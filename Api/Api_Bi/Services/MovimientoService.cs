using Api_Bi.Dtos;
using Api_Bi.Interfaces;
using Core.Model;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Api_Bi.Services;

public class MovimientoService : IMovimientoService
{
    private readonly BancoDbContext _db;
    public MovimientoService(BancoDbContext db) => _db = db;

    public async Task<Result<List<PaymentResponse>>> PaymentGet(Guid customerId, CancellationToken ct = default)
    {
        if (customerId == Guid.Empty)
            return Result<List<PaymentResponse>>.Fail("customerId inválido.");

        var items = await _db.Payments
            .Where(p => p.customer_id == customerId)
            .OrderByDescending(p => p.created_at)
            .Select(p => new PaymentResponse(
                p.payment_id,
                p.service_provider,
                p.amount,
                p.status,
                p.created_at
            ))
            .ToListAsync(ct);

        return Result<List<PaymentResponse>>.Ok(items);
    }

    public async Task<Result<PaymentResponse>> PaymentRegister(PaymentRegisterRequest dto, CancellationToken ct = default)
    {
        if (dto.customer_id == Guid.Empty)
            return Result<PaymentResponse>.Fail("customerId es requerido.");

        if (dto.amount <= 0)
            return Result<PaymentResponse>.Fail("El monto debe ser mayor a 0.");

        if (dto.amount > 1500)
            return Result<PaymentResponse>.Fail("Rechazado: montos > 1500 Bs.");

        var currency = string.IsNullOrWhiteSpace(dto.currency) ? "BOB" : dto.currency.Trim().ToUpperInvariant();
        if (currency != "BOB")
            return Result<PaymentResponse>.Fail("Rechazado: solo se permiten montos en BOB.");

        var entity = new Payment
        {
            customer_id = dto.customer_id,
            service_provider = dto.service_provider.Trim(),
            amount = decimal.Round(dto.amount, 2),
            currency = currency,
            status = "pendiente",
            created_at = DateTime.UtcNow
        };

        await _db.Payments.AddAsync(entity, ct);
        await _db.SaveChangesAsync(ct);

        var resp = new PaymentResponse(
            entity.payment_id,
            entity.service_provider,
            entity.amount,
            entity.status,
            entity.created_at
        );

        return Result<PaymentResponse>.Ok(resp, "Pago registrado.");
    }
}