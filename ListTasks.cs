namespace Todo1
{
    public class ListTasks
    {
        public string? Name { get; set; }
        public List<TodoTask> Tasks { get; set; }
        public ListTasks()
        {
            Tasks = new List<TodoTask>(); 
        }
        public void AddTask(TodoTask task)
        {
            Tasks.Add(task);
        }
        public void RemoveTask(TodoTask task)
        {
            Tasks.Remove(task);
        }  
        public override string ToString()
        {
            string result = $"List: {Name}\n";
            foreach (var task in Tasks)
                result += $"  - {task.title}\n";
            return result;
        }
        public void Destroy()
        {
            Tasks.Clear();
            Name = null;
        }


    }
}