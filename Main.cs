using SOLID_Fundamentals;

var emailService = new EmailService();
var smsService = new SmsService();

var order = new Order
{
    Id = 1,
    TotalAmount = 100.50m,
    PaymentMethod = "CreditCard",
    Items = new List<string> { "Laptop", "Mouse" },
    CustomerEmail = "bobkov@gmail.com",
    CustomerPhone = "+7234567890"
};

var notificationService = new OrderNotificationService(emailService, smsService);
notificationService.PlaceOrder(order);

Console.WriteLine("\nПроект скомпилирован без ошибок!");