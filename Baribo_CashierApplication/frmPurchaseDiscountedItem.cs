using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Baribo_CashierApplication
{
    public partial class Form1 : Form
    {
        DiscountedItem item;
        public Form1()
        {
            InitializeComponent();
        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void btnCompute_Click(object sender, EventArgs e)
        {
            string name = txtItem.Text;
            double price = Convert.ToDouble(txtPrice.Text);
            int quantity = Convert.ToInt32(txtQuantity.Text);

            double discount = Convert.ToDouble(txtDiscount.Text);

            item = new DiscountedItem(name, price, quantity, discount); 
            lblTotalAmount.Text = item.getTotalPrice().ToString("0.00");

        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            double payment = Convert.ToDouble(txtPayment.Text);
            item.setPayment(payment);
            lblChange.Text = item.getChage().ToString("0.00");
        }
    }
}
