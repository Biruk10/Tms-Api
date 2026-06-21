using System.ComponentModel.DataAnnotations;

public class PaymentOptions
{
    // 1. ይህ ሊንክ መኖር ግዴታ ነው
    [Required(ErrorMessage = "The GatewayUrl field is required.")]
    [Url(ErrorMessage = "The GatewayUrl must be a valid URL.")]
    public required string GatewayUrl { get; init; }

    // 2. የተቀማጭ ገንዘብ መጠን ከ 100 እስከ 100,000 ብር ብቻ መሆን አለበት
    [Range(100, 100000, ErrorMessage = "MaxDepositBirr must be between 100 and 100,000 ETB.")]
    public decimal MaxDepositBirr { get; init; }
}