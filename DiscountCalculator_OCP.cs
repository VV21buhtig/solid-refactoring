namespace SOLID_Fundamentals
{
    public interface IDiscountStrategy
    {
        bool AppliesTo(string customerType);
        decimal CalculateDiscount(decimal orderAmount);
    }

    public class RegularDiscountStrategy : IDiscountStrategy
    {
        public bool AppliesTo(string customerType) => customerType == "Regular";
        public decimal CalculateDiscount(decimal orderAmount) => orderAmount * 0.05m;
    }

    public class PremiumDiscountStrategy : IDiscountStrategy
    {
        public bool AppliesTo(string customerType) => customerType == "Premium";
        public decimal CalculateDiscount(decimal orderAmount) => orderAmount * 0.10m;
    }

    public class VIPDiscountStrategy : IDiscountStrategy
    {
        public bool AppliesTo(string customerType) => customerType == "VIP";
        public decimal CalculateDiscount(decimal orderAmount) => orderAmount * 0.15m;
    }

    public class StudentDiscountStrategy : IDiscountStrategy
    {
        public bool AppliesTo(string customerType) => customerType == "Student";
        public decimal CalculateDiscount(decimal orderAmount) => orderAmount * 0.08m;
    }

    public class SeniorDiscountStrategy : IDiscountStrategy
    {
        public bool AppliesTo(string customerType) => customerType == "Senior";
        public decimal CalculateDiscount(decimal orderAmount) => orderAmount * 0.07m;
    }

    public class NoDiscountStrategy : IDiscountStrategy
    {
        public bool AppliesTo(string customerType) => true;
        public decimal CalculateDiscount(decimal orderAmount) => 0;
    }

    public interface IShippingCostStrategy
    {
        bool AppliesTo(string shippingMethod);
        decimal CalculateCost(decimal weight, string destination);
    }

    public class StandardShippingStrategy : IShippingCostStrategy
    {
        public bool AppliesTo(string shippingMethod) => shippingMethod == "Standard";
        public decimal CalculateCost(decimal weight, string destination) => 5.00m + (weight * 0.5m);
    }

    public class ExpressShippingStrategy : IShippingCostStrategy
    {
        public bool AppliesTo(string shippingMethod) => shippingMethod == "Express";
        public decimal CalculateCost(decimal weight, string destination) => 15.00m + (weight * 1.0m);
    }

    public class OvernightShippingStrategy : IShippingCostStrategy
    {
        public bool AppliesTo(string shippingMethod) => shippingMethod == "Overnight";
        public decimal CalculateCost(decimal weight, string destination) => 25.00m + (weight * 2.0m);
    }

    public class InternationalShippingStrategy : IShippingCostStrategy
    {
        public bool AppliesTo(string shippingMethod) => shippingMethod == "International";
        public decimal CalculateCost(decimal weight, string destination)
        {
            return destination switch
            {
                "USA" => 30.00m,
                "Europe" => 35.00m,
                "Asia" => 40.00m,
                _ => 50.00m
            };
        }
    }

    public class DefaultShippingStrategy : IShippingCostStrategy
    {
        public bool AppliesTo(string shippingMethod) => true;
        public decimal CalculateCost(decimal weight, string destination) => 0;
    }

    public class DiscountCalculator
    {
        private readonly IEnumerable<IDiscountStrategy> _discountStrategies;
        private readonly IEnumerable<IShippingCostStrategy> _shippingStrategies;

        public DiscountCalculator(
            IEnumerable<IDiscountStrategy> discountStrategies,
            IEnumerable<IShippingCostStrategy> shippingStrategies)
        {
            _discountStrategies = discountStrategies;
            _shippingStrategies = shippingStrategies;
        }

        public decimal CalculateDiscount(string customerType, decimal orderAmount)
        {
            var strategy = _discountStrategies.FirstOrDefault(s => s.AppliesTo(customerType))
                ?? new NoDiscountStrategy();
            return strategy.CalculateDiscount(orderAmount);
        }

        public decimal CalculateShippingCost(string shippingMethod, decimal weight, string destination)
        {
            var strategy = _shippingStrategies.FirstOrDefault(s => s.AppliesTo(shippingMethod))
                ?? new DefaultShippingStrategy();
            return strategy.CalculateCost(weight, destination);
        }
    }
}