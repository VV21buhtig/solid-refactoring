namespace SOLID_Fundamentals
{
    public interface IEmailService
    {
        void SendEmail(string to, string subject, string body);
    }

    public interface ISmsService
    {
        void SendSms(string phoneNumber, string message);
    }

    public class EmailService : IEmailService
    {
        public void SendEmail(string to, string subject, string body)
        {
            Console.WriteLine($"Sending email to {to}: {subject}");
        }
    }

    public class SmsService : ISmsService
    {
        public void SendSms(string phoneNumber, string message)
        {
            Console.WriteLine($"Sending SMS to {phoneNumber}: {message}");
        }
    }

    public class OrderNotificationService
    {
        private readonly IEmailService _emailService;
        private readonly ISmsService _smsService;

        public OrderNotificationService(IEmailService emailService, ISmsService smsService)
        {
            _emailService = emailService;
            _smsService = smsService;
        }

        public void PlaceOrder(Order order)
        {
            _emailService.SendEmail(
                order.CustomerEmail,
                "Order Confirmation",
                $"Your order #{order.Id} has been placed. Amount: {order.TotalAmount:C}");

            _smsService.SendSms(
                order.CustomerPhone,
                $"Order #{order.Id} confirmed. Thank you!");
        }
    }

    public class PromotionService
    {
        private readonly IEmailService _emailService;

        public PromotionService(IEmailService emailService)
        {
            _emailService = emailService;
        }

        public void SendPromotion(string email, string promotion)
        {
            _emailService.SendEmail(email, "Special Promotion", promotion);
        }
    }
}