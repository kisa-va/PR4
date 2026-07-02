using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace PR4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            comboBoxLanguage.SelectedIndex = 0;
            StartPosition = FormStartPosition.CenterScreen;
        }

        private void Button_Click(object sender, EventArgs e)
        {
            string word = textBox1.Text.Trim();

            if (string.IsNullOrEmpty(word))
            {
                label1.Text = "Пожалуйста, введите слово!";
                return;
            }

            if (word.Contains(" "))
            {
                label1.Text = "Слово не должно содержать пробелов!";
                return;
            }

            string selectedLanguage = comboBoxLanguage.SelectedItem.ToString();
            Dictionary<char, int> scores;

            if (selectedLanguage == "English")
            {
                scores = ScrabbleScores.EnglishScores;
            }
            else
            {
                scores = ScrabbleScores.RussianScores;
            }

            if (!ScrabbleScores.IsWordValid(word, scores))
            {
                string invalidLetters = "";
                string wordUpper = word.ToUpper();

                foreach (char c in wordUpper)
                {
                    if (!scores.ContainsKey(c))
                    {
                        invalidLetters += c + " ";
                    }
                }

                label1.Text = $"Слово содержит недопустимые буквы: {invalidLetters}\nПроверьте, что выбран правильный язык!";
                return;
            }

            int totalScore = ScrabbleScores.CalculateScore(word, scores);
            string languageName = ScrabbleScores.GetLanguageName(scores);

            label1.Text = $"Слово \"{word}\" стоит {totalScore} очков\n(Использованы {languageName} буквы)";
        }

        private void ОчиститьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            label1.Text = "";
        }

        private void ВыйтиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void ИнформацияОСоздателеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            label1.Text = "Программа для подсчета очков в игре Scrabble\nРазработана студентом ПР-4\nВерсия 1.0";
        }
    }
}