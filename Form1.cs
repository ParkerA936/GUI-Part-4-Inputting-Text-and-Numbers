using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GUI_Part_4___Inputting_Text_and_Numbers
{
    public partial class FormInput : Form
    {
        public FormInput()
        {
            InitializeComponent();
        }

        private void btnCalculatePrice_Click(object sender, EventArgs e)
        {
            string item; int quantity; double price, totalPrice;
            
                item = txtItem.Text;
            { price = Convert.ToDouble(txtPrice.Text);
                quantity = Convert.ToInt32(txtQuantity.Text);
                if (Double.TryParse(txtPrice.Text, out price))

                {
                    if (Int32.TryParse(txtQuantity.Text, out quantity))
                    {
                        totalPrice = price * quantity;
                        if (quantity > 0 && price > 0)
                        {
                            lblTotalPrice.Text = "Final Price for " + quantity + " " + item + "(s) is: $" + totalPrice;
                        }
                        else
                        {
                            lblTotalPrice.Text = "Error";
                        }
                    }
                    else
                    {

                    }
                }
                else
                {

                }


            }
        }
}   }
