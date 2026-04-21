using ToDo.API.Data;
using ToDo.API.Utils;

namespace ToDo.API.Services.Contract
{
    public interface IStatusService
    {
        Task<ServiceResponse<Status[]>> GetAll();
    }
}
