using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace WindowsFormsApplication29
{
    public partial class Form1 : Form
    {
        Dictionary<string, int> _accounts = new Dictionary<string, int>();
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string name = txtBoxItem.Text;
                int item = Convert.ToInt32(txtBoxName.Text);

                _accounts.Add(name, item);

                lstBoxAA.Items.Add(name + ":" + item);

                txtBoxItem.Clear();
                txtBoxName.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error found" + ex.Message + "\n" + ex.StackTrace);

            }
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            try
            {
                string name = txtBoxItem.Text;
                int items = Convert.ToInt32(txtBoxName.Text);

                _accounts.Add(name, items);

                lstBoxAA.Items.Add(name + ":" + items);

                txtBoxItem.Clear();
                txtBoxName.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error found" + ex.Message + "\n" + ex.StackTrace);

            }
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            try
            {
                lstBoxAA.Items.RemoveAt(lstBoxAA.SelectedIndex);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error found" + ex.Message + "\n" + ex.StackTrace);
            }
        }

        private void clearToolStripMenuItem_Click(object sender, EventArgs e)
        {
            lstBoxAA.Items.Clear();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form1.ActiveForm.Close();
        }
    }
}


