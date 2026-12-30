namespace Verdocs.Models;

/// <summary>
/// Known values for <see cref="IdEventWebhookBody.Reason"/> (the js-sdk TIdFailedReason union):
/// why a signer failed ID verification. Properties stay typed as string so an unknown future
/// value never breaks deserialization.
/// </summary>
public static class IdFailedReason
{
    /// <summary>The ID didn't pass the document check.</summary>
    public const string DocumentNotApproved = "document_not_approved";

    /// <summary>The selfie wasn't of a live person.</summary>
    public const string LivenessFailed = "liveness_failed";

    /// <summary>No liveness result came back while one was required.</summary>
    public const string LivenessMissing = "liveness_missing";

    /// <summary>The selfie didn't match the photo on the ID.</summary>
    public const string FaceMismatch = "face_mismatch";

    /// <summary>No face match score came back while one was required.</summary>
    public const string FaceCompareMissing = "face_compare_missing";

    /// <summary>The date of birth on the ID didn't match the one the sender entered.</summary>
    public const string RecipientMismatch = "recipient_mismatch";

    /// <summary>ID Verification Plus couldn't run its identity check.</summary>
    public const string ExpectIdUnavailable = "expectid_unavailable";

    /// <summary>ID Verification Plus couldn't confirm the identity on the ID.</summary>
    public const string IdentityNotVerified = "identity_not_verified";

    /// <summary>The signer ran out of attempts.</summary>
    public const string TooManyAttempts = "too_many_attempts";
}
