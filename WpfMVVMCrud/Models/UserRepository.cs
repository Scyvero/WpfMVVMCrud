using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace WpfMVVMCrud.Models
{
    public class UserRepository
    {
        public ObservableCollection<User> GetAllUsers()
        {
            using (var context = new DatabaseContext())
            {
                var list = context.Users.ToList();
                return new ObservableCollection<User>(list);
            }
        }

        public static void AddUser(User user)
        {
            using (var context = new DatabaseContext())
            {
                context.Users.Add(user);
                context.SaveChanges();
            }
        }
        public static void EditUser(User user)
        {
            using (var context = new DatabaseContext())
            {
                var existingUser = context.Users.Find(user.Id);
                if (existingUser != null)
                {
                    existingUser.Name = user.Name;
                    existingUser.Email = user.Email;
                    existingUser.Phone = user.Phone;
                    existingUser.Position = user.Position;
                    context.SaveChanges();
                }
            }
        }
        public static void DeleteUser(User user) {
            using (var context = new DatabaseContext())
            {
                var existingUser = context.Users.Find(user.Id);
                if (existingUser != null)
                {
                    context.Users.Remove(existingUser);
                    context.SaveChanges();
                }
            }
        }
    }
}
