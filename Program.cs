
namespace Todo1
{
    public class Program
    {
        public static void Main()
        {
            Dictionary<Person, GroupList> dict = new Dictionary<Person, GroupList>();


            //Creating user
            Person abdullah = new Person("abdullah");
            
            //Creating tasks
            TodoTask t0 = new TodoTask("Learn Fundamentals of C sharp");
            TodoTask t1 = new TodoTask("Learn OOP of C sharp");
            TodoTask t2 = new TodoTask("Task id 2");
            TodoTask t3 = new TodoTask("Task id 3");
            
            //Creating List
            ListTasks CsTasks = new ListTasks();
            CsTasks.AddTask(t0); CsTasks.AddTask(t1);
            
            ListTasks Tasks = new ListTasks();
            Tasks.AddTask(t2); Tasks.AddTask(t3); 

            //Creating Group of list
            GroupList ListsOfAbdullah = new GroupList();

            ListsOfAbdullah.AddGroup(CsTasks);
            ListsOfAbdullah.AddGroup(Tasks);

            dict[abdullah] = ListsOfAbdullah;

            for (int i = 0 ; i < ListsOfAbdullah.Count ; i++)
            {
                Console.WriteLine(ListsOfAbdullah.List[i]);
            }

            //Creating new user 
            Person mohammed = new Person("mohammed");
            
            // Creating Moh Tasks 
            TodoTask mohTask0 = new TodoTask("Mohammed Task 0");
            TodoTask mohTask1 = new TodoTask("Mohammed Task 1");

            // Creating List 
            ListTasks MohList = new ListTasks();

            //add items 
            MohList.AddTask(mohTask0); MohList.AddTask(mohTask1);

            //Creating Group
            GroupList ListsOfMoh = new GroupList();
            ListsOfMoh.AddGroup(MohList);

            //Storing all the data into dicit 
            dict[abdullah] = ListsOfAbdullah;
            dict[mohammed] = ListsOfMoh;



            foreach (var entry in dict)
            {
                Console.Write($"{entry.Key.Username} | {entry.Value}");
            }

            // Clearing the lists 
            ListsOfAbdullah.Destroy();
            ListsOfMoh.Destroy();

            // Person Ali = new Person("Ali");

        }
    }
}