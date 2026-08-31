using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace SiAODKurs
{
    public partial class MatrixOfWays : Form
    {
        bool editing = false;
        int vertexes;
        MainForm mainForm;
        private Button btnEdit;
        private Button btnGenerate;
        List<TextBox> fields = new List<TextBox>();
        public MatrixOfWays(MainForm mainForm, int countOfVertex)
        {
            InitializeComponent();
            vertexes = countOfVertex;
            this.mainForm = mainForm;
            this.Size = new Size(120 + 30 * vertexes, 120 + 22 * vertexes);// 20+20*vertexes+30*vertexes, 60+22*vertexes+30*vertexes
            btnEdit = new Button() { Text = "Изменить матрицу", Location = new Point(10, 10), Width=90, Height=40 };
            btnGenerate = new Button() { Text = "Изменить матрицу", Location = new Point(110, 10), Width = 90, Height = 40 };
            for (int i = 0; i < vertexes; i++)
            {
                for(int j = 0; j < vertexes; j++)
                {
                    fields.Add(new TextBox() { Location = new Point(30 + 30 * j, 70 + 20 * i), Width = 30, ReadOnly = true, Enabled = false, Text = mainForm.smej[i][j].ToString()});
                    
                }
            }
            
            foreach(var f in fields)
            {
                f.KeyPress += CheckKeyPress;
                this.Controls.Add(f);
            }

            this.Controls.Add(btnEdit);
            this.Controls.Add(btnGenerate);
            btnEdit.Click += BtnEdit_Click;
            btnGenerate.Click += BtnGenerate_Click;
        }

        private void BtnGenerate_Click(object sender, EventArgs e)
        {
            Random random = new Random();
            int count = 0;
            foreach (var f in fields)
            {
                if (count % (vertexes + 1) != 0)
                {
                    f.Text = random.Next(100).ToString();
                }
                count++;
            }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (!editing)
            {
                editing = true;
                int count = 0;
                foreach (var f in fields)
                {
                    if (count % (vertexes + 1) != 0)
                    {
                        f.ReadOnly = !f.ReadOnly;
                        f.Enabled = !f.Enabled;
                    }
                    count++;
                }
            }
            else
            {
                editing = false;
                int count = 0;
                bool stop=false;
                for (int i = 0; i < vertexes; i++)
                {
                    for(int j = 0; j < vertexes; j++)
                    {
                        //if (i == j) continue;
                        if (mainForm.smej[i][j] == double.PositiveInfinity && fields[count].Text != "-" && !stop)
                        {
                            stop = true;
                        }
                        if(fields[count].Text!="") mainForm.smej[i][j] = Convert.ToDouble(fields[count].Text.ToString());
                        else mainForm.smej[i][j] = double.PositiveInfinity;
                        mainForm.ChangeEdges();
                        //(Convert.ToInt32(regionNumbers[i])
                        //mainForm.smej[i][j] = Convert.ToDouble(fields[count].Text);
                        count++;
                    }
                }
                count = 0;
                foreach (var f in fields)
                {
                    if (count % (vertexes + 1) != 0)
                    {
                        f.ReadOnly = !f.ReadOnly;
                        f.Enabled = !f.Enabled;
                    }
                    count++;
                    //double b = Convert.ToDouble("24,1");
                }
                
            }
        }

        private void CheckKeyPress(object sender, KeyPressEventArgs e)
        {
            
            TextBox textBox = sender as TextBox;
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar)&&e.KeyChar!=',')
            {
                e.Handled = true;
                return;
            }
            
            if(e.KeyChar==','&& textBox.Text.IndexOf(',') > -1)
            {
                e.Handled=true;
            }
        }
    }
}
