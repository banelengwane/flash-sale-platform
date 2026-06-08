using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Contracts;
using MassTransit;
using Microsoft.AspNetCore.Mvc;

namespace Ordering.Api.Controllers
{
  [ApiController]
  [Route("api/[controller]")]
  public class OrderController : ControllerBase
  {
    private readonly IPublishEndpoint _publishEndpoint;

    public OrderController(IPublishEndpoint publishEndpoint)
    {
      _publishEndpoint = publishEndpoint;
    }

    [HttpPost]
    public async Task<IActionResult> CreateOrder(int productId, int quantity)
    {
        // 1. logic here to save the order locally to the Ordering DB 

        // 2. Publish the event to RabbitMQ broker asynchronously 
        await _publishEndpoint.Publish<ProductOrderedEvent>(new
        {
            ProductId = productId,
            Quantity = quantity    
        });

        return Ok(new { Message = "Order accepted. Processing inventory..."});        
    }
  }
}