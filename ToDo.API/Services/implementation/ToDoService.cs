using Microsoft.EntityFrameworkCore;
using ToDo.API.Data;
using ToDo.API.Data.DTO;
using ToDo.API.Services.Contract;
using ToDo.API.Utils;

namespace ToDo.API.Services.implementation
{
    public class ToDoService : IToDoService
    {
        public readonly ToDoDataContext _context;
        public ToDoService(ToDoDataContext context)
        {
            _context = context;
        }


        public async Task<ServiceResponse<ToDoItemDto[]>> GetToDoItems()
        {
            var response = new ServiceResponse<ToDoItemDto[]>();

            try
            {
                var items = await _context.Items.Select(item => new ToDoItemDto
                {
                    itemId =   item.itemId,
                    title = item.title,
                    description = item.description,
                    statusId = item.statusId,
                }).ToListAsync();

                response.Success = true;
                response.Data = items.ToArray();
                response.Message = "Items retreived successfully";
            }
            catch (Exception)
            {
                response.Success = false;
                response.Data = Array.Empty<ToDoItemDto>();
                response.Message = "An unexpected error occured while trying to retrieve items";
            }
            return response;
        }

        public async Task<ServiceResponse<ToDoItemDto>> AddToDoItem(ToDoActivity toDoActivity)
        {
            var response = new ServiceResponse<ToDoItemDto>();

            if(toDoActivity == null)
            {
                response.Success = false;
                response.Message = "Invalid payload";
                return response;
            }

            try
            {
                var item = new ToDoActivity
                {
                    title = toDoActivity.title,
                    description = toDoActivity.description,
                    statusId = toDoActivity.statusId,
                    eventId = toDoActivity.eventId
                };

                await _context.AddAsync(toDoActivity);
                await _context.SaveChangesAsync();
                response.Success = true;
                response.Message = "Item updated successfully";
                response.Data = new ToDoItemDto
                {
                    itemId = item.itemId,
                    title = item.title,
                    description = item.description,
                    statusId = item.statusId
                };

                return response;
            }
            catch (Exception)
            {

                response.Success = false;
                response.Message = "An unexpected error occured";
                return response;
            }
        }

        public async Task<ServiceResponse<ToDoItemDto>> UpdateToDoItem(ToDoItemDto toDoActivity)
        {
            var response = new ServiceResponse<ToDoItemDto>();

            if (toDoActivity == null) 
            {
                response.Success = false;
                response.Message = "Invalid payload";
                return response;
            }

            try
            {
                var item = await _context.Items.FindAsync(toDoActivity.itemId);

                if(item == null)
                {
                    response.Success = false;
                    response.Message = "record not found can not execute update";
                    return response;
                }

                item.title = toDoActivity.title;
                item.description = toDoActivity.description;
                item.statusId = toDoActivity.statusId;

                await _context.SaveChangesAsync();

                response.Success = true;
                response.Message = "Item updated successfully";
                response.Data = new ToDoItemDto
                {
                    itemId = item.itemId,
                    title = item.title,
                    description = item.description,
                    statusId = item.statusId,
                };

                return response;
            }
            catch (Exception)
            {

                response.Success = false;
                response.Message = "An unexpected error occured";
                return response;

            }
        }
    }
}
