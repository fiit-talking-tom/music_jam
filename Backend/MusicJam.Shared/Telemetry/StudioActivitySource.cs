using System.Diagnostics;

namespace Shared.Telemetry;

public static class StudioActivitySource
{
    public const string Name = "MusicJam.Studio";
    public static readonly ActivitySource Source = new(Name);
    
    public static class Activity
    {
        public static class PackServiceActivity
        {
            public const string ActivityName = "PacksService";
            public const string GetShortPacks = "GetShortPacks";
            public const string GetPackCards = "GetPackCards";
            public const string GetEditPack = "GetEditPack";
            public const string GetPack = "GetPack";
            public const string Create = "Create";
            public const string Update = "Update";
            public const string Delete = "Delete";

        }
        
        public static class QuestionServiceActivity
        {
            public const string ActivityName = "QuestionService";
            public const string GetQuestions = "GetQuestions";
            public const string Create = "Create";
            public const string Get = "Get";
            public const string Delete = "Delete";
            public const string Update = "Update";
            public const string GetTrack = "GetTrack";
        }
        
        public static class AuthServiceActivity
        {
            public const string ActivityName = "AuthService";
            public const string Login = "Login";
            public const string Register = "Register";
        }
        
        public static class TrackServiceActivity
        {
            public const string ActivityName = "TracksService";
            public const string UploadTrack = "UploadTrack";
            public const string DeleteTrack = "DeleteTrack";
            public const string GetTrackSize = "GetTrackSize";
            public const string GetTrack = "GetTrack";
            public const string GetTrackRange = "GetTrackRange";

        }
        
        public static class AgreementServiceActivity
        {
            public const string ActivityName = "AgreementsService";
            public const string GetLatestByType = "GetLatestByType";
            public const string CreateUserAgreementAcceptance = "CreateUserAgreementAcceptance";
            public const string CreateUserAgreementAcceptances = "CreateUserAgreementAcceptances";
            public const string GetActiveUserAgreementAcceptance = "GetActiveUserAgreementAcceptance";
            public const string GetActiveUserAgreementAcceptances = "GetActiveUserAgreementAcceptances";

        }
    }
}