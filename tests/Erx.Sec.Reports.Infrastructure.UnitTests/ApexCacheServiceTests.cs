using System;
using System.Threading.Tasks;
using Autofac.Extras.Moq;
using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Domain.DataTransferObjects.AlphaPointMessages;
using Erx.Sec.Reports.Domain.DataTransferObjects.Apex;
using Erx.Sec.Reports.Infrastructure.Apex;
using FluentAssertions;
using Moq;
using NUnit.Framework;

namespace Erx.Sec.Reports.Infrastructure.UnitTests
{
    public class ApexCacheServiceTests
    {
        private AutoMock _mock;
        private ApexCacheService _sut;
        private Mock<ICache> _cacheMock;
        private Mock<IApexService> _apexServiceMock;

        [SetUp]
        public void Setup()
        {
            _mock = AutoMock.GetLoose();
            _sut = _mock.Create<ApexCacheService>();
            _cacheMock = _mock.Mock<ICache>();
            _apexServiceMock = _mock.Mock<IApexService>();
        }

        [TearDown]
        public void TearDown()
        {
            _mock.Dispose();
        }

        [Test]
        public async Task GetApexAccountByIdAsync_NotFound_ReturnsNull()
        {
            // Arrange
            const int accountId = 1;
            var key = $"{nameof(ApexCacheService)}.{nameof(ApexCacheService.GetApexAccountByIdAsync)}.{accountId}";
            _cacheMock.Setup(e => e.KeyExistsAsync(key))
                .ReturnsAsync(() => false);
            _apexServiceMock.Setup(e => e.GetApexAccountByIdAsync(accountId))
                .ReturnsAsync(() => null);

            // Act
            var actual = await _sut.GetApexAccountByIdAsync(accountId);

            // Assert
            actual.Should().BeNull();
            _cacheMock.Verify();
        }

        [Test]
        public async Task GetApexAccountByIdAsync_FoundOnCache_ReturnsObject()
        {
            // Arrange
            const int accountId = 1;
            var key = $"{nameof(ApexCacheService)}.{nameof(ApexCacheService.GetApexAccountByIdAsync)}.{accountId}";
            _cacheMock.Setup(e => e.KeyExistsAsync(key))
                .ReturnsAsync(() => true);
            var expected = new ApexAccount { AccountId = accountId };
            _cacheMock.Setup(e => e.GetRecordAsync<ApexAccount>(key))
                .ReturnsAsync(() => expected);

            // Act
            var actual = await _sut.GetApexAccountByIdAsync(accountId);

            // Assert
            actual.Should().NotBeNull();
            actual.AccountId.Should().Be(accountId);
            _cacheMock.Verify();
        }

        [Test]
        public async Task GetApexAccountByIdAsync_FoundOnService_ReturnsObject()
        {
            // Arrange
            const int accountId = 1;
            var key = $"{nameof(ApexCacheService)}.{nameof(ApexCacheService.GetApexAccountByIdAsync)}.{accountId}";
            _cacheMock.Setup(e => e.KeyExistsAsync(key))
                .ReturnsAsync(() => false);
            var expected = new ApexAccount { AccountId = accountId };
            _cacheMock.Setup(e => e.SetRecordAsync(key, expected, TimeSpan.FromMinutes(10)))
                .Returns(Task.CompletedTask);
            _apexServiceMock.Setup(e => e.GetApexAccountByIdAsync(accountId))
                .ReturnsAsync(() => expected);

            // Act
            var actual = await _sut.GetApexAccountByIdAsync(accountId);

            // Assert
            actual.Should().NotBeNull();
            actual.AccountId.Should().Be(accountId);
            _cacheMock.Verify();
            _apexServiceMock.Verify();
        }

        [Test]
        public async Task GetDepositInfoAsync_Pass_ReturnsObject()
        {
            // Arrange
            const int accountId = 1, referenceId = 1;
            var expected = new DepositInfo();
            _apexServiceMock.Setup(e => e.GetDepositInfoAsync(accountId, referenceId))
                .ReturnsAsync(expected);

            // Act
            var actual = await _sut.GetDepositInfoAsync(accountId, referenceId);

            // Assert
            actual.Should().NotBeNull();
            _apexServiceMock.Verify();
        }

        [Test]
        public async Task GetWithdrawInfoAsync_Pass_ReturnsObject()
        {
            // Arrange
            const int accountId = 1, referenceId = 1;
            var expected = new Domain.DataTransferObjects.AlphaPointMessages.WithdrawTicket();
            _apexServiceMock.Setup(e => e.GetWithdrawInfoAsync(accountId, referenceId))
                .ReturnsAsync(expected);

            // Act
            var actual = await _sut.GetWithdrawInfoAsync(accountId, referenceId);

            // Assert
            actual.Should().NotBeNull();
            _apexServiceMock.Verify();
        }

        [Test]
        public async Task GetProductByIdAsync_NotFound_ReturnsNull()
        {
            // Arrange
            const int productId = 1;
            var key = $"{nameof(ApexCacheService)}.{nameof(ApexCacheService.GetProductByIdAsync)}.{productId}";
            _cacheMock.Setup(e => e.KeyExistsAsync(key))
                .ReturnsAsync(() => false);
            _apexServiceMock.Setup(e => e.GetProductByIdAsync(productId))
                .ReturnsAsync(() => null);

            // Act
            var actual = await _sut.GetProductByIdAsync(productId);

            // Assert
            actual.Should().BeNull();
            _cacheMock.Verify();
            _apexServiceMock.Verify();
        }

