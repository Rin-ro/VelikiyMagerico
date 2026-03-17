using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace VelikiyMagerico
{
    /// <summary>
    /// Логика взаимодействия для AnswerPage.xaml
    /// </summary>
    public partial class AnswerPage : Page
    {
        public AnswerPage()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string str = TBox.Text?.Trim().ToLower();

            if (string.IsNullOrEmpty(str))
            {
                NavigationService.Navigate(new QuestionPage(AnswersRandom.GetRandomAnswer("EmptyStr")));
                return;
            }

            if (str.Length < 2)
            {
                NavigationService.Navigate(new QuestionPage(AnswersRandom.GetRandomAnswer("ShortStr")));
                return;
            }
            string[] slova = str.Split(
                new char[] { ' ', ',', '?', '.', '!', ';', ':', '-' },
                StringSplitOptions.RemoveEmptyEntries);
            string questionType = "Unknown";
            foreach (string s in slova)
            {
                string word = s.Trim();
                if (word.Contains("?") || word.EndsWith("?"))
                    continue;
                if (IsMatch(word, "где", "куда", "откуда"))
                {
                    questionType = "Where";
                    break;
                }
                else if (IsMatch(word, "когда"))
                {
                    questionType = "When";
                    break;
                }
                else if (IsMatch(word, "почему", "зачем"))
                {
                    questionType = "Why";
                    break;
                }
                else if (IsMatch(word, "можно", "возможно", "разрешено", "стоит", "нужно", "выйти", "закрыть", "сделать", "начать"))
                {
                    questionType = "Yes";
                    break;
                }
                else if (IsMatch(word, "или", "альтернатива", "вариант", "что выбрать"))
                {
                    questionType = "Or";
                    break;
                }
                else if (IsMatch(word, "сколько", "много", "мало", "число", "цифра"))
                {
                    questionType = "HowMany";
                    break;
                }
                else if (IsMatch(word, "кто", "какой", "чьё", "чей"))
                {
                    questionType = "Who";
                    break;
                }
                else if (IsMatch(word, "что", "как", "каково", "какая", "какие"))
                {
                    questionType = "What";
                    break;
                }
            }
            if (questionType == "Unknown")
            {
                questionType = "Maybe";
            }
            NavigationService.Navigate(new QuestionPage(AnswersRandom.GetRandomAnswer(questionType)));
            //string str = TBox.Text;
            //string[] slova = str.Split( new char[] { ' ', ',', '?', '.', '!' }, StringSplitOptions.RemoveEmptyEntries);
            //string questionType = String.Empty;
            //foreach (string s in slova)
            //{
            //    if()
            //    {

            //    }
            //}
            //NavigationService.Navigate(new QuestionPage(questionType));
        }
        private bool IsMatch(string word, params string[] matches)
        {
            foreach (string m in matches)
            {
                if (word.Contains(m) || word.StartsWith(m) || word.EndsWith(m))
                    return true;
            }
            return false;
        }
    }
}
