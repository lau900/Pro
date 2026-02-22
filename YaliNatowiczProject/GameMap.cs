// animate movement  - more poses. add banana gathering.
using Android.App;          // Dialog
using Android.Content;      // Context
using Android.Content.Res;  // AssetManager
using Android.Graphics;     // Canvas, Paint, Color
using Android.OS;           // Handler
using Android.Views;        // View, MotionEvent
using Android.Widget;       // Button, TextView
using AndroidX.LocalBroadcastManager.Content;
using System;   // EventArgs, Exception
using System.IO;    // StreamReader
using System.Threading;
using YaliNatowiczProject.YaliNatowiczProject;
using Bitmap = Android.Graphics.Bitmap; //Bitmap
using Java.Lang;

namespace YaliNatowiczProject
{
    public class GameMap : SurfaceView, ISurfaceHolderCallback, IRunnable
    {
        private readonly Bitmap bgBitmap, branchLeft, branchRight, spikesLeft, spikesRight, banana;
        private readonly Paint p, pTitle, pWhite;
        private readonly Handler handler;
        private Tile[,] map;

        private int score, height, width, mapDY;
        private Dialog pauseDialog, lostDialog;
        private readonly Player monkey;
        private bool animate = true;
        private const int tileSize = 217; // fixed tile size
        private const int initialMapDY = tileSize * 80 - tileSize * 10;

        readonly SoundHelper sound;
        private readonly MoveHelper mh;

        private long touchStartTime;
        private const long LONG_PRESS_THRESHOLD = 250;

        readonly ISharedPreferences sp;
        private readonly bool difficulty;
        //RectF r;

        public Action<int> OnGameFinished;

        private System.Threading.Thread gameThread;
        private bool isRunning = false;
        private readonly ISurfaceHolder surfaceHolder;
        public GameMap(Context context, bool gameplay, bool difficulty, int volume, SoundHelper sound) : base(context)
        {
            surfaceHolder = Holder;
            surfaceHolder.AddCallback(this);


            Toast.MakeText(context, "GAMEPLAY: " + gameplay + ", DIFFICULTY: " + difficulty + ", VOLUME: " + volume, ToastLength.Long).Show();
            this.difficulty = difficulty;
            this.sound = sound;
            mapDY = initialMapDY;
            bgBitmap = BitmapFactory.DecodeResource(context.Resources, Resource.Drawable.bg_green);
            spikesLeft = BitmapFactory.DecodeResource(context.Resources, Resource.Drawable.spikes_left);
            spikesRight = BitmapFactory.DecodeResource(context.Resources, Resource.Drawable.spikes_right);
            branchLeft = BitmapFactory.DecodeResource(context.Resources, Resource.Drawable.left_branch);
            branchRight = BitmapFactory.DecodeResource(context.Resources, Resource.Drawable.right_branch);
            banana = BitmapFactory.DecodeResource(context.Resources, Resource.Drawable.banana);

            handler = new Handler(Looper.MainLooper);
            score = 0;

            monkey = new Player(context, handler);

            p = new Paint();
            pWhite = new Paint();
            pWhite.Color = Android.Graphics.Color.White;
            p.Color = new Android.Graphics.Color(255, 255, 246, 143);
            pTitle = new Paint();
            pTitle.Color = new Android.Graphics.Color(255, 255, 246, 143);
            pTitle.TextAlign = Paint.Align.Center;
            pTitle.TextSize = 100;

            LoadMapFile("Map.txt");
            sp = context.GetSharedPreferences("temp_best_score", Android.Content.FileCreationMode.Private);

            mh = new MoveHelper(sound, monkey, handler, tileSize, BranchInLine, PlayerHitSpike, OpenPlayerLostDialog, () => { }, MoveMap, GetPlayerTileY, PlayerHitEndOfScreen);

            //r = new RectF(monkey.GetX(), monkey.GetY(), monkey.GetX()-100, monkey.GetY()-100);
        }
        public void SurfaceCreated(ISurfaceHolder holder)
        {
            isRunning = true;
            gameThread = new System.Threading.Thread(Run);
            gameThread.Start();
        }

        public void SurfaceChanged(ISurfaceHolder holder, Format format, int width, int height)
        {
            //ISurfaceHolderCallback צריך את הפונקציה כדי לממש ממשק 
        }

