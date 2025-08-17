using Autofac.Extras.Moq;
using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerOutstanding.Commands.GeneratePdfOutstandingReportCommand;
using Erx.Sec.Reports.Domain.Models.Exchange;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Moq;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.UnitTests.ThailandSecuritiesAndExchangeCommissionReports.CustomerOutstanding.Commands
{
    internal class GeneratePdfOutstandingReportCommandTests
    {
        private AutoMock _mock;
        private GeneratePdfOutstandingReportCommandHandler _sut;
        private Mock<IExchangeRepository<Investor>> _investorRepositoryMock;
        private Mock<IExchangeRepository<OutstandingAssets>> _outstandingAssetRepositoryMock;
        private Mock<IDateTimeProvider> _dateTimeProviderMock;
        private Mock<IPdfConverter> _pdfServiceMock;
        private Mock<IConfiguration> _configurationMock;

        [SetUp]
        public void Setup()
        {
            _mock = AutoMock.GetLoose();
            _sut = _mock.Create<GeneratePdfOutstandingReportCommandHandler>();
            _investorRepositoryMock = _mock.Mock<IExchangeRepository<Investor>>();
            _outstandingAssetRepositoryMock = _mock.Mock<IExchangeRepository<OutstandingAssets>>();
            _dateTimeProviderMock = _mock.Mock<IDateTimeProvider>();
            _pdfServiceMock = _mock.Mock<IPdfConverter>();
            _configurationMock = _mock.Mock<IConfiguration>();
        }

        [TearDown]
        public void TearDown()
        {
            _mock.Dispose();
        }

        [Test]
        public async Task SendEmail_To_Investors()
        {
            // Arrange
            var datetime = DateTime.UtcNow;
            var investor = new Investor
            {
                Id = "INVESTOR_ID",
                OktaId = "OKTA_ID"
            };
            var assets = new List<OutstandingAssets>
            {
                new OutstandingAssets{
                    Id = investor.OktaId,
                    DateTime = datetime.ToString("yyyy-MM-dd"),
                    Assets = new List<Asset>
                    {
                        new Asset
                        {
                            Balance = 0,
                            Symbol = "THB"
                        },
                        new Asset
                        {
                            Balance = 0,
                            Symbol = "BTC"
                        },
                    }
                }
            };
            _dateTimeProviderMock.Setup(e => e.Parse(It.IsAny<string>())).Returns(datetime);
            _investorRepositoryMock.Setup(e => e.GetEntityByIdAsync(investor.Id, investor.Id, default)).ReturnsAsync(investor);
            _outstandingAssetRepositoryMock.Setup(x => x.QueryDefinitionAsync(
                    It.IsAny<Func<IOrderedQueryable<OutstandingAssets>, IQueryable<OutstandingAssets>>>(), default))
                .ReturnsAsync(assets.AsQueryable);

            // Act


            // Assert
            var exception = Assert.ThrowsAsync<Exception>(async () =>
            {
                await _sut.Handle(new GeneratePdfOutstandingReportCommand
                {
                    DateTime = datetime.ToString("yyyy-MM-dd"),
                    InvestorId = investor.Id
                }, CancellationToken.None);
            });

            exception.Should().NotBeNull();
            exception.Message.Should().Be("Asset not found");
        }
    }
}
