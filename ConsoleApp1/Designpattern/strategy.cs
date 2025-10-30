using System;

namespace DesignPatterns

{

    public interface IPaymentStrategy

    {

        void Pay(decimal amount);

    }

    public class PayPalPayment : IPaymentStrategy

    {

        public void Pay(decimal amount)

        {

            Console.WriteLine($"Paid {amount} using PayPal.");

        }

    }

    public class CreditCardPayment : IPaymentStrategy

    {

        public void Pay(decimal amount)

        {

            Console.WriteLine($"Paid {amount} using Credit Card.");

        }

    }

    public class PaymentContext

    {

        private IPaymentStrategy _paymentStrategy;

        public void SetPaymentStrategy(IPaymentStrategy strategy)

        {

            _paymentStrategy = strategy;

        }

        public void Pay(decimal amount)

        {

            if (_paymentStrategy == null)

            {

                Console.WriteLine("No payment strategy selected.");

            }

            else

            {

                _paymentStrategy.Pay(amount);

            }

        }

    }

   

}

