namespace Verdocs.Models;

/// <summary>Settings for payment fields (the js-sdk IPaymentFieldConfig). There are none yet beyond the type.</summary>
public sealed record PaymentFieldConfig : FieldConfig
{
    /// <summary>Creates settings for a payment field.</summary>
    public PaymentFieldConfig()
    {
        Type = FieldType.Payment;
    }
}
