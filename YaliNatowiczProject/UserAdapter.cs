using Android.Content;    // Context
using Android.Views;     // View, ViewGroup, LayoutInflater
using Android.Widget;    // BaseAdapter, TextView
using System.Collections.Generic;
using System.Linq; // List<T>

namespace YaliNatowiczProject
{
    public class UserAdapter : BaseAdapter<User>
    {

        private readonly Context context;
        public List<User> objects;

        public UserAdapter(Context context, List<User> objects)
        {
            this.context = context;
            this.objects = objects.OrderBy(o => o.BestScore).Reverse().ToList();
        }
        public List<User> GetList()
        {
            return this.objects;
        }
        public override int Count
        {
            get { return this.objects.Count; }
        }
        public override User this[int position]
        {
            get { return this.objects[position]; }
        }
        public override View GetView(int position, View convertView, ViewGroup parent)
        {
            LayoutInflater layoutInflater = ((StatsActivity)context).LayoutInflater;
            View view = convertView ?? layoutInflater.Inflate(Resource.Layout.leaderboard_item, parent, false);
            TextView tvUsername = (TextView)view.FindViewById(Resource.Id.tvusername);
            TextView tvBestscore = (TextView)view.FindViewById(Resource.Id.tvbestscore);
            TextView tvPlace = (TextView)view.FindViewById(Resource.Id.tvplace);
            User temp = objects[position];
            if (temp != null)
            {
                tvUsername.Text = temp.UserName;
                tvBestscore.Text = temp.BestScore.ToString();
                tvPlace.Text = (position + 1).ToString();
            }
            return view;
        }
        public override Java.Lang.Object GetItem(int position) // I don't use this function. I have to implement it though.
        {
            return null;
        }

        public override long GetItemId(int position)
        {
            return position;
        }
    }
}