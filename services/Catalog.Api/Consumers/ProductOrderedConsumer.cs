using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Catalog.Api.Repositories;
using Contracts;
using MassTransit;

namespace Catalog.Api.Consumers
{
  public class ProductOrderedConsumer : IConsumer<ProductOrderedEvent>
  {
        private readonly IProductRepository _repository;
        public ProductOrderedConsumer(IProductRepository repository)
        {
                _repository = repository;
        }

        public async Task Consume(ConsumeContext<ProductOrderedEvent> context)
        {
            var message = context.Message;

            //call the business logic repo layer to manipulate database state 
            await _repository.DecreaseStockAsync(message.ProductId, message.Quantity);
        }
  }
}