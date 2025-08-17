using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Autofac.Extras.Moq;
using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Application.Options;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerWallet.Commands;
using Erx.Sec.Reports.Domain.DataTransferObjects.SecuritiesAndExchangeCommission;
using Erx.Sec.Reports.Domain.Models;
using Erx.Sec.Reports.Domain.Models.Exchange;
using ERX;
using FluentAssertions;
using Microsoft.Extensions.Options;
using Moq;
using NUnit.Framework;

namespace Erx.Sec.Reports.Application.UnitTests.ThailandSecuritiesAndExchangeCommissionReports.CustomerWallet.Commands
{
    internal class CreateCustomerWalletsReportCommandTests
    {
        private AutoMock _mock;
        private CreateCustomerWalletsReportCommandHandler _sut;
        private Mock<IExchangeRepository<Investor>> _repositoryMock;
        private Mock<ISecRepository<Domain.Models.CustomerWallet>> _secRepositoryMock;
        private Mock<ISecRepository<Domain.Models.DtwReport>> _dtwRepositoryMock;
        private Mock<ISecRepository<Domain.Models.OrderBook>> _orderBookRepositoryMock;
        private Mock<IWalletService> _walletServiceMock;
        private Mock<ISecMapper> _secMapperMock;
        private Mock<ISecConfiguration> _configurationMock;
        private Mock<IDateTimeProvider> _dateTimeProviderMock;
        private Mock<IOptions<SecOptions>> _secOptionsMock;

        [SetUp]
        public void Setup()
        {
            _mock = AutoMock.GetLoose();
            _sut = _mock.Create<CreateCustomerWalletsReportCommandHandler>();
            _repositoryMock = _mock.Mock<IExchangeRepository<Investor>>();
            _secRepositoryMock = _mock.Mock<ISecRepository<Domain.Models.CustomerWallet>>();
            _dtwRepositoryMock = _mock.Mock<ISecRepository<Domain.Models.DtwReport>>();
            _orderBookRepositoryMock = _mock.Mock<ISecRepository<Domain.Models.OrderBook>>();
            _walletServiceMock = _mock.Mock<IWalletService>();
            _secMapperMock = _mock.Mock<ISecMapper>();
            _configurationMock = _mock.Mock<ISecConfiguration>();
            _dateTimeProviderMock = _mock.Mock<IDateTimeProvider>();
            _secOptionsMock = _mock.Mock<IOptions<SecOptions>>();
        }

        [TearDown]
        public void TearDown()
        {
            _mock.Dispose();
        }

        [Test]
        public async Task Case1_CreateWallet_SameMonthTransaction()
        {
            // Arrange
            const string datetime = "2021-09-31";
            var fromDateTime = new DateTime(2021, 9, 01);
            var toDateTime = fromDateTime.AddMonths(1);
            var runDateTime = toDateTime.AddDays(-1);
            var investorId = Uuid.NewUuid();
            var customerCode = investorId.ToGuid().ToString("N");
            var oktaId = Guid.NewGuid().ToString("N");
            var expectedReportDate = new DateTime(2021, 9, 15);
            var request = new CreateCustomerWalletsReportCommand { DateTime = datetime };
            _dateTimeProviderMock.Setup(e => e.Parse(datetime)).Returns(runDateTime);
            _configurationMock.Setup(e => e.GetExcludedInvestorIdsAsync())
                .ReturnsAsync(new List<Domain.Models.Configuration>());
            _walletServiceMock.Setup(e => e.GetInvestorWalletsAsync(fromDateTime, toDateTime))
                .ReturnsAsync(new List<WalletAddress>
                {
                    new()
                    {
                        Username = oktaId,
                        CreateDateTime = new DateTime(2021, 9, 17),
                        Address = "XTZ Wallet"
                    }
                });
            _repositoryMock.Setup(e => e.QueryAsync(It.IsAny<Func<Investor, bool>>()))
                .ReturnsAsync(new List<Investor> { new() { Id = investorId, OktaId = oktaId } }.AsQueryable());
            _dtwRepositoryMock.Setup(e =>
                    e.QueryDefinitionAsync(It.IsAny<Func<IOrderedQueryable<DtwReport>, IQueryable<DtwReport>>>(),
                        CancellationToken.None))
                .ReturnsAsync(new List<DtwReport>
                {
                    new()
                    {
                        CustomerCode = customerCode,
                        ReportDateTime = new DateTime(2021, 9, 17)
                    },
                    new()
                    {
                        CustomerCode = customerCode,
                        ReportDateTime = expectedReportDate
                    }
                }.AsQueryable);
            _secOptionsMock.SetupGet(e => e.Value).Returns(new SecOptions());
            _secRepositoryMock.Setup(e => e.CreateEntityAsync(It.IsAny<Domain.Models.CustomerWallet>()))
                .Returns(Task.CompletedTask);

            // Act
            var result = await _sut.Handle(request, CancellationToken.None);

            // Assert
            result.Should().BeTrue();
            _secRepositoryMock.Verify(e => e.CreateEntityAsync(
                It.Is<Domain.Models.CustomerWallet>(f => f.ReportDate == expectedReportDate.AddHours(7))), Times.Once);
        }

        [Test]
        public async Task Case2_CreateWallet_DifferentMonthTransaction()
        {
            // Arrange
            const string datetime = "2021-10-30";
            var fromDateTime = new DateTime(2021, 10, 01);
            var toDateTime = fromDateTime.AddMonths(1);
            var runDateTime = toDateTime.AddDays(-1);
            var investorId = Uuid.NewUuid();
            var oktaId = Guid.NewGuid().ToString("N");
            var expectedReportDate = new DateTime(2021, 10, 17);
            var request = new CreateCustomerWalletsReportCommand { DateTime = datetime };
            _dateTimeProviderMock.Setup(e => e.Parse(datetime)).Returns(runDateTime);
            _configurationMock.Setup(e => e.GetExcludedInvestorIdsAsync())
                .ReturnsAsync(new List<Domain.Models.Configuration>());
            _walletServiceMock.Setup(e => e.GetInvestorWalletsAsync(fromDateTime, toDateTime))
                .ReturnsAsync(new List<WalletAddress>
                {
                    new()
                    {
                        Username = oktaId,
                        CreateDateTime = new DateTime(2021, 10, 17),
                        Address = "XTZ Wallet"
                    }
                });
            _repositoryMock.Setup(e => e.QueryAsync(It.IsAny<Func<Investor, bool>>()))
                .ReturnsAsync(new List<Investor> { new() { Id = investorId, OktaId = oktaId } }.AsQueryable());
            _secOptionsMock.SetupGet(e => e.Value).Returns(new SecOptions());
            _secRepositoryMock.Setup(e => e.CreateEntityAsync(It.IsAny<Domain.Models.CustomerWallet>()))
                .Returns(Task.CompletedTask);

            // Act
            var result = await _sut.Handle(request, CancellationToken.None);

            // Assert
            result.Should().BeTrue();
            _secRepositoryMock.Verify(e => e.CreateEntityAsync(
                It.Is<Domain.Models.CustomerWallet>(f => f.ReportDate == expectedReportDate.AddHours(7))), Times.Once);
        }

