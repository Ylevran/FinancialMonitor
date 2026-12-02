using FinancialMonitor.Controllers;
using FinancialMonitor.Domain.Enums;
using FinancialMonitor.Domain.Models;
using FinancialMonitor.DTOs;
using FinancialMonitor.Services;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using NSubstitute;
using Xunit;

namespace FinancialMonitor.Tests.Controllers;

public class TransactionsControllerTests
{
    private readonly ITransactionProcessor _processor = Substitute.For<ITransactionProcessor>();
    private readonly TransactionsController _sut;

    public TransactionsControllerTests()
    {
        _sut = new TransactionsController(_processor);
    }

    [Fact]
    public async Task Add_ShouldReturn201WithTransaction_WhenRequestIsValid()
    {
        // Arrange
        var transaction = new Transaction(Guid.NewGuid(), 50.0, "GBP", TransactionStatus.Pending,
            DateTime.UtcNow);
        _processor.ProcessTransactionAsync(50.0, "GBP").Returns(transaction);

        // Act
        var result = await _sut.Add(new AddTransactionRequest(50.0, "GBP"));

        // Assert
        var objectResult = result.Should().BeOfType<ObjectResult>().Subject;
        objectResult.StatusCode.Should().Be(201);
        objectResult.Value.Should().Be(transaction);
    }

    [Fact]
    public async Task Add_ShouldCallProcessorWithCorrectArguments_WhenRequestIsValid()
    {
        // Arrange
        var transaction = new Transaction(Guid.NewGuid(), 99.9, "JPY", TransactionStatus.Pending,
            DateTime.UtcNow);
        _processor.ProcessTransactionAsync(99.9, "JPY").Returns(transaction);

        // Act
        await _sut.Add(new AddTransactionRequest(99.9, "JPY"));

        // Assert
        await _processor.Received(1).ProcessTransactionAsync(99.9, "JPY");
    }

}