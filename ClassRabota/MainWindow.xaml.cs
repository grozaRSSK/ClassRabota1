using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Praktic4;

namespace ClassRabota
{
    /// <summary>
    /// Главное окно приложения для работы с классом Triad
    /// </summary>

    public partial class MainWindow : Window
    {
        private Triad _triad1;
        private Triad _triad2;
        public MainWindow()
        {

            InitializeComponent();
            _triad1 = new Triad(10, 10, 10);
            _triad2 = new Triad(5, 5, 5);
            InitializeTextBoxes();
        }

        private void InitializeTextBoxes()
        {

                TriadFirst1.Text = _triad1.Firstnumber.ToString();
                TriadSecond1.Text = _triad1.Secondnumber.ToString();  // Первая триада
                TriadThird1.Text = _triad1.Thirdnumber.ToString();

                TriadFirst2.Text = _triad2.Firstnumber.ToString();
                TriadSecond2.Text = _triad2.Secondnumber.ToString(); // Вторая триада
                TriadThird2.Text = _triad2.Thirdnumber.ToString();

        }

        private void btnExit_click(object sender, RoutedEventArgs e)         // Кнопка выхода
        {
            this.Close();
        }

        private void btnInfo_click(object sender, RoutedEventArgs e) // Кнопка информации
        {
            MessageBox.Show("Выполнил Громов Андрей Васильевич, Вариант - 6" + "\r\nРабота с классами. Перегрузка операций: " +
         "\r\nСоздать класс Triad (тройка положительных чисел). Разработать операции определения равенства/неравенства чисел true/false. Разработать операции проверки полного равенства/неравенства чисел в триадах (a1,b1,c1) == (a2,b2,c2).");
        }



        private void btnCalculateSum_click(object sender, RoutedEventArgs e)         // Кнопка проверки равенства 
        {
            Otvet1.Clear();
            Otvet2.Clear();
                bool triad1Equal = _triad1.AreNumbersEqual();
                bool triad2Equal = _triad2.AreNumbersEqual();

                string triad1Result, triad2Result;

                if (triad1Equal)
                    triad1Result = "равны";
                else
                    triad1Result = "не равны";

                if (triad2Equal)
                    triad2Result = "равны";
                else
                    triad2Result = "не равны";

                Otvet2.Text = $"Триада 1: числа {triad1Result}\n" +
                            $"Триада 2: числа {triad2Result}";
            


                bool areEqual = _triad1 == _triad2;
                bool areNotEqual = _triad1 != _triad2;

                string equalResult;
            string equalNotResult;

            if (areEqual)
                    equalResult = "равны";
                else
                    equalResult = "не равны";

            if (areNotEqual)
                equalNotResult = "не равны";
            else
                equalNotResult = "равны";

            Otvet1.Text = $"Триады {equalResult}\n" +
             $"Триады {equalNotResult}";

                
            
        }

        private void btnIncreaseByOne_click(object sender, RoutedEventArgs e) // Кнопка увеличения на 1
        {
            Otvet1.Clear();
            Otvet2.Clear();
            _triad1.IncreaseAllByOne();
            _triad2.IncreaseAllByOne();
            InitializeTextBoxes();
            
        }

        private void btnIncreaseByTen_click(object sender, RoutedEventArgs e) // Кнопка увеличения на 10
        {
            Otvet1.Clear();
            Otvet2.Clear();
            _triad1.IncreaseAllByTen();
            _triad2.IncreaseAllByTen();
            InitializeTextBoxes();
            
        }

        private void btnSetSameValue_click(object sender, RoutedEventArgs e) // Кнопка ставит одинаковое значение 
        {
            _triad1.SetParams(10);
            _triad2.SetParams(10);
            InitializeTextBoxes();
        }

        private void btnClear_click(object sender, RoutedEventArgs e) // Кнопка очищает значение
        {
            TriadFirst1.Clear();
            TriadSecond1.Clear();
            TriadThird1.Clear();
            TriadFirst2.Clear();
            TriadSecond2.Clear();
            TriadThird2.Clear();
            Otvet1.Clear();
            Otvet2.Clear();
            _triad1.SetParams(0);
            _triad2.SetParams(0);
            InitializeTextBoxes();

        }

        private void btnInputValues_click(object sender, RoutedEventArgs e)
        {
            Otvet1.Clear();
            Otvet2.Clear();
            
            string input1 = Microsoft.VisualBasic.Interaction.InputBox( // открытие диалогового окна с помощью метода из библиотеки Microsoft.VisualBasic 
                "Введите три числа для первой триады (через пробел):",
                "Ввод первой триады",
                $"{_triad1.Firstnumber} {_triad1.Secondnumber} {_triad1.Thirdnumber}"); // отображение значений которые находяться в триаде

            if (!string.IsNullOrEmpty(input1)) // проверка на пустое поле 
            {
                string[] numbers1 = input1.Split(' '); // разделение на массив по пробелам 
                if (numbers1.Length == 3) // проверка на ровно три элемента
                {
                    try
                    {
                        _triad1.SetParams(double.Parse(numbers1[0]), double.Parse(numbers1[1]), double.Parse(numbers1[2])); //обработка чисел и сохранение с помощью метода SetParams
                    }
                    catch
                    {
                        MessageBox.Show("Неверный формат чисел для первой триады!");
                    }
                }
                else
                {
                    MessageBox.Show("Есть лишний символ!");
                }
            }


            string input2 = Microsoft.VisualBasic.Interaction.InputBox(// открытие диалогового окна с помощью метода из библиотеки Microsoft.VisualBasic 
                "Введите три числа для второй триады (через пробел):",
                "Ввод второй триады",
                $"{_triad2.Firstnumber} {_triad2.Secondnumber} {_triad2.Thirdnumber}");// отображение значений которые находяться в триаде 

            if (!string.IsNullOrEmpty(input2)) // проверка на пустое поле
            {
                string[] numbers2 = input2.Split(' ');// разделение на массив по пробелам 
                if (numbers2.Length == 3) // проверка на ровно три элемента
                {
                    try
                    {
                        _triad2.SetParams(double.Parse(numbers2[0]), double.Parse(numbers2[1]), double.Parse(numbers2[2])); //обработка чисел и сохранение с помощью метода SetParams
                    }
                    catch
                    {
                        MessageBox.Show("Неверный формат чисел для второй триады!");
                    }
                }
                else
                {
                    MessageBox.Show("Есть лишний символ!");
                }
            }
            InitializeTextBoxes(); // обновление текстбоксов
        }
    }
}
