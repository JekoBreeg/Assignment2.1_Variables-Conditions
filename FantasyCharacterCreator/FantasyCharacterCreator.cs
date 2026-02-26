using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FantasyCharacterCreator
{
    public partial class FantasyCharacterCreator : Form
    {
        public FantasyCharacterCreator()
        {
            InitializeComponent();
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            // Declare variables of different types
            string characterName = txtCharacterName.Text;   // string variable
            int age;                                        // int variable
            bool isValidAge = int.TryParse(txtCharacterAge.Text, out age);  // bool variable

            // First conditional: check if name is empty
            if (characterName == "")
            {
                MessageBox.Show("Please enter a character name.");
                return;
            }

            // Second conditional: check if age is valid number
            if (!isValidAge)
            {
                MessageBox.Show("Age must be a valid number.");
                return;
            }
            else
            {
                if (age <= 0)
                {
                    MessageBox.Show("Age must be greater than 0.");
                    return;
                }
            }

            string selectedClass = cmbClass.SelectedItem?.ToString();

            if (selectedClass == null)
            {
                MessageBox.Show("Please select a character class.");
                return;
            }

            lblOutput.Text = "Character Created!\n\n" +
                             "Name: " + characterName + "\n" +
                             "Age: " + age + "\n" +
                             "Class: " + selectedClass;
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtCharacterName.Clear();
            txtCharacterAge.Clear();
            cmbClass.SelectedIndex = -1;
            lblOutput.Text = "";
        }
    }
}
