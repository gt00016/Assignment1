using System.Reflection.Metadata;

namespace Assignment1
{
    public partial class Form1 : Form
    {
        private const decimal PAY_HOUR = 10.50m;

        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void lblFirstName_Click(object sender, EventArgs e)
        {

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtFirstName.Text = "";
            txtLastName.Text = "";
            txtHoursWorked.Text = "";


        }

        private void btnSummarize_Click(object sender, EventArgs e)
        {
            string firstName = txtFirstName.Text;
            string lastName = txtLastName.Text;

            decimal hoursWorked = decimal.Parse(txtHoursWorked.Text);
            double payTotal = (double)(hoursWorked * PAY_HOUR);
        }

        private void txtFirstName_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtLastName_TextChanged(object sender, EventArgs e)
        {

        }

        
    }
}
