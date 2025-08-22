using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pizza_Project
{
    public partial class OrderForm : Form
    {
        OrderClass order = new OrderClass();
        
        public OrderForm()
        {
            InitializeComponent();
        }
        void SizePrice()
        {
           
            if (btnSmall.Checked)
            {
                order.PizzaPrice += Convert.ToInt32(btnSmall.Tag);
                order.PizzaSize = OrderClass.eSize.eSmall;
            }
            else if (btnMedium.Checked)
            {
                order.PizzaPrice += Convert.ToInt32(btnMedium.Tag);
                order.PizzaSize = OrderClass.eSize.eMedium;

            }
            else if (btnLarge.Checked)
            {
                order.PizzaPrice += Convert.ToInt32(btnLarge.Tag);
                order.PizzaSize = OrderClass.eSize.eLarge;

            }
        }
        void CrustPrice()
        {
            
            if (btnThinCrust.Checked)
            {
                order.PizzaPrice += Convert.ToInt32(btnThinCrust.Tag);
                order.PizzaCrustType = OrderClass.eCrustType.eThinCrust;
            }
            else if (btnThickCrust.Checked)
            {
                order.PizzaPrice += Convert.ToInt32(btnThickCrust.Tag);
                order.PizzaCrustType = OrderClass.eCrustType.eThickCrust;

            }


        }
        void EatInOut()
        {
            if (btnEatIn.Checked)
            {
                order.WhereToEatPizza = OrderClass.eWhereToEat.eEatIn;
            }
            else if (btnTakeOut.Checked)
            {
                order.WhereToEatPizza = OrderClass.eWhereToEat.eTakeOut;

            }

        }
        void ToppingsPrice()
        {
            if (chkExtraChees.Checked)
            {
                order.PizzaPrice += Convert.ToInt32(chkExtraChees.Tag);
                order.PizzaTopping += (int)OrderClass.eToppings.eExtraCheese;
            }
            if (chkMushrooms.Checked)
            {
                order.PizzaPrice += Convert.ToInt32(chkMushrooms.Tag);
                order.PizzaTopping += (int)OrderClass.eToppings.eMushrooms;
            }
            if (chkOlives.Checked)
            {
                order.PizzaPrice += Convert.ToInt32(chkOlives.Tag);
                order.PizzaTopping += (int)OrderClass.eToppings.eOlives;
            }
            if (chkTomatoes.Checked)
            {
                order.PizzaPrice += Convert.ToInt32(chkTomatoes.Tag);
                order.PizzaTopping += (int)OrderClass.eToppings.eTomamoes;
            }
            if (chkPeppers.Checked)
            {
                order.PizzaPrice += Convert.ToInt32(chkPeppers.Tag);
                order.PizzaTopping += (int)OrderClass.eToppings.ePeppers;
            }
            if (chkOnion.Checked)
            {
                order.PizzaPrice += Convert.ToInt32(chkOnion.Tag);
                order.PizzaTopping += (int)OrderClass.eToppings.eOnion;
            }

        }
        private void UpdatePrice()
        {
            order.PizzaPrice = 0;
            order.PizzaTopping = 0;
            order.WhereToEatPizza = 0;
            order.PizzaSize = 0;
            order.PizzaCrustType = 0;
            SizePrice();
            CrustPrice();
            EatInOut();
            ToppingsPrice();

            PriceLabel.Text= order.PizzaPrice.ToString() + '$';
            lblTopping.Text = order.eToppingsToString();
        }

        private void btnSmall_CheckedChanged(object sender, EventArgs e)
        {
            UpdatePrice();
            lblSize.Text = order.SizeToString();
        }

        private void btnMedium_CheckedChanged(object sender, EventArgs e)
        {
            UpdatePrice();
            lblSize.Text = order.SizeToString();

        }

        private void btnLarge_CheckedChanged(object sender, EventArgs e)
        {
            UpdatePrice();
            lblSize.Text = order.SizeToString();

        }

        private void chkExtraChees_CheckedChanged(object sender, EventArgs e)
        {
            UpdatePrice();

        }

        private void chkMushrooms_CheckedChanged(object sender, EventArgs e)
        {
            UpdatePrice();

        }

        private void chkTomatoes_CheckedChanged(object sender, EventArgs e)
        {
            UpdatePrice();

        }

        private void chkOnion_CheckedChanged(object sender, EventArgs e)
        {
            UpdatePrice();

        }

        private void chkOlives_CheckedChanged(object sender, EventArgs e)
        {
            UpdatePrice();

        }

        private void chkPeppers_CheckedChanged(object sender, EventArgs e)
        {
            UpdatePrice();

        }

        private void btnTakeOut_CheckedChanged(object sender, EventArgs e)
        {
            UpdatePrice();
            lblWhereToEat.Text=order.eWhereToEatToString();
        }

        private void btnEatIn_CheckedChanged(object sender, EventArgs e)
        {
            UpdatePrice();
            lblWhereToEat.Text = order.eWhereToEatToString();

        }

        private void btnThickCrust_CheckedChanged(object sender, EventArgs e)
        {
            UpdatePrice();
            lblCrustType.Text= order.eCrustTypeToString();
        }

        private void btnThinCrust_CheckedChanged(object sender, EventArgs e)
        {
            UpdatePrice();
            lblCrustType.Text = order.eCrustTypeToString();

        }

        void ResetForm()
        {
            order = new OrderClass();
            gpCrustType.Enabled = true;
            gpToppings.Enabled = true;
            gpWhereToEat.Enabled = true;
            gpSize.Enabled = true;
            chkExtraChees.Checked = false;
            chkMushrooms.Checked = false;
            chkOlives.Checked = false;
            chkOnion.Checked = false;
            chkPeppers.Checked = false;
            chkTomatoes.Checked = false;
            btnEatIn.Checked = false;
            btnTakeOut.Checked = false;
            btnSmall.Checked = false;
            btnLarge.Checked = false;
            btnThickCrust.Checked = false;
            btnThinCrust.Checked = false;
        }
        
        private void btnResetForm_Click(object sender, EventArgs e)
        {
            ResetForm();
        }
           

        private void btnOrderPizza_Click(object sender, EventArgs e)
        {
            var res = MessageBox.Show("Confirm Order", "Confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (res == DialogResult.OK)
            {
                gpCrustType.Enabled = false;
                gpToppings.Enabled = false;
                gpWhereToEat.Enabled = false;
                gpSize.Enabled = false;
            }
        }

        private void OrderForm_Load(object sender, EventArgs e)
        {
            ResetForm();
        }
    }
}
