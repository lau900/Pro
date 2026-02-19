//******add actual mp3*************
using Android.App;  // Activity
using Android.Content;
using Android.Media;
using Android.OS;   // Bundle
using Android.Widget;     // Buttons, SeekBar
using System;
using YaliNatowiczProject.YaliNatowiczProject;   // EventArgs

namespace YaliNatowiczProject
{
    [Activity(Label = "SettingsActivity")]
    public class SettingsActivity : Activity
    {
        Button btHome, btDifficulty;
        SeekBar sbVolume;
        bool isAdvanced;
        int volume;
        ISharedPreferences prefs;
        const string KEY_SETTINGS = "settings";
        const string KEY_DIFFICULTY = "difficulty_advanced";
        const string KEY_VOLUME = "sound_volume";
        SoundHelper sound;

        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
            SetContentView(Resource.Layout.settings);

            sbVolume = (SeekBar)FindViewById(Resource.Id.sbvolume);
            btHome = (Button)FindViewById(Resource.Id.bthomesettings);
            btDifficulty = (Button)FindViewById(Resource.Id.btdifficulty);

            prefs = GetSharedPreferences(KEY_SETTINGS, FileCreationMode.Private);
            isAdvanced = prefs.GetBoolean(KEY_DIFFICULTY, false); // Default difficulty is easy.
            volume = prefs.GetInt(KEY_VOLUME, 0); // Default volume is 0.
            sbVolume.Progress = volume;
            btDifficulty.Text = isAdvanced ? "Difficulty: ADVANCED" : "Difficulty: BEGINNER";

            sbVolume.StopTrackingTouch += SbVolume_StopTrackingTouch;
            btHome.Click += BtHome_Click;
            btDifficulty.Click += BtDifficulty_Click;

            sound = new SoundHelper(this, volume);
        }

        private void SbVolume_StopTrackingTouch(object sender, SeekBar.StopTrackingTouchEventArgs e) //data saved when user lifts finger from screen.
        {
            var editor = prefs.Edit();
            editor.PutInt(KEY_VOLUME, sbVolume.Progress);
            editor.Apply();
            sound.UpdateVolume(prefs.GetInt(KEY_VOLUME, 0));
            sound.PlaySelect();
        }

        private void BtDifficulty_Click(object sender, EventArgs e)
        {
            isAdvanced = !isAdvanced;
            btDifficulty.Text = isAdvanced ? "Difficulty: advanced" : "Difficulty: beginner";
            var editor = prefs.Edit();
            editor.PutBoolean(KEY_DIFFICULTY, isAdvanced);
            editor.Apply();
            sound.PlaySelect();
        }

        private void BtHome_Click(object sender, EventArgs e)
        {
            Intent intent = new Intent();
            intent.PutExtra("difficulty", prefs.GetBoolean(KEY_DIFFICULTY, false));
            intent.PutExtra("volume", prefs.GetInt(KEY_VOLUME, 0));
            SetResult(Result.Ok, intent);
            Finish();
            sound.PlaySelect();
        }
    }
}