namespace TechnicalStation.Core.Application.Commands.User
{
    public class ChangePasswordCommand
    {
        private int userId;

        private string password;

        public ChangePasswordCommand(int userId, string password)
        {
            this.userId = userId;
            this.password = password;
        }

        public int UserId => this.userId;

        public string Password => this.password;
    }
}
