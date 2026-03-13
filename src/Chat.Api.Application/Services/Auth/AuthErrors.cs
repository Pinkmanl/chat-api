using Chat.Api.Domain.Abstractions;

namespace Chat.Api.Application.Services.Auth
{
    public static class AuthErrors
    {
        public static readonly Error InvalidEri = Error.Validation(
            "Auth.InvalidEri");

        public static readonly Error InvalidCredentials = Error.Validation(
            "Auth.InvalidCredentials");

        public static readonly Error UnAuthorized = Error.Validation(
            "Auth.UnAuthorized");

        public static readonly Error PhoneAlreadyExists = Error.Validation(
            "Auth.PhoneAlreadyExists");

        public static readonly Error InvalidOtp = Error.Validation(
            "Auth.InvalidOtp");

        public static readonly Error PhoneNotFound = Error.Validation(
            "Auth.PhoneNotFound");

        public static readonly Error MyIdSynced = Error.Validation(
            "Auth.MyIdSynced");

        public static readonly Error OtpAlreadySent = Error.Validation(
            "Auth.OtpAlreadySent");

        public static readonly Error TooManyFailedAttempts = Error.Validation(
            "Auth.TooManyFailedAttempts");

        public static readonly Error LimitExceed = Error.Validation(
            "Auth.LimitExceed");
    }
}
