using Api_Bi.Dtos;
using Core.Model;

namespace Api_Bi.Interfaces;

public interface IMovimientoService
{
    Task<Result<List<PaymentResponse>>> PaymentGet(Guid customerId, CancellationToken ct = default);
    Task<Result<PaymentResponse>> PaymentRegister(PaymentRegisterRequest dto, CancellationToken ct = default);


}
