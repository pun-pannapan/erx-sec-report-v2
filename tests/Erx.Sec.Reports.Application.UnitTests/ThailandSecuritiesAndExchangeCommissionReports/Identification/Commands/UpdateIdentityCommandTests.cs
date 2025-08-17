using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Autofac.Extras.Moq;
using Erx.Sec.Reports.Application.Interfaces;
using Erx.Sec.Reports.Application.ThailandSecuritiesAndExchangeCommissionReports.Identification.Commands;
using Erx.Sec.Reports.Domain.Models.Exchange;
using ERX;
using FluentAssertions;
using MediatR;
using Moq;
using NUnit.Framework;

namespace Erx.Sec.Reports.Application.UnitTests.ThailandSecuritiesAndExchangeCommissionReports.Identification.Commands
{
    internal class UpdateIdentityCommandTests
    {
        private AutoMock _mock;
        private UpdateIdentityCommandHandler _sut;
        private Mock<IExchangeRepository<Investor>> _repositoryMock;
        private Mock<IDateTimeProvider> _dateTimeProviderMock;
        private Mock<ISecRepository<Domain.Models.Identification>> _secRepositoryMock;
        private Mock<IMediator> _mediatorMock;
        private Mock<ISecConfiguration> _configurationMock;

        [SetUp]
        public void Setup()
        {
            _mock = AutoMock.GetLoose();
            _sut = _mock.Create<UpdateIdentityCommandHandler>();
            _repositoryMock = _mock.Mock<IExchangeRepository<Investor>>();
            _dateTimeProviderMock = _mock.Mock<IDateTimeProvider>();
            _secRepositoryMock = _mock.Mock<ISecRepository<Domain.Models.Identification>>();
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

            var request = new UpdateIdentityCommand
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

            var data = new Domain.Models.Identification
            {
                ReportDate = datetime.AddHours(7),
                IsUpdate = false
            };
            _mediatorMock.Setup(e => e.Send(It.IsAny<MapIdentityCommand>(), CancellationToken.None))
                .ReturnsAsync(data);

            _secRepositoryMock.Setup(e => e.CreateEntityAsync(data)).Returns(Task.CompletedTask);

            // Act
            var result = await _sut.Handle(request, CancellationToken.None);

            // Assert
            result.Should().BeTrue();
            _secRepositoryMock.Verify(e => e.CreateEntityAsync(data), Times.Once);
            _secRepositoryMock.Verify(e => e.UpdateEntityAsync(data), Times.Never);
            _dateTimeProviderMock.VerifyGet(e => e.ThaiTime, Times.Exactly(3));
            _mediatorMock.Verify(e => e.Send(
                    It.Is<MapIdentityCommand>(f => f.ReportDate == _dateTimeProviderMock.Object.ThaiTime && !f.IsUpdate),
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

            var request = new UpdateIdentityCommand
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

            var data = new Domain.Models.Identification
            {
                ReportDate = datetime,
                IsUpdate = false,
                OpeningAccountDate = datetime
            };
            var previous = new Domain.Models.Identification
            {
                ReportDate = datetime.AddDays(-3),
                IsUpdate = false
            };
            _secRepositoryMock.SetupSequence(
                    e => e.QueryDefinitionAsync(
                        It.IsAny<Func<IOrderedQueryable<Domain.Models.Identification>, IQueryable<Domain.Models.Identification>>>(),
                        CancellationToken.None))
                .ReturnsAsync(new List<Domain.Models.Identification> { previous }.AsQueryable())
                .ReturnsAsync(new List<Domain.Models.Identification>().AsQueryable());

            _mediatorMock.Setup(e => e.Send(It.IsAny<MapIdentityCommand>(), CancellationToken.None))
                .ReturnsAsync(data);

            _secRepositoryMock.Setup(e => e.CreateEntityAsync(data)).Returns(Task.CompletedTask);

            // Act
            var result = await _sut.Handle(request, CancellationToken.None);

            // Assert
            result.Should().BeTrue();
            _secRepositoryMock.Verify(e => e.CreateEntityAsync(data), Times.Never);
            _secRepositoryMock.Verify(e => e.UpdateEntityAsync(data), Times.Once);
            _dateTimeProviderMock.VerifyGet(e => e.ThaiTime, Times.Exactly(2));
            _mediatorMock.Verify(e => e.Send(
                    It.Is<MapIdentityCommand>(f => f.ReportDate == datetime.AddDays(-3) && !f.IsUpdate),
                    CancellationToken.None),
                Times.Once);
        }

        [Test]
        public async Task UpdateCustomerDataReport_Existing_Customer_Update_Information()
        {
            // Arrange
            var id = Uuid.Parse("Jm_UcJrir0iwYDUTejbypA");
            var datetime = new DateTime(2021, 1, 10);
            _dateTimeProviderMock.SetupGet(e => e.UtcNow).Returns(datetime);
            _dateTimeProviderMock.SetupGet(e => e.ThaiTime).Returns(datetime.AddHours(7));

            var request = new UpdateIdentityCommand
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

            var data = new Domain.Models.Identification
            {
                ReportDate = datetime.AddDays(-3),
                IsUpdate = false,
                OpeningAccountDate = datetime.AddDays(-3)
            };
            var previous = new Domain.Models.Identification
            {
                ReportDate = datetime.AddMonths(-3),
                IsUpdate = false
            };
            _secRepositoryMock.SetupSequence(
                    e => e.QueryDefinitionAsync(
                        It.IsAny<Func<IOrderedQueryable<Domain.Models.Identification>, IQueryable<Domain.Models.Identification>>>(),
                        CancellationToken.None))
                .ReturnsAsync(new List<Domain.Models.Identification>().AsQueryable())
                .ReturnsAsync(new List<Domain.Models.Identification> { previous }.AsQueryable());

            _mediatorMock.Setup(e => e.Send(It.IsAny<MapIdentityCommand>(), CancellationToken.None))
                .ReturnsAsync(data);

            _secRepositoryMock.Setup(e => e.CreateEntityAsync(data)).Returns(Task.CompletedTask);

            // Act
            var result = await _sut.Handle(request, CancellationToken.None);

            // Assert
            result.Should().BeTrue();
            _secRepositoryMock.Verify(e => e.CreateEntityAsync(data), Times.Once);
            _secRepositoryMock.Verify(e => e.UpdateEntityAsync(data), Times.Never);
            _dateTimeProviderMock.VerifyGet(e => e.ThaiTime, Times.Exactly(3));
            _mediatorMock.Verify(e => e.Send(
                    It.Is<MapIdentityCommand>(f => f.ReportDate == _dateTimeProviderMock.Object.ThaiTime && f.IsUpdate),
                    CancellationToken.None),
                Times.Once);
        }
    }
}
