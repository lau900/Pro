// all good.
using Android.App;  // Activity, Dialog
using Android.Content;  // Intent
using Android.Icu.Text;
using Android.OS;   // Bundle
using Android.Runtime;  // GeneratedEnum (permissions callback)
using Android.Widget;   // Button, EditText
using System;
using YaliNatowiczProject.YaliNatowiczProject;   // EventArgs

namespace YaliNatowiczProject
{
    [Activity(Label = "Peak", Theme = "@style/AppTheme", MainLauncher = true)] // Icon = "@mipmap/app_icon"
    public class MainActivity : Activity
    {
        Button btUser, btPlay, btStats, btSettings, btSetUser, btDismiss, btDismissEdit, btChangePassword, btUnregister;
        EditText etPassword, etUserName, etEditPassword;
        Dialog userDialog;
        User user;
        private IDisposable _subscription;

        const int REQUEST_GAME = 1001;
        const int REQUEST_SETTINGS = 0110;

        bool difficulty = false;
        int volume = 0;

        SoundHelper sound;

        ISharedPreferences sp;
        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
            Xamarin.Essentials.Platform.Init(this, savedInstanceState);
            SetContentView(Resource.Layout.activity_main);
            
            sound = new SoundHelper(this, volume);

            btUser = (Button)FindViewById(Resource.Id.btuser);
            btPlay = (Button)FindViewById(Resource.Id.btplay);
            btStats = (Button)FindViewById(Resource.Id.btstats);
            btSettings = (Button)FindViewById(Resource.Id.btsettings);
            _subscription = FireBaseHelper.firebase.Child("Users").AsObservable<User>().Subscribe(d =>
            {
                Console.WriteLine($"Event: {d.EventType}, User: {d.Object.UserName}");
            });

            btUser.Click += BtUser_Click;
            btPlay.Click += BtPlay_Click;
            btStats.Click += BtStats_Click;
            btSettings.Click += BtSettings_Click;
            ChangeConnectionUser();
        }

        private async void ChangeConnectionUser()
        {
            user = null;   
            sp = this.GetSharedPreferences("username", Android.Content.FileCreationMode.Private);
            var editor = sp.Edit();
            string registeredUserName = Intent.GetStringExtra("username");
            if (!string.IsNullOrEmpty(registeredUserName))
            {
                user = await FireBaseHelper.Get(registeredUserName);
                editor.PutString("username", registeredUserName);
                editor.Commit();
            }
            if(!string.IsNullOrEmpty(sp.GetString("username", "")))
                user = await FireBaseHelper.Get(sp.GetString("username",""));
        }

        private void BtUser_Click(object sender, EventArgs e)
        {
            if(user!=null)
               Toast.MakeText(this, "BEST SCORE: "+user.BestScore, ToastLength.Short).Show();
            userDialog = new Dialog(this);
            if (user == null)
                ShowRegistrationDialog();
            else
                ShowEditDialog();
            sound.PlaySelect();
        }

        private void ShowEditDialog()
        {
            userDialog.SetContentView(Resource.Layout.edit_dialog);
            etEditPassword = (EditText)userDialog.FindViewById(Resource.Id.etchangepassword);
            btChangePassword = (Button)userDialog.FindViewById(Resource.Id.btedit);
            btDismissEdit = (Button)userDialog.FindViewById(Resource.Id.btcloseedit);
            btUnregister = (Button)userDialog.FindViewById(Resource.Id.btunregister);
            TextView tvEdit = (TextView)userDialog.FindViewById(Resource.Id.tvedit);
            tvEdit.Text = "EDIT " + user.UserName + "'S USER";
            btChangePassword.Click -= BtChangePassword_Click;
            btChangePassword.Click += BtChangePassword_Click;
            btDismissEdit.Click -= BtDismissEdit_Click;
            btDismissEdit.Click += BtDismissEdit_Click;
            btUnregister.Click -= BtUnregister_Click;
            btUnregister.Click += BtUnregister_Click;
            userDialog.SetCancelable(false);
            userDialog.Show();
        }

