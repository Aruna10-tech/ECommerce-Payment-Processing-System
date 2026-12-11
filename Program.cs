
namespace ECommercePaymentSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            List<PaymentProcessor> payments = new List<PaymentProcessor>
            {
                new CreditCardProcessor(2500),
                new PayPalProcessor(1500)
            };

            foreach (PaymentProcessor payment in payments)
            {
                payment.ProcessPayment();
                payment.PrintReceipt();

                Console.WriteLine("------------------------");
            }
        }
    }
}
