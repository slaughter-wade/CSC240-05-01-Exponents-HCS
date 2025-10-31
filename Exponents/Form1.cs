using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

/**************************************
 * Name: Hannah Slaughter
 * Date: October 31, 2025
 * Description: A program using user-created methods
 *              for the math functions Square and Cube
 * Assistance: N/A
 *************************************/

namespace Exponents
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void xGoButton_Click(object sender, EventArgs e)
        {
            // STORAGE
            int number, squared, cubed;

            // INPUT
            number = int.Parse(xInputTextBox.Text);

            // PROCESS
            squared = Square(number);
            cubed = Cube(number);

            // OUTPUT
            xSquaredLabel.Text = "Squared: " + squared;
            xCubedLabel.Text = "Cubed: " + cubed;
            xSquaredLabel.Visible = true;
            xCubedLabel.Visible = true;

            // Disable the Go button to prevent re-entry
            xGoButton.Enabled = false;
        }

        public int Square(int num)
        {
            return num * num;
        }

        public int Cube(int num)
        {
            return num * num * num;
        }

        private void xResetButton_Click(object sender, EventArgs e)
        {
            // Clear the input and output text
            xInputTextBox.Clear();
            xSquaredLabel.Text = "";
            xCubedLabel.Text = "";

            // Hide the output labels
            xSquaredLabel.Visible = false;
            xCubedLabel.Visible = false;

            // Re-enable the Go button
            xGoButton.Enabled = true;

            // Set focus back to the input box
            xInputTextBox.Focus();
        }
    }
}
