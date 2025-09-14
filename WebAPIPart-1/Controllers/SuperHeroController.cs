using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebAPIPart_1.Models;
using WebAPIPart_1.Services;

namespace WebAPIPart_1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SuperHeroController : ControllerBase
    {
        private readonly ISuperHeroService _context;    //interface ka injection kiye hai yaha.

        public SuperHeroController(ISuperHeroService context)
        {
            _context = context;
        }
        [HttpGet] //for get all the list of data ie table
        public async Task<ActionResult<List<SuperHeros>>> GetAllHeros()
        {
            return Ok(_context.GetAllHeros()); // yaha humlog service wale class say data le rhe hai mtlb intermediate hua service repository pattern yahi hota hai
        }
        ///////////////////////////////////////////////////////////////////////////////////////////////////////
        //for get the single data
        [HttpGet("{id}")]
        public async Task<ActionResult<SuperHeros>>GetHerosById(int id)
        {
            SuperHeros? a = _context.GetHerosById(id);
            if (a == null)
                return NotFound("Data Not found");
            return Ok(a); // dont pass the object of the list here pass the "a" for return the single value
        }
        ///////////////////////////////////////////////////////////////////////////////////////////////////////
        //for adding the new value we will post
        [HttpPost]
        public async Task<ActionResult<List<SuperHeros>>>AddHerosById(SuperHeros obj)
        {
            return Ok(_context.AddHerosById(obj)); // we only write the implementation of the method funcnality is in the service class
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////////
        /// Now for update the Data, we will use the Put method its similar to post by id here also we will first search the id and then update it
        [HttpPut("{id}")]              //in this case also we have to return List
        public async Task<ActionResult<List<SuperHeros>>> UpdateHeros(int id, SuperHeros newobj) 
        {
            var b= _context.UpdateHeros(id, newobj);
            if (b == null)
                return NotFound("Data Not found");
            return Ok(b);
        }
        ///////////////////////////////////////////////////////////////////////////////////////////////////////
        /// Now for Delete the Data,we will use the Delete method its similar to Update by id so will copy the above and simlpy and change it
        [HttpDelete("{id}")]              //in this case also we have to return List
        public async Task<ActionResult<List<SuperHeros>>> DeleteHeros(int id)// we will take only id here
        {
            var b = _context.DeleteHeros(id);
            if (b == null)
                return NotFound("Data Not found");
            return Ok(b);
        }
    }
}
