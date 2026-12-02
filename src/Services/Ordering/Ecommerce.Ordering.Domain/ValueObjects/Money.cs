using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Ecommerce.Ordering.Domain.ValueObjects
{
    public sealed record Money
    {
        public decimal Amount {get;}
        public string Currency{get;}

        public Money(decimal amount, string currency)
        {
            if(amount < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount),"Money amount cannot be negative");
            }

            if (string.IsNullOrWhiteSpace(currency))
            {
                throw new ArgumentException("Currency is required.", nameof(currency));
            }

            currency = currency.Trim().ToUpperInvariant();

            if(currency.Length != 3 || currency.Any(character => character is < 'A' or > 'Z'))
            {
                throw new ArgumentException("Currency must be a three-letter code.", nameof(currency));
            }


            // After passed all the validations set the properties:
            Amount= amount;
            Currency = currency;
        }


        public Money Add(Money other)
        {
            ArgumentNullException.ThrowIfNull(other);

            if(Currency != other.Currency)
            {
                throw new InvalidOperationException("Cannot add money with a different currencies");
            }

            return new Money(Amount + other.Amount, Currency); // Sum the latest amount and keep the same currency.
        }
    }
}