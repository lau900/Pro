using Android.App;  // Activity
using Android.Content;
using Android.OS;   // Bundle
using Android.Widget;   // ListView, Button, TextView
using AndroidX.LocalBroadcastManager.Content;
using Javax.Sql;
using System;   // EventArgs
using System.Collections.Generic;
using System.Threading.Tasks;
using YaliNatowiczProject.YaliNatowiczProject;   // List<T>

namespace YaliNatowiczProject
{
    [Activity(Label = "StatsActivity")]
    public class StatsActivity : Activity
    {
        public static List<User> listLeaders;
        UserAdapter leadersAdapter;
        ListView lvLeaders;
        Button btHome;
        TextView tvPersonalBest;
        private string registered;
        private IDisposable _subscription;
        SoundHelper sound;
        protected async override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
            registered = Intent.GetStringExtra("registered") ?? "";
            SetContentView(Resource.Layout.statistics);
            int volume = Intent.GetIntExtra("volume", 0); 
            sound = new SoundHelper(this, volume);
            _subscription = FireBaseHelper.firebase.Child("Users").AsObservable<User>().Subscribe(d =>
            {
                Console.WriteLine($"Event: {d.EventType}, User: {d.Object.UserName}");
            });
            if (!string.IsNullOrEmpty(registered))
            {

            }
            listLeaders = new List<User>();
            listLeaders = await FireBaseHelper.GetAll();
            btHome = (Button)FindViewById(Resource.Id.bthomestats);
            tvPersonalBest = (TextView)FindViewById(Resource.Id.tvbestscore);

            User user = FindUserByName(registered);
            if (user != null)
                tvPersonalBest.Text = "Personal best: " + user.BestScore;

            btHome.Click += BtHome_Click;
            ShowLeadersList();
        }

        private User FindUserByName(string currentUserName)
        {
            foreach (User user in listLeaders)
            {
                if (user.UserName == currentUserName)
                    return user;
            }
            return null;    //username does not exist in list or player is currently not logged in, so recieved username is "".
        }

        private void BtHome_Click(object sender, EventArgs e)
        {
            sound.PlaySelect();
            this.Finish();
        }
        
        private void ShowLeadersList()
        {
            leadersAdapter = new UserAdapter(this, listLeaders);
            lvLeaders = (ListView)FindViewById(Resource.Id.lvleaders);
            lvLeaders.Adapter = leadersAdapter;
            lvLeaders.ItemLongClick += LvLeaders_ItemLongClick;
        }

        private void LvLeaders_ItemLongClick(object sender, AdapterView.ItemLongClickEventArgs e)
        {
            if (string.IsNullOrEmpty(registered))
            {
                Toast.MakeText(this, "Guests cannot delete users!", ToastLength.Short).Show();
                return;
            }
            User clickedUser = listLeaders[e.Position];
            if (clickedUser.UserName != registered)
            {
                Toast.MakeText(this, "You can only remove your own record!", ToastLength.Short).Show();
                return;
            }
            Android.App.AlertDialog.Builder builder = new Android.App.AlertDialog.Builder(this);
            builder.SetTitle("Delete User");
            builder.SetMessage($"Are you sure you want to remove {clickedUser.UserName}?");
            builder.SetPositiveButton("Yes", async (s, args) =>
            {
                await DeleteUser(clickedUser);
            });
            builder.SetNegativeButton("No", (s, args) => { });
            builder.Show();
        }

        private async Task DeleteUser(User clickedUser)
        {
            sound.PlaySelect();
            bool success = await FireBaseHelper.Delete(clickedUser.UserName);

            if (success)
            {
                listLeaders.Remove(clickedUser);
                leadersAdapter.NotifyDataSetChanged();

                if (clickedUser.UserName == registered)
                {
                    tvPersonalBest.Text = "Personal best: 0";
                    registered = "";
                }

                Toast.MakeText(this, "User removed successfully", ToastLength.Short).Show();
            }
            else
            {
                Toast.MakeText(this, "Failed to delete from server", ToastLength.Short).Show();
            }
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            _subscription?.Dispose();
        }
    }
}