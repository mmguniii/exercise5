namespace Restoruant
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        double doner = 2.50;
        double kofte = 3.00;
        double pizza = 11.50;
        double hamburger = 5.50;
        double spagetti = 9.00;
        double lahmacun = 4.00;
        double pide = 6.00;
        double toyuq = 5.50;
        double xengel = 7.00;
        double total = 0.00;
        double remain = 0.00;
        private void button4_Click(object sender, EventArgs e)
        {
            if(listBox1.Items.Count == 0)
            {
                MessageBox.Show("Səbətiniz boşdur");
            }
            else if(textBox2.Text == "")
            {
                MessageBox.Show("Zəhmət olmasa ödəniş məbləğini daxil edin!");
            }
            else if(Convert.ToDouble(textBox2.Text) < total)
            {
                MessageBox.Show("Zəhmət olmasa kifayət qədər məbləğ daxil edin!");
            }
            else textBox3.Text = (Convert.ToDouble(textBox2.Text) - total).ToString() + " AZN";
        }



        private void button3_Click(object sender, EventArgs e)
        {
            textBox1.Text = total.ToString() + " AZN";
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            total += toyuq;
            listBox1.Items.Add("Toyuq - " + toyuq + " AZN");
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            total += spagetti;
            listBox1.Items.Add("Spagetti - " + spagetti + " AZN");
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            total += xengel;
            listBox1.Items.Add("Xəngəl - " + xengel + " AZN");
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            total += doner;
            listBox1.Items.Add("Dönər - " + doner + " AZN");
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            total += hamburger;
            listBox1.Items.Add("Hamburger - " + hamburger + " AZN");
        }


        private void pictureBox7_Click(object sender, EventArgs e)
        {
            total += kofte;
            listBox1.Items.Add("Köftə - " + kofte + " AZN");
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            total += pizza;
            listBox1.Items.Add("Pizza - " + pizza + " AZN");
        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            total += pide;
            listBox1.Items.Add("Pide - " + pide + " AZN");
        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {
            total += lahmacun;
            listBox1.Items.Add("Lahmacun - " + lahmacun + " AZN");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            total = 0.00;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            switch (listBox1.SelectedItem)
            {
                case "Dönər - 2.5 AZN":
                    total -= doner;
                    break;
                case "Köftə - 3 AZN":
                    total -= kofte;
                    break;
                case "Pizza - 11.5 AZN":
                    total -= pizza;
                    break;
                case "Hamburger - 5.5 AZN":
                    total -= hamburger;
                    break;
                case "Spagetti - 9 AZN":
                    total -= spagetti;
                    break;
                case "Lahmacun - 4 AZN":
                    total -= lahmacun;
                    break;
                case "Pide - 6 AZN":
                    total -= pide;
                    break;
                case "Toyuq - 5.5 AZN":
                    total -= toyuq;
                    break;
                case "Xəngəl - 7 AZN":
                    total -= xengel;
                    break;
            }
            listBox1.Items.Remove(listBox1.SelectedItem);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            total = 0.00;
            remain = 0.00;
        }
    }
}
