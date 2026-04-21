using Microsoft.EntityFrameworkCore;
using ToDo.API.Data;
using ToDo.API.Services.Contract;
using ToDo.API.Utils;

namespace ToDo.API.Services.implementation
{
    public class StatusService : IStatusService
    {
        private readonly ToDoDataContext _context;
        public StatusService(ToDoDataContext context)
        {
            _context = context;
        }

        public async Task<ServiceResponse<Status[]>> GetAll()
        {
            var response = new ServiceResponse<Status[]>();
            try
            {
                var statuses = await _context.Statuses.ToListAsync();
                response.Success = true;
                response.Message = "Statuses retreived successfully";
                response.Data = statuses.ToArray();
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
