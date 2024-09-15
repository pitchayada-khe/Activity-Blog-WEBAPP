namespace WEBAPP_MINIPROJECT.Models
{
    public class AccountModel
    {
        public string DisplayName {  get; set; }
        public string Username { get; set; }
        public string Password { get; set; }

        public AccountModel(string displayName, string username, string password) 
        {
            DisplayName = displayName;
            Username = username;
            Password = password;
        }
    }
}
