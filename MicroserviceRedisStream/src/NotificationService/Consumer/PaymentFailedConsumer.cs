using MassTransit;
using NotificationService.Email.Services;
using Shared.Event;

namespace NotificationService.Consumer;

public class PaymentFailedConsumer : IConsumer<PaymentFailedEvent>
{
    private readonly ILogger<PaymentFailedConsumer> _logger;
    private readonly IEmailService _emailService;

    public PaymentFailedConsumer(ILogger<PaymentFailedConsumer> logger, IEmailService emailService)
    {
        _logger = logger;
        _emailService = emailService;
    }

    public async Task Consume(ConsumeContext<PaymentFailedEvent> context)
    {
        var message = context.Message;
        _logger.LogWarning("❌ [PAYMENT FAILED] Ödeme başarısız oldu. OrderId: {OrderId}, UserId: {UserId}, Reason: {Reason}", 
            message.OrderId, message.UserId, message.Reason);
        
        var recipientEmail = $"{message.UserId}@example.com";

        try
        {
            await _emailService.SendPaymentFailedEmailAsync(
                recipientEmail,
                message.UserId,
                message.OrderId,
                message.Amount,
                message.Reason,
                message.CreatedAt);

            _logger.LogInformation("✉️ [NOTIFICATION] Kullanıcıya ödeme başarısız bildirimi gönderildi. UserId: {UserId}", message.UserId);
        }
        catch (Exception ex)
        {
             _logger.LogError(ex, "❌ [NOTIFICATION] Email gönderimi başarısız. UserId: {UserId}", message.UserId);
        }
    }
}
