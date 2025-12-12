using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly AppDbContext _db;

    public ProductsController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IEnumerable<Product>> Get() => await _db.Products.ToListAsync();

    [HttpPost]
    public async Task<Product> Post(Product product)
    {
        _db.Products.Add(product);
        await _db.SaveChangesAsync(); 
        return product;
    }
}

