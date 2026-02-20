namespace GameShop.Portal.SharedContracts.Dto.Payment;

public record PaymentDto(
    string PaymentId, 
    int OrderId, 
    decimal Amount, 
    string Status, 
    string Signature 
);

  