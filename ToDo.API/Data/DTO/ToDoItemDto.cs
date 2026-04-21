namespace ToDo.API.Data.DTO
{
    public class ToDoItemDto
    {
        public int itemId { get; set; }
        public string title { get; set; }
        public string description { get; set; }
        public int statusId { get; set; }
    }
}
