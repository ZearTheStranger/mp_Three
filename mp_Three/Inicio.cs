using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace mp_Three
{
    public partial class Inicio : Form
    {
        public Inicio()
        {
            InitializeComponent();
        }

        private void btn_Entrar_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            this.Hide();
            form1.ShowDialog();
            this.Show();

        }

        private int targetY;


        private void Inicio_Load(object sender, EventArgs e)
        {
            // Guardamos la posición final
            targetY = this.Top;

            // Empezamos más abajo
            this.Top += 50;

            // Totalmente transparente
            this.Opacity = 0;

            // Iniciamos el timer
            timerFade.Start();
        }

        private void timerFade_Tick(object sender, EventArgs e)
        {
            // Fade in
            if (this.Opacity < 1)
                this.Opacity += 0.05;

            // Slide up
            if (this.Top > targetY)
                this.Top -= 2;

            // Cuando termina la animación
            if (this.Opacity >= 1 && this.Top <= targetY)
            {
                this.Opacity = 1;
                this.Top = targetY;
                timerFade.Stop();
            }
        }
    }
}
