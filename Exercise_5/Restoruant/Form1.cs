namespace RestaurantApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // Məhsul qiymətləri
        double dnrPrice = 2.50;
        double kftePrice = 3.00;
        double pzaPrice = 11.50;
        double hmbPrice = 5.50;
        double spgPrice = 9.00;
        double lhmcnPrice = 4.00;
        double pdePrice = 6.00;
        double tyqPrice = 5.50;
        double xnglPrice = 7.00;

        double totalAmount = 0.00;
        double remaining = 0.00;

        private void button4_Click(object sender, EventArgs e)
        {
            if (listBox1.Items.Count == 0)
            {
                MessageBox.Show("Səbətiniz boşdur!");
            }
            else if (textBox2.Text == "")
            {
                MessageBox.Show("Zəhmət olmasa ödəniş məbləğini daxil edin!");
            }
            else if (Convert.ToDouble(textBox2.Text) < totalAmount)
            {
                MessageBox.Show("Zəhmət olmasa kifayət qədər məbləğ daxil edin!");
            }
            else
            {
                textBox3.Text = (Convert.ToDouble(textBox2.Text) - totalAmount).ToString("0.00") + " AZN";
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            textBox1.Text = totalAmount.ToString("0.00") + " AZN";
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            totalAmount += tyqPrice;
            listBox1.Items.Add("Toyuq - " + tyqPrice + " AZN");
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            totalAmount += spgPrice;
            listBox1.Items.Add("Spagetti - " + spgPrice + " AZN");
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            totalAmount += xnglPrice;
            listBox1.Items.Add("Xəngəl - " + xnglPrice + " AZN");
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            totalAmount += dnrPrice;
            listBox1.Items.Add("Dönər - " + dnrPrice + " AZN");
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            totalAmount += hmbPrice;
            listBox1.Items.Add("Hamburger - " + hmbPrice + " AZN");
        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {
            totalAmount += kftePrice;
            listBox1.Items.Add("Köftə - " + kftePrice + " AZN");
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            totalAmount += pzaPrice;
            listBox1.Items.Add("Pizza - " + pzaPrice + " AZN");
        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            totalAmount += pdePrice;
            listBox1.Items.Add("Pide - " + pdePrice + " AZN");
        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {
            totalAmount += lhmcnPrice;
            listBox1.Items.Add("Lahmacun - " + lhmcnPrice + " AZN");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            totalAmount = 0.00;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            switch (listBox1.SelectedItem)
            {
                case "Dönər - 2.5 AZN": totalAmount -= dnrPrice; break;
                case "Köftə - 3 AZN": totalAmount -= kftePrice; break;
                case "Pizza - 11.5 AZN": totalAmount -= pzaPrice; break;
                case "Hamburger - 5.5 AZN": totalAmount -= hmbPrice; break;
                case "Spagetti - 9 AZN": totalAmount -= spgPrice; break;
                case "Lahmacun - 4 AZN": totalAmount -= lhmcnPrice; break;
                case "Pide - 6 AZN": totalAmount -= pdePrice; break;
                case "Toyuq - 5.5 AZN": totalAmount -= tyqPrice; break;
                case "Xəngəl - 7 AZN": totalAmount -= xnglPrice; break;
            }
            listBox1.Items.Remove(listBox1.SelectedItem);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            totalAmount = 0.00;
            remaining = 0.00;
        }
    }
}
