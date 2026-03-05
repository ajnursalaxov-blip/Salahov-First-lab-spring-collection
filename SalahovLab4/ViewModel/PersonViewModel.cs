using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using Newtonsoft.Json;
using SalahovLab4.Helper;
using SalahovLab4.Model;
using SalahovLab4.View;

namespace SalahovLab4.ViewModel
{
    public class PersonViewModel : INotifyPropertyChanged
    {
        private readonly string path;
        private string _jsonPersons = string.Empty;
        public string Error { get; set; }

        private PersonDpo _selectedPersonDpo;
        public PersonDpo SelectedPersonDpo
        {
            get => _selectedPersonDpo;
            set { _selectedPersonDpo = value; OnPropertyChanged(); }
        }

        public ObservableCollection<Person> ListPerson { get; set; }
        public ObservableCollection<PersonDpo> ListPersonDpo { get; set; }

        public PersonViewModel()
        {
            
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string projectDir = Path.GetFullPath(Path.Combine(baseDir, @"..\.."));
            string dataDir = Path.Combine(projectDir, "DataModels");
            if (!Directory.Exists(dataDir))
                Directory.CreateDirectory(dataDir);
            path = Path.Combine(dataDir, "PersonData.json");

            ListPerson = LoadPerson();
            ListPersonDpo = GetListPersonDpo();
        }

        public ObservableCollection<Person> LoadPerson()
        {
            try
            {
                if (!File.Exists(path))
                {
                    File.WriteAllText(path, "[]");
                    return new ObservableCollection<Person>();
                }
                _jsonPersons = File.ReadAllText(path);
                if (!string.IsNullOrEmpty(_jsonPersons))
                    return JsonConvert.DeserializeObject<ObservableCollection<Person>>(_jsonPersons) ?? new ObservableCollection<Person>();
            }
            catch (Exception ex)
            {
                Error = "Ошибка загрузки файла сотрудников: " + ex.Message;
                MessageBox.Show(Error, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            return new ObservableCollection<Person>();
        }

        private void SaveChanges(ObservableCollection<Person> listPersons)
        {
            try
            {
                var json = JsonConvert.SerializeObject(listPersons, Newtonsoft.Json.Formatting.Indented);
                File.WriteAllText(path, json);
            }
            catch (IOException e)
            {
                Error = "Ошибка записи json файла \n" + e.Message;
                MessageBox.Show(Error, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public ObservableCollection<PersonDpo> GetListPersonDpo()
        {
            var res = new ObservableCollection<PersonDpo>();
            foreach (var p in ListPerson)
                res.Add(new PersonDpo().CopyFromPerson(p));
            return res;
        }

        public int MaxId()
        {
            int max = 0;
            foreach (var r in ListPerson)
                if (max < r.Id) max = r.Id;
            return max;
        }

        private RelayCommand _addPerson;
        public RelayCommand AddPerson => _addPerson ?? (_addPerson = new RelayCommand(ExecuteAddPerson));

        private void ExecuteAddPerson(object obj)
        {
            var wn = new WindowNewEmployee { Title = "Новый сотрудник" };
            var per = new PersonDpo { Id = MaxId() + 1, Birthday = DateTime.Now };
            wn.DataContext = per;
            if (wn.ShowDialog() == true)
            {
                var r = (Role)wn.CbRole.SelectedItem;
                if (r != null)
                {
                    per.RoleName = r.NameRole;
                    ListPersonDpo.Add(per);
                    ListPerson.Add(new Person().CopyFromPersonDPO(per));
                    SaveChanges(ListPerson);
                }
            }
        }

        private RelayCommand _editPerson;
        public RelayCommand EditPerson => _editPerson ?? (_editPerson = new RelayCommand(ExecuteEditPerson, CanExecuteEditPerson));

        private void ExecuteEditPerson(object obj)
        {
            if (SelectedPersonDpo == null) return;
            var wn = new WindowNewEmployee { Title = "Редактирование данных сотрудника" };
            var temp = SelectedPersonDpo.ShallowCopy();
            wn.DataContext = temp;
            if (wn.ShowDialog() == true)
            {
                var r = (Role)wn.CbRole.SelectedItem;
                if (r != null)
                {
                    SelectedPersonDpo.RoleName = r.NameRole;
                    SelectedPersonDpo.FirstName = temp.FirstName;
                    SelectedPersonDpo.LastName = temp.LastName;
                    SelectedPersonDpo.Birthday = temp.Birthday;

                    var p = ListPerson.FirstOrDefault(x => x.Id == SelectedPersonDpo.Id);
                    if (p != null)
                    {
                        p.RoleId = r.Id;
                        p.FirstName = SelectedPersonDpo.FirstName;
                        p.LastName = SelectedPersonDpo.LastName;
                        p.Birthday = SelectedPersonDpo.Birthday?.ToString("dd.MM.yyyy") ?? "";
                    }
                    SaveChanges(ListPerson);
                }
            }
        }
        private bool CanExecuteEditPerson(object obj) => SelectedPersonDpo != null && ListPersonDpo.Count > 0;

        private RelayCommand _deletePerson;
        public RelayCommand DeletePerson => _deletePerson ?? (_deletePerson = new RelayCommand(ExecuteDeletePerson, CanExecuteDeletePerson));

        private void ExecuteDeletePerson(object obj)
        {
            var result = MessageBox.Show($"Удалить данные по сотруднику: {SelectedPersonDpo.LastName} {SelectedPersonDpo.FirstName}", "Предупреждение", MessageBoxButton.OKCancel, MessageBoxImage.Warning);
            if (result == MessageBoxResult.OK)
            {
                ListPersonDpo.Remove(SelectedPersonDpo);
                var p = ListPerson.FirstOrDefault(x => x.Id == SelectedPersonDpo.Id);
                if (p != null) ListPerson.Remove(p);
                SaveChanges(ListPerson);
            }
        }
        private bool CanExecuteDeletePerson(object obj) => SelectedPersonDpo != null && ListPersonDpo.Count > 0;

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string prop = "") =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
    }
}