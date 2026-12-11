
namespace ECommercePaymentSystem
{
    public class PayPalProcessor : PaymentProcessor
    {
        public PayPalProcessor(decimal amount) : base(amount)
        {
        }

        public override void ProcessPayment()
        {
            Console.WriteLine("Verifying PayPal Login...");
            Console.WriteLine("PayPal Payment Processed Successfully!");
        }
    }
}
