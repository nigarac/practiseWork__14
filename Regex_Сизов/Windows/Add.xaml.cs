using System;
using System.Globalization;
using System.Windows;

namespace Regex_Сизов.Windows
{
    /// <summary>
    /// Логика взаимодействия для Add.xaml
    /// </summary>
    public partial class Add : Window
    {
        public Classes.Passport EditPassports;

        public Add(Classes.Passport EditPassports)
        {
            InitializeComponent();

            if (EditPassports != null)
            {
                Name.Text = EditPassports.Name;
                FirstName.Text = EditPassports.FirstName;
                LastName.Text = EditPassports.LastName;
                Issued.Text = EditPassports.Issued;
                DateOfIssued.Text = EditPassports.DateOfIssued;
                DepartmentCode.Text = EditPassports.DepartmentCode;
                SeriesAndNumber.Text = EditPassports.SeriesAndNumber;
                DateOfBirth.Text = EditPassports.DateOfBirth;
                PlaceOfBirth.Text = EditPassports.PlaceOfBirth;

                this.EditPassports = EditPassports;
                BtnAdd.Content = "Изменить";
            }
        }
        private void AddPassport(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(Name.Text) || !Classes.common.CheckRegex.Match("^[а-яА-Я]*$", Name.Text))
            {
                MessageBox.Show("Не правильно указано имя пользователя");
                return;
            }

            if (string.IsNullOrEmpty(FirstName.Text) || !Classes.common.CheckRegex.Match("^[а-яА-Я]*$", FirstName.Text))
            {
                MessageBox.Show("Не правильно указано фамилия пользователя");
                return;
            }

            if (string.IsNullOrEmpty(LastName.Text) || !Classes.common.CheckRegex.Match("^[а-яА-Я]*$", LastName.Text))
            {
                MessageBox.Show("Не правильно указано отчество пользователя");
                return;
            }
            bool isValid = DateTime.TryParseExact(
                DateOfIssued.Text,
                "dd.MM.yyyy",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTime date
            ) && date <= DateTime.Today; ;
            if (!isValid)
            {
                MessageBox.Show("Введите корректную дату выдачии");
                return;
            }
            if (string.IsNullOrEmpty(DepartmentCode.Text) || !Classes.common.CheckRegex.Match(@"^\d{3}-\d{3}$", DepartmentCode.Text))
            {
                MessageBox.Show("Не правильно указано код подразделения");
                return;
            }
            if (string.IsNullOrEmpty(SeriesAndNumber.Text) || !Classes.common.CheckRegex.Match(@"^\d{4}\s\d{6}$", SeriesAndNumber.Text))
            {
                MessageBox.Show("Не правильно указана серия и номер паспорта");
                return;
            }
            bool isValid2 = DateTime.TryParseExact(
                    DateOfBirth.Text,
                    "dd.MM.yyyy",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime date2
                ) && date2 <= DateTime.Today; ;
            if (!isValid2)
            {
                MessageBox.Show("Введите корректную дату рождения");
                return;
            }
            if (string.IsNullOrWhiteSpace(Issued.Text) || !Classes.common.CheckRegex.Match(@"^[а-яА-ЯёЁ0-9 .№,-]+$", Issued.Text))
            {
                MessageBox.Show("Неправильно указано место выдачи");
                return;
            }
            if (string.IsNullOrWhiteSpace(PlaceOfBirth.Text) || !Classes.common.CheckRegex.Match(@"^[а-яА-ЯёЁ0-9 .,-]+$", PlaceOfBirth.Text))
            {
                MessageBox.Show("Неправильно указано место рождения");
                return;
            }
            if (EditPassports == null)
            {
                EditPassports = new Classes.Passport();
                MainWindow.init.Passports.Add(EditPassports);
            }
            if (date < date2)
            {
                MessageBox.Show("Дата выдачи не может быть раньше даты рождения");
                return;
            }

            EditPassports.Name = Name.Text;
            EditPassports.FirstName = FirstName.Text;
            EditPassports.LastName = LastName.Text;
            EditPassports.Issued = Issued.Text;
            EditPassports.DateOfIssued = DateOfIssued.Text;
            EditPassports.DepartmentCode = DepartmentCode.Text;
            EditPassports.SeriesAndNumber = SeriesAndNumber.Text;
            EditPassports.DateOfBirth = DateOfBirth.Text;
            EditPassports.PlaceOfBirth = PlaceOfBirth.Text;

            MainWindow.init.LoadPassport();
            this.Close();
        }
    }
}
