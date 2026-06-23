using System.Data;

namespace Todo1
{
    public class GroupList
    {
        public List<ListTasks> List {get; private set;} = new();
        public void AddGroup(ListTasks list)
        {
            List.Add(list);
        }
        public void RemoveTask(ListTasks list)
        {
            List.Remove(list);
        }
        public int Count => List.Count;
        public void Destroy()
        {
            List = new();
        }
        public override string ToString()
        {
            string result = "";
            foreach (var list in List)
                result += list.ToString();
            return result;
        }
    }
}