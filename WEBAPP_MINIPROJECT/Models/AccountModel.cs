namespace WEBAPP_MINIPROJECT.Models
{
    public class AccountModel
    {
        public string Username { get; set; }
        public string Password { get; set; }

        public AccountModel(string username, string password) 
        {
            Username = username;
            Password = password;
        }
    }
}
