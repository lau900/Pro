// background music..
using Android.App;
using Android.Content;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace YaliNatowiczProject
{
    using Android.Content;
    using Android.Media;

    namespace YaliNatowiczProject
    {
        public class SoundHelper
        {
            private readonly SoundPool soundPool;
            private readonly int jumpSoundId, landSoundId, lostSoundId, slideSoundId, selectSoundId, pickUpSoundId;
            private int slideStreamId;
            private float volume;
            public SoundHelper(Context context, float initialVolume)
            {
                this.volume = initialVolume;
                AudioAttributes audioAttributes = new AudioAttributes.Builder()
                    .SetUsage(AudioUsageKind.Game)
                    .SetContentType(AudioContentType.Sonification)
                    .Build();

                soundPool = new SoundPool.Builder()
                    .SetMaxStreams(5)
                    .SetAudioAttributes(audioAttributes)
                    .Build();

                jumpSoundId = soundPool.Load(context, Resource.Raw.Jump2, 1);
                landSoundId = soundPool.Load(context, Resource.Raw.Land2, 1);
                lostSoundId = soundPool.Load(context, Resource.Raw.Lost, 1);
                slideSoundId = soundPool.Load(context, Resource.Raw.Slide, 1);
                selectSoundId = soundPool.Load(context, Resource.Raw.Select, 1);
                pickUpSoundId = soundPool.Load(context, Resource.Raw.PickUp2, 1);
            }
            public void UpdateVolume(float newVolume)
            {
                this.volume = newVolume;

                if (slideStreamId != 0)
                {
                    soundPool.SetVolume(slideStreamId, volume, volume);
                }
            }
            public void PlayJump() => soundPool.Play(jumpSoundId, volume, volume, 1, 0, 1.0f);
            public void PlayLand() => soundPool.Play(landSoundId, volume, volume, 1, 0, 1.0f);
            public void PlayLost() => soundPool.Play(lostSoundId, volume, volume, 2, 0, 1.0f);

            public void PlaySelect() => soundPool.Play(selectSoundId, volume, volume, 2, 0, 1.0f);
            public void StartSlide()
            {
                if (slideStreamId == 0)
                    slideStreamId = soundPool.Play(slideSoundId, volume, volume, 1, -1, 1.0f);
            }

            public void StopSlide()
            {
                if (slideStreamId != 0)
                {
                    soundPool.Stop(slideStreamId);
                    slideStreamId = 0;
                }
            }

            public void Release() => soundPool.Release();
        }
    }
}