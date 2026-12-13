using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ch5method
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btncalculate_Click(object sender, EventArgs e)
        {
            //creating vareables
            string name;
            double programmarks, databaseMarks, networkmarks;
            try
            {



                name = txtstudentname.Text.Trim();

                if (name == "")
                {
                    MessageBox.Show("please enter your name");
                    return;
                }
                if (name.Any(char.IsDigit))
                {
                    MessageBox.Show("only letter Accept");
                    return;

                }
                if (!char.IsUpper(name[0]))
                {
                    MessageBox.Show("name is only accept capital letter");
                    return;
                }


                programmarks = double.Parse(txtprograming.Text);
                databaseMarks = double.Parse(txtdatabase.Text);
                networkmarks = double.Parse(txtnetworking.Text);

                if (!validmark(programmarks) || !validmark(databaseMarks) || !validmark(networkmarks))
                {
                    MessageBox.Show("marks must be between 0_100");
                    return;
                }
                double total = calculatetotal(programmarks, databaseMarks, networkmarks);

                double avarage = calculateavarage(total);

                string garate = getgared(avarage);

                string status = getstatus(avarage);
                lbltotal.Text = total.ToString();
                lblavrage.Text = avarage.ToString("f2");
                lblgrade.Text = garate;
                lblstatus.Text = status;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                MessageBox.Show("only double numbers");
            }



        }
        public bool validmark(double mark)
        {
            return mark >= 0 && mark <= 100;
        }
        public double calculatetotal(double p, double d, double n)
        {
            return p + d + n;
        }
        public double calculateavarage(double total)
        {
            return total / 3;
        }
        public string getgared(double avarage)
        {
            if (avarage >= 90)
                return "A";
            else if (avarage >= 80)
                return "B";
            else if (avarage >= 70)
                return "c";
            else
            {
                return "D";
            }




        }
        public string getstatus(double avarage)
        {
            if (avarage >= 60)
                return "PASS";
            else
            {
                return " FAIL";
            }
        }
    }
}
        
    

