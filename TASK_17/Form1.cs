using System;

using System.Linq;

using System.Windows.Forms;



namespace WinFormsApp5

{

    public partial class Form1 : Form

    {

        string[] sozler = { "kitab", "qələm", "məktəb", "dəftər", "pəncərə" };

        string soz;

        char[] gizli;

        int can = 3;



        public Form1()

        {

            InitializeComponent();



            Random rnd = new Random();

            soz = sozler[rnd.Next(sozler.Length)];

            gizli = new string('_', soz.Length).ToCharArray();



            label1.Text = string.Join(" ", gizli);

            label2.Text = "Qalan can: " + can;

        }



        private void button1_Click(object sender, EventArgs e)

        {

            if (textBox1.Text == "")

            {

                return;

            }



            char herf = char.ToLower(textBox1.Text[0]);

            textBox1.Clear();



            if (soz.Contains(herf))

            {

                for (int i = 0; i < soz.Length; i++)

                {

                    if (soz[i] == herf)

                    {

                        gizli[i] = herf;

                    }

                }

                label1.Text = string.Join(" ", gizli);

            }

            else

            {

                can--;

                label2.Text = "Qalan can: " + can;

            }



            if (!gizli.Contains('_'))

            {

                button1.Enabled = false;

                MessageBox.Show("Qazandınız!");

            }

            else if (can == 0)

            {

                button1.Enabled = false;

                MessageBox.Show("Uduzdunuz!");

            }

        }

    }

}

