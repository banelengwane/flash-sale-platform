using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using Catalog.Api.Controller;
using Catalog.Api.Models;
using Catalog.Api.Repositories;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace Catalog.Tests
{
    public class CatalogControllerTests
    {
        [Fact]
        public async Task GetProductById_ReturnsOk_WhenProductExists()
        {
            //arrange
            var mockRepo = new Mock<IProductRepository>();
            var expectedProduct = new Product { Id = 1, Name = "Limited Sneaker", Price = 2500, Stock = 10 };
            mockRepo.Setup(repo => repo.GetByIdAsync(1)).ReturnsAsync(expectedProduct);

            var controller = new CatalogController(mockRepo.Object);

            //Act 
            var result = await controller.GetProductById(1);

            // assert 
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnProduct = Assert.IsType<Product>(okResult.Value);
            Assert.Equal(expectedProduct.Name, returnProduct.Name);

        }
    }
}