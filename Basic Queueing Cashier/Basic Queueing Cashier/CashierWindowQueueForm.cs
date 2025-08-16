using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BasicQueuingCashier;
using Timer = System.Windows.Forms.Timer;
namespace Basic_Queueing_Cashier
{
    public partial class CashierWindowQueueForm : Form
    {
        private Timer timer;

        public CashierWindowQueueForm()
        {
            InitializeComponent();

            timer = new Timer();
            timer.Interval = (1 * 1000); 
            timer.Tick += new EventHandler(timer1_Tick);
            timer.Start();

            listCashierQueue.View = View.List;
            listCashierQueue.MultiSelect = false;
            listCashierQueue.Scrollable = true;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            DisplayCashierQueue(CashierClass.CashierQueue);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DisplayCashierQueue(CashierClass.CashierQueue);
        }

        public void DisplayCashierQueue(IEnumerable CashierList)
        {
            listCashierQueue.Items.Clear();

            foreach (object obj in CashierList)
            {
                listCashierQueue.Items.Add(obj.ToString());
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (CashierClass.CashierQueue.Count > 0)
            {
                string served = CashierClass.CashierQueue.Dequeue();
                MessageBox.Show("Now serving: " + served, "Cashier Window");
                DisplayCashierQueue(CashierClass.CashierQueue);
            }
            else
            {
                MessageBox.Show("No more students in the queue.", "Cashier Window");
            }
        }

    }
}