        [Test]
        public async Task Case3_CreateMultipleWallets_SameMonthTransaction()
        {
            // Arrange
            const string datetime = "2021-09-31";
            var fromDateTime = new DateTime(2021, 9, 01);
            var toDateTime = fromDateTime.AddMonths(1);
            var runDateTime = toDateTime.AddDays(-1);
            var investorId = Uuid.NewUuid();
            var customerCode = investorId.ToGuid().ToString("N");
            var oktaId = Guid.NewGuid().ToString("N");
            var expectedReportDate = new DateTime(2021, 9, 15);
            var request = new CreateCustomerWalletsReportCommand { DateTime = datetime };
            _dateTimeProviderMock.Setup(e => e.Parse(datetime)).Returns(runDateTime);
            _configurationMock.Setup(e => e.GetExcludedInvestorIdsAsync())
                .ReturnsAsync(new List<Domain.Models.Configuration>());
            _walletServiceMock.Setup(e => e.GetInvestorWalletsAsync(fromDateTime, toDateTime))
                .ReturnsAsync(new List<WalletAddress>
                {
                    new()
                    {
                        Username = oktaId,
                        CreateDateTime = new DateTime(2021, 9, 17),
                        Address = "XTZ Wallet"
                    },
                    new()
                    {
                        Username = oktaId,
                        CreateDateTime = new DateTime(2021, 9, 23),
                        Address = "BTC Wallet"
                    }
                });
            _repositoryMock.Setup(e => e.QueryAsync(It.IsAny<Func<Investor, bool>>()))
                .ReturnsAsync(new List<Investor> { new() { Id = investorId, OktaId = oktaId } }.AsQueryable());
            _dtwRepositoryMock.Setup(e =>
                    e.QueryDefinitionAsync(It.IsAny<Func<IOrderedQueryable<DtwReport>, IQueryable<DtwReport>>>(),
                        CancellationToken.None))
                .ReturnsAsync(new List<DtwReport>
                {
                    new()
                    {
                        CustomerCode = customerCode,
                        ReportDateTime = new DateTime(2021, 9, 17)
                    },
                    new()
                    {
                        CustomerCode = customerCode,
                        ReportDateTime = expectedReportDate
                    }
                }.AsQueryable);
            _secOptionsMock.SetupGet(e => e.Value).Returns(new SecOptions());
            _secRepositoryMock.Setup(e => e.CreateEntityAsync(It.IsAny<Domain.Models.CustomerWallet>()))
                .Returns(Task.CompletedTask);

            // Act
            var result = await _sut.Handle(request, CancellationToken.None);

            // Assert
            result.Should().BeTrue();
            _secRepositoryMock.Verify(e => e.CreateEntityAsync(
                It.Is<Domain.Models.CustomerWallet>(
                    f => f.ReportDate == expectedReportDate.AddHours(7) &&
                         f.WalletAddress == "XTZ Wallet")), Times.Once);
            _secRepositoryMock.Verify(e => e.CreateEntityAsync(
                It.Is<Domain.Models.CustomerWallet>(
                    f => f.ReportDate == expectedReportDate.AddHours(7) &&
                         f.WalletAddress == "BTC Wallet")), Times.Once);
        }


        [Test]
        public async Task Case4_CreateMultipleWallets_DifferentMonthTransaction()
        {
            // Arrange
            const string datetime = "2021-10-30";
            var fromDateTime = new DateTime(2021, 10, 01);
            var toDateTime = fromDateTime.AddMonths(1);
            var runDateTime = toDateTime.AddDays(-1);
            var investorId = Uuid.NewUuid();
            var oktaId = Guid.NewGuid().ToString("N");
            var expectedReportDate = new DateTime(2021, 10, 17);
            var request = new CreateCustomerWalletsReportCommand { DateTime = datetime };
            _dateTimeProviderMock.Setup(e => e.Parse(datetime)).Returns(runDateTime);
            _configurationMock.Setup(e => e.GetExcludedInvestorIdsAsync())
                .ReturnsAsync(new List<Domain.Models.Configuration>());
            _walletServiceMock.Setup(e => e.GetInvestorWalletsAsync(fromDateTime, toDateTime))
                .ReturnsAsync(new List<WalletAddress>
                {
                    new()
                    {
                        Username = oktaId,
                        CreateDateTime = new DateTime(2021, 10, 17),
                        Address = "XTZ Wallet"
                    },
                    new()
                    {
                        Username = oktaId,
                        CreateDateTime = new DateTime(2021, 10, 23),
                        Address = "BTC Wallet"
                    }
                });
            _repositoryMock.Setup(e => e.QueryAsync(It.IsAny<Func<Investor, bool>>()))
                .ReturnsAsync(new List<Investor> { new() { Id = investorId, OktaId = oktaId } }.AsQueryable());
            _secOptionsMock.SetupGet(e => e.Value).Returns(new SecOptions());
            _secRepositoryMock.Setup(e => e.CreateEntityAsync(It.IsAny<Domain.Models.CustomerWallet>()))
                .Returns(Task.CompletedTask);

            // Act
            var result = await _sut.Handle(request, CancellationToken.None);

            // Assert
            result.Should().BeTrue();
            _secRepositoryMock.Verify(e => e.CreateEntityAsync(
                It.Is<Domain.Models.CustomerWallet>(
                    f => f.ReportDate == expectedReportDate.AddHours(7) &&
                         f.WalletAddress == "XTZ Wallet")), Times.Once);
            _secRepositoryMock.Verify(e => e.CreateEntityAsync(
                It.Is<Domain.Models.CustomerWallet>(
                    f => f.ReportDate == expectedReportDate.AddHours(7) &&
                         f.WalletAddress == "BTC Wallet")), Times.Once);
        }
    }
}
