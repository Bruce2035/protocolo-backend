namespace Protocolo.Api.Shared.Domain;

public enum RequestStatus
{
    Pending = 1,
    InReview = 2,
    Reviewed = 3,
    InVerification = 4,
    Verified = 5,
    AwaitingResubmission = 6,
    InRelease = 7,
    Released = 8,
    InFormatting = 9,
    Formatted = 10,
    AwaitingPublication = 11,
    Published = 12,
    Printed = 13,
}
