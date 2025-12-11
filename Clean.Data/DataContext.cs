using Clean.Core.Entities;

namespace Clean.Data
{
    public class DataContext
    {
        public List<User> Users {  get; set; }

        public DataContext()
        {
            Users  = [new User() { Id="1", Name="me", Email="me@gmail.com"}];
        }
    }
}
