namespace Todo
{
    public class Person
    {
        public string Username { get; private set;}
        public Person(string username)
        {
            Username = username; 
        }
    }
}