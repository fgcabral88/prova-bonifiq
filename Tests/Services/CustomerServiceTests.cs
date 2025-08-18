using Xunit;
using FluentAssertions;
using ProvaPub.Tests.Utils;
using ProvaPub.Domain.Models;
using ProvaPub.Application.Services;
using ProvaPub.Tests.Utils.Interfaces;
using ProvaPub.Application.Exceptions.Customer;

namespace ProvaPub.Tests
{
    public class CustomerServiceTests
    {
        private readonly ITestDbContextFactory _dbFactory;
        private readonly IDateTimeProviderFactory _clockFactory;

        public CustomerServiceTests()
        {
            var services = new ServiceCollection();

            // registrar as factories locais de teste
            services.AddSingleton<ITestDbContextFactory, TestDbContextFactory>();
            services.AddSingleton<IDateTimeProviderFactory, DateTimeProviderFactory>();

            var provider = services.BuildServiceProvider();
            _dbFactory = provider.GetRequiredService<ITestDbContextFactory>();
            _clockFactory = provider.GetRequiredService<IDateTimeProviderFactory>();
        }

        [Fact(DisplayName = "CanPurchase lança exceção se CustomerId inválido")]
        public async Task CanPurchase_InvalidCustomerId_ThrowsCustomerArgumentException()
        {
            // Arrange
            await using var ctx = _dbFactory.Create(nameof(CanPurchase_InvalidCustomerId_ThrowsCustomerArgumentException));

            var clock = _clockFactory.Create(DateTime.UtcNow);
            var svc = new CustomerService(ctx, clock);

            // Act
            Func<Task> act = async () => await svc.CanPurchase(0, 10m);

            // Assert
            await act.Should().ThrowAsync<CustomerArgumentException>().WithMessage("*greater than zero*");
        }

        [Fact(DisplayName = "CanPurchase lança exceção se PurchaseValue inválido")]
        public async Task CanPurchase_InvalidPurchaseValue_ThrowsCustomerArgumentException()
        {
            // Arrange
            await using var ctx = _dbFactory.Create(nameof(CanPurchase_InvalidPurchaseValue_ThrowsCustomerArgumentException));

            var clock = _clockFactory.Create(DateTime.UtcNow);
            var svc = new CustomerService(ctx, clock);

            // Act
            Func<Task> act = async () => await svc.CanPurchase(1, 0m);

            // Assert
            await act.Should().ThrowAsync<CustomerArgumentException>().WithMessage("*greater than zero*");
        }

        [Fact(DisplayName = "CanPurchase lança exceção se cliente não encontrado")]
        public async Task CanPurchase_CustomerNotFound_ThrowsCustomerNotFoundException()
        {
            // Arrange
            await using var ctx = _dbFactory.Create(nameof(CanPurchase_CustomerNotFound_ThrowsCustomerNotFoundException));

            var clock = _clockFactory.Create(DateTime.UtcNow);
            var svc = new CustomerService(ctx, clock);

            // Act
            Func<Task> act = async () => await svc.CanPurchase(999, 10m);

            // Assert
            await act.Should().ThrowAsync<CustomerNotFoundException>();
        }

        [Fact(DisplayName = "Cliente com ordem no último mês não pode comprar")]
        public async Task CanPurchase_OrdersInLastMonth_ReturnsFalse()
        {
            // Arrange
            var dbName = nameof(CanPurchase_OrdersInLastMonth_ReturnsFalse);
            var now = new DateTime(2025, 08, 18, 10, 0, 0, DateTimeKind.Utc);

            await using (var populateCtx = _dbFactory.Create(dbName))
            {
                var customer = new Customer 
                { 
                    Id = 1,
                    Name = "C1" 
                };

                customer.Orders = new List<Order>
                {
                    new Order 
                    { 
                        Id = 1,
                        CustomerId = 1,
                        OrderDate = now.AddDays(-10) 
                    }
                };
                populateCtx.Customers.Add(customer);
                populateCtx.Orders.AddRange(customer.Orders);

                await populateCtx.SaveChangesAsync();
            }

            await using var testCtx = _dbFactory.Create(dbName);

            var svc = new CustomerService(testCtx, _clockFactory.Create(now));

            // Act
            var result = await svc.CanPurchase(1, 50m);

            // Assert
            result.Should().BeFalse();
        }

        [Fact(DisplayName = "Cliente com ordem exatamente 1 mês atrás pode comprar")]
        public async Task CanPurchase_OrderExactlyOneMonthAgo_ReturnsTrue()
        {
            // Arrange
            var dbName = nameof(CanPurchase_OrderExactlyOneMonthAgo_ReturnsTrue);
            var now = new DateTime(2025, 08, 18, 10, 0, 0, DateTimeKind.Utc);

            await using (var populateCtx = _dbFactory.Create(dbName))
            {
                var customer = new Customer 
                { 
                    Id = 99,
                    Name = "Edge"
                };

                customer.Orders = new List<Order>
                {
                    new Order 
                    { 
                        Id = 2,
                        CustomerId = 99,
                        OrderDate = now.AddMonths(-1) 
                    }
                };
                populateCtx.Customers.Add(customer);
                populateCtx.Orders.AddRange(customer.Orders);

                await populateCtx.SaveChangesAsync();
            }

            await using var testCtx = _dbFactory.Create(dbName);

            var svc = new CustomerService(testCtx, _clockFactory.Create(now));

            // Act
            var result = await svc.CanPurchase(99, 100m);

            // Assert
            result.Should().BeTrue();
        }

