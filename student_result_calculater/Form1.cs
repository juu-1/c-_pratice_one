using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace student_result_calculater
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            //creating variables

            string names;
            double programming, database, networking;

            //reading names

            names = txtstudentname.Text.Trim();

            //checking validation names is empty

            if (names == "")
            {

                MessageBox.Show("please enter your full name");

                return;
            }
            try
            {
                //reading other inputs data conversion

                programming = double.Parse(txtprograming.Text);
                database = double.Parse(txtdatabasemarks.Text);
                networking = double.Parse(txtnetworkingmarks.Text);

                //checking validation marks ila 0
                if (!validatemarks(programming, database, networking))
                {

                    MessageBox.Show("please marks ha udhaxaeeyo 1_100");
                    return;
                }

                double sums = sum(programming, database, networking);

                //calculate the average
                double avg = averages(sums);
               

                //calculate grade
                string grade = grades(avg);
               

                string status = statuss(avg);

                result(sums, avg, grade, status);
               
                
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
                MessageBox.Show("marks double bis loo ogolyahy");

            }

        }

        //creating method 

        //validation method = checking (marks >0<100)

        public bool validatemarks(double p, double d, double n)
        {
            //making decison 

            if (p < 0 || p > 100 || d < 0 || d > 100 || n < 0 || n > 100)
            {
                return false;
            }
            return true;
        }

        //creating function using sum of marks

        public double sum(double p, double d, double n)
        {

            double sum = p + d + n;
            return sum;

        }

        //create funcation to calculate average
        public double averages(double total)
        {
            double averages = total / 3;
            return averages;
        }

        //calculate the grade
        public string grades(double grades)
        {
            if (grades >= 90)
            {
                return "A";
            }
            else if (grades >= 80)
            {

                return "B";
            }
            else
            {
                return "F";
            }
                  
        }

        public string statuss(double avg) {

            string status;

            if(avg >= 60)
            {
                return status = "Pass";
            }
            else
            {
                return status = "Fail";
            }
        
        }

        public void result(double total, double avg, string grade, string status)
        {
            lbltotal.Text = total.ToString();
            lblaverage.Text = avg.ToString("f2");
            lblgrade.Text = grade.ToString();
            lblresult.Text = status.ToString();
        }
    }
}