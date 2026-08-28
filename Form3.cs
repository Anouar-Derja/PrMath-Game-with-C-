using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Math_Game_with_C_.Properties;
using static Math_Game_with_C_.Form2;
using static Math_Game_with_C_.Form2.MathQuizHelper;

namespace Math_Game_with_C_
{
    
    public partial class Form3 : Form
    {
        private Quiz CurrentQuiz = new Quiz();
        private int CurrentQuestionIndex = 0;
        private GameSettings Settings;
        public Form3(GameSettings gameSettings)
        {
            InitializeComponent();
            this.Settings = gameSettings;
            InitializeQuiz();
            DisplayQuestion();
            UpdateLabels();
        }
        private void InitializeQuiz()
        {
            CurrentQuiz.QuestionLevel = Settings.Difficulty;
            CurrentQuiz.OpType = Settings.Operation;
            CurrentQuiz.NumberOfQuestions = (short)Settings.NumberOfRounds;

            for (int i = 0; i < Settings.NumberOfRounds; i++)
            {
                CurrentQuiz.Questions[i] = GenerateQuestion(Settings.Difficulty, Settings.Operation);
            }
        }
        private void DisplayQuestion()
        {
            if (CurrentQuestionIndex >= Settings.NumberOfRounds)
            {
                EndQuiz();
                return;
            }

            stQuestion currentQuestion = CurrentQuiz.Questions[CurrentQuestionIndex];

            lblNumber1.Text = currentQuestion.Number1.ToString();
            lblOperator.Text = GetOpTypeSymbol(currentQuestion.OperationType);
            lblNumber2.Text = currentQuestion.Number2.ToString();
            txtAnswer.Clear();
            txtAnswer.Focus();
        }
        private void UpdateLabels()
        {
            lblRounds.Text = $"Total Rounds : {Settings.NumberOfRounds}";
           
            lblRight.Text = $"Correct Answers : {CurrentQuiz.RightAnswers}";
            lblWrong.Text = $"Wrong Answers : {CurrentQuiz.WrongAnswers}";
        }
        private void EndQuiz()
        {
            CurrentQuiz.IsPassed = CurrentQuiz.RightAnswers >= (Settings.NumberOfRounds / 2);

            string result = CurrentQuiz.IsPassed ? "Congratulations! You passed!" : "Try again! You didn't pass.";
            MessageBox.Show($"{result}\nScore: {CurrentQuiz.RightAnswers}/{Settings.NumberOfRounds}");

            btnNext.Enabled = false;
            txtAnswer.Enabled = false;
        }

        public class stQuestion
        {
            public int Number1 = 0;
            public int Number2 = 0;
            public enOpertionType OperationType;  // Fixed typo in "Operation"
            public EnQuestionLevel QuestionLevel; // Consistent naming
            public int CorrectAnswer = 0;
            public int PlayerAnswer = 0;
            public bool AnswerResult = false;
        }

        public class Quiz
        {
            public stQuestion[] Questions = new stQuestion[100]; // Fixed array initialization
            public short NumberOfQuestions;
            public EnQuestionLevel QuestionLevel;
            public enOpertionType OpType;
            public short WrongAnswers = 0;
            public short RightAnswers = 0;
            public bool IsPassed = false;
        }
        public stQuestion GenerateQuestion(EnQuestionLevel QuestionLevel,enOpertionType OpType)
        {
            stQuestion Question = new stQuestion();
            if (QuestionLevel == EnQuestionLevel.Mix)
            {
                QuestionLevel = (EnQuestionLevel)RandomNumber(1, 3);
            }
            if (OpType == enOpertionType.MixOp)
                OpType = GetRandomOperationType();

            Question.OperationType = OpType;
            switch (QuestionLevel)
            {
                case EnQuestionLevel.EasyLevel:
                    Question.Number1 = RandomNumber(1, 10);
                    Question.Number2 = RandomNumber(1, 10);
                    break;
                case EnQuestionLevel.MedLevel:
                    Question.Number1 = RandomNumber(10, 50);
                    Question.Number2 = RandomNumber(10, 50);
                    break;
                case EnQuestionLevel.HardLevel:
                    Question.Number1 = RandomNumber(50, 100);
                    Question.Number2 = RandomNumber(50, 100);
                    break;
            }
            Question.CorrectAnswer = SimpleCalculator(Question.Number1,Question.Number2,Question.OperationType);
            Question.QuestionLevel = QuestionLevel;
            return Question;
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAnswer.Text))
            {
                MessageBox.Show("Please enter an answer!");
                return;
            }

            stQuestion currentQuestion = CurrentQuiz.Questions[CurrentQuestionIndex];

            if (int.TryParse(txtAnswer.Text, out int playerAnswer))
            {
                currentQuestion.PlayerAnswer = playerAnswer;
                currentQuestion.AnswerResult = (playerAnswer == currentQuestion.CorrectAnswer);

                if (currentQuestion.AnswerResult)
                    CurrentQuiz.RightAnswers++;
                else
                    CurrentQuiz.WrongAnswers++;

                CurrentQuestionIndex++;
                UpdateLabels();
                DisplayQuestion();
            }
            else
            {
                MessageBox.Show("Please enter a valid number!");
            }
        
        }

        private void btnRestart_Click(object sender, EventArgs e)
        {
            CurrentQuestionIndex = 0;
            CurrentQuiz.RightAnswers = 0;
            CurrentQuiz.WrongAnswers = 0;

            InitializeQuiz();
            DisplayQuestion();
            UpdateLabels();

            btnNext.Enabled = true;
            txtAnswer.Enabled = true;
        }

        private void lblRounds_Click(object sender, EventArgs e)
        {

        }

        private void Form3_Load(object sender, EventArgs e)
        {

        }
    }
}
