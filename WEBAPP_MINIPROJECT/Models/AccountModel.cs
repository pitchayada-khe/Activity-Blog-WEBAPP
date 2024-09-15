namespace WEBAPP_MINIPROJECT.Models
{
    public class AccountModel
    {
        public string Email {  get; set; }
        public string Username { get; set; }
        public string Password { get; set; }

        public AccountModel(string email, string username, string password) 
        {
            Email = email;
            Username = username;
            Password = password;
        }
    }
}