        [Fact(DisplayName = "Primeira compra acima de 100 retorna false")]
        public async Task CanPurchase_FirstTimeBuyer_PurchaseAbove100_ReturnsFalse()
        {
            // Arrange
            var dbName = nameof(CanPurchase_FirstTimeBuyer_PurchaseAbove100_ReturnsFalse);
            var now = new DateTime(2025, 08, 18, 11, 0, 0, DateTimeKind.Utc);

            await using (var populateCtx = _dbFactory.Create(dbName))
            {
                populateCtx.Customers.Add(new Customer 
                { 
                    Id = 2,
                    Name = "C2" 
                });
                await populateCtx.SaveChangesAsync();
            }

            await using var testCtx = _dbFactory.Create(dbName);

            var svc = new CustomerService(testCtx, _clockFactory.Create(now));

            // Act
            var result = await svc.CanPurchase(2, 150m);

            // Assert
            result.Should().BeFalse();
        }

        [Fact(DisplayName = "Primeira compra exatamente 100 retorna true")]
        public async Task CanPurchase_FirstTimeBuyer_PurchaseEquals100_ReturnsTrue()
        {
            // Arrange
            var dbName = nameof(CanPurchase_FirstTimeBuyer_PurchaseEquals100_ReturnsTrue);
            var now = new DateTime(2025, 08, 18, 11, 0, 0, DateTimeKind.Utc);

            await using (var populateCtx = _dbFactory.Create(dbName))
            {
                populateCtx.Customers.Add(new Customer 
                { 
                    Id = 3,
                    Name = "C3"
                });

                await populateCtx.SaveChangesAsync();
            }

            await using var testCtx = _dbFactory.Create(dbName);

            var svc = new CustomerService(testCtx, _clockFactory.Create(now));

            // Act
            var result = await svc.CanPurchase(3, 100m);

            // Assert
            result.Should().BeTrue();
        }

        [Fact(DisplayName = "Primeira compra de baixo valor retorna true")]
        public async Task CanPurchase_FirstTimeBuyer_SmallValue_ReturnsTrue()
        {
            // Arrange
            var dbName = nameof(CanPurchase_FirstTimeBuyer_SmallValue_ReturnsTrue);
            var now = new DateTime(2025, 08, 18, 11, 0, 0, DateTimeKind.Utc);

            await using (var populateCtx = _dbFactory.Create(dbName))
            {
                populateCtx.Customers.Add(new Customer 
                { 
                    Id = 30,
                    Name = "C30"
                });

                await populateCtx.SaveChangesAsync();
            }

            await using var testCtx = _dbFactory.Create(dbName);

            var svc = new CustomerService(testCtx, _clockFactory.Create(now));

            // Act
            var result = await svc.CanPurchase(30, 1m);

            // Assert
            result.Should().BeTrue();
        }

        [Fact(DisplayName = "Compra antes das 08h retorna false")]
        public async Task CanPurchase_TimeBefore8_ReturnsFalse()
        {
            // Arrange
            var dbName = nameof(CanPurchase_TimeBefore8_ReturnsFalse);
            var now = new DateTime(2025, 08, 18, 7, 0, 0, DateTimeKind.Utc);

            await using (var populateCtx = _dbFactory.Create(dbName))
            {
                var customer = new Customer
                {
                    Id = 4,
                    Name = "C4",
                    Orders = new List<Order> 
                    { 
                        new Order 
                        { 
                            Id = 10, 
                            CustomerId = 4, 
                            OrderDate = now.AddYears(-1)
                        } 
                    }
                };
                populateCtx.Customers.Add(customer);
                populateCtx.Orders.AddRange(customer.Orders);

                await populateCtx.SaveChangesAsync();
            }

            await using var testCtx = _dbFactory.Create(dbName);

            var svc = new CustomerService(testCtx, _clockFactory.Create(now));

            // Act
            var result = await svc.CanPurchase(4, 50m);

            // Assert
            result.Should().BeFalse();
        }

        [Fact(DisplayName = "Compra exatamente às 08h retorna true")]
        public async Task CanPurchase_ExactlyAt8_ReturnsTrue()
        {
            // Arrange
            var dbName = nameof(CanPurchase_ExactlyAt8_ReturnsTrue);
            var now = new DateTime(2025, 08, 18, 8, 0, 0, DateTimeKind.Utc);

            await using (var populateCtx = _dbFactory.Create(dbName))
            {
                var customer = new Customer 
                { 
                    Id = 40,
                    Name = "C40",
                    Orders = new List<Order>()
                };

                populateCtx.Customers.Add(customer);

                await populateCtx.SaveChangesAsync();
            }

            await using var testCtx = _dbFactory.Create(dbName);

            var svc = new CustomerService(testCtx, _clockFactory.Create(now));

            // Act
            var result = await svc.CanPurchase(40, 50m);

            // Assert
            result.Should().BeTrue();
        }

        [Fact(DisplayName = "Compra exatamente às 18h retorna true")]
        public async Task CanPurchase_ExactlyAt18_ReturnsTrue()
        {
            // Arrange
            var dbName = nameof(CanPurchase_ExactlyAt18_ReturnsTrue);
            var now = new DateTime(2025, 08, 18, 18, 0, 0, DateTimeKind.Utc);

            await using (var populateCtx = _dbFactory.Create(dbName))
            {
                var customer = new Customer 
                { 
                    Id = 41,
                    Name = "C41",
                    Orders = new List<Order>() 
                };

                populateCtx.Customers.Add(customer);

                await populateCtx.SaveChangesAsync();
            }

            await using var testCtx = _dbFactory.Create(dbName);

            var svc = new CustomerService(testCtx, _clockFactory.Create(now));

            // Act
            var result = await svc.CanPurchase(41, 50m);

            // Assert
            result.Should().BeTrue();
        }

        [Fact(DisplayName = "Compra após 18h retorna false")]
        public async Task CanPurchase_TimeAfter18_ReturnsFalse()
        {
            // Arrange
            var dbName = nameof(CanPurchase_TimeAfter18_ReturnsFalse);
            var now = new DateTime(2025, 08, 18, 19, 0, 0, DateTimeKind.Utc);

            await using (var populateCtx = _dbFactory.Create(dbName))
            {
                var customer = new Customer
                {
                    Id = 5,
                    Name = "C5",
                    Orders = new List<Order> 
                    { 
                        new Order 
                        { 
                            Id = 11, 
                            CustomerId = 5,
                            OrderDate = now.AddYears(-1) 
                        } 
                    }
                };
                populateCtx.Customers.Add(customer);
                populateCtx.Orders.AddRange(customer.Orders);

                await populateCtx.SaveChangesAsync();
            }

            await using var testCtx = _dbFactory.Create(dbName);

            var svc = new CustomerService(testCtx, _clockFactory.Create(now));

            // Act
            var result = await svc.CanPurchase(5, 20m);

            // Assert
            result.Should().BeFalse();
        }

        [Fact(DisplayName = "Compra no fim de semana retorna false")]
        public async Task CanPurchase_Weekend_ReturnsFalse()
        {
            // Arrange
            var dbName = nameof(CanPurchase_Weekend_ReturnsFalse);
            var now = new DateTime(2025, 08, 16, 10, 0, 0, DateTimeKind.Utc);

            await using (var populateCtx = _dbFactory.Create(dbName))
            {
                var customer = new Customer
                {
                    Id = 6,
                    Name = "C6",
                    Orders = new List<Order> 
                    { 
                        new Order
                        {
                            Id = 12, 
                            CustomerId = 6,
                            OrderDate = now.AddYears(-1) 
                        } 
                    }
                };

                populateCtx.Customers.Add(customer);
                populateCtx.Orders.AddRange(customer.Orders);

                await populateCtx.SaveChangesAsync();
            }

            await using var testCtx = _dbFactory.Create(dbName);

            var svc = new CustomerService(testCtx, _clockFactory.Create(now));

            // Act
            var result = await svc.CanPurchase(6, 20m);

            // Assert
            result.Should().BeFalse();
        }

        [Fact(DisplayName = "Cliente com todas condições atendidas retorna true")]
        public async Task CanPurchase_AllConditionsMet_ReturnsTrue()
        {
            // Arrange
            var dbName = nameof(CanPurchase_AllConditionsMet_ReturnsTrue);
            var now = new DateTime(2025, 08, 18, 10, 0, 0, DateTimeKind.Utc);

            await using (var populateCtx = _dbFactory.Create(dbName))
            {
                var customer = new Customer
                {
                    Id = 7,
                    Name = "C7",
                    Orders = new List<Order> 
                    { 
                        new Order 
                        {
                            Id = 20,
                            CustomerId = 7,
                            OrderDate = now.AddYears(-2)
                        } 
                    }
                };

                populateCtx.Customers.Add(customer);
                populateCtx.Orders.AddRange(customer.Orders);

                await populateCtx.SaveChangesAsync();
            }

            await using var ctx2 = _dbFactory.Create(dbName);

            var svc = new CustomerService(ctx2, _clockFactory.Create(now));

            // Act
            var result = await svc.CanPurchase(7, 200m);

            // Assert
            result.Should().BeTrue();
        }
    }
}
