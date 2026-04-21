using Microsoft.EntityFrameworkCore;
using ToDo.API.Data;
using ToDo.API.Services.Contract;
using ToDo.API.Utils;

namespace ToDo.API.Services.implementation
{
    public class EventService : IEventService
    {
        private readonly ToDoDataContext _context;
        public EventService(ToDoDataContext context)
        {
            _context = context;
        }

        public async Task<ServiceResponse<Event[]>> GetAll()
        {
            var response = new ServiceResponse<Event[]>();
            try
            {
                var events = await _context.Events.ToListAsync();
                response.Success = true;
                response.Message = "Events retreived successfully";
                response.Data = events.ToArray();

                return response;

            }
            catch (Exception)
            {

                response.Success = false;
                response.Message = "An unexpected error occured while trying to retrieve status";
                return response;
            }
        }
    }
}
