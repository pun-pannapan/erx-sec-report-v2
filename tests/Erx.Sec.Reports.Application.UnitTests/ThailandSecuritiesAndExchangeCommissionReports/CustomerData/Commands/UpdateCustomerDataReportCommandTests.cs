using Autofac.Extras.Moq;
using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.CustomerData.Commands;
using Erx.Sec.Reports.Domain.Models.Exchange;
using ERX;
using FluentAssertions;
using MediatR;
using Moq;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Sec.Reports.Application.UnitTests.ThailandSecuritiesAndExchangeCommissionReports.CustomerData.Commands
{
    internal class UpdateCustomerDataReportCommandTests
    {
        private AutoMock _mock;
        private UpdateCustomerDataReportCommandHandler _sut;
        private Mock<IExchangeRepository<Investor>> _repositoryMock;
        private Mock<IDateTimeProvider> _dateTimeProviderMock;
        private Mock<ISecRepository<Domain.Models.CustomerData>> _secRepositoryMock;
        private Mock<IMediator> _mediatorMock;
        private Mock<ISecConfiguration> _configurationMock;

        [SetUp]
        public void Setup()
        {
            _mock = AutoMock.GetLoose();
            _sut = _mock.Create<UpdateCustomerDataReportCommandHandler>();
            _repositoryMock = _mock.Mock<IExchangeRepository<Investor>>();
            _dateTimeProviderMock = _mock.Mock<IDateTimeProvider>();
            _secRepositoryMock = _mock.Mock<ISecRepository<Domain.Models.CustomerData>>();
            _mediatorMock = _mock.Mock<IMediator>();
            _configurationMock = _mock.Mock<ISecConfiguration>();
        }

        [TearDown]
        public void TearDown()
        {
            _mock.Dispose();
        }

        [Test]
        public async Task UpdateCustomerDataReport_New_Customer()
        {
            // Arrange
            var id = Uuid.Parse("Jm_UcJrir0iwYDUTejbypA");
            var datetime = new DateTime(2021, 1, 10);
            _dateTimeProviderMock.SetupGet(e => e.UtcNow).Returns(datetime);
            _dateTimeProviderMock.SetupGet(e => e.ThaiTime).Returns(datetime.AddHours(7));

            var investor = new Investor
            {
                Id = id,
                AccountOpenedDate = datetime,
                AccountClosedDate = null,
                IsRejectEmailSent = false,
                IsSubmitConfirmed = true,
                IsKycCompleted = true
            };
            _repositoryMock.Setup(e => e.GetEntityByIdAsync(id, id, null)).ReturnsAsync(investor);

            _configurationMock.Setup(e => e.GetExcludedInvestorIdsAsync())
                .ReturnsAsync(new List<Domain.Models.Configuration>());

            var data = new Domain.Models.CustomerData
            {
                ReportDate = datetime.AddHours(7),
                IsUpdate = false
            };
            _mediatorMock.Setup(e => e.Send(It.IsAny<MapInvestorDataCommand>(), CancellationToken.None))
                .ReturnsAsync(data);

            _secRepositoryMock.Setup(e => e.CreateEntityAsync(data)).Returns(Task.CompletedTask);

            // Act
            var request = new UpdateCustomerDataReportCommand
            {
                InvestorId = id
            };
            var result = await _sut.Handle(request, CancellationToken.None);

            // Assert
            result.Should().BeTrue();
            _secRepositoryMock.Verify(e => e.CreateEntityAsync(data), Times.Once);
            _secRepositoryMock.Verify(e => e.UpdateEntityAsync(data), Times.Never);
            _dateTimeProviderMock.VerifyGet(e => e.ThaiTime, Times.Exactly(1));
            _mediatorMock.Verify(e => e.Send(
                    It.Is<MapInvestorDataCommand>(f => f.ReportDate == _dateTimeProviderMock.Object.ThaiTime && !f.IsUpdate),
                    CancellationToken.None),
                Times.Once);
        }

        [Test]
        public async Task UpdateCustomerDataReport_New_Customer_Update_Information()
        {
            // Arrange
            var id = Uuid.Parse("Jm_UcJrir0iwYDUTejbypA");
            var datetime = new DateTime(2021, 1, 10);
            _dateTimeProviderMock.SetupGet(e => e.UtcNow).Returns(datetime);
            _dateTimeProviderMock.SetupGet(e => e.ThaiTime).Returns(datetime.AddHours(7));

            var request = new UpdateCustomerDataReportCommand
            {
                InvestorId = id
            };
            var investor = new Investor
            {
                Id = id,
                AccountOpenedDate = datetime,
                AccountClosedDate = null,
                IsRejectEmailSent = false,
                IsSubmitConfirmed = true,
                IsKycCompleted = true
            };
            _repositoryMock.Setup(e => e.GetEntityByIdAsync(id, id, null)).ReturnsAsync(investor);

            _configurationMock.Setup(e => e.GetExcludedInvestorIdsAsync())
                .ReturnsAsync(new List<Domain.Models.Configuration>());

            var data = new Domain.Models.CustomerData
            {
                ReportDate = datetime,
                IsUpdate = false,
                OpeningAccountDate = datetime
            };
            var previous = new Domain.Models.CustomerData
            {
                ReportDate = datetime.AddDays(-3),
                IsUpdate = false
            };
            _secRepositoryMock.SetupSequence(
                    e => e.QueryDefinitionAsync(
                        It.IsAny<Func<IOrderedQueryable<Domain.Models.CustomerData>, IQueryable<Domain.Models.CustomerData>>>(),
                        CancellationToken.None))
                .ReturnsAsync(new List<Domain.Models.CustomerData> { previous }.AsQueryable())
                .ReturnsAsync(new List<Domain.Models.CustomerData>().AsQueryable());

            _mediatorMock.Setup(e => e.Send(It.IsAny<MapInvestorDataCommand>(), CancellationToken.None))
                .ReturnsAsync(data);

            _secRepositoryMock.Setup(e => e.CreateEntityAsync(data)).Returns(Task.CompletedTask);

            // Act
            var result = await _sut.Handle(request, CancellationToken.None);

            // Assert
            result.Should().BeTrue();
            _secRepositoryMock.Verify(e => e.CreateEntityAsync(data), Times.Never);
            _secRepositoryMock.Verify(e => e.UpdateEntityAsync(data), Times.Once);
            _dateTimeProviderMock.VerifyGet(e => e.ThaiTime, Times.Exactly(1));
        }

        [Test]
        public async Task UpdateCustomerDataReport_Existing_Customer_Update_Information()
        {
            // Arrange
            var id = Uuid.Parse("Jm_UcJrir0iwYDUTejbypA");
            var datetime = new DateTime(2021, 1, 10);
            _dateTimeProviderMock.SetupGet(e => e.UtcNow).Returns(datetime);
            _dateTimeProviderMock.SetupGet(e => e.ThaiTime).Returns(datetime.AddHours(7));

            var request = new UpdateCustomerDataReportCommand
            {
                InvestorId = id
            };
            var investor = new Investor
            {
                Id = id,
                AccountOpenedDate = datetime.AddMonths(-1),
                AccountClosedDate = null,
                IsRejectEmailSent = false,
                IsSubmitConfirmed = true,
                IsKycCompleted = true
            };
            _repositoryMock.Setup(e => e.GetEntityByIdAsync(id, id, null)).ReturnsAsync(investor);

            _configurationMock.Setup(e => e.GetExcludedInvestorIdsAsync())
                .ReturnsAsync(new List<Domain.Models.Configuration>());

            var data = new Domain.Models.CustomerData
            {
                ReportDate = datetime.AddDays(-3),
                IsUpdate = false,
                OpeningAccountDate = datetime
            };
            var previous = new Domain.Models.CustomerData
            {
                ReportDate = datetime.AddMonths(-3),
                IsUpdate = false
            };
            _secRepositoryMock.SetupSequence(
                    e => e.QueryDefinitionAsync(
                        It.IsAny<Func<IOrderedQueryable<Domain.Models.CustomerData>, IQueryable<Domain.Models.CustomerData>>>(),
                        CancellationToken.None))
                .ReturnsAsync(new List<Domain.Models.CustomerData>().AsQueryable())
                .ReturnsAsync(new List<Domain.Models.CustomerData> { previous }.AsQueryable());

            _mediatorMock.Setup(e => e.Send(It.IsAny<MapInvestorDataCommand>(), CancellationToken.None))
                .ReturnsAsync(data);

            _secRepositoryMock.Setup(e => e.CreateEntityAsync(data)).Returns(Task.CompletedTask);

            // Act
            var result = await _sut.Handle(request, CancellationToken.None);

            // Assert
            result.Should().BeTrue();
            _secRepositoryMock.Verify(e => e.CreateEntityAsync(data), Times.Once);
            _secRepositoryMock.Verify(e => e.UpdateEntityAsync(data), Times.Never);
            _dateTimeProviderMock.VerifyGet(e => e.ThaiTime, Times.Exactly(1));
            _mediatorMock.Verify(e => e.Send(
                    It.Is<MapInvestorDataCommand>(f => f.ReportDate == _dateTimeProviderMock.Object.ThaiTime && f.IsUpdate),
                    CancellationToken.None),
                Times.Once);
        }

        [Test]
        public async Task UpdateCustomerDataReport_RequireUpdate_True()
        {
            // Arrange
            var id = Uuid.Parse("Jm_UcJrir0iwYDUTejbypA");
            var datetime = new DateTime(2021, 1, 10);
            _dateTimeProviderMock.SetupGet(e => e.UtcNow).Returns(datetime);
            _dateTimeProviderMock.SetupGet(e => e.ThaiTime).Returns(datetime.AddHours(7));

            var investor = new Investor
            {
                Id = id,
                AccountOpenedDate = datetime,
                AccountClosedDate = null,
                IsRejectEmailSent = false,
                IsSubmitConfirmed = true,
                IsKycCompleted = true
            };
            _repositoryMock.Setup(e => e.GetEntityByIdAsync(id, id, null)).ReturnsAsync(investor);

            _configurationMock.Setup(e => e.GetExcludedInvestorIdsAsync())
                .ReturnsAsync(new List<Domain.Models.Configuration>());

            var previous = new Domain.Models.CustomerData
            {
                ReportDate = datetime.AddMonths(-3),
                IsUpdate = false
            };
            _secRepositoryMock.SetupSequence(
                    e => e.QueryDefinitionAsync(
                        It.IsAny<Func<IOrderedQueryable<Domain.Models.CustomerData>, IQueryable<Domain.Models.CustomerData>>>(),
                        CancellationToken.None))
                .ReturnsAsync(new List<Domain.Models.CustomerData>().AsQueryable())
                .ReturnsAsync(new List<Domain.Models.CustomerData> { previous }.AsQueryable());

            var current = new Domain.Models.CustomerData
            {
                ReportDate = datetime.AddHours(7),
                IsUpdate = false,
                //Title = "Ms.",
                //FirstNameTh = "Demo",
                //FirstNameEn = "Test",
                //MiddleNameEn = "Demo",
                //MiddleNameTh = "Test",
                //LastNameEn = "Demo",
                //LastNameTh = "Test"
                //Country = "TH",
                //ContactEmailAddress = "test@erx.io",
                //BankShortName = "Demo",
                //BankBranchCode = "Demo",
                BankAccountNumber = "Demo"
            };
            _mediatorMock.Setup(e => e.Send(It.IsAny<MapInvestorDataCommand>(), CancellationToken.None))
                .ReturnsAsync(current);

            _secRepositoryMock.Setup(e => e.CreateEntityAsync(current)).Returns(Task.CompletedTask);

            // Act
            var request = new UpdateCustomerDataReportCommand
            {
                InvestorId = id
            };
            var result = await _sut.Handle(request, CancellationToken.None);


            // Assert
            _secRepositoryMock.Verify(e => e.CreateEntityAsync(current), Times.Once);
        }
    }
}
