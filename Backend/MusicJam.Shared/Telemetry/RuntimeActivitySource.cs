using System.Diagnostics;

namespace Shared.Telemetry;

public static class RuntimeActivitySource
{
    public const string Name = "MusicJam.Runtime";
    public static readonly ActivitySource Source = new(Name);
    
    public static class Activity
    {
        public static class GameServiceActivity
        {
            public const string ActivityName = "GameService";
            public const string Create = "Create";
            public const string Get = "Get";

        }
        
        public static class InviteServiceActivity
        {
            public const string ActivityName = "InviteService";
            public const string CreateInvite = "CreateInvite";
            public const string JoinGameByCode = "JoinGameByCode";
            public const string JoinGameByLink = "JoinGameByLink";
        }
        
        public static class AuthServiceActivity
        {
            public const string ActivityName = "AuthService";
            public const string Login = "Login";
            public const string Register = "Register";
        }
        
        public static class UsersServiceActivity
        {
            public const string ActivityName = "UsersService";
            public const string GetRole = "GetRole";
            public const string IsHost = "IsHost";

        }
        
        public static class WaitingRoomServiceActivity
        {
            public const string ActivityName = "WaitingRoomService";
            public const string Join = "Join";
            public const string LeaveTeam = "LeaveTeam";
            public const string KickTeam = "KickTeam";
            public const string Disconnect = "Disconnect";
        }
    }
}