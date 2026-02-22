// add more character poses to animate the movement.
using Android.Content;    // Context
using Android.Graphics;
using Android.OS;
using System;
using System.ComponentModel;
using System.Threading;    // Bitmap

namespace YaliNatowiczProject
{
    public class Player
    {
        private readonly Context context;
        private readonly Bitmap[] bitmaps;
        private readonly Bitmap idleBitmap;
        private readonly int initialX=210, initialY=1330;
        private int x, y;
        private bool headedRight;

        private int currentFrameIndex;
        private int frameDelayCounter;
        private const int FRAME_DELAY_SPEED = 3;

        Handler handler;
        public bool stop;
        public int Stamina { get;  private set; }
        public Player(Context context, Handler handler)
        {
            this.context = context;
            bitmaps = new Bitmap[]{
            BitmapFactory.DecodeResource(context.Resources, Resource.Drawable.monkey_anim_onbranch_0),
            BitmapFactory.DecodeResource(context.Resources, Resource.Drawable.monkey_anim_jump_1),
            BitmapFactory.DecodeResource(context.Resources, Resource.Drawable.monkey_anim_jump_2),
            BitmapFactory.DecodeResource(context.Resources, Resource.Drawable.monkey_anim_jump_3),
            BitmapFactory.DecodeResource(context.Resources, Resource.Drawable.monkey_anim_jump_4),
            BitmapFactory.DecodeResource(context.Resources, Resource.Drawable.monkey_anim_jump_5),
            BitmapFactory.DecodeResource(context.Resources, Resource.Drawable.monkey_anim_jump_6)};
            idleBitmap = bitmaps[0];
            x = initialX;
            y = initialY;
            Stamina = 2;
            headedRight = true;

            currentFrameIndex = -1;
            this.handler = handler;
        }
        public Bitmap GetCurrentBitmap()
        {
            Bitmap bmpToDraw;

            if (currentFrameIndex == -1 || currentFrameIndex >= bitmaps.Length)
            {
                bmpToDraw = idleBitmap;
            }
            else
            {
                bmpToDraw = bitmaps[currentFrameIndex];
            }

            // If we are heading Right, we flip the image (assuming source images face Left)
            if (headedRight)
            {
                return FlipBitmap(bmpToDraw);
            }

            return bmpToDraw;
        }
        private Bitmap FlipBitmap(Bitmap src)
        {
            Matrix matrix = new Matrix();
            matrix.PreScale(-1.0f, 1.0f); // Mirror horizontally
            return Bitmap.CreateBitmap(src, 0, 0, src.Width, src.Height, matrix, true);
        }
        public void AdvanceAnimation()
        {
            frameDelayCounter++;
            if (frameDelayCounter >= FRAME_DELAY_SPEED)
            {
                frameDelayCounter = 0;
                currentFrameIndex++;
                // If animation finishes, stay on the last frame or reset? 
                // Let's loop the last few frames if falling, or stop at end.
                if (currentFrameIndex >= bitmaps.Length)
                {
                    currentFrameIndex = bitmaps.Length - 1;
                }
            }
        }

        public void ResetAnimation()
        {
            currentFrameIndex = -1; // Reset to idle
            frameDelayCounter = 0;
        }

        public void StartJumpAnimation()
        {
            currentFrameIndex = 0;
        }
        public void Relocate()
        {
            this.x = initialX;
            this.y = initialY;
            Stamina = 2;
            headedRight = true;
        }
        public void SetX(int x)
        {
            this.x = x;
        }
        public void Right()
        {
            x += 18;
        }
        public void Left()
        {
            x -= 18;
        }
        public void AddToY(int dy)
        {
            y -= dy;
        }
        public void Slide()
        {
            y+=2;
        }
        public int GetX()   { return x; }
        public int GetY() { return y; }

        public void DrainStamina()
        {
            Stamina--;
        }
        public void RestoreStamina()
        {
            if(Stamina ==0)
                Stamina = 2;
        }
        public void SwitchDir()
        {
            headedRight = ! headedRight;
        }
        public bool GetIsRight()
        {
            return headedRight;
        }
    }
}