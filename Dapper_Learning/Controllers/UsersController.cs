using System.Threading.Tasks;
using Dapper_Learning.Model;
using Microsoft.AspNetCore.Mvc;


namespace Dapper_Learning.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private IDapper _dapperService;
       public UsersController(IDapper dapper)
        {
            _dapperService = dapper;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Userr>>> GetAll()
        {
            var users = await _dapperService.AllUsers();
            return Ok(users);
        }
        [HttpPost]
        public  async Task<ActionResult> create(Userr user)
        {
            var data = await _dapperService.Add(user);
            if (data == null) return NotFound("no data found");

            return Ok(data);
           
        }


    }
}
