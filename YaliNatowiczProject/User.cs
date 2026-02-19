namespace YaliNatowiczProject
{
    public class User
    {
        public string UserName { get; set;  }
        public string Password { get; set;  }
        public int BestScore { get; set;  }
        public User(string username, string password)
        {
            UserName = username;
            Password = password;
            BestScore = 0;
        }
        public User() { }
        public void SetBestScore(int newScore)
        {
            if(newScore > BestScore)
                BestScore = newScore;
        }
    }
}