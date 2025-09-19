using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.HttpLogging;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace KSHDotNetTrainingInPersonBatch1.WebApi.Controllers
{
    //https://localhost:44301/api/product
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder()
        {
            DataSource = ".",
            InitialCatalog = "InPersonBatch1MiniPOS",
            UserID = "sa",
            Password = "sasa@123",
            TrustServerCertificate = true
        };

        [HttpGet]
        public IActionResult GetProducts()
        {
            return Ok("Success Get");
        }

        [HttpPost]
        public IActionResult CreateProducts()
        {
            return Ok("Success Post");
        }

        [HttpPut]
        public IActionResult UpsertProducts()
        {
            return Ok("Success Put");
        }

        [HttpPatch]
        public IActionResult UpdateProucts()
        {
            return Ok("Success Patch");
        }
        
        [HttpDelete]
        public IActionResult DeleteProducts()
        {
            return Ok("Success Delete");
        }
    }
    // Model class representing a product
    // Dto - Data Transfer Object or View Model
    public class ProductModel
    {
        public string ProductID { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public bool DeleteFlag { get; set; }

    }
}
