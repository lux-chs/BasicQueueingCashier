using BasicQueuingCashier;
using System;
using System.Windows.Forms;

namespace Basic_Queueing_Cashier
{
    public partial class QueueingForm : Form
    {
        private CashierClass cashier;

        public QueueingForm()
        {
            InitializeComponent();
           
            cashier = new CashierClass();

            CashierWindowQueueForm cashierWindow = new CashierWindowQueueForm();
            cashierWindow.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            lblQueue.Text = cashier.CashierGeneratedNumber("P - ");
            CashierClass.getNumberInQueue = lblQueue.Text;
            CashierClass.CashierQueue.Enqueue(CashierClass.getNumberInQueue);
        }
    }
}
