using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows;
using Newtonsoft.Json;
using SalahovLab4.Helper;
using SalahovLab4.Model;
using SalahovLab4.View;

namespace SalahovLab4.ViewModel
{
    public class RoleViewModel : INotifyPropertyChanged
    {
        private readonly string path;
        private string _jsonRoles = string.Empty;
        public string Error { get; set; }

        private Role _selectedRole;
        public Role SelectedRole
        {
            get => _selectedRole;
            set
            {
                _selectedRole = value;
                OnPropertyChanged();
                EditRole?.CanExecute(true);
            }
        }

        public ObservableCollection<Role> ListRole { get; set; }

        public RoleViewModel()
        {
            
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string projectDir = Path.GetFullPath(Path.Combine(baseDir, @"..\.."));
            string dataDir = Path.Combine(projectDir, "DataModels");
            if (!Directory.Exists(dataDir))
                Directory.CreateDirectory(dataDir);
            path = Path.Combine(dataDir, "RoleData.json");

            ListRole = LoadRole();
        }

        public ObservableCollection<Role> LoadRole()
        {
            try
            {
                if (!File.Exists(path))
                {
                    File.WriteAllText(path, "[]");
                    return new ObservableCollection<Role>();
                }
                _jsonRoles = File.ReadAllText(path);
                if (!string.IsNullOrEmpty(_jsonRoles))
                    return JsonConvert.DeserializeObject<ObservableCollection<Role>>(_jsonRoles) ?? new ObservableCollection<Role>();
            }
            catch (Exception ex)
            {
                Error = "Ошибка загрузки файла ролей: " + ex.Message;
                MessageBox.Show(Error, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            return new ObservableCollection<Role>();
        }

        private void SaveChanges(ObservableCollection<Role> listRole)
        {
            try
            {
                var json = JsonConvert.SerializeObject(listRole, Newtonsoft.Json.Formatting.Indented);
                File.WriteAllText(path, json);
            }
            catch (IOException e)
            {
                Error = "Ошибка записи json файла \n" + e.Message;
                MessageBox.Show(Error, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public int MaxId()
        {
            int max = 0;
            foreach (var r in ListRole)
                if (max < r.Id) max = r.Id;
            return max;
        }

        private RelayCommand _addRole;
        public RelayCommand AddRole => _addRole ?? (_addRole = new RelayCommand(ExecuteAddRole));

        private void ExecuteAddRole(object obj)
        {
            var wnRole = new WindowNewRole { Title = "Новая должность" };
            var role = new Role { Id = MaxId() + 1 };
            wnRole.DataContext = role;
            if (wnRole.ShowDialog() == true)
            {
                ListRole.Add(role);
                SaveChanges(ListRole);
            }
            SelectedRole = role;
        }

        private RelayCommand _editRole;
        public RelayCommand EditRole => _editRole ?? (_editRole = new RelayCommand(ExecuteEditRole, CanExecuteEditRole));

        private void ExecuteEditRole(object obj)
        {
            var wnRole = new WindowNewRole { Title = "Редактирование должности" };
            var tempRole = SelectedRole.ShallowCopy();
            wnRole.DataContext = tempRole;
            if (wnRole.ShowDialog() == true)
            {
                SelectedRole.NameRole = tempRole.NameRole;
                SaveChanges(ListRole);
            }
        }
        private bool CanExecuteEditRole(object obj) => SelectedRole != null && ListRole.Count > 0;

        private RelayCommand _deleteRole;
        public RelayCommand DeleteRole => _deleteRole ?? (_deleteRole = new RelayCommand(ExecuteDeleteRole, CanExecuteDeleteRole));

        private void ExecuteDeleteRole(object obj)
        {
            var result = MessageBox.Show($"Удалить данные по должности: {SelectedRole.NameRole}", "Предупреждение", MessageBoxButton.OKCancel, MessageBoxImage.Warning);
            if (result == MessageBoxResult.OK)
            {
                ListRole.Remove(SelectedRole);
                SaveChanges(ListRole);
            }
        }
        private bool CanExecuteDeleteRole(object obj) => SelectedRole != null && ListRole.Count > 0;

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string prop = "") =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
    }
}