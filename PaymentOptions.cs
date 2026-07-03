using System.ComponentModel.DataAnnotations;

public class PaymentOptions
{
    // 1. 
    [Required(ErrorMessage = "The GatewayUrl field is required.")]
    [Url(ErrorMessage = "The GatewayUrl must be a valid URL.")]
    public required string GatewayUrl { get; init; }

    // 2. 
    [Range(100, 100000, ErrorMessage = "MaxDepositBirr must be between 100 and 100,000 ETB.")]
    public decimal MaxDepositBirr { get; init; }
}