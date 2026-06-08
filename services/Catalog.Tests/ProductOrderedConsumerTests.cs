using MassTransit;
using MassTransit.Testing;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Catalog.Api.Consumers;
using Catalog.Api.Repositories;
using Contracts;

namespace Catalog.Tests;

public class ProductOrderedConsumerTests
{
    [Fact]
    public async Task Consumer_Should_Decrease_Stock_When_Event_Received()
    {
        // Arrange
        var mockRepo = new Mock<IProductRepository>();
        
        // Build a testing provider harnessing MassTransit virtual brokers
        var provider = new ServiceCollection()
            .AddMassTransitTestHarness(x =>
            {
                x.AddConsumer<ProductOrderedConsumer>();
            })
            .AddSingleton(mockRepo.Object)
            .BuildServiceProvider();

        var harness = provider.GetRequiredService<ITestHarness>();
        await harness.Start();

        try
        {
            // Act: Simulate a message being published to the broker network
            await harness.Bus.Publish<ProductOrderedEvent>(new { ProductId = 1, Quantity = 2 });

            // Assert 1: Verify the message actually reached the consumer endpoint
            Assert.True(await harness.Consumed.Any<ProductOrderedEvent>());

            // Assert 2: Verify our core repository logic was triggered to subtract stock
            mockRepo.Verify(r => r.DecreaseStockAsync(1, 2), Times.Once);    
        }
        finally
        {
            //clean up the harness bus
            await harness.Stop();
            await provider.DisposeAsync(); 
        }
        
    }
}