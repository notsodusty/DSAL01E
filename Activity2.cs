using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LESSON1
{
    public partial class Activity2 : Form
    {
        public Activity2()
        {
            InitializeComponent();
        }
        private void label3_Click(object sender, EventArgs e)
        {

        }
        private void label5_Click(object sender, EventArgs e)
        {

        }
        private void textBox9_TextChanged(object sender, EventArgs e)
        {

        }
        private void pictureBox12_Click(object sender, EventArgs e)
        {

        }
        private void label12_Click(object sender, EventArgs e)
        {

        }
        private void Activity2_Load(object sender, EventArgs e)
        {
            this.BackColor = Color.DarkOrange;
            itemnameTextbox.Enabled = false;
            priceTextbox.Enabled = false;
            discount_amountTextbox.Enabled = false;
            discounted_amountTextbox.Enabled = false;
            total_quantityTextbox.Enabled = false;
            total_discountTextbox.Enabled = false;
            total_discountedTextbox.Enabled = false;
            changeTextbox.Enabled = false;


            pictureBox20.Image = Image.FromFile("C:\\Users\\C203-07\\source\\repos\\notsodusty\\Lesson2_DSAL01E\\LESSON1\\Nuggets.jpg");
            pictureBox19.Image = Image.FromFile("C:\\Users\\C203-07\\source\\repos\\notsodusty\\Lesson2_DSAL01E\\LESSON1\\PotatoBites.jpg");
            pictureBox18.Image = Image.FromFile("C:\\Users\\C203-07\\source\\repos\\notsodusty\\Lesson2_DSAL01E\\LESSON1\\MozzarellaCheeseSticks.jpg");
            pictureBox17.Image = Image.FromFile("C:\\Users\\C203-07\\source\\repos\\notsodusty\\Lesson2_DSAL01E\\LESSON1\\CheesyFries.jpg");
            pictureBox16.Image = Image.FromFile("C:\\Users\\C203-07\\source\\repos\\notsodusty\\Lesson2_DSAL01E\\LESSON1\\FrenchFries.jpg");

            name1lbl.Text = "Bacon King";
            name2lbl.Text = "Bacon King Jr.";
            name3lbl.Text = "Chicken King";
            name4lbl.Text = "Spicy Chicken King";
            name5lbl.Text = "Double Bacon King";
            name6lbl.Text = "Whopper";
            name7lbl.Text = "Whopper Jr.";
            name8lbl.Text = "Flame Grilled Cheeseburger";
            name9lbl.Text = "Flame Grilled Double Cheeseburger";
            name10lbl.Text = "Flame Grilled Hamburger";
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            int qty;
            double price, discount_amount, discounted_amount;
            qty = Convert.ToInt32(quantityTextbox.Text);
            price = Convert.ToDouble(priceTextbox.Text);

            discount_amount = (qty * price) * 0.10;
            discounted_amount = (qty * price) - discount_amount;

            discount_amountTextbox.Text = discount_amount.ToString("n");
            discounted_amountTextbox.Text = discounted_amount.ToString("n");

            withdiscRbtn.Checked = false;
            employeeRbtn.Checked = false;
            nodiscRbtn.Checked = false;

        }

        private void withdiscRbtn_CheckedChanged(object sender, EventArgs e)
        {
            int qty;
            double price, discount_amount, discounted_amount;
            qty = Convert.ToInt32(quantityTextbox.Text);
            price = Convert.ToDouble(priceTextbox.Text);

            discount_amount = (qty * price) * 0.10;
            discounted_amount = (qty * price) - discount_amount;

            discount_amountTextbox.Text = discount_amount.ToString("n");
            discounted_amountTextbox.Text = discounted_amount.ToString("n");

            seniorcitizenRbtn.Checked = false;
            employeeRbtn.Checked = false;
            nodiscRbtn.Checked = false;
        }

        private void employeeRbtn_CheckedChanged(object sender, EventArgs e)
        {
            int qty;
            double price, discount_amount, discounted_amount;
            qty = Convert.ToInt32(quantityTextbox.Text);
            price = Convert.ToDouble(priceTextbox.Text);

            discount_amount = (qty * price) * 0.15;
            discounted_amount = (qty * price) - discount_amount;

            discount_amountTextbox.Text = discount_amount.ToString("n");
            discounted_amountTextbox.Text = discounted_amount.ToString("n");

            seniorcitizenRbtn.Checked = false;
            withdiscRbtn.Checked = false;
            nodiscRbtn.Checked = false;
        }

        private void nodiscRbtn_CheckedChanged(object sender, EventArgs e)
        {
            int qty;
            double price, discount_amount, discounted_amount;
            qty = Convert.ToInt32(quantityTextbox.Text);
            price = Convert.ToDouble(priceTextbox.Text);

            discount_amount = (qty * price) * 0;
            discounted_amount = (qty * price) - discount_amount;

            discount_amountTextbox.Text = discount_amount.ToString("n");
            discounted_amountTextbox.Text = discounted_amount.ToString("n");

            withdiscRbtn.Checked = false;
            employeeRbtn.Checked = false;
            seniorcitizenRbtn.Checked = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int qty;
            double discount_amount, discounted_amount, cash_rendered, change;

            qty = Convert.ToInt32(quantityTextbox.Text);
            discount_amount = Convert.ToDouble(discount_amountTextbox.Text);
            discounted_amount = Convert.ToDouble(discounted_amountTextbox.Text);
            cash_rendered = Convert.ToDouble(cash_renderedTextbox.Text);

            int qty_total = 0;
            double discount_totalgiven = 0;
            double discounted_total = 0;

            qty_total += qty;
            discount_totalgiven += discount_amount;
            discounted_total += discounted_amount;
            change = cash_rendered - discounted_amount;


            total_quantityTextbox.Text = qty_total.ToString("n");
            total_discountTextbox.Text = discount_totalgiven.ToString("n");
            total_discountedTextbox.Text = discounted_total.ToString("n");
            changeTextbox.Text = change.ToString("n");
            cash_renderedTextbox.Text = cash_rendered.ToString("n");
        }

        private void exitBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void newBtn_Click(object sender, EventArgs e)
        {
            itemnameTextbox.Clear();
            priceTextbox.Clear();
            quantityTextbox.Clear();
            discount_amountTextbox.Clear();
            discounted_amountTextbox.Clear();
            changeTextbox.Clear();
            cash_renderedTextbox.Clear();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            itemnameTextbox.Text = "Bacon King";
            priceTextbox.Text = "350";
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            itemnameTextbox.Text = "Bacon King Jr.";
            priceTextbox.Text = "300";
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            itemnameTextbox.Text = "Chicken King";
            priceTextbox.Text = "280";
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            itemnameTextbox.Text = "Spicy Chicken King";
            priceTextbox.Text = "300";
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            itemnameTextbox.Text = "Double Bacon King";
            priceTextbox.Text = "400";
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            itemnameTextbox.Text = "Whopper";
            priceTextbox.Text = "300";
        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {
            itemnameTextbox.Text = "Whopper Jr.";
            priceTextbox.Text = "250";
        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {
            itemnameTextbox.Text = "Flame Grilled Cheeseburger";
            priceTextbox.Text = "230";
        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            itemnameTextbox.Text = "Flame Grilled Double Cheeseburger";
            priceTextbox.Text = "280";
        }

        private void pictureBox10_Click(object sender, EventArgs e)
        {
            itemnameTextbox.Text = "Flame Grilled Hamburger";
            priceTextbox.Text = "200";
        }

        private void pictureBox11_Click(object sender, EventArgs e)
        {
            itemnameTextbox.Text = "Pepperoni Bacon Whopper";
            priceTextbox.Text = "400";
        }

        private void pictureBox12_Click_1(object sender, EventArgs e)
        {
            itemnameTextbox.Text = "Pepperoni Bacon Whopper Jr.";
            priceTextbox.Text = "350";
        }

        private void pictureBox13_Click(object sender, EventArgs e)
        {
            itemnameTextbox.Text = "Plant Based Whopper";
            priceTextbox.Text = "280";
        }

        private void pictureBox14_Click(object sender, EventArgs e)
        {
            itemnameTextbox.Text = "Plant Based Whopper Jr.";
            priceTextbox.Text = "230";
        }

        private void pictureBox15_Click(object sender, EventArgs e)
        {
            itemnameTextbox.Text = "Quarter Pound King";
            priceTextbox.Text = "320";
        }

        private void pictureBox16_Click(object sender, EventArgs e)
        {
            itemnameTextbox.Text = "French Fries";
            priceTextbox.Text = "80";
        }

        private void pictureBox17_Click(object sender, EventArgs e)
        {
            itemnameTextbox.Text = "Cheesy Fries";
            priceTextbox.Text = "120";
        }

        private void pictureBox18_Click(object sender, EventArgs e)
        {
            itemnameTextbox.Text = "Mozzarella Sticks";
            priceTextbox.Text = "100";
        }

        private void pictureBox19_Click(object sender, EventArgs e)
        {
            itemnameTextbox.Text = "Potato Bites";
            priceTextbox.Text = "130";
        }
        
        private void pictureBox20_Click(object sender, EventArgs e)
        {
            itemnameTextbox.Text = "Nuggets";
            priceTextbox.Text = "150"; 
        }
    }
}
