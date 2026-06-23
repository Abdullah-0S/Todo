namespace Todo1
{
    public class TodoTask
    {
        private static int _counter = 0;

        private int _id;
        public string title; 
        // public string describtion; 
        public int Id { get{return _id;} }
        public TodoTask(string title)
        {
            _id = ++_counter;
            this.title = title;
            // this.describtion = describtion;
        }
        public override string ToString()
        {
            return $"Task id: {_id}, Task title: {title}";
        }
    }
}