using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;
using Ecommerce.Ordering.Domain.ValueObjects;
namespace Ecommerce.Ordering.Domain.Tests.ValueObjects
{
    public sealed class MoneyTests
    {
        [Fact] //This attribute tells xUnit that the following method is a test case
        public void SameValues_ShouldBeEqual()
        {

            //Arrange: prepare the objects

            var first  = new Money(1500m, "mxn");
            var second = new Money(1500m,"MXn");

            //Act: perform the action to be tested ("Compare the objects")
            var result = first == second;

            //Assert: Verify the expected outcome.
            Assert.True(result);
        }

        [Fact]
        public void ObjectCreated_ShouldNotBeNegative()
        {
            //Arrange: 
            const decimal invalidAmount = -100m;

            //Act:
            Action action = () => new Money(invalidAmount,"MXN");

            //Assert
            Assert.Throws<ArgumentOutOfRangeException>(action);
        }

        [Fact]
        public void Add_ShouldReturnCorrectAmount()
        {
            //Arrange: 

            Money money = new Money(100m,"MXN");
            Money amountToAdd = new Money(100.50m,"MXN");
            Money expectedResult = new Money(200.50m,"MXN");

            //Act:
             Money result = money.Add(amountToAdd);

            //Assert
            Assert.Equal(expectedResult,result);

        }

         [Fact]
        public void Add_ShouldReturnCorrectAmountWithImmutability()
        {
            // Arrange
            var price = new Money(1500m, "MXN");
            var shipping = new Money(200m, "MXN");

            // Act
            var total = price.Add(shipping);

            // Assert
            Assert.Equal(1700m, total.Amount);
            Assert.Equal("MXN", total.Currency);

            // Original objects must remain unchanged.
            Assert.Equal(1500m, price.Amount);
            Assert.Equal(200m, shipping.Amount);

            // Add() must return a new instance. (Immutability in action)
            Assert.NotSame(price, total);

        }

        [Fact]
        public void Add_WithDifferentCurrencies_ShouldThrowException()
        {
             //Arrange: 

            Money money = new Money(100m,"MXN");
            Money amountToAdd = new Money(100.50m,"USD");

            //Act:

            Action action = () => money.Add(amountToAdd);

            //Assert
            Assert.Throws<InvalidOperationException>(action);
        }

    }
}