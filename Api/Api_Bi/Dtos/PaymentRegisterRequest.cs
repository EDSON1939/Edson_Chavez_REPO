
namespace Api_Bi.Dtos;

public record PaymentRegisterRequest(
     
     Guid customer_id,
    
     string service_provider,

     decimal amount ,

     string currency     
    );