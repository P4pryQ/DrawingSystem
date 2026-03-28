using drawingSystem.Model;
using System.Collections.ObjectModel;

namespace drawingSystem
{
    
    public partial class MainPage : ContentPage
    {
        public ObservableCollection<Student> Students { get; set; } = new ObservableCollection<Student>();

        public MainPage()
        {
            InitializeComponent();
            StudentsCollectionView.ItemsSource = Students;
        }

        private void OnAddStudentClicked(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(StudentNameEntry.Text))
            {
                Students.Add(new Student { Name = StudentNameEntry.Text });
                StudentNameEntry.Text = string.Empty;
            }
        }

        private void OnDeleteStudentClicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            var student = button?.CommandParameter as Student;
            if (student != null)
            {
                Students.Remove(student);
            }
        }

        private async void OnSaveClassClicked(object sender, EventArgs e)
        {
            string className = ClassNameEntry.Text;
            if (string.IsNullOrWhiteSpace(className))
            {
                await DisplayAlert("Błąd", "Wpisz nazwę klasy!", "OK");
                return;
            }

            try
            {
                string fileName = Path.Combine(FileSystem.AppDataDirectory, $"{className}.txt");

                Directory.CreateDirectory(Path.GetDirectoryName(fileName));

                var lines = Students.Select(s => s.Name).ToArray();
                File.WriteAllLines(fileName, lines);

                await DisplayAlert("Sukces", $"Zapisano klasę {className}", "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlert("Błąd", ex.Message, "OK");
            }
        }

        private async void OnLoadClassClicked(object sender, EventArgs e)
        {
            string className = ClassNameEntry.Text;
            string fileName = Path.Combine(FileSystem.AppDataDirectory, $"{className}.txt");

            if (File.Exists(fileName))
            {
                Students.Clear();
                var lines = File.ReadAllLines(fileName);
                foreach (var line in lines)
                {
                    if (!string.IsNullOrWhiteSpace(line))
                        Students.Add(new Student { Name = line });
                }
            }
            else
            {
                await DisplayAlert("Błąd", "Nie znaleziono pliku dla tej klasy", "OK");
            }
        }

        private void OnRandomStudentClicked(object sender, EventArgs e)
        {
            if (Students.Count == 0)
            {
                ResultLabel.Text = "Lista jest pusta!";
                return;
            }

            Random rnd = new Random();
            int index = rnd.Next(Students.Count);
            ResultLabel.Text = $"Wylosowano: {Students[index].Name}";
        }

        private void OnClassNameChanged(object sender, TextChangedEventArgs e)
        {
            Students.Clear();

            if (ResultLabel != null)
            {
                ResultLabel.Text = string.Empty;
            }
        }

        private async void OnEditStudentClicked(object sender, EventArgs e)
        {
            var button = (Button)sender;
            var student = (Student)button.CommandParameter;

            string newName = await DisplayPromptAsync("Edycja", "Wpisz nowe dane:", "OK", "Anuluj", initialValue: student.Name);

            if (!string.IsNullOrWhiteSpace(newName))
            {
                int index = Students.IndexOf(student);
                Students[index] = new Student { Name = newName };
            }
        }
    }

}
