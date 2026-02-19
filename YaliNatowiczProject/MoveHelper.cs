//make moovement smoother. collission checking better.
using Android.App;
using Android.Content;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using Java.Lang;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using YaliNatowiczProject.YaliNatowiczProject;

namespace YaliNatowiczProject
{
    public class MoveHelper
    {
        private readonly Player player;
        private readonly Handler handler;
        private readonly int tileSize;
        private const int normalJumpForce = 18;
        private const int strongJumpForce = 25;
        private const int gravity = -10;

        private bool animate = true;
        private bool slidingDown = false;
        private bool jumpRight;
        private int playerDY;

        // callbacks (GameMap provides these)
        private readonly Func<int,char, int> GetBranch;
        private readonly Func<int> GetPlayerTileY;
        private readonly Func<bool> PlayerHitSpike;
        private readonly Func<bool> PlayerHitEndOfScreen;
        private readonly Action OnPlayerLost;
        private readonly Action<int> MoveMap;
        private readonly Action Invalidate;


        readonly SoundHelper sound;
        public MoveHelper(SoundHelper sound, Player player,Handler handler,int tileSize,Func<int,char, int> GetBranch,Func<bool> PlayerHitSpike, Action OnPlayerLost,Action Invalidate, Action<int> MoveMap, Func<int> GetPlayerTileY, Func<bool> PlayerHitEndOfScreen)
        {
            this.player = player;
            this.handler = handler;
            this.tileSize = tileSize;
            this.GetBranch = GetBranch;
            this.PlayerHitSpike = PlayerHitSpike;
            this.OnPlayerLost = OnPlayerLost;
            this.Invalidate = Invalidate;
            this.MoveMap = MoveMap;
            this.GetPlayerTileY = GetPlayerTileY;
            this.PlayerHitEndOfScreen = PlayerHitEndOfScreen;
            this.sound = sound;
        }
        public bool Land(int targetX)
        {
            int px = player.GetX();
            if (targetX > 0 && System.Math.Abs(px - targetX) <= 14)
            {
                if (PlayerHitSpike())
                {
                    OnPlayerLost();
                    return true;
                }
                sound.PlayLand();
                sound.StartSlide();
                slidingDown = true;
                player.RestoreStamina();

                SlideDown();
                return true;
            }
            return false;
        }
        public void StartJump(bool isLong)
        {
            if (animate && player.Stamina>0)
            {
                sound.StopSlide();
                sound.PlayJump();
                handler.RemoveCallbacksAndMessages(null);
                slidingDown = false;
                player.StartJumpAnimation();

                playerDY = isLong ? strongJumpForce : normalJumpForce;
                jumpRight = player.GetIsRight();
                AnimateYAxis();
                if(jumpRight)
                    MoveRight();
                else
                    MoveLeft();
                player.SwitchDir();
                player.DrainStamina();
            }
        }
        private void AnimateYAxis()
        {
            if (animate && !slidingDown)
            {
                playerDY += gravity / 10;
                if (playerDY < -25) playerDY = -25;

                player.AddToY(playerDY);

                int desiredScreenY = 1330; 
                int delta = player.GetY() - desiredScreenY;
                int smoothDelta = delta / 15; 
                MoveMap(-smoothDelta);

                int tileY = GetPlayerTileY();
                int px = player.GetX();
                if (PlayerHitEndOfScreen())
                {
                    OnPlayerLost();
                    return;
                }
                if (PlayerHitSpike())
                {
                    OnPlayerLost();
                    return;
                }
                Invalidate();
                handler.PostDelayed(AnimateYAxis, 16);
            }
        }


        public void MoveRight()
        {
            if (animate && jumpRight)
            {
                int tileY = GetPlayerTileY();
                int targetX = GetBranch(tileY,'r') * tileSize - 100;
                player.Right();
                if (PlayerHitEndOfScreen())
                {
                    OnPlayerLost();
                    return;
                }
                if (Land(targetX))
                    return;
                handler.PostDelayed(MoveRight, 16);
            }
        }
        public void MoveLeft()
        {
            if (animate && !jumpRight)
            {
                player.AdvanceAnimation();
                int tileY = GetPlayerTileY();
                int leftB = GetBranch(tileY, 'l');
                int targetX = leftB * tileSize + tileSize;
                player.Left();
                if (PlayerHitEndOfScreen())
                {
                    OnPlayerLost();
                    return;
                }
                if (Land(targetX))
                    return;
                handler.PostDelayed(MoveLeft, 16);
            }
        }
        public void SlideDown()
        {
            if (!animate || !slidingDown)
                return;

            player.Slide();

            int tileY = GetPlayerTileY();

            if (GetBranch(tileY, 'a') < 0)
            {
                sound.StopSlide();
                slidingDown = false;
                playerDY = 0; 

                handler.RemoveCallbacksAndMessages(null);

                AnimateYAxis(); 
                return;
            }
            Invalidate();
            handler.PostDelayed(SlideDown, 16);
        }
        public void Stop()
        {
            animate = false;
            handler.RemoveCallbacksAndMessages(null);
        }

        public void Resume()
        {
            animate = true;
        }
    }
}