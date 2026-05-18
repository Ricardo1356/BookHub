using BL.DTOs.Order;
using BL.DTOs.OrderItem;
using BL.Helpers;
using BL.Services;
using DAL.Enums;
using DAL.Models;
using Infrastructure.Repository;
using NSubstitute;
using TestUtilities.Data;

namespace BL.Tests.Services
{
    public class OrderServiceTests
    {
        private readonly IOrderRepository _orderRepositoryMock;
        private readonly IOrderItemRepository _orderItemRepositoryMock;
        private readonly IGiftCardCouponRepository _giftCardCouponRepositoryMock;
        private readonly OrderService _orderService;
        private readonly List<Order> _orders;
        private const int TestUserId = 101;

        public OrderServiceTests()
        {
            _orderRepositoryMock = Substitute.For<IOrderRepository>();
            _orderItemRepositoryMock = Substitute.For<IOrderItemRepository>();
            _giftCardCouponRepositoryMock = Substitute.For<IGiftCardCouponRepository>();
            _orderService = new OrderService(_orderRepositoryMock, _orderItemRepositoryMock, _giftCardCouponRepositoryMock);

            // Assuming TestDataLists.GetOrders creates a list of orders with items.
            // For clarity, let's create it here.
            _orders = new List<Order>
            {
                TestDataHelper.CreateTestOrder(1, TestUserId),
                TestDataHelper.CreateTestOrder(2, TestUserId)
            };
            _orders[0].Items.Add(TestDataHelper.CreateTestOrderItem(10, 1, 2, 15.00m)); // Total: 30.00
            OrderHelper.RecalculateTotal(_orders[0]);
            _orders[1].Status = OrderStatus.Completed;
        }

        [Fact]
        public async Task GetAllAsync_WithFilter_ShouldReturnFilteredOrders()
        {
            // Arrange
            var filter = new OrderFilterDTO { Statuses = new List<OrderStatus> { OrderStatus.Completed } };
            var filteredOrders = _orders.Where(o => o.Status == OrderStatus.Completed).ToList();
            var pagedResult = (Items: (IEnumerable<Order>)filteredOrders, TotalCount: filteredOrders.Count);

            _orderRepositoryMock.GetFilteredAsync(filter.UserIds, filter.Statuses, filter.PaymentStatuses, filter.FromDate, filter.ToDate, 1, 10).Returns(pagedResult);

            // Act
            var result = await _orderService.GetFilteredAsync(filter, 1, 10);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(filteredOrders.Count, result.TotalCount);
            Assert.All(result.Items, item => Assert.Equal(OrderStatus.Completed, item.Status));
        }

        [Fact]
        public async Task GetByIdAsync_WhenOrderExists_ShouldReturnOrderDTO()
        {
            // Arrange
            var order = _orders.First();
            _orderRepositoryMock.GetByIdAsync(order.Id).Returns(order);

            // Act
            var result = await _orderService.GetByIdAsync(order.Id);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(order.Id, result.Id);
            Assert.Equal(order.UserId, result.UserId);
        }

        [Fact]
        public async Task CreateAsync_ShouldCreateOrderAndReturnId()
        {
            // Arrange
            var createDto = new OrderCreateDTO { UserId = TestUserId };
            var newOrder = new Order { Id = 99, UserId = TestUserId, Status = OrderStatus.Pending, Items = new List<OrderItem>() };
            _orderRepositoryMock.AddAsync(Arg.Any<Order>()).Returns(newOrder);

            // Act
            var resultId = await _orderService.CreateAsync(createDto);

            // Assert
            Assert.Equal(newOrder.Id, resultId);
            await _orderRepositoryMock.Received(1).AddAsync(Arg.Is<Order>(o => o.UserId == TestUserId));
        }

        [Fact]
        public async Task UpdateAsync_WhenOrderExists_ShouldUpdateStatus()
        {
            // Arrange
            var order = _orders.First(o => o.Status == OrderStatus.Pending);
            var updateDto = new OrderUpdateDTO { Status = OrderStatus.Shipped };
            _orderRepositoryMock.GetByIdAsync(order.Id).Returns(order);
            _orderRepositoryMock.UpdateAsync(Arg.Any<Order>()).Returns(x => x.Arg<Order>());

            // Act
            var result = await _orderService.UpdateAsync(order.Id, updateDto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(OrderStatus.Shipped, result.Status);
            await _orderRepositoryMock.Received(1).UpdateAsync(Arg.Is<Order>(o => o.Status == OrderStatus.Shipped));
        }

        [Fact]
        public async Task DeleteAsync_WhenOrderExists_ShouldReturnTrue()
        {
            // Arrange
            var order = _orders.First();
            _orderRepositoryMock.ExistsAsync(order.Id).Returns(true);

            // Act
            var result = await _orderService.DeleteAsync(order.Id);

            // Assert
            Assert.True(result);
            await _orderRepositoryMock.Received(1).DeleteAsync(order.Id);
        }

        [Fact]
        public async Task CreateItemAsync_WhenOrderExists_ShouldAddItemAndRecalculateTotal()
        {
            // Arrange
            var order = _orders.First();
            var itemCreateDto = new OrderItemCreateDTO { BookId = 4, Quantity = 1, UnitPrice = 20.00m };

            // CORRECTED: Mock GetByIdWithItemsAsync
            _orderRepositoryMock.GetByIdWithItemsAsync(order.Id).Returns(order);

            var initialTotal = order.TotalAmount;
            var newItemTotal = itemCreateDto.Quantity * itemCreateDto.UnitPrice;

            // Act
            var result = await _orderService.CreateItemAsync(order.Id, itemCreateDto);

            // Assert
            Assert.NotNull(result);
            await _orderRepositoryMock.Received(1).UpdateAsync(Arg.Is<Order>(o => o.TotalAmount == initialTotal + newItemTotal));
        }

        [Fact]
        public async Task UpdateItemAsync_WhenItemExists_ShouldUpdateQuantityAndRecalculateTotal()
        {
            // Arrange
            var order = _orders.First();
            var itemToUpdate = order.Items.First();
            var itemUpdateDto = new OrderItemUpdateDTO { Quantity = 5 };

            // CORRECTED: Mock GetByIdWithItemsAsync
            _orderRepositoryMock.GetByIdWithItemsAsync(order.Id).Returns(order);

            var initialTotal = order.TotalAmount;
            var initialItemTotal = itemToUpdate.Quantity * itemToUpdate.UnitPrice;
            var updatedItemTotal = itemUpdateDto.Quantity.Value * itemToUpdate.UnitPrice;

            // Act
            var result = await _orderService.UpdateItemAsync(order.Id, itemToUpdate.Id, itemUpdateDto);

            // Assert
            Assert.NotNull(result);
            await _orderRepositoryMock.Received(1).UpdateAsync(Arg.Is<Order>(o => o.TotalAmount == initialTotal - initialItemTotal + updatedItemTotal));
        }

        [Fact]
        public async Task DeleteItemAsync_WhenItemExists_ShouldRemoveItemAndRecalculateTotal()
        {
            // Arrange
            var order = _orders.First();
            var itemToDelete = order.Items.First();

            // CORRECTED: Mock GetByIdWithItemsAsync
            _orderRepositoryMock.GetByIdWithItemsAsync(order.Id).Returns(order);

            var initialTotal = order.TotalAmount;
            var itemTotal = itemToDelete.Quantity * itemToDelete.UnitPrice;

            // Act
            var result = await _orderService.DeleteItemAsync(order.Id, itemToDelete.Id);

            // Assert
            Assert.True(result);
            await _orderRepositoryMock.Received(1).UpdateAsync(Arg.Is<Order>(o => o.TotalAmount == initialTotal - itemTotal));
        }

        [Fact]
        public async Task CreateAsync_WithValidGiftCardCoupon_ShouldApplyDiscount()
        {
            // Arrange
            var giftCard = TestDataHelper.CreateTestGiftCard(1, "Holiday Special", 50m, DateTime.UtcNow.AddDays(-10), DateTime.UtcNow.AddDays(20));
            var coupon = TestDataHelper.CreateTestGiftCardCoupon(1, giftCard.Id, "HOLIDAY2024", false, null);
            coupon.GiftCard = giftCard;

            var createDto = new OrderCreateDTO
            {
                UserId = TestUserId,
                Status = OrderStatus.Pending,
                Items = new List<OrderItemCreateDTO>
                {
                    new OrderItemCreateDTO { BookId = 1, Quantity = 2, UnitPrice = 50m } // Total: 100
                },
                GiftCardCouponCode = "HOLIDAY2024"
            };

            _giftCardCouponRepositoryMock.GetByCodeAsync("HOLIDAY2024").Returns(coupon);
            _orderRepositoryMock.AddAsync(Arg.Any<Order>()).Returns(x =>
            {
                var order = x.Arg<Order>();
                order.Id = 99;
                return order;
            });

            // Act
            var resultId = await _orderService.CreateAsync(createDto);

            // Assert
            Assert.Equal(99, resultId);
            await _orderRepositoryMock.Received(1).AddAsync(Arg.Is<Order>(o =>
                o.GiftCardCouponId == coupon.Id &&
                o.TotalAmount == 50m // 100 - 50 discount
            ));
            await _giftCardCouponRepositoryMock.Received(1).UpdateAsync(Arg.Is<GiftCardCoupon>(c => c.IsUsed == true));
        }

        [Fact]
        public async Task CreateAsync_WithExpiredGiftCard_ShouldThrowArgumentException()
        {
            // Arrange
            var giftCard = TestDataHelper.CreateTestGiftCard(1, "Expired Card", 50m, DateTime.UtcNow.AddDays(-30), DateTime.UtcNow.AddDays(-5));
            var coupon = TestDataHelper.CreateTestGiftCardCoupon(1, giftCard.Id, "EXPIRED2024", false, null);
            coupon.GiftCard = giftCard;

            var createDto = new OrderCreateDTO
            {
                UserId = TestUserId,
                Status = OrderStatus.Pending,
                GiftCardCouponCode = "EXPIRED2024"
            };

            _giftCardCouponRepositoryMock.GetByCodeAsync("EXPIRED2024").Returns(coupon);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _orderService.CreateAsync(createDto));
        }

        [Fact]
        public async Task CreateAsync_WithAlreadyUsedCoupon_ShouldThrowArgumentException()
        {
            // Arrange
            var giftCard = TestDataHelper.CreateTestGiftCard(1, "Holiday Special", 50m, DateTime.UtcNow.AddDays(-10), DateTime.UtcNow.AddDays(20));
            var coupon = TestDataHelper.CreateTestGiftCardCoupon(1, giftCard.Id, "USED2024", true, 123);
            coupon.GiftCard = giftCard;

            var createDto = new OrderCreateDTO
            {
                UserId = TestUserId,
                Status = OrderStatus.Pending,
                GiftCardCouponCode = "USED2024"
            };

            _giftCardCouponRepositoryMock.GetByCodeAsync("USED2024").Returns(coupon);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _orderService.CreateAsync(createDto));
        }

        [Fact]
        public async Task CreateAsync_WithNonExistentCoupon_ShouldThrowArgumentException()
        {
            // Arrange
            var createDto = new OrderCreateDTO
            {
                UserId = TestUserId,
                Status = OrderStatus.Pending,
                GiftCardCouponCode = "NONEXISTENT"
            };

            _giftCardCouponRepositoryMock.GetByCodeAsync("NONEXISTENT").Returns(Task.FromResult<GiftCardCoupon?>(null));

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _orderService.CreateAsync(createDto));
        }

        [Fact]
        public async Task ApplyGiftCardAsync_WhenOrderExists_ShouldApplyDiscountAndRecalculateTotal()
        {
            // Arrange
            var order = _orders.First();
            var giftCard = TestDataHelper.CreateTestGiftCard(1, "Summer Sale", 20m, DateTime.UtcNow.AddDays(-5), DateTime.UtcNow.AddDays(30));
            var coupon = TestDataHelper.CreateTestGiftCardCoupon(1, giftCard.Id, "SUMMER2024", false, null);
            coupon.GiftCard = giftCard;

            _orderRepositoryMock.GetByIdWithItemsAsync(order.Id).Returns(order);
            _giftCardCouponRepositoryMock.GetByCodeAsync("SUMMER2024").Returns(coupon);
            _orderRepositoryMock.UpdateAsync(Arg.Any<Order>()).Returns(x => x.Arg<Order>());

            var initialTotal = order.TotalAmount;

            // Act
            var result = await _orderService.ApplyGiftCardAsync(order.Id, "SUMMER2024");

            // Assert
            Assert.NotNull(result);
            Assert.Equal(order.Id, result.Id);
            await _orderRepositoryMock.Received(1).UpdateAsync(Arg.Is<Order>(o =>
                o.GiftCardCouponId == coupon.Id &&
                o.TotalAmount == Math.Max(0, initialTotal - 20m)
            ));
            await _giftCardCouponRepositoryMock.Received(1).UpdateAsync(Arg.Is<GiftCardCoupon>(c => c.IsUsed == true));
        }

        [Fact]
        public async Task ApplyGiftCardAsync_WhenOrderDoesNotExist_ShouldThrowArgumentException()
        {
            // Arrange
            _orderRepositoryMock.GetByIdWithItemsAsync(999).Returns(Task.FromResult<Order?>(null));

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _orderService.ApplyGiftCardAsync(999, "SUMMER2024"));
        }

        [Fact]
        public async Task ApplyGiftCardAsync_WhenOrderAlreadyHasGiftCard_ShouldThrowArgumentException()
        {
            // Arrange
            var order = _orders.First();
            order.GiftCardCouponId = 5; // Already has a gift card

            _orderRepositoryMock.GetByIdWithItemsAsync(order.Id).Returns(order);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _orderService.ApplyGiftCardAsync(order.Id, "ANOTHER2024"));
        }

        [Fact]
        public async Task ApplyGiftCardAsync_WithFutureValidGiftCard_ShouldThrowArgumentException()
        {
            // Arrange
            var order = _orders.First();
            var giftCard = TestDataHelper.CreateTestGiftCard(1, "Future Card", 50m, DateTime.UtcNow.AddDays(10), DateTime.UtcNow.AddDays(40));
            var coupon = TestDataHelper.CreateTestGiftCardCoupon(1, giftCard.Id, "FUTURE2024", false, null);
            coupon.GiftCard = giftCard;

            _orderRepositoryMock.GetByIdWithItemsAsync(order.Id).Returns(order);
            _giftCardCouponRepositoryMock.GetByCodeAsync("FUTURE2024").Returns(coupon);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _orderService.ApplyGiftCardAsync(order.Id, "FUTURE2024"));
        }

        [Fact]
        public async Task ApplyGiftCardAsync_WithDiscountGreaterThanTotal_ShouldSetTotalToZero()
        {
            // Arrange
            var order = TestDataHelper.CreateTestOrder(10, TestUserId);
            order.Items.Add(TestDataHelper.CreateTestOrderItem(20, 1, 1, 25m)); // Total: 25
            OrderHelper.RecalculateTotal(order);

            var giftCard = TestDataHelper.CreateTestGiftCard(1, "Big Discount", 100m, DateTime.UtcNow.AddDays(-5), DateTime.UtcNow.AddDays(30));
            var coupon = TestDataHelper.CreateTestGiftCardCoupon(1, giftCard.Id, "BIG2024", false, null);
            coupon.GiftCard = giftCard;

            _orderRepositoryMock.GetByIdWithItemsAsync(order.Id).Returns(order);
            _giftCardCouponRepositoryMock.GetByCodeAsync("BIG2024").Returns(coupon);
            _orderRepositoryMock.UpdateAsync(Arg.Any<Order>()).Returns(x => x.Arg<Order>());

            // Act
            var result = await _orderService.ApplyGiftCardAsync(order.Id, "BIG2024");

            // Assert
            Assert.NotNull(result);
            await _orderRepositoryMock.Received(1).UpdateAsync(Arg.Is<Order>(o => o.TotalAmount == 0m));
        }
    }
}