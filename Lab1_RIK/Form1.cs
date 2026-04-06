using System;
using System.Windows.Forms;
using System.IO;

namespace Lab1_RIK
{
    public partial class Form1 : Form
    {
        // Список питань (Космос + Ім'я)
        string[] questions = {
            "1. Ваше ім'я.",
            "2. Ваш вік.",
            "3. Ваша стать.",
            "4. Яка ваша улюблена планета Сонячної системи?",
            "5. Чи вірите ви в існування позаземного життя? (Так/Ні)",
            "6. Куди б ви хотіли полетіти: на Місяць чи на Марс?",
            "7. Ваш улюблений фільм або книга про космос?",
            "8. Чи погодилися б ви на політ в один кінець заради колонізації Марса? (Так/Ні)",
            "9. Якби ви відкрили нову планету, як би ви її назвали?",
            "10. Через скільки років, на вашу думку, люди висадяться на Марс?",
            "11. Яка космічна компанія вам цікавіша: NASA чи SpaceX?",
            "12. Яке космічне явище вас найбільше захоплює (чорні діри, туманності тощо)?",
            "13. Чи варто людству витрачати великі кошти на дослідження космосу? (Так/Ні)"
        };

        int currentQuestionIndex = 0;
        string userName = "Невідомий";

        public Form1()
        {
            InitializeComponent();

            // Налаштування форми
            this.StartPosition = FormStartPosition.CenterScreen;
            label1.Text = questions[0];

            // --- НОВІ ПОКРАЩЕННЯ ---
            // 1. Робимо так, щоб кнопка Enter натискала кнопку button1
            this.AcceptButton = button1;

            // 2. Ставимо курсор у поле вводу одразу при запуску
            this.ActiveControl = textBox1;
        }

        private void SaveAnswerToFile(string question, string answer)
        {
            string filePath = "results.txt";
            string dataToSave = $"{DateTime.Now} | {userName}: {question} - {answer}\n";
            File.AppendAllText(filePath, dataToSave);
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            if (currentQuestionIndex < questions.Length)
            {
                // Запам'ятовуємо ім'я, якщо це перше питання
                if (currentQuestionIndex == 0)
                {
                    // Перевірка, щоб ім'я не було порожнім
                    if (string.IsNullOrWhiteSpace(textBox1.Text))
                    {
                        MessageBox.Show("Будь ласка, введіть своє ім'я!");
                        textBox1.Focus(); // Повертаємо курсор
                        return; // Зупиняємо виконання, поки не введуть ім'я
                    }
                    userName = textBox1.Text;
                }

                // Зберігаємо відповідь
                SaveAnswerToFile(questions[currentQuestionIndex], textBox1.Text);

                // Переходимо до наступного питання
                currentQuestionIndex++;

                // Очищаємо поле і ПОВЕРТАЄМО КУРСОР (автофокус)
                textBox1.Text = "";
                textBox1.Focus(); // <--- Ця команда ставить курсор назад у поле

                if (currentQuestionIndex < questions.Length)
                {
                    label1.Text = questions[currentQuestionIndex];
                }
                else
                {
                    // Фініш
                    label1.Text = $"Дякуємо, {userName}! Опитування завершено.";
                    button1.Text = "Пройти ще раз";

                    // Відключаємо поле вводу, щоб не блимало
                    textBox1.Enabled = false;
                    this.AcceptButton = null; // Вимикаємо Enter, щоб випадково не перезапустити

                    MessageBox.Show("Ваші відповіді успішно збережено!");
                }
            }
            else
            {
                // Скидання для нового проходження
                currentQuestionIndex = 0;
                userName = "Невідомий";
                label1.Text = questions[0];
                button1.Text = "Далі";

                textBox1.Enabled = true; // Вмикаємо поле назад
                textBox1.Text = "";
                textBox1.Focus(); // Ставимо курсор
                this.AcceptButton = button1; // Вмикаємо Enter назад
            }
        }

        private void label1_Click(object sender, EventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void button1_Click(object sender, EventArgs e) { }
    }
}