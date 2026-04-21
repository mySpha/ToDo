using System.Threading.Tasks;
using ToDo.API.Data;
using ToDo.API.Data.DTO;
using ToDo.API.Utils;

namespace ToDo.API.Services.Contract
{
    public interface IToDoService
    {
        Task<ServiceResponse<ToDoItemDto[]>> GetToDoItems();
        Task<ServiceResponse<ToDoItemDto>> AddToDoItem(ToDoActivity toDoActivity);
        Task<ServiceResponse<ToDoItemDto>> UpdateToDoItem(ToDoItemDto toDoActivity);

    }
}