        private void ShowRegistrationDialog()
        {
            userDialog.SetContentView(Resource.Layout.registration_dialog);
            etPassword = (EditText)userDialog.FindViewById(Resource.Id.etpassword);
            etUserName = (EditText)userDialog.FindViewById(Resource.Id.etusername);
            btSetUser = (Button)userDialog.FindViewById(Resource.Id.btadd);
            btDismiss = (Button)userDialog.FindViewById(Resource.Id.btclose);
            btSetUser.Click -= BtSetUser_Click;
            btSetUser.Click += BtSetUser_Click;
            btDismiss.Click -= BtDismiss_Click;
            btDismiss.Click += BtDismiss_Click;
            userDialog.SetCancelable(false);
            userDialog.Show();
        }
        private void BtUnregister_Click(object sender, EventArgs e)
        {
            sound.PlaySelect();
            sp = this.GetSharedPreferences("username", Android.Content.FileCreationMode.Private);
            var editor = sp.Edit();
            editor.PutString("username", "");
            editor.Commit();
            ChangeConnectionUser();
            userDialog.Dismiss();
        }

        private void BtDismissEdit_Click(object sender, EventArgs e)
        {
            userDialog.Dismiss();
            sound.PlaySelect();
        }

        private async void BtChangePassword_Click(object sender, EventArgs e) // Change password logic here
        {
            sound.PlaySelect();
            if (user == null)
            {
                user.Password = etPassword.Text;
                await FireBaseHelper.Update(user);
                userDialog.Dismiss();
            }
        }

        private void BtDismiss_Click(object sender, EventArgs e)
        {
            userDialog.Dismiss();
            sound.PlaySelect();
        }

        private async void BtSetUser_Click(object sender, EventArgs e)
        {
            sp = this.GetSharedPreferences("username", Android.Content.FileCreationMode.Private);
            bool exists = await FireBaseHelper.Exist(etUserName.Text);
            if (string.IsNullOrEmpty(etUserName.Text) || string.IsNullOrEmpty(etPassword.Text))
            {
                Toast.MakeText(this, "please make sure you have typed in your password and username.", ToastLength.Long).Show();
            }
            else if (!exists)
            {
                user = new User(etUserName.Text, etPassword.Text);
                await FireBaseHelper.Add(user);
                var editor = sp.Edit();
                editor.PutString("username", etUserName.Text);
                editor.Commit();
                ChangeConnectionUser();
                userDialog.Dismiss();
            }
            else
            {
                User regUser = await FireBaseHelper.Get(etUserName.Text);
                if (regUser.UserName == etUserName.Text && regUser.Password == etPassword.Text)
                {
                    var editor = sp.Edit();
                    editor.PutString("username", etUserName.Text);
                    editor.Commit();
                    ChangeConnectionUser();
                    userDialog.Dismiss();
                }
            }
            sound.PlaySelect();
        }

        private void BtSettings_Click(object sender, EventArgs e)
        {
            Intent intent = new Intent(this, typeof(SettingsActivity));
            StartActivityForResult(intent, REQUEST_SETTINGS);
            sound.PlaySelect();
        }

        private void BtStats_Click(object sender, EventArgs e)
        {
            Intent intent = new Intent(this, typeof(StatsActivity));
            if (user != null)
                intent.PutExtra("registered", user.UserName);
            sound.PlaySelect();
            StartActivity(intent);
        }

        private void BtPlay_Click(object sender, EventArgs e)
        {
            Intent intent = new Intent(this, typeof(GameActivity));
            intent.PutExtra("difficulty", difficulty);
            intent.PutExtra("volume", volume);
            sound.PlaySelect();
            StartActivityForResult(intent, REQUEST_GAME);
        }
        protected override async void OnActivityResult(int requestCode, Result resultCode, Intent intent)
        {
            base.OnActivityResult(requestCode, resultCode, intent);

            if (requestCode == REQUEST_GAME && resultCode == Result.Ok)
            {
                int score = intent.GetIntExtra("score", 0);
                if (user != null)
                {
                    user.SetBestScore(score);
                    await FireBaseHelper.Update(user);
                }
            }
            else if (requestCode == REQUEST_SETTINGS && resultCode == Result.Ok)
            {
                difficulty = intent.GetBooleanExtra("difficulty", false);
                volume = intent.GetIntExtra("volume", 0);
            }
        }

        protected override void OnDestroy()
        {
            _subscription?.Dispose();
            base.OnDestroy();
        }
        public override void OnRequestPermissionsResult(int requestCode, string[] permissions, [GeneratedEnum] Android.Content.PM.Permission[] grantResults)
        {
            Xamarin.Essentials.Platform.OnRequestPermissionsResult(requestCode, permissions, grantResults);

            base.OnRequestPermissionsResult(requestCode, permissions, grantResults);
        }
    }
}