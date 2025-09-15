using System.Reflection.Metadata;

namespace Assignment1
{
    public partial class frmWorkHours : Form
    {
        private const decimal PAY_HOUR = 10.50m;

        public frmWorkHours()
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
            lblSumResult.Text = "";

        }

        private void btnSummarize_Click(object sender, EventArgs e)
        {
            try
            {
                string firstName = txtFirstName.Text;
                string lastName = txtLastName.Text;

                decimal hoursWorked = decimal.Parse(txtHoursWorked.Text);
                decimal payTotal = (decimal)(hoursWorked * PAY_HOUR);

                lblSumResult.Text = $"{firstName} {lastName} worked {hoursWorked} hours at ${PAY_HOUR} an hour for a total of ${payTotal}";
                lblSumResult.ForeColor = Color.Black;
            }

            catch
            {
                lblSumResult.Text = "Please enter a valid number for hours worked.";
                lblSumResult.ForeColor = Color.Red;
            }
            
        }

        private void txtFirstName_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtLastName_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblSumResult_Click(object sender, EventArgs e)
        {
            
        }
    }
}
