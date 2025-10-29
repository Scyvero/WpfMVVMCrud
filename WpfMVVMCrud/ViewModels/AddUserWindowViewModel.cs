using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using WpfMVVMCrud.Commands;
using WpfMVVMCrud.Models;

namespace WpfMVVMCrud.ViewModels
{
    public class AddUserWindowViewModel
    {
        public ICommand AddUser { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Position { get; set; }
        public AddUserWindowViewModel()
        {
            AddUser = new RelayCommand(AddUserExecute, CanAddUser);

        }
        private bool CanAddUser(object obj)
        {
            return true;
        }

        private void AddUserExecute(object obj)
        {

            try
            {
                UserRepository.AddUser(new User() { Name = Name, Email = Email, Phone = Phone, Position = Position });
            }
            catch (Exception ex)
            {
                // Handle exceptions (e.g., log the error, show a message to the user, etc.)
                Console.WriteLine($"Error adding user: {ex.Message}");
                MessageBox.Show("An error occurred while adding the user. Please try again.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);

            }
        }
    }
}
