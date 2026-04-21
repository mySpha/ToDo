using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ToDo.API.Data;
using ToDo.API.Data.DTO;
using ToDo.API.Services.Contract;

namespace ToDo.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [EnableCors("CorsPolicy")]
    public class ToDoController : ControllerBase
    {
        private readonly ToDoDataContext _context;
        private readonly IToDoService _toDoService;
        public ToDoController(ToDoDataContext context,IToDoService toDoService)
        {
            _context = context;
            _toDoService = toDoService;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var response = await _toDoService.GetToDoItems();
            if (!response.Success)
            {
                //TODO
                // _logger.LogError(ex, "Error updating ToDo item");
                //Do NOT return raw ex.Message (security risk)
                return BadRequest(response);
            }
            return Ok(response);
        }

        [HttpPost()]
        public async Task<IActionResult> Post(ToDoActivity data)
        {
            var response = await _toDoService.AddToDoItem(data);
            if (!response.Success)
            {
                return BadRequest(response);
            }
            return Ok(response);

        }

        [HttpPut]
        public async Task<IActionResult> Update(ToDoItemDto data)
        {
            var response = await _toDoService.UpdateToDoItem(data);

            if (!response.Success)
            {
                return BadRequest(response);
            }
            return Ok(response);


         
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (id == 0)
            {
                return BadRequest("Invalid payload.");
            }
            try
            {
                var itemToDelete = await _context.Items.FindAsync(id);
                if (itemToDelete == null)
                {
                    return NotFound(new
                    {
                        status = "Error",
                        message = "record not found, can not execute delete."
                    });
                }
                _context.Remove(itemToDelete);
                await _context.SaveChangesAsync();
                return Ok(itemToDelete);

            } 
            catch (Exception ex)
            {
                ex.ToString();
                //TODO
                // _logger.LogError(ex, "Error updating ToDo item");
                //Do NOT return raw ex.Message (security risk)
                return StatusCode(500, new
                {
                    status = "Error",
                    message = "An unexpected error occurred.",
                });
            }
           
        }
    }
}