        public void SurfaceDestroyed(ISurfaceHolder holder)
        {
            isRunning = false;
            try
            {
                gameThread.Join();
            }
            catch (System.Exception e)
            {
                System.Diagnostics.Debug.WriteLine(e.Message);
            }
        }
        public void Run()
        {
            while (isRunning)
            {
                if (!surfaceHolder.Surface.IsValid)
                    continue;

                Canvas canvas = null;
                try
                {
                    canvas = surfaceHolder.LockCanvas();
                    if (canvas != null)
                    {
                        lock (surfaceHolder)
                        {
                            DrawGame(canvas);
                        }
                    }
                }
                catch (System.Exception e)
                {
                    System.Console.WriteLine(e.Message);
                }
                finally
                {
                    if (canvas != null)
                    {
                        surfaceHolder.UnlockCanvasAndPost(canvas);
                    }
                }
            }
        }
        private void SetExtrasToMap(int x, int y, bool difficulty)
        {
            if (difficulty)
            {
                if (map[y, x] != null && y % 2 == 1)
                    map[y, x].SetSpike();
                if (map[y, x] != null && !map[y, x].IsSpike)
                    if (y % 5 == 2)
                        map[y, x].SetBanana(true);
            }
            else
            {
                if (map[y, x] != null && y % 4 == 1)
                    map[y, x].SetSpike();
                if (map[y, x] != null && !map[y, x].IsSpike)
                    if (y % 5 == 2)
                        map[y, x].SetBanana(true);
            }
        }
        private bool PlayerHitSpike() // במקום לבדוק עם איקס של שחקן שווה לאיקס של כמה תיילים, לבדוק טווח איקסים של שחקן עבור טייל אחד.
        {
            int tileY = GetPlayerTileY();
            int tileX = monkey.GetX() / tileSize;

            if (tileY >= 0 && tileY < height && tileX >= 0 && tileX < width - 1)
            {
                Tile tile = map[tileY, tileX];
                Tile tile2 = map[tileY, tileX + 1];
                return tile != null && tile.IsSpike || tile2 != null && tile2.IsSpike;
            }
            return false;
        }
        private bool PlayerGathersB() // במקום לבדוק עם איקס של שחקן שווה לאיקס של כמה תיילים, לבדוק טווח איקסים של שחקן עבור טייל אחד.
        {
            int tileY = GetPlayerTileY();
            int tileX = monkey.GetX() / tileSize;

            if (tileY >= 0 && tileY < height && tileX >= 0 && tileX < width - 1)
            {
                Tile tile = map[tileY, tileX];
                Tile tile2 = map[tileY, tileX + 1];
                if(tile != null && tile.IsBanana)
                {
                    score += 50;
                    tile.SetBanana(false);
                }
                else if(tile2 != null && tile2.IsBanana)
                {
                    score += 50;
                    tile2.SetBanana(false);
                }
            }
            return false;
        }
        private bool PlayerHitEndOfScreen()
        {
            int playerY = monkey.GetY();
            int playerX = monkey.GetX();
            return (playerX >= width * tileSize || playerX <= 0 || playerY >= height * tileSize || playerY <= 0);
        }
        private int GetPlayerTileY()
        {
            return (monkey.GetY() + mapDY) / tileSize;
        }
        private void LoadMapFile(string filename)
        {
            string mapdata = LoadMapFromAssets(filename); // מחרוזת שהיא התוכן של הקובץ
            string[] rows = mapdata.Split(new char[] { '\n' }, StringSplitOptions.RemoveEmptyEntries); //מערך של מחרוזות, כל מחרוזת היא שורה בטקסט
            this.height = rows.Length;
            this.width = rows[0].Trim().Length;
            map = new Tile[height, width];
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    string row = rows[y].Trim(); //הסרנו מהמחרוזת רווחים, ותווים שמציינים מעבר שורה
                    map[y, x] = CreateTile(row[x]);
                    SetExtrasToMap(x, y, difficulty);
                }
            }
        }

        private string LoadMapFromAssets(string filename)
        {
            string mapData;
            try
            {
                AssetManager am = Context.Assets;
                using (StreamReader reader = new StreamReader(am.Open(filename)))
                {
                    mapData = reader.ReadToEnd();
                }
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine("Error loading map: " + ex.Message);
                return string.Empty;
            }
            return mapData;
        }
        public override bool OnTouchEvent(MotionEvent e)
        {
            if (e.Action == MotionEventActions.Down)
            {
                if ((int)e.GetX() <= 150 && (int)e.GetY() <= 150)
                {
                    OpenExitDialog();
                    return true;
                }
            }

            if (e.Action == MotionEventActions.Down)
            {
                touchStartTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            }
            else if (e.Action == MotionEventActions.Up)
            {
                long duration = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() - touchStartTime;

                if (duration > LONG_PRESS_THRESHOLD)
                {
                    PlayerClicks(true); 
                }
                else
                {
                    PlayerClicks(false);
                }
            }

            return true;
        }
        private void PlayerClicks(bool isLongClick)
        {
            mh.StartJump(isLongClick);
        }
        public int BranchInLine(int line, char branch) // a-all, l-left, r-right
        {
            if (line < 0 || line >= map.GetLength(0))
                return -1;

            for (int i = 0; i < map.GetLength(1); i++)
            {
                var tile = map[line, i];

                if (tile != null)
                {
                    if (branch == 'r' && tile.TileType == 'r')
                        return i;

                    if (branch == 'l' && tile.TileType == 'l')
                        return i;

                    if (branch == 'a' && (tile.TileType == 'l' || tile.TileType == 'r'))
                        return i;
                }
            }
            return -1;
        }

        private void MoveMap(int dy)
        {
            if (animate)
            {
                lock (surfaceHolder)
                {
                    mapDY -= dy;
                    if(dy>0)
                        score++;
                }
            }
        }
        private void OpenPlayerLostDialog()
        {
            animate = false;
            handler.RemoveCallbacksAndMessages(null);

            sound.StopSlide();
            sound.PlayLost();

            var editor = sp.Edit();
            int currrentBest = sp.GetInt("temp_best_score", 0);
            if (score > currrentBest)
                editor.PutInt("temp_best_score", score);
            editor.Commit();

            lostDialog = new Dialog(Context);
            lostDialog.SetContentView(Resource.Layout.lost_dialog);
            lostDialog.SetCancelable(false);
            Button btPlayAgain = (Button)lostDialog.FindViewById(Resource.Id.btplayagain);
            Button btBack = (Button)lostDialog.FindViewById(Resource.Id.btbackhome);
            TextView tvScore = (TextView)lostDialog.FindViewById(Resource.Id.tvgamescore);
            tvScore.Text = "YOUR SCORE: " + score;
            btPlayAgain.Click += BtPlayAgain_Click;
            btBack.Click += BtBack_Click;
            lostDialog.Show();
        }

        private void BtBack_Click(object sender, EventArgs e)
        {
            sound.PlaySelect();
            OnGameFinished?.Invoke(sp.GetInt("temp_best_score", 0));
        }

        private void BtPlayAgain_Click(object sender, EventArgs e)
        {
            sound.PlaySelect();
            lock (surfaceHolder) 
            {
                this.mapDY = initialMapDY;
                this.score = 0;
                this.monkey.Relocate();
                this.animate = true;
            }
            lostDialog.Dismiss();
        }

        private void OpenExitDialog()
        {
            sound.StopSlide();
            sound.PlaySelect();
            this.animate = false;
            pauseDialog = new Dialog(Context);
            pauseDialog.SetContentView(Resource.Layout.pause_dialog);
            pauseDialog.SetCancelable(false);
            Button btResume = (Button)pauseDialog.FindViewById(Resource.Id.btresume);
            Button btEndGame = (Button)pauseDialog.FindViewById(Resource.Id.btendgame);
            TextView tvTempScore = (TextView)pauseDialog.FindViewById(Resource.Id.tvtempgamescore);
            tvTempScore.Text = "YOUR SCORE: " + score;
            btResume.Click += BtResume_Click;
            btEndGame.Click += BtEndGame_Click;
            pauseDialog.Show();
        }

        private void BtEndGame_Click(object sender, EventArgs e)
        {
            sound.PlaySelect();
            isRunning = false;
            try { gameThread.Join(); } catch { }
            OnGameFinished?.Invoke(sp.GetInt("temp_best_score", 0));
        }

        private void BtResume_Click(object sender, EventArgs e)
        {
            sound.PlaySelect();
            this.animate = true;
            mh.Resume();
            pauseDialog.Dismiss();
        }
        public Tile CreateTile(char tiletype)
        {
            switch (tiletype)
            {
                case 'r':
                    return new Tile(branchRight, tiletype);
                case 'l':
                    return new Tile(branchLeft, tiletype);
                default:
                    return null;
            }
        }
        protected void DrawGame(Canvas canvas)
        {
            canvas.DrawBitmap(bgBitmap, 0, 0, null);

            for (int y = 0; y < this.height; y++)
            {
                for (int x = 0; x < this.width; x++)
                {
                    if (map[y, x] != null)
                    {
                        canvas.DrawBitmap(map[y, x].Bitmap, x * tileSize, y * tileSize - mapDY, null);
                        if (map[y, x].IsSpike)
                        {
                            switch (map[y, x].TileType)
                            {
                                case 'r':
                                    canvas.DrawBitmap(spikesRight, (x - 1) * tileSize, y * tileSize - mapDY, null);
                                    break;
                                case 'l':
                                    canvas.DrawBitmap(spikesLeft, (x + 1) * tileSize, y * tileSize - mapDY, null);
                                    break;

                            }
                        }
                        if (map[y, x].IsBanana)
                        {
                            switch (map[y, x].TileType)
                            {
                                case 'r':
                                    canvas.DrawBitmap(banana, (x - 1) * tileSize, y * tileSize - mapDY, null);
                                    break;
                                case 'l':
                                    canvas.DrawBitmap(banana, (x + 1) * tileSize, y * tileSize - mapDY, null);
                                    break;

                            }
                        }
                    }
                }
            }
            canvas.DrawCircle(100, 100, 70, p);
            canvas.DrawRect(76, 67, 90, 133, pWhite);
            canvas.DrawRect(110, 67, 124, 133, pWhite);
            canvas.DrawText(score.ToString(), canvas.Width / 2, 150, pTitle);
            canvas.DrawBitmap(monkey.GetCurrentBitmap(), monkey.GetX(), monkey.GetY(), null);
        }
        public void PauseGameLoop()
        {
            this.animate = false;
            isRunning = false;
            mh.Stop();
            handler.RemoveCallbacksAndMessages(null);
        }
        public void ResumeGameLoop()
        {
            if (!isRunning && surfaceHolder.Surface.IsValid)
            {
                isRunning = true;
                gameThread = new System.Threading.Thread(Run);
                gameThread.Start();
            }
        }
    }
}
