using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace LAB_19
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            // Встановлюємо заголовок вікна
            this.Text = "Впорядкування за кодами Unicode";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // 1. Очищаємо список результатів від попередніх запусків
            listBox1.Items.Clear();

            // 2. Отримуємо масив рядків із TextBox
            // Властивість Lines автоматично розділяє текст по кожному натисканню Enter
            string[] inputLines = textBox1.Lines;

            // 3. Перевіряємо, чи ввів користувач хоча б щось
            if (inputLines != null && inputLines.Length > 0 && !string.IsNullOrWhiteSpace(textBox1.Text))
            {
                // 4. Сортування
                // .Where прибирає порожні рядки (якщо ви випадково натиснули Enter зайвий раз)
                // .OrderBy сортує за кодами (Ordinal)
                var sortedResult = inputLines
                    .Where(line => !string.IsNullOrWhiteSpace(line))
                    .OrderBy(line => line, StringComparer.Ordinal)
                    .ToArray();

                // 5. Виводимо результат у ListBox
                listBox1.Items.AddRange(sortedResult);
            }
            else
            {
                MessageBox.Show("Будь ласка, введіть кілька рядків тексту для сортування.", "Попередження");
            }
        }

        // Ці методи можна залишити порожніми, якщо ви не плануєте додавати в них логіку
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void listBox1_SelectedIndexChanged(object sender, EventArgs e) { }
    }
}