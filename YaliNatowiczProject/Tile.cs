//******Inheritance, Polymorphism ?!*************
using Android.Graphics;
using System;    // Bitmap

namespace YaliNatowiczProject
{
    public class Tile
    {
        public Bitmap Bitmap { get; }
        public char TileType { get; }
        public bool IsSpike { get; private set; }
        public bool IsBanana { get; private set; }
        public Tile(Bitmap bitmap, char tileType)
        {
            Bitmap = bitmap;
            TileType = tileType;
            IsSpike = false;
            IsBanana = false;
        }
        public void SetSpike()
        {
            if(TileType == 'l' || TileType == 'r')
                IsSpike = true;
        }
        public void SetBanana(bool isBanana)
        {
            if (TileType == 'l' || TileType == 'r')
                IsBanana = isBanana;
        }
    }
}