// all good.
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
using Firebase.Database;
using Firebase.Database.Query;
using System.Threading.Tasks;
using Android.Bluetooth;

namespace YaliNatowiczProject
{
    public class FireBaseHelper
    {
        public static FirebaseClient firebase = new FirebaseClient("https://leaderboard-c7437-default-rtdb.europe-west1.firebasedatabase.app/");

        public static async Task<List<User>> GetAll()
        {
            return (await firebase
              .Child("Users")
              .OnceAsync<User>()).Select(item => new User
              {
                  UserName = item.Object.UserName,
                  Password = item.Object.Password,
                  BestScore = item.Object.BestScore,
              }).ToList();
        }
        public static async Task<bool> Exist(String username)
        {
            List<User> lst = await GetAll();
            foreach (User user in lst)
            {
                if (user.UserName.Equals(username))
                    return true;
            }
            return false;
        }
        public static async Task Add(User user)
        {
            await firebase.Child("Users").PostAsync(user);
        }
        public static async Task<User> Get(string username)
        {
            var allUsers = await GetAll();
            await firebase.Child("Users").OnceAsync<User>();
            return allUsers.Where(a => a.UserName.Equals(username)).FirstOrDefault();
        }
        public static async Task Update(User user)
        {
            var toUpdateUser = (await firebase.Child("Users").OnceAsync<User>()).Where(a => a.Object.UserName.Equals(user.UserName)).FirstOrDefault();
            await firebase.Child("Users").Child(toUpdateUser.Key).PutAsync(user);
        }
        public static async Task<bool> Delete(string username)
        {
            try
            {
                var toDeleteUser = (await firebase.Child("Users").OnceAsync<User>()).Where(a => a.Object.UserName == username).FirstOrDefault();
                await firebase.Child("Users").Child(toDeleteUser.Key).DeleteAsync();
                return true;
            }
            catch { return false; }
        }
    }
}