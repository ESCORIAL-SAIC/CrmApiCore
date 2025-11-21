using CrmApiCore.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace CrmApiCore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomersController(ESCORIALContext _context) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetCustomers()
        {
            var query = _context.VCliente.Where(c => c.Denominacion == "CARRCO S.A.").ToList();
            return Ok(query);
        }
    }
}