        [Test]
        public async Task GetProductByIdAsync_FoundOnCache_ReturnsObject()
        {
            // Arrange
            const int productId = 1;
            var key = $"{nameof(ApexCacheService)}.{nameof(ApexCacheService.GetProductByIdAsync)}.{productId}";
            _cacheMock.Setup(e => e.KeyExistsAsync(key))
                .ReturnsAsync(() => true);
            var expected = new ApexProduct();
            _cacheMock.Setup(e => e.GetRecordAsync<ApexProduct>(key))
                .ReturnsAsync(() => expected);

            // Act
            var actual = await _sut.GetProductByIdAsync(productId);

            // Assert
            actual.Should().NotBeNull();
            _cacheMock.Verify();
        }

        [Test]
        public async Task GetProductByIdAsync_FoundOnService_ReturnsObject()
        {
            // Arrange
            const int productId = 1;
            var key = $"{nameof(ApexCacheService)}.{nameof(ApexCacheService.GetProductByIdAsync)}.{productId}";
            _cacheMock.Setup(e => e.KeyExistsAsync(key))
                .ReturnsAsync(() => false);
            var expected = new ApexProduct();
            _cacheMock.Setup(e => e.SetRecordAsync(key, expected, TimeSpan.FromMinutes(10)))
                .Returns(Task.CompletedTask);
            _apexServiceMock.Setup(e => e.GetProductByIdAsync(productId))
                .ReturnsAsync(() => expected);

            // Act
            var actual = await _sut.GetProductByIdAsync(productId);

            // Assert
            actual.Should().NotBeNull();
            _cacheMock.Verify();
            _apexServiceMock.Verify();
        }

        [Test]
        public async Task GetInstrumentByIdAsync_FoundOnService_ReturnsObject()
        {
            // Arrange
            const int instrumentId = 1;
            var key = $"{nameof(ApexCacheService)}.{nameof(ApexCacheService.GetInstrumentByIdAsync)}.{instrumentId}";
            _cacheMock.Setup(e => e.KeyExistsAsync(key))
                .ReturnsAsync(() => false);
            var expected = new ApexInstrument();
            _cacheMock.Setup(e => e.SetRecordAsync(key, expected, TimeSpan.FromMinutes(10)))
                .Returns(Task.CompletedTask);
            _apexServiceMock.Setup(e => e.GetInstrumentByIdAsync(instrumentId))
                .ReturnsAsync(() => expected);

            // Act
            var actual = await _sut.GetInstrumentByIdAsync(instrumentId);

            // Assert
            actual.Should().NotBeNull();
            _cacheMock.Verify();
            _apexServiceMock.Verify();
        }

        [Test]
        public async Task GetInstrumentByIdAsync_FoundOnCache_ReturnsObject()
        {
            // Arrange
            const int instrumentId = 1;
            var key = $"{nameof(ApexCacheService)}.{nameof(ApexCacheService.GetInstrumentByIdAsync)}.{instrumentId}";
            _cacheMock.Setup(e => e.KeyExistsAsync(key))
                .ReturnsAsync(() => true);
            var expected = new ApexInstrument();
            _cacheMock.Setup(e => e.GetRecordAsync<ApexInstrument>(key))
                .ReturnsAsync(() => expected);

            // Act
            var actual = await _sut.GetInstrumentByIdAsync(instrumentId);

            // Assert
            actual.Should().NotBeNull();
            _cacheMock.Verify();
        }

        [Test]
        public async Task GetInstrumentByIdAsync_NotFound_ReturnsNull()
        {
            // Arrange
            const int instrumentId = 1;
            var key = $"{nameof(ApexCacheService)}.{nameof(ApexCacheService.GetInstrumentByIdAsync)}.{instrumentId}";
            _cacheMock.Setup(e => e.KeyExistsAsync(key))
                .ReturnsAsync(() => false);
            _apexServiceMock.Setup(e => e.GetInstrumentByIdAsync(instrumentId))
                .ReturnsAsync(() => null);

            // Act
            var actual = await _sut.GetInstrumentByIdAsync(instrumentId);

            // Assert
            actual.Should().BeNull();
            _cacheMock.Verify();
            _apexServiceMock.Verify();
        }

        [Test]
        public void TryGetIpAddress_Success_Returns()
        {
            // Arrange
            const long ip = 1;
            const string expectedIpAddress = "0.0.0.1";

            // Act
            var actual = _sut.TryGetIpAddress(ip, out var address);

            // Assert
            actual.Should().BeTrue();
            address.Should().Be(expectedIpAddress);
        }

        [Test]
        public void TryGetIpAddress_Failed_Returns()
        {
            // Arrange
            const long ip = -1;

            // Act
            var actual = _sut.TryGetIpAddress(ip, out var address);

            // Assert
            actual.Should().BeFalse();
            address.Should().BeNullOrEmpty();
        }
    }
}
