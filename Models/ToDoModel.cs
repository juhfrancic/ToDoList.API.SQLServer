namespace ToDo.API.Models
{
    public class ToDoModel
    {
        public Guid Id { get; set;  }
        public string Title { get; set; }
        public bool IsCompleted { get; set; }

        public ToDoModel(string title)
        {
            Id = Guid.NewGuid();
            Title = title;
            IsCompleted = false;
        }
    }
}
