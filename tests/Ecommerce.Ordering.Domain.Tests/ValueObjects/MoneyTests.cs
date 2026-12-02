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
        [Fact]
        public void SameValues_ShouldBeEqual()
        {

            //Arrange

            var first  = new Money(1500m, "mxn");
            var second = new Money(1500m,"MXn");

            //Act

            var result = first == second;

            //Assert
            Assert.True(result);
        }
    }
}