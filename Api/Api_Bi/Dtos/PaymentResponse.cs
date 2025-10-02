
namespace Api_Bi.Dtos;

public record PaymentResponse(Guid paymentId, string serviceProvider, decimal amount, string status, DateTime createdAt);
