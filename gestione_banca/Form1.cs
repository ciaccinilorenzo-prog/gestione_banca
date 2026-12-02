using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace gestione_banca
{
    public partial class Form1 : Form
    {
        int[]
        saldo = new int[] { 11534, -2345, 3451, 127, 45673, -13, 3452 };

        int i;

        public struct persona
        {
            public string cognome;
            public string nome;
        }

        string[] numero = new string[] { "11264", "99780", "00342", "03419", "34562", "09887", "02341" };
        persona[] persone;

        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            persona mario, p2, p3, p4, p5, p6, p7;
            mario.nome = "Mario";
            mario.cognome = "Roggero";
            p2.nome = "Luigi";
            p2.cognome = "Bianchi";
            p3.nome = "Giulia";
            p3.cognome = "Belli";
            p4.nome = "Fabio";
            p4.cognome = "Dotti";
            p5.nome = "Gianna";
            p5.cognome = "Merli";
            p6.nome = "Giulio";
            p6.cognome = "Zeri";
            p7.nome = "Maria";
            p7.cognome = "Botti";


            persone = new persona[] { mario, p2, p3, p4, p5, p6, p7 };
        }

        private void cmb_dato_SelectedIndexChanged(object sender, EventArgs e)
        {

            switch (cmb_dato.SelectedIndex)
            {
                case 1:
                    txt_nome.Visible = true;
                    lbl_nome.Visible = true;
                    txt_importo.Visible = false;
                    lbl_saldo.Visible = false;
                    txt_numero.Visible = false;
                    lbl_numero.Visible = false;
                    btn_controllo.Enabled = true;
                    break;

                case 3:
                    txt_nome.Visible = false;
                    lbl_nome.Visible = false;
                    txt_importo.Visible = false;
                    lbl_saldo.Visible = false;
                    txt_numero.Visible = true;
                    lbl_numero.Visible = true;
                    btn_controllo.Enabled = true;
                    break;

                case 2:
                    txt_nome.Visible = false;
                    lbl_nome.Visible = false;
                    txt_importo.Visible = true;
                    lbl_saldo.Visible = true;
                    txt_numero.Visible = false;
                    lbl_numero.Visible = false;
                    btn_controllo.Enabled = true;
                    break;

                case 0:
                    txt_importo.Visible = false;
                    lbl_saldo.Visible = false;
                    txt_numero.Visible = false;
                    lbl_numero.Visible = false;
                    txt_nome.Visible = false;
                    lbl_nome.Visible = false;
                    btn_controllo.Enabled = false;
                    break;
            }
        }

        private void btn_poveri_Click(object sender, EventArgs e)
        {
            lbl_poveri.Visible = true;
            btn_poveri.Visible = false;
            btn_nascondi_poveri.Visible = true;
            i = 0;
            string output = "";
            while (i < 7)
            {
                if (saldo[i] < 0)
                {
                    output = output + persone[i] + ", ";
                }

                i++;
            }

            lbl_poveri.Text = "I clienti con il conto negativo (i poveri) sono: " + output;
        }

        private void btn_nascondi_poveri_Click(object sender, EventArgs e)
        {
            btn_poveri.Visible = true;
            btn_nascondi_poveri.Visible = false;
            lbl_poveri.Visible = false;

        }

        private void btn_visualizza_M_Click(object sender, EventArgs e)
        {
            lbl_media.Visible = true;
            btn_visualizza_M.Visible = false;
            btn_nascondi_M.Visible = true;
            i = 0;
            float output = 0;
            for (i = 0; i < 7; i++)
            {
                output += saldo[i];
            }
            output /= 7;
            lbl_media.Text = "La Media Dei Conti Ammonta a: " + output;
        }

        private void btn_nascondi_m_Click(object sender, EventArgs e)
        {
            btn_poveri.Visible = true;
            btn_nascondi_poveri.Visible = false;
            lbl_media.Visible = false;
        }



        private void btn_controllo_Click(object sender, EventArgs e)
        {
            switch (cmb_dato.SelectedIndex)
            {
                case 1:

                    while (txt_nome.Text != persone[i].nome || txt_nome.Text != persone[i].cognome)
                    {
                        i++;
                    }
                    lbl_nome.Text = "Il Saldo Ammonta a: " + saldo[i] + ", il Numero Cliente è: " + numero[i];
                    break;

                case 3:
                    while (txt_numero.Text != numero[i])
                    {

                        i++;
                    }
                    lbl_numero.Text = "Il Cliente Selezionato è: " + persone[i].nome + persone[i].cognome + ", Il Saldo Ammonta a:" + saldo[i];
                    break;

                case 2:
                    while (txt_importo.Text != Convert.ToString(saldo[i]))
                    {
                        i++;
                    }
                    lbl_saldo.Text = "Il Cliente Selezionato è: " + persone[i].nome + persone[i].cognome + ", il Numero Cliente è: " + numero[i];
                    break;

                case 0:

                    break;
            }
        }

        private void btn_visualizzaricchione_Click(object sender, EventArgs e)
        {
            btn_nascondiricchioni.Visible = true;
            btn_visualizzaricchione.Visible = false;
            lbl_ricchioni.Visible = true;
            i = 0;
            int max = 0, j = 0;
            for(i = 0; i < 7; i++)
            {
                if (saldo[i] > max)
                {
                    max = saldo[i];
                    j = i;
                }
            }
            lbl_ricchioni.Text = "La Persona Con Più Soldi Nel Conto è: " + persone[j].nome + " " + persone[j].cognome;
        }

        private void btn_nascondiricchioni_Click(object sender, EventArgs e)
        {
            btn_nascondiricchioni.Visible = false;
            btn_visualizzaricchione.Visible = true;
            lbl_ricchioni.Visible = false;
        }
    }
}

        

