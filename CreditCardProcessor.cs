
namespace ECommercePaymentSystem
{
    public class CreditCardProcessor : PaymentProcessor
    {
        public CreditCardProcessor(decimal amount) : base(amount)
        {
        }

        public override void ProcessPayment()
        {
            Console.WriteLine("Validating Credit Card Details...");
            Console.WriteLine("Credit Card Payment Authorized Successfully!");
        }
    }
}
