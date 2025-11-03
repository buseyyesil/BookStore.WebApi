using BookStore.BusinessLayer.Abstract;
using BookStore.EntityLayer.Concreate;
using BookStore.WebApi.Dtos.ProductDtos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet]
        public IActionResult ProductList()
        {
            return Ok(_productService.TGetAll());
        }

        [HttpPost]
        public IActionResult CreateProduct(CreateProductDto createProductDto)
        {
            Product product = new Product
            {
                ProductName = createProductDto.ProductName,
                ProductStock = createProductDto.ProductStock,
                ProductPrice = createProductDto.ProductPrice,
                ImageUrl = createProductDto.ImageUrl,
                Description = createProductDto.Description,
                AuthorName = createProductDto.AuthorName,
                CategoryId = createProductDto.CategoryId
            };
            _productService.TAdd(product);
            return Ok("Ekleme işlemi başarılı");
        }

        [HttpPut]
        public IActionResult UpdateProduct(UpdateProductDto updateProductDto)
        {
            Product product = new Product
            {
                ProductId = updateProductDto.ProductId,
                ProductName = updateProductDto.ProductName,
                ProductStock = updateProductDto.ProductStock,
                ProductPrice = updateProductDto.ProductPrice,
                ImageUrl = updateProductDto.ImageUrl,
                Description = updateProductDto.Description,
                AuthorName = updateProductDto.AuthorName,
                CategoryId = updateProductDto.CategoryId
            };
            _productService.TUpdate(product);
            return Ok("Güncelleme işlemi başarılı");
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteProduct(int id)
        {
            _productService.TDelete(id);
            return Ok("Silme işlemi başarılı");
        }

        [HttpGet("{id}")]
        public IActionResult GetProduct(int id)
        {
            return Ok(_productService.TGetById(id));
        }

        [HttpGet("ProductsCount")]
        public IActionResult ProductCount()
        {
            return Ok(_productService.TGetProductCount());
        }

        [HttpGet("LastFourBooks")]
        public IActionResult LastFourBooks()
        {
            return Ok(_productService.TGetLastFourBooks());
        }

        [HttpGet("BestSellingBook")]
        public IActionResult BestSellingBook()
        {
            return Ok(_productService.TGetRandomBook());
        }
    }
}