using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace RPGCreator
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        // Создание персонажа
        private void CreateButton_Click(object sender, RoutedEventArgs e)
        {
            string name = NameTextBox.Text.Trim();
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Введите имя персонажа!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string characterClass = GetSelectedClass();
            List<string> skills = GetSelectedSkills();

            string result = $"=== Персонаж создан ===\n\n";
            result += $"Имя: {name}\n";
            result += $"Класс: {characterClass}\n\n";

            if (skills.Count > 0)
            {
                result += "Навыки:\n";
                foreach (string skill in skills)
                {
                    result += $"  • {skill}\n";
                }
            }
            else
            {
                result += "Навыки: не выбраны\n";
            }

            ResultTextBox.Text = result;
        }

        // Сброс всех полей
        private void ResetButton_Click(object sender, RoutedEventArgs e)
        {
            NameTextBox.Text = string.Empty;
            WarriorRadio.IsChecked = true;   // устанавливаем класс по умолчанию

            // Снимаем все галочки навыков
            SmithingCheck.IsChecked = false;
            AlchemyCheck.IsChecked = false;
            PotionCheck.IsChecked = false;
            LockpickCheck.IsChecked = false;
            StealthCheck.IsChecked = false;

            ResultTextBox.Text = string.Empty;
        }
        private void RandomButton_Click(object sender, RoutedEventArgs e)
        {
            Random random = new Random();
            string[] names = { "Артур", "Мерлин", "Леголас", "Арагорн", "Гэндальф", "Торин", "Боромир", "Фарамир" };
            NameTextBox.Text = names[random.Next(names.Length)];
            RadioButton[] classRadios = { WarriorRadio, MageRadio, ArcherRadio, RogueRadio };
            classRadios[random.Next(classRadios.Length)].IsChecked = true;
            CheckBox[] skillChecks = { SmithingCheck, AlchemyCheck, PotionCheck, LockpickCheck, StealthCheck };
            foreach (var check in skillChecks)
                check.IsChecked = false;

            int skillCount = random.Next(1, 4);
            var shuffled = skillChecks.OrderBy(x => random.Next()).Take(skillCount);
            foreach (var check in shuffled)
                check.IsChecked = true;
        }
        private string GetSelectedClass()
        {
            if (WarriorRadio.IsChecked == true) return "Воин";
            if (MageRadio.IsChecked == true) return "Маг";
            if (ArcherRadio.IsChecked == true) return "Лучник";
            if (RogueRadio.IsChecked == true) return "Вор";
            return "Не выбран";
        }
        private List<string> GetSelectedSkills()
        {
            List<string> skills = new List<string>();
            if (SmithingCheck.IsChecked == true) skills.Add("Кузнечное дело");
            if (AlchemyCheck.IsChecked == true) skills.Add("Алхимия");
            if (PotionCheck.IsChecked == true) skills.Add("Зельеварение");
            if (LockpickCheck.IsChecked == true) skills.Add("Взлом замков");
            if (StealthCheck.IsChecked == true) skills.Add("Скрытность");
            return skills;
        }
    }
}