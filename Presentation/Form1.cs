namespace Presentation
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Stop();
            label1.BackColor = Color.Green;
            label2.BackColor = SystemColors.Control;
            label3.BackColor = SystemColors.Control;
            timer2.Start();
            

        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            timer2.Stop();
            label1.BackColor = SystemColors.Control;
            label2.BackColor = Color.Yellow;
            label3.BackColor = SystemColors.Control;
            timer3.Start();

        }

        private void timer3_Tick(object sender, EventArgs e)
        {
            timer3.Stop();
            label1.BackColor = SystemColors.Control;
            label2.BackColor= SystemColors.Control;
            label3.BackColor = Color.Red;
            timer1.Start();
        }
    }
}
