// all good.
using Android.App;  // Activity
using Android.Content;  // Context (passed to GameMap)
using Android.Icu.Text;
using Android.OS;
using Android.Widget;
using AndroidX.LocalBroadcastManager.Content;
using System;
using System.Threading.Tasks;
using YaliNatowiczProject.YaliNatowiczProject;   // Bundle

namespace YaliNatowiczProject
{
    [Activity(Label = "GameActivity")]
    public class GameActivity : Activity
    {
        GameMap g;
        SoundHelper sound;
        //bool userAskBack = false;
        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
            bool gameplay = Intent.GetBooleanExtra("gameplay", false);
            bool difficulty = Intent.GetBooleanExtra("difficulty", false);
            int volume = Intent.GetIntExtra("volume", 0);
            sound = new SoundHelper(this, volume);
            Intent.GetBooleanExtra("gameplay", false);
            g = new GameMap(this, gameplay, difficulty, volume, sound);
            SetContentView(g);
            g.OnGameFinished = FinishGame;
            //g.t.Start();
        }

        private void FinishGame(int score)
        {
            Intent intent = new Intent();
            intent.PutExtra("score", score);
            SetResult(Result.Ok, intent);
            Finish();
        }
        //protected override void OnResume()
        //{
        //    base.OnResume();
        //    if (g != null)
        //    {
        //        g.resume();
        //    }
        //}
        protected override void OnPause()
        {
            base.OnPause();
            if (g != null)
            {
                g.PauseGameLoop();
            }
        }
        protected override void OnResume()
        {
            base.OnResume();
            if (g != null)
            {
                g.ResumeGameLoop();
            }
        }
    }
}