using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Lab01_ООП
{
    public partial class FfrmLab1 : Form
    {
        public FfrmLab1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnRun_Click(object sender, EventArgs e)
        {
            double x = Convert.ToDouble(txtX.Text); // Отримання числа x з текстового поля та конвертація в double
            double Result = x - Math.Pow(x, 3) / 3 + Math.Pow(x, 5) / 5; // Обчислення виразу за формулою
            LblResult.Text = Result.ToString(); // Виведення результату в мітку (Label)
            LstResult.Items.Add(Result.ToString()); // Додавання результату в список (ListBox)
        }

        private void txtX_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtX.Text != "")
            {
                return;
            }

            if ((e.KeyChar >= '0') && (e.KeyChar <= '9'))
            {
                // цифра 
                return;
            }

            if (e.KeyChar == '.')
            {
                // крапку замінемо комою 
                e.KeyChar = ',';
            }

            if (e.KeyChar == ',')
            {
                if (txtX.Text.IndexOf(',') != -1)
                {
                    // кома вже є в полі редагування 
                    e.Handled = true;
                }
                return;
            }

            if (Char.IsControl(e.KeyChar))
            {
                // <Enter>, <Backspace>, <Esc> 
                if (e.KeyChar == (char)Keys.Enter)
                    // натиснута клавіша <Enter> 
                    // встановити курсор на кнопку OK 
                    btnRun.Focus();
                return;
            }

            // інші  символи заборонені 
            e.Handled = true;
        }

        private void btnClear_Click(object sender, EventArgs e) // Кнопка очищення полів Завдання 1
        {
            txtX.Clear(); // Очищення поля введення x
            LblResult.Text = string.Empty; // Очищення тексту мітки результату
            LstResult.Items.Clear(); // Повне очищення списку результатів
        }

        //task2
        private void bntSum_Click(object sender, EventArgs e) // Обробник кнопки обчислення суми
        {
            double a1 = Convert.ToDouble(txtA1.Text); // Отримуємо перший член прогресії
            double d = Convert.ToDouble(txtD.Text); // Отримуємо різницю (знаменник)
            double n = Convert.ToDouble(txtN.Text); // Отримуємо кількість членів
            double Sum = (2 * a1 + d * (n - 1)) / 2 * n; // Формула суми арифметичної прогресії
            LblSum.Text = Sum.ToString(); // Виведення результату в Label
        }

        private void txtA1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtX.Text != "")
            {
                return;
            }

            if ((e.KeyChar >= '0') && (e.KeyChar <= '9'))
            {
                // цифра 
                return;
            }

            if (e.KeyChar == '.')
            {
                // крапку замінемо комою 
                e.KeyChar = ',';
            }

            if (e.KeyChar == ',')
            {
                if (txtX.Text.IndexOf(',') != -1)
                {
                    // кома вже є в полі редагування 
                    e.Handled = true;
                }
                return;
            }

            if (Char.IsControl(e.KeyChar))
            {
                // <Enter>, <Backspace>, <Esc> 
                if (e.KeyChar == (char)Keys.Enter)
                    // натиснута клавіша <Enter> 
                    // встановити курсор на кнопку OK 
                    bntSum.Focus();
                return;
            }

            // інші  символи заборонені 
            e.Handled = true;
        }
        private void txtD_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtD.Text != "")
            {
                return;
            }

            if ((e.KeyChar >= '0') && (e.KeyChar <= '9'))
            {
                // цифра 
                return;
            }

            if (e.KeyChar == '.')
            {
                // крапку замінемо комою 
                e.KeyChar = ',';
            }

            if (e.KeyChar == ',')
            {
                if (txtD.Text.IndexOf(',') != -1)
                {
                    // кома вже є в полі редагування 
                    e.Handled = true;
                }
                return;
            }

            if (Char.IsControl(e.KeyChar))
            {
                // <Enter>, <Backspace>, <Esc> 
                if (e.KeyChar == (char)Keys.Enter)
                    // натиснута клавіша <Enter> 
                    // встановити курсор на кнопку OK 
                    bntSum.Focus();
                return;
            }

            // інші  символи заборонені 
            e.Handled = true;
        }
        private void txtN_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtN.Text != "")
            {
                return;
            }

            if ((e.KeyChar >= '0') && (e.KeyChar <= '9'))
            {
                // цифра 
                return;
            }

            if (e.KeyChar == '.')
            {
                // крапку замінемо комою 
                e.KeyChar = ',';
            }

            if (e.KeyChar == ',')
            {
                if (txtN.Text.IndexOf(',') != -1)
                {
                    // кома вже є в полі редагування 
                    e.Handled = true;
                }
                return;
            }

            if (Char.IsControl(e.KeyChar))
            {
                // <Enter>, <Backspace>, <Esc> 
                if (e.KeyChar == (char)Keys.Enter)
                    // натиснута клавіша <Enter> 
                    // встановити курсор на кнопку OK 
                    bntSum.Focus();
                return;
            }

            // інші  символи заборонені 
            e.Handled = true;
        }

        //task3
        private void btnRun3_Click(object sender, EventArgs e)
        {
            try
            {
                double a = Convert.ToDouble(txtA.Text); // Сторона a
                double b = Convert.ToDouble(txtB.Text); // Сторона b
                double c = Convert.ToDouble(txtC.Text); // Сторона c
                bool isEquilateral = (a == b) && (b == c); // Логічна перевірка: чи рівні всі сторони
                LblRslt.Text = isEquilateral.ToString(); // Виведення True або False
            }
            catch (Exception) // Якщо виникла помилка (наприклад, порожнє поле)
            {
                LblRslt.Text = "Error"; // Виведення повідомлення про помилку
            }
        }
        private void txtA_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtA.Text != "")
            {
                return;
            }

            if ((e.KeyChar >= '0') && (e.KeyChar <= '9'))
            {
                // цифра 
                return;
            }

            if (e.KeyChar == '.')
            {
                // крапку замінемо комою 
                e.KeyChar = ',';
            }

            if (e.KeyChar == ',')
            {
                if (txtA.Text.IndexOf(',') != -1)
                {
                    // кома вже є в полі редагування 
                    e.Handled = true;
                }
                return;
            }

            if (Char.IsControl(e.KeyChar))
            {
                // <Enter>, <Backspace>, <Esc> 
                if (e.KeyChar == (char)Keys.Enter)
                    // натиснута клавіша <Enter> 
                    // встановити курсор на кнопку OK 
                    btnRun3.Focus();
                return;
            }

            // інші  символи заборонені 
            e.Handled = true;
        }
        private void txtB_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtB.Text != "")
            {
                return;
            }

            if ((e.KeyChar >= '0') && (e.KeyChar <= '9'))
            {
                // цифра 
                return;
            }

            if (e.KeyChar == '.')
            {
                // крапку замінемо комою 
                e.KeyChar = ',';
            }

            if (e.KeyChar == ',')
            {
                if (txtB.Text.IndexOf(',') != -1)
                {
                    // кома вже є в полі редагування 
                    e.Handled = true;
                }
                return;
            }

            if (Char.IsControl(e.KeyChar))
            {
                // <Enter>, <Backspace>, <Esc> 
                if (e.KeyChar == (char)Keys.Enter)
                    // натиснута клавіша <Enter> 
                    // встановити курсор на кнопку OK 
                    btnRun3.Focus();
                return;
            }

            // інші  символи заборонені 
            e.Handled = true;
        }
        private void txtC_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtC.Text != "")
            {
                return;
            }

            if ((e.KeyChar >= '0') && (e.KeyChar <= '9'))
            {
                // цифра 
                return;
            }

            if (e.KeyChar == '.')
            {
                // крапку замінемо комою 
                e.KeyChar = ',';
            }

            if (e.KeyChar == ',')
            {
                if (txtC.Text.IndexOf(',') != -1)
                {
                    // кома вже є в полі редагування 
                    e.Handled = true;
                }
                return;
            }

            if (Char.IsControl(e.KeyChar))
            {
                // <Enter>, <Backspace>, <Esc> 
                if (e.KeyChar == (char)Keys.Enter)
                    // натиснута клавіша <Enter> 
                    // встановити курсор на кнопку OK 
                    btnRun3.Focus();
                return;
            }

            // інші  символи заборонені 
            e.Handled = true;
        }

        //task4
        private void btnRunM_Click(object sender, EventArgs e)
        {
            string password = txtPsswrd.Text;
            switch (password) // Перевірка значень через конструкцію switch
            {
                case "9583":
                case "1747":
                    LblMdls.Text = ("Доступні модулі: A, B, C"); // Повний доступ
                    break;
                case "3331":
                case "7922":
                    LblMdls.Text = ("Доступні модулі: B, C"); // Частковий доступ
                    break;
                case "9455":
                case "8997":
                    LblMdls.Text = ("Доступний модуль: C"); // Мінімальний доступ
                    break; 
                default:
                    LblMdls.Text = ("Пароль невірний або доступ заборонено."); // Повідомлення про відмову
                    break;
            }
        }
        private void txtPsswrd_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtC.Text != "")
            {
                return;
            }

            if ((e.KeyChar >= '0') && (e.KeyChar <= '9'))
            {
                // цифра 
                return;
            }
        }

            //task5
        private void btnRun5_Click(object sender, EventArgs e)
        {
            double N5 = Convert.ToDouble(txtPif.Text); // Отримуємо межу N
            StringBuilder sb = new StringBuilder(); // Клас для ефективного створення довгих рядків
            for (int i = 1; i < N5; i++) // Зовнішній цикл для сторони a
            {
                for (int j = i; j < N5; j++) // Середній цикл для сторони b (починаємо з i, щоб уникнути дублів 3-4 та 4-3)
                { 
                    for (int k = j; k < N5; k++) // Внутрішній цикл для гіпотенузи c
                    {
                        if (i * i + j * j == k * k) // Перевірка умови Піфагора
                            sb.AppendLine($"{i}^2 + {j}^2 = {k}^2"); // Додавання знайденої трійки в рядок
                    }
                }
            }
            LblPif.Text = sb.Length > 0 ? sb.ToString() : "No results"; // Виведення результатів або повідомлення про їх відсутність
        }
        private void txtPif_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtPif.Text != "")
            {
                return;
            }

            if ((e.KeyChar >= '0') && (e.KeyChar <= '9'))
            {
                // цифра 
                return;
            }

            if (e.KeyChar == '.')
            {
                // крапку замінемо комою 
                e.KeyChar = ',';
            }

            if (e.KeyChar == ',')
            {
                if (txtPif.Text.IndexOf(',') != -1)
                {
                    // кома вже є в полі редагування 
                    e.Handled = true;
                }
                return;
            }

            if (Char.IsControl(e.KeyChar))
            {
                // <Enter>, <Backspace>, <Esc> 
                if (e.KeyChar == (char)Keys.Enter)
                    // натиснута клавіша <Enter> 
                    // встановити курсор на кнопку OK 
                    btnRun5.Focus();
                return;
            }

            // інші  символи заборонені 
            e.Handled = true;
        }


        //task6
        private void btnRun6_Click(object sender, EventArgs e)
        {
            int[] nums = txtNums.Text.Split(' ').Select(int.Parse).ToArray(); // Розбиття рядка чисел на масив цілих чисел
            int minIdx = 0, maxIdx = 0; // Змінні для збереження індексів
            for (int i = 1; i<nums.Length; i++) // Пошук індексів min та max
            {
                if (nums[i] < nums[minIdx]) minIdx = i; // Оновлення індексу мінімуму
                if (nums[i] > nums[maxIdx]) maxIdx = i; // Оновлення індексу максимуму
            }

            int start = Math.Min(minIdx, maxIdx); // Визначаємо ліву межу проміжку
            int end = Math.Max(minIdx, maxIdx); // Визначаємо праву межу проміжку
            int sum7 = 0; // Змінна для накопичення суми

            for (int i = start; i <= end; i++) sum7 += nums[i]; // Цикл додавання всіх чисел між межами (включно)

            LblSum6.Text = $"Сума між {nums[minIdx]} та {nums[maxIdx]}: {sum7}"; // Виведення результату з поясненням, які числа були min та max
        }

        //task7
        private void btnRun7_Click(object sender, EventArgs e)
        {
            string input = txtStr.Text; // Отримуємо рядок символів
            int index = input.IndexOf(':'); // Знаходимо позицію першої двокрапки

            if (index != -1) // Якщо символ знайдено
            {
                string v = $"{index}"; // Перетворюємо індекс (який і є кількістю символів перед ним) у рядок
                LblResult7.Text = v; // Виведення кількості символів
            }
            else // Якщо двокрапки немає у рядку
                LblResult7.Text = "Двокрапку не знайдено"; // Повідомлення для користувача
        }
    }
}
