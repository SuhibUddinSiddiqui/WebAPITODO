namespace TodoBackend.Model
{
    public class TodoItem
    {

        public int Id { get; set; }
        public string Title { get; set; }
        public DateTime? Deadline { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime CreatedAt { get; set; }

        

    }

}
