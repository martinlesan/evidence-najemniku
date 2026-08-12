namespace Evidence_najemniku___Leskovjan
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        string[] byt = new string[13];
        int cisloBytu;
        double[] najem = new double[13];

        private void nastehovat_Click(object sender, EventArgs e)
        {
            cisloBytu = Convert.ToInt32(cislobytnumericUpDown.Value);
            byt[cisloBytu] = rodinatextBox.Text;
            string zprava = byt[cisloBytu] + " je/jsou nastìhován/nastìhování do bytu è." + cisloBytu.ToString();
            MessageBox.Show(zprava);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            byt[0] = "Køepelkovi";
            byt[1] = "Novákovi";
            byt[3] = "Brachtl";
            byt[12] = "Augustýnovi";

            najem[0] = 5000;
            najem[1] = 4000;
            najem[3] = 5000;
            najem[12] = 6000;
        }

        private void zobrazitVse_Click(object sender, EventArgs e)
        {
            string zprava = null;
            for (int i = 0; i < byt.Length; i++)
            {
                zprava += i.ToString() + ": " + byt[i] + Environment.NewLine;
            }
            MessageBox.Show(zprava);
        }

        private void vystehovat_Click(object sender, EventArgs e)
        {
            cisloBytu = Convert.ToInt32(cislobytnumericUpDown.Value);
            string byvalynajemnici = byt[cisloBytu];
            byt[cisloBytu] = null;
            string zprava = byvalynajemnici + " je/jsou vystìhován/vystìhování z bytu è." + cisloBytu.ToString();
            MessageBox.Show(zprava);
        }

        private void zobrazit_Click(object sender, EventArgs e)
        {
            cisloBytu = Convert.ToInt32(cislobytnumericUpDown.Value);
            string zprava = cisloBytu.ToString() + ": " + byt[cisloBytu];
            MessageBox.Show(zprava);
        }

        private void zobrazitnajem_Click(object sender, EventArgs e)
        {
            cisloBytu = Convert.ToInt32(cislobytnumericUpDown.Value);
            najem[cisloBytu] = Convert.ToDouble(najemtextBox.Text);
        }

        private void zobrazitrodinuanajem_Click(object sender, EventArgs e)
        {
            cisloBytu = Convert.ToInt32(cislobytnumericUpDown.Value);
            string zprava = byt[cisloBytu].ToString() + ": " + najem[cisloBytu];
            MessageBox.Show(zprava);
        }
    }
}