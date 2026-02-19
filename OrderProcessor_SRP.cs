namespace SOLID_Fundamentals
{
    public interface IOrderRepository
    {
        void AddOrder(Order order);
        Order GetById(int orderId);
        IEnumerable<Order> GetAll();
    }

    public class InMemoryOrderRepository : IOrderRepository
    {
        private readonly List<Order> _orders = new();

        public void AddOrder(Order order)
        {
            _orders.Add(order);
            Console.WriteLine($"Order {order.Id} added");
        }

        public Order GetById(int orderId) => _orders.FirstOrDefault(o => o.Id == orderId);
        public IEnumerable<Order> GetAll() => _orders;
    }

    public interface IPaymentProcessor
    {
        void ProcessPayment(string paymentMethod, decimal amount);
    }

    public class PaymentProcessor : IPaymentProcessor
    {
        public void ProcessPayment(string paymentMethod, decimal amount)
        {
            Console.WriteLine($"Processing payment of {amount:C} via {paymentMethod}");
        }
    }

    public interface IInventoryService
    {
        void UpdateInventory(List<string> items);
    }

    public class InventoryService : IInventoryService
    {
        public void UpdateInventory(List<string> items)
        {
            Console.WriteLine($"Updating inventory for {items.Count} items");
        }
    }

    public interface INotificationService
    {
        void SendEmail(string to, string message);
    }

    public class EmailNotificationService : INotificationService
    {
        public void SendEmail(string to, string message)
        {
            Console.WriteLine($"Sending email to {to}: {message}");
        }
    }

    public interface ILoggingService
    {
        void Log(string message);
    }

    public class DatabaseLoggingService : ILoggingService
    {
        public void Log(string message)
        {
            Console.WriteLine($"[LOG] {message}");
        }
    }

    public interface IReceiptGenerator
    {
        void GenerateReceipt(Order order);
    }

    public class ReceiptGenerator : IReceiptGenerator
    {
        public void GenerateReceipt(Order order)
        {
            Console.WriteLine($"Generating receipt for order {order.Id}, amount: {order.TotalAmount:C}");
        }
    }

    public class OrderService
    {
        private readonly IOrderRepository _repository;
        private readonly IPaymentProcessor _paymentProcessor;
        private readonly IInventoryService _inventoryService;
        private readonly INotificationService _notificationService;
        private readonly ILoggingService _loggingService;
        private readonly IReceiptGenerator _receiptGenerator;

        public OrderService(
            IOrderRepository repository,
            IPaymentProcessor paymentProcessor,
            IInventoryService inventoryService,
            INotificationService notificationService,
            ILoggingService loggingService,
            IReceiptGenerator receiptGenerator)
        {
            _repository = repository;
            _paymentProcessor = paymentProcessor;
            _inventoryService = inventoryService;
            _notificationService = notificationService;
            _loggingService = loggingService;
            _receiptGenerator = receiptGenerator;
        }

        public void ProcessOrder(int orderId)
        {
            var order = _repository.GetById(orderId);
            if (order == null)
                throw new Exception($"Order {orderId} not found");

            if (order.TotalAmount <= 0)
                throw new Exception("Invalid order amount");

            _paymentProcessor.ProcessPayment(order.PaymentMethod, order.TotalAmount);
            _inventoryService.UpdateInventory(order.Items);
            _notificationService.SendEmail(order.CustomerEmail, $"Order {orderId} processed");
            _loggingService.Log($"Order {orderId} processed at {DateTime.Now}");
            _receiptGenerator.GenerateReceipt(order);
        }
    }

    public class ReportService
    {
        private readonly IOrderRepository _repository;

        public ReportService(IOrderRepository repository)
        {
            _repository = repository;
        }

        public void GenerateMonthlyReport()
        {
            var orders = _repository.GetAll();
            decimal totalRevenue = orders.Sum(o => o.TotalAmount);
            int totalOrders = orders.Count();
            Console.WriteLine($"Monthly Report: {totalOrders} orders, Revenue: {totalRevenue:C}");
        }

        public void ExportToExcel(string filePath)
        {
            Console.WriteLine($"Exporting orders to {filePath}");
        }
    }
}