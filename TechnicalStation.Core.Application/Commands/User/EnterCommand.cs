namespace TechnicalStation.Core.Application.Commands.User
{
    public class EnterCommand
    {
        private string login;

        private string password;

        public string Login
        {
            get { return this.login; }
        }

        public string Password
        {
            get { return this.password; }
        }

        public EnterCommand(string login, string password)
        {
            this.login = login;
            this.password = password;
        }
    }
}
