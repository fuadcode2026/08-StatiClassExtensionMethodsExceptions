namespace LoginTask
{
    public class User
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public bool IsLocked { get; set; }
        public int FailedAttempts { get; set; }
        public User(string usernmae, string password)
        {
            Username = usernmae;
            Password = password;
            IsLocked = false;
            FailedAttempts = 0;
        }

    }
}
