using BlazingPizza.Data;
using BlazzingPizza.Shared.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BlazingPizza.Web.Controllers;

[Route("api/[controller]")]
[ApiController]
public class SpecialsController : ControllerBase
{
    private readonly PizzaStoreContext _db;

    public SpecialsController(PizzaStoreContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<List<PizzaSpecial>>> GetSpecials()
    {
        var list = await _db.Specials.ToListAsync();
        return list.OrderByDescending(s => s.BasePrice).ToList();
    }
}
