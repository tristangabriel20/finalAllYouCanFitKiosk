using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ALLYOUCANFIT2
{
    public partial class DiscountedPaymentForm : Form
    {
        private string mealName;
        private double calories;
        private double protein;
        private double finalPrice;
        private double discountPercent;

        public DiscountedPaymentForm(string mealName, double calories, double protein, double finalPrice, double discountRate)
        {
            InitializeComponent();

            this.mealName = mealName;
            this.calories = calories;
            this.protein = protein;
            this.finalPrice = finalPrice;
            this.discountPercent = discountRate;
        }

        private void DiscountedPaymentForm_Load(object sender, EventArgs e)
        {
            listBox1.Items.Clear();

            // Add items one by one
            listBox1.Items.Add("=== EMPLOYEE DISCOUNT SUMMARY ===");
            listBox1.Items.Add($"Meal: {mealName}");
            listBox1.Items.Add($"Calories: {calories}");
            listBox1.Items.Add($"Protein: {protein}");

            // Separator
            listBox1.Items.Add("------------------------------------");

            // Display the discount applied and the final price
            listBox1.Items.Add($"Employee Discount: {discountPercent * 100}%");
            listBox1.Items.Add($"Final Price: ₱{finalPrice:N2}");

            // Separator
            listBox1.Items.Add("------------------------------------");
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

            MessageBox.Show(
                "Payment Successful!\nThank you for your order.",
                "Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            this.Close();
        }
    }
}
