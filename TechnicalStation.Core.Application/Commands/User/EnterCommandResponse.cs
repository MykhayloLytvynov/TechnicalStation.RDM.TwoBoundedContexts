using RemoteNotes.Core.Dto.Data;

namespace TechnicalStation.Core.Application.Commands.User
{
    public class EnterCommandResponse
    {
        public UserInfo UserInfo { get; private set; }

        public EnterCommandResponse(UserInfo userInfo)
        {
            this.UserInfo = userInfo;
        }
    }
}
