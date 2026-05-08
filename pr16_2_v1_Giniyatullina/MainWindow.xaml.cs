using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace pr16_2_v1_Giniyatullina
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public List<string> student = new List<string>();

        public class StudentInfo
        {
            public string Name { get; set; }
            public string Group { get; set; }
            public string Item { get; set; }
            public string Grade { get; set; }
        }

        public List<StudentInfo> studentsWithGroups = new List<StudentInfo>();

        private StudentInfo studentBeingEdited = null;

        public MainWindow()
        {
            InitializeComponent();
            cmbGroup.SelectedIndex = 0;
            cmbFilter.SelectedIndex = 0;
            cmbSort.SelectedIndex = 0;
            cmbItem.SelectedIndex = 0;
            cmbGrade.SelectedIndex = 0;

            editNameBox.Text = "";
            editGroupBox.SelectedIndex = 0;
            editItemBox.SelectedIndex = 0;
            editGradeBox.SelectedIndex = 0;
        }

        private void add_Click(object sender, RoutedEventArgs e)
        {
            string input = txtInput.Text.Trim();
            if (!string.IsNullOrEmpty(input))
            {
                if (!char.IsUpper(input[0]))
                {
                    MessageBox.Show("Фамилия должна начинаться с заглавной буквы!",
                                    "Ошибка", MessageBoxButton.OK);
                    txtInput.Clear();
                    return;
                }
                if (student.Contains(input))
                {
                    MessageBox.Show($"Фамилия '{input}' уже существует в списке!",
                                    "Ошибка", MessageBoxButton.OK);
                    txtInput.Clear();
                    return;
                }
                student.Add(input);

                string selectedGroup = (cmbGroup.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "Не указана";
                string selectedItem = (cmbItem.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "Не указана";
                string selectedGrade = (cmbGrade.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "Не указана";

                studentsWithGroups.Add(new StudentInfo { Name = input, Group = selectedGroup, Item = selectedItem, Grade = selectedGrade });

                txtInput.Clear();

                ApplyFilterAndSort();
            }
            else
            {
                MessageBox.Show("Введите фамилию!", "Ошибка", MessageBoxButton.OK);
                return;
            }
        }

        private void delete_Click(object sender, RoutedEventArgs e)
        {
            student.Clear();
            studentsWithGroups.Clear();
            dataGrid.ItemsSource = null;
            editNameBox.Text = "";
            editGroupBox.SelectedIndex = 0;
            editItemBox.SelectedIndex = 0;
            editGradeBox.SelectedIndex = 0;
            studentBeingEdited = null;
            editStatusLabel.Content = "Выберите студента из таблицы для редактирования";
        }

        private void deleteSelected_Click(object sender, RoutedEventArgs e)
        {
            if (dataGrid.SelectedItem is StudentInfo selectedStudent)
            {
                student.Remove(selectedStudent.Name);
                studentsWithGroups.Remove(selectedStudent);

                if (studentBeingEdited == selectedStudent)
                {
                    studentBeingEdited = null;
                    editNameBox.Text = "";
                    editGroupBox.SelectedIndex = 0;
                    editItemBox.SelectedIndex = 0;
                    editGradeBox.SelectedIndex = 0;
                    editStatusLabel.Content = "Выберите студента из таблицы для редактирования";
                }

                ApplyFilterAndSort();

                MessageBox.Show($"Студент '{selectedStudent.Name}' удален!", "Удаление", MessageBoxButton.OK);
            }
            else
            {
                MessageBox.Show("Выберите студента для удаления!", "Ошибка", MessageBoxButton.OK);
            }
        }

        private void ApplyFilterAndSort()
        {
            IEnumerable<StudentInfo> filteredList = studentsWithGroups;

            string filterValue = (cmbFilter.SelectedItem as ComboBoxItem)?.Content.ToString();

            if (!string.IsNullOrEmpty(filterValue) && filterValue != "Без фильтра")
            {
                filteredList = filteredList.Where(s => s.Group == filterValue);
            }

            string sortValue = (cmbSort.SelectedItem as ComboBoxItem)?.Content.ToString();

            if (sortValue == "По алфавиту фамилий")
            {
                filteredList = filteredList.OrderBy(s => s.Name);
            }
            else if (sortValue == "По группе")
            {
                filteredList = filteredList.OrderBy(s => s.Group).ThenBy(s => s.Name);
            }

            dataGrid.ItemsSource = filteredList.ToList();
        }

        private void cmbFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilterAndSort();
        }

        private void cmbSort_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilterAndSort();
        }

        private void dataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dataGrid.SelectedItem is StudentInfo selectedStudent)
            {
                studentBeingEdited = selectedStudent;
                editNameBox.Text = selectedStudent.Name;

                int groupIndex = -1;
                for (int i = 0; i < editGroupBox.Items.Count; i++)
                {
                    ComboBoxItem item = editGroupBox.Items[i] as ComboBoxItem;
                    if (item != null && item.Content.ToString() == selectedStudent.Group)
                    {
                        groupIndex = i;
                        break;
                    }
                }
                if (groupIndex >= 0)
                {
                    editGroupBox.SelectedIndex = groupIndex;
                }
                else
                {
                    editGroupBox.SelectedIndex = 0;
                }

                // Установка выбранного предмета
                int itemIndex = -1;
                for (int i = 0; i < editItemBox.Items.Count; i++)
                {
                    ComboBoxItem item = editItemBox.Items[i] as ComboBoxItem;
                    if (item != null && item.Content.ToString() == selectedStudent.Item)
                    {
                        itemIndex = i;
                        break;
                    }
                }
                if (itemIndex >= 0)
                {
                    editItemBox.SelectedIndex = itemIndex;
                }
                else
                {
                    editItemBox.SelectedIndex = 0;
                }

                // Установка выбранной оценки
                int gradeIndex = -1;
                for (int i = 0; i < editGradeBox.Items.Count; i++)
                {
                    ComboBoxItem item = editGradeBox.Items[i] as ComboBoxItem;
                    if (item != null && item.Content.ToString() == selectedStudent.Grade)
                    {
                        gradeIndex = i;
                        break;
                    }
                }
                if (gradeIndex >= 0)
                {
                    editGradeBox.SelectedIndex = gradeIndex;
                }
                else
                {
                    editGradeBox.SelectedIndex = 0;
                }

                editStatusLabel.Content = "Редактирование студента: " + selectedStudent.Name;
                editStatusLabel.Foreground = Brushes.Blue;
            }
            else
            {
                if (studentBeingEdited == null)
                {
                    editStatusLabel.Content = "Выберите студента из таблицы для редактирования";
                    editStatusLabel.Foreground = Brushes.Gray;
                }
            }
        }

        private void saveEdit_Click(object sender, RoutedEventArgs e)
        {
            if (studentBeingEdited == null)
            {
                MessageBox.Show("Сначала выберите студента для редактирования!", "Ошибка", MessageBoxButton.OK);
                return;
            }

            string newName = editNameBox.Text.Trim();
            if (string.IsNullOrEmpty(newName))
            {
                MessageBox.Show("Фамилия не может быть пустой!", "Ошибка", MessageBoxButton.OK);
                return;
            }

            if (!char.IsUpper(newName[0]))
            {
                MessageBox.Show("Фамилия должна начинаться с заглавной буквы!", "Ошибка", MessageBoxButton.OK);
                return;
            }

            if (student.Contains(newName) && studentBeingEdited.Name != newName)
            {
                MessageBox.Show($"Фамилия '{newName}' уже существует в списке!", "Ошибка", MessageBoxButton.OK);
                return;
            }

            string newGroup = (editGroupBox.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "ПР21";
            string newItem = (editItemBox.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "РМП";
            string newGrade = (editGradeBox.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "5";

            string oldName = studentBeingEdited.Name;
            if (oldName != newName)
            {
                student.Remove(oldName);
                student.Add(newName);
            }

            studentBeingEdited.Name = newName;
            studentBeingEdited.Group = newGroup;
            studentBeingEdited.Item = newItem;
            studentBeingEdited.Grade = newGrade;

            ApplyFilterAndSort();

            editStatusLabel.Content = "Изменения сохранены для студента: " + newName;
            editStatusLabel.Foreground = Brushes.Green;

            MessageBox.Show("Изменения успешно сохранены!", "Редактирование", MessageBoxButton.OK);
        }

        private void cancelEdit_Click(object sender, RoutedEventArgs e)
        {
            if (studentBeingEdited != null)
            {
                editNameBox.Text = studentBeingEdited.Name;

                int groupIndex = -1;
                for (int i = 0; i < editGroupBox.Items.Count; i++)
                {
                    ComboBoxItem item = editGroupBox.Items[i] as ComboBoxItem;
                    if (item != null && item.Content.ToString() == studentBeingEdited.Group)
                    {
                        groupIndex = i;
                        break;
                    }
                }
                if (groupIndex >= 0)
                {
                    editGroupBox.SelectedIndex = groupIndex;
                }

                int itemIndex = -1;
                for (int i = 0; i < editItemBox.Items.Count; i++)
                {
                    ComboBoxItem item = editItemBox.Items[i] as ComboBoxItem;
                    if (item != null && item.Content.ToString() == studentBeingEdited.Item)
                    {
                        itemIndex = i;
                        break;
                    }
                }
                if (itemIndex >= 0)
                {
                    editItemBox.SelectedIndex = itemIndex;
                }

                int gradeIndex = -1;
                for (int i = 0; i < editGradeBox.Items.Count; i++)
                {
                    ComboBoxItem item = editGradeBox.Items[i] as ComboBoxItem;
                    if (item != null && item.Content.ToString() == studentBeingEdited.Grade)
                    {
                        gradeIndex = i;
                        break;
                    }
                }
                if (gradeIndex >= 0)
                {
                    editGradeBox.SelectedIndex = gradeIndex;
                }

                editStatusLabel.Content = "Редактирование отменено для студента: " + studentBeingEdited.Name;
                editStatusLabel.Foreground = Brushes.Orange;
            }
            else
            {
                editNameBox.Text = "";
                editGroupBox.SelectedIndex = 0;
                editItemBox.SelectedIndex = 0;
                editGradeBox.SelectedIndex = 0;
                editStatusLabel.Content = "Редактирование отменено";
                editStatusLabel.Foreground = Brushes.Gray;
            }
        }
    }
}
