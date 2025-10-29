using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using WpfMVVMCrud.Models;
using WpfMVVMCrud.Commands;
using WpfMVVMCrud.Views;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
namespace WpfMVVMCrud.ViewModels
{
    public class MainWindowViewModel: INotifyPropertyChanged
    {
        public ICommand ShowEditWindow { get; set; }
        public ICommand ShowAddWindow { get; set; }
        public ICommand DeleteButtonCLick { get; set; }
        public ObservableCollection<User> UsersList { get; set; }

        private User? _selectedUser;
        public User? SelectedUser
        {
            get { return _selectedUser; }
            set
            {
                _selectedUser = value;
                OnUserChanged(nameof(SelectedUser));
            }
        }
        public MainWindowViewModel()
        {
            UsersList = new UserRepository().GetAllUsers();
            ShowAddWindow = new RelayCommand(ShowAddWindowExecute, CanShowAddWindow);
            ShowEditWindow = new RelayCommand(ShowEditWindowExecute, CanShowEditWindow);
            DeleteButtonCLick = new RelayCommand(DeleteButtonCLickExecute, CanDeleteButtonCLick);

        }
        private bool CanDeleteButtonCLick(object obj)
        {
            return true;
        }
        private bool CanShowAddWindow(object obj)
        {
            return true;
        }
        private bool CanShowEditWindow(object obj)
        {
            return true;
        }
        private void DeleteButtonCLickExecute(object obj)
        {
            if (SelectedUser == null)
                return;
            MessageBoxResult result = MessageBox.Show("Are you sure you want to delete the selected user?", "Confirmation", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            
            UserRepository.DeleteUser(SelectedUser);
            RefreshUsers();
        }
        private void ShowEditWindowExecute(object obj)
        {
            if (SelectedUser == null)
                return;

            var mainWindow = obj as Views.MainWindow;
            var EditUserWindow = new EditUserWindow(SelectedUser);
            EditUserWindow.Owner = mainWindow;
            EditUserWindow.WindowStartupLocation = System.Windows.WindowStartupLocation.CenterOwner;
            EditUserWindow.Closed += (s, e) => RefreshUsers();
            EditUserWindow.Show();
        }
        private void ShowAddWindowExecute(object obj)
        {
            var mainWindow = obj as Views.MainWindow;
            AddUserWindow _addUserWindow = new AddUserWindow();
            _addUserWindow.Owner = mainWindow;
            _addUserWindow.WindowStartupLocation = System.Windows.WindowStartupLocation.CenterOwner;
            _addUserWindow.Closed += (s, e) => RefreshUsers();
            _addUserWindow.Show();
            


        }
        private void RefreshUsers()
        {
            var _RepoUsers = new UserRepository().GetAllUsers();
            UsersList.Clear();

            foreach (var u in _RepoUsers)
            {
                UsersList.Add(u);
            }
        }
        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnUserChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
