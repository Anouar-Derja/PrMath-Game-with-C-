using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Math_Game_with_C_.Properties;

namespace Math_Game_with_C_
{
     public partial class Form2 : Form
     {
        private MathQuizHelper.enOpertionType currentChoice = MathQuizHelper.enOpertionType.Add;
        private MathQuizHelper.EnQuestionLevel currentDifficulty = MathQuizHelper.EnQuestionLevel.EasyLevel;
        private int numberofRounds = 1;
        public Form2()
        {
            InitializeComponent();
            rbAdd.Checked = true;

            // Wire up all radio buttons to the same event handler
            rbAdd.CheckedChanged += RadioButton_CheckedChanged;
            rbSub.CheckedChanged += RadioButton_CheckedChanged;
            rbMultip.CheckedChanged += RadioButton_CheckedChanged;
            rbDiv.CheckedChanged += RadioButton_CheckedChanged;
            rbAlloper.CheckedChanged += RadioButton_CheckedChanged;

            rbEasy.Checked = true;
            rbEasy.CheckedChanged += DifficultyRadioButton_CheckedChanged;
            rbMeduim.CheckedChanged += DifficultyRadioButton_CheckedChanged;
            rbHard.CheckedChanged += DifficultyRadioButton_CheckedChanged;
            RbMix.CheckedChanged += DifficultyRadioButton_CheckedChanged;

            cbRounds.SelectedIndexChanged += RoundsComboBox_SelectedIndexChanged;
            InitializeRoundsComboBox();
        }

       

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (cbRounds.SelectedItem == null)
            {
                MessageBox.Show("Please select number of rounds!");
                return;
            }
            GameSettings gameSettings = new GameSettings
           
            {
                Operation = currentChoice,
                Difficulty = currentDifficulty,
                NumberOfRounds = numberofRounds
            };
            Form3 form3 = new Form3(gameSettings);
            form3.ShowDialog();

        }
        public class GameSettings
        {
            public  MathQuizHelper.enOpertionType Operation { get; set; }
            public   MathQuizHelper.EnQuestionLevel Difficulty { get; set; }
            public  int NumberOfRounds { get; set; }
        }
        public static class MathQuizHelper
        {
            public enum EnQuestionLevel { EasyLevel = 1, MedLevel = 2, HardLevel = 3, Mix = 4 };
            public enum enOpertionType { Add = 1, Sub = 2, Mult = 3, Div = 4, MixOp = 5 };

            private static readonly Random _random = new Random();
            public static int RandomNumber(int from, int to)
            {
                return _random.Next(from, to + 1);
            }
            public static string GetOpTypeSymbol(enOpertionType Optype)
            {
                switch (Optype)
                {
                    case enOpertionType.Add:
                        return "+";
                    case enOpertionType.Sub:
                        return "-";
                    case enOpertionType.Mult:
                        return "*";
                    case enOpertionType.Div:
                        return "/";
                    default:
                        return "Mix";
                }
            }
            public static enOpertionType GetRandomOperationType()
            {
                return (enOpertionType)RandomNumber(1, 4);
            }
            public static string GetQuestionLeveltext(EnQuestionLevel Questiontype)
            {
                string[] arrQuestionLevelText = { "Easy", "Medium", "Hard", "Mixed" };
                return arrQuestionLevelText[(int)Questiontype - 1];
            }
            public static int SimpleCalculator(int Number1, int Number2, enOpertionType Optype)
            {
                switch (Optype)
                {
                    case enOpertionType.Add:
                        return Number1 + Number2;
                    case enOpertionType.Sub:
                        return Number1 - Number2;
                    case enOpertionType.Mult:
                        return Number1 * Number2;
                    case enOpertionType.Div:
                        return (Number2 != 0) ? (Number1 / Number2) : 0;
                    default:
                        return Number1 + Number2;
                }
            }
        }
        private void RadioButton_CheckedChanged(object sender, EventArgs e)
        {
            if (!(sender is RadioButton radio) || !radio.Checked) return;

            if (radio == rbAdd)
                currentChoice = MathQuizHelper.enOpertionType.Add;
            else if (radio == rbSub)
                currentChoice = MathQuizHelper.enOpertionType.Sub;
            else if (radio == rbMultip)
                currentChoice = MathQuizHelper.enOpertionType.Mult;
            else if (radio == rbDiv)
                currentChoice = MathQuizHelper.enOpertionType.Div;
            else if (radio == rbAlloper)
                currentChoice = MathQuizHelper.enOpertionType.MixOp;

        }

        private void DifficultyRadioButton_CheckedChanged(object sender, EventArgs e)
        {
            if (!(sender is RadioButton radio) || !radio.Checked) return;

            if (radio == rbEasy)
                currentDifficulty = MathQuizHelper.EnQuestionLevel.EasyLevel;
            else if (radio == rbMeduim)
                currentDifficulty = MathQuizHelper.EnQuestionLevel.MedLevel;
            else if (radio == rbHard)
                currentDifficulty = MathQuizHelper.EnQuestionLevel.HardLevel;
            else if (radio == RbMix)
                currentDifficulty = MathQuizHelper.EnQuestionLevel.Mix;
        }
        private void RoundsComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbRounds.SelectedItem != null)
            {
                numberofRounds = int.Parse(cbRounds.SelectedItem.ToString());
            }
        }
        private void InitializeRoundsComboBox()
        {
            cbRounds.Items.Clear();
            for (int i = 1; i <= 5; i++)
            {
                cbRounds.Items.Add(i.ToString());
            }
            cbRounds.SelectedIndex = 0; // Select first item (1 round)
        }


    }
}
