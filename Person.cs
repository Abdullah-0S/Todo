namespace Todo1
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