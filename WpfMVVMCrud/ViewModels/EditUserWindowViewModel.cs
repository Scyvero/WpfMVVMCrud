using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using WpfMVVMCrud.Commands;
using WpfMVVMCrud.Models;

namespace WpfMVVMCrud.ViewModels
{
    public class EditUserWindowViewModel
    {
        int id;

        public ICommand EditUser { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Position { get; set; }
        public EditUserWindowViewModel(User user)
        {
            id = user.Id;
            Name = user.Name;
            Email = user.Email;
            Phone = user.Phone;
            Position = user.Position;
            EditUser = new RelayCommand(EditUserExecute, CanEditUser);
        }
        private bool CanEditUser(object obj)
        {
            return true;
        }
        private void EditUserExecute(object obj)
        {
            
            // Implementation for editing a user goes here
            UserRepository.EditUser(new User() {Id = id, Name = Name, Email = Email, Phone = Phone, Position = Position });
        }
    }
}
