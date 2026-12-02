namespace gestione_banca
{
    partial class Form1
    {
        /// <summary>
        /// Variabile di progettazione necessaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Pulire le risorse in uso.
        /// </summary>
        /// <param name="disposing">ha valore true se le risorse gestite devono essere eliminate, false in caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Codice generato da Progettazione Windows Form

        /// <summary>
        /// Metodo necessario per il supporto della finestra di progettazione. Non modificare
        /// il contenuto del metodo con l'editor di codice.
        /// </summary>
        private void InitializeComponent()
        {
            this.cmb_dato = new System.Windows.Forms.ComboBox();
            this.lbl_1 = new System.Windows.Forms.Label();
            this.txt_nome = new System.Windows.Forms.TextBox();
            this.txt_numero = new System.Windows.Forms.TextBox();
            this.txt_importo = new System.Windows.Forms.TextBox();
            this.lbl_nome = new System.Windows.Forms.Label();
            this.lbl_numero = new System.Windows.Forms.Label();
            this.lbl_saldo = new System.Windows.Forms.Label();
            this.btn_controllo = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.btn_poveri = new System.Windows.Forms.Button();
            this.lbl_poveri = new System.Windows.Forms.Label();
            this.btn_nascondi_poveri = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.btn_nascondi_M = new System.Windows.Forms.Button();
            this.btn_visualizza_M = new System.Windows.Forms.Button();
            this.lbl_media = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.btn_visualizzaricchione = new System.Windows.Forms.Button();
            this.lbl_ricchioni = new System.Windows.Forms.Label();
            this.btn_nascondiricchioni = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // cmb_dato
            // 
            this.cmb_dato.FormattingEnabled = true;
            this.cmb_dato.Items.AddRange(new object[] {
            "Seleziona qui ->",
            "Nome ",
            "Saldo",
            "Numero"});
            this.cmb_dato.Location = new System.Drawing.Point(26, 43);
            this.cmb_dato.Name = "cmb_dato";
            this.cmb_dato.Size = new System.Drawing.Size(132, 21);
            this.cmb_dato.TabIndex = 0;
            this.cmb_dato.Text = "Seleziona qui ->";
            this.cmb_dato.SelectedIndexChanged += new System.EventHandler(this.cmb_dato_SelectedIndexChanged);
            // 
            // lbl_1
            // 
            this.lbl_1.AutoSize = true;
            this.lbl_1.Location = new System.Drawing.Point(31, 13);
            this.lbl_1.Name = "lbl_1";
            this.lbl_1.Size = new System.Drawing.Size(138, 13);
            this.lbl_1.TabIndex = 1;
            this.lbl_1.Text = "Seleziona il Dato da Inserire";
            // 
            // txt_nome
            // 
            this.txt_nome.Location = new System.Drawing.Point(28, 83);
            this.txt_nome.Name = "txt_nome";
            this.txt_nome.Size = new System.Drawing.Size(65, 20);
            this.txt_nome.TabIndex = 2;
            this.txt_nome.Visible = false;
            // 
            // txt_numero
            // 
            this.txt_numero.Location = new System.Drawing.Point(28, 83);
            this.txt_numero.Name = "txt_numero";
            this.txt_numero.Size = new System.Drawing.Size(66, 20);
            this.txt_numero.TabIndex = 3;
            this.txt_numero.Visible = false;
            // 
            // txt_importo
            // 
            this.txt_importo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_importo.Location = new System.Drawing.Point(28, 83);
            this.txt_importo.Name = "txt_importo";
            this.txt_importo.Size = new System.Drawing.Size(67, 20);
            this.txt_importo.TabIndex = 4;
            this.txt_importo.Visible = false;
            // 
            // lbl_nome
            // 
            this.lbl_nome.AutoSize = true;
            this.lbl_nome.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_nome.Location = new System.Drawing.Point(31, 121);
            this.lbl_nome.Name = "lbl_nome";
            this.lbl_nome.Size = new System.Drawing.Size(2, 15);
            this.lbl_nome.TabIndex = 5;
            this.lbl_nome.Visible = false;
            // 
            // lbl_numero
            // 
            this.lbl_numero.AutoSize = true;
            this.lbl_numero.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_numero.Location = new System.Drawing.Point(31, 121);
            this.lbl_numero.Name = "lbl_numero";
            this.lbl_numero.Size = new System.Drawing.Size(2, 15);
            this.lbl_numero.TabIndex = 6;
            this.lbl_numero.Visible = false;
            // 
            // lbl_saldo
            // 
            this.lbl_saldo.AutoSize = true;
            this.lbl_saldo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_saldo.Location = new System.Drawing.Point(31, 121);
            this.lbl_saldo.Name = "lbl_saldo";
            this.lbl_saldo.Size = new System.Drawing.Size(2, 15);
            this.lbl_saldo.TabIndex = 7;
            this.lbl_saldo.Visible = false;
            // 
            // btn_controllo
            // 
            this.btn_controllo.Enabled = false;
            this.btn_controllo.Location = new System.Drawing.Point(26, 150);
            this.btn_controllo.Name = "btn_controllo";
            this.btn_controllo.Size = new System.Drawing.Size(87, 27);
            this.btn_controllo.TabIndex = 8;
            this.btn_controllo.Text = "controlla";
            this.btn_controllo.UseVisualStyleBackColor = true;
            this.btn_controllo.Click += new System.EventHandler(this.btn_controllo_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(254, 13);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(165, 13);
            this.label1.TabIndex = 9;
            this.label1.Text = "Vedi Chi è Fallito cioè Con i Debiti";
            // 
            // btn_poveri
            // 
            this.btn_poveri.Location = new System.Drawing.Point(257, 43);
            this.btn_poveri.Name = "btn_poveri";
            this.btn_poveri.Size = new System.Drawing.Size(104, 20);
            this.btn_poveri.TabIndex = 10;
            this.btn_poveri.Text = "Visualizza";
            this.btn_poveri.UseVisualStyleBackColor = true;
            this.btn_poveri.Click += new System.EventHandler(this.btn_poveri_Click);
            // 
            // lbl_poveri
            // 
            this.lbl_poveri.AutoSize = true;
            this.lbl_poveri.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_poveri.Location = new System.Drawing.Point(257, 86);
            this.lbl_poveri.Name = "lbl_poveri";
            this.lbl_poveri.Size = new System.Drawing.Size(2, 15);
            this.lbl_poveri.TabIndex = 11;
            this.lbl_poveri.Visible = false;
            // 
            // btn_nascondi_poveri
            // 
            this.btn_nascondi_poveri.Location = new System.Drawing.Point(257, 43);
            this.btn_nascondi_poveri.Name = "btn_nascondi_poveri";
            this.btn_nascondi_poveri.Size = new System.Drawing.Size(102, 20);
            this.btn_nascondi_poveri.TabIndex = 12;
            this.btn_nascondi_poveri.Text = "nascondi";
            this.btn_nascondi_poveri.UseVisualStyleBackColor = true;
            this.btn_nascondi_poveri.Visible = false;
            this.btn_nascondi_poveri.Click += new System.EventHandler(this.btn_nascondi_poveri_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(530, 17);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(146, 13);
            this.label2.TabIndex = 13;
            this.label2.Text = "Visualizza La Media Dei Conti";
            // 
            // btn_nascondi_M
            // 
            this.btn_nascondi_M.Location = new System.Drawing.Point(533, 44);
            this.btn_nascondi_M.Name = "btn_nascondi_M";
            this.btn_nascondi_M.Size = new System.Drawing.Size(102, 20);
            this.btn_nascondi_M.TabIndex = 15;
            this.btn_nascondi_M.Text = "nascondi";
            this.btn_nascondi_M.UseVisualStyleBackColor = true;
            this.btn_nascondi_M.Visible = false;
            this.btn_nascondi_M.Click += new System.EventHandler(this.btn_nascondi_m_Click);
            // 
            // btn_visualizza_M
            // 
            this.btn_visualizza_M.Location = new System.Drawing.Point(533, 43);
            this.btn_visualizza_M.Name = "btn_visualizza_M";
            this.btn_visualizza_M.Size = new System.Drawing.Size(104, 20);
            this.btn_visualizza_M.TabIndex = 14;
            this.btn_visualizza_M.Text = "Visualizza";
            this.btn_visualizza_M.UseVisualStyleBackColor = true;
            this.btn_visualizza_M.Click += new System.EventHandler(this.btn_visualizza_M_Click);
            // 
            // lbl_media
            // 
            this.lbl_media.AutoSize = true;
            this.lbl_media.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_media.Location = new System.Drawing.Point(506, 81);
            this.lbl_media.Name = "lbl_media";
            this.lbl_media.Size = new System.Drawing.Size(2, 15);
            this.lbl_media.TabIndex = 16;
            this.lbl_media.Visible = false;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(38, 264);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(184, 13);
            this.label3.TabIndex = 17;
            this.label3.Text = "visualizza chi ha piu denaro nel conto";
            // 
            // btn_visualizzaricchione
            // 
            this.btn_visualizzaricchione.Location = new System.Drawing.Point(41, 280);
            this.btn_visualizzaricchione.Name = "btn_visualizzaricchione";
            this.btn_visualizzaricchione.Size = new System.Drawing.Size(75, 23);
            this.btn_visualizzaricchione.TabIndex = 18;
            this.btn_visualizzaricchione.Text = "visualizza";
            this.btn_visualizzaricchione.UseVisualStyleBackColor = true;
            this.btn_visualizzaricchione.Click += new System.EventHandler(this.btn_visualizzaricchione_Click);
            // 
            // lbl_ricchioni
            // 
            this.lbl_ricchioni.AutoSize = true;
            this.lbl_ricchioni.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_ricchioni.Location = new System.Drawing.Point(44, 316);
            this.lbl_ricchioni.Name = "lbl_ricchioni";
            this.lbl_ricchioni.Size = new System.Drawing.Size(2, 15);
            this.lbl_ricchioni.TabIndex = 19;
            this.lbl_ricchioni.Visible = false;
            // 
            // btn_nascondiricchioni
            // 
            this.btn_nascondiricchioni.Location = new System.Drawing.Point(38, 280);
            this.btn_nascondiricchioni.Name = "btn_nascondiricchioni";
            this.btn_nascondiricchioni.Size = new System.Drawing.Size(75, 23);
            this.btn_nascondiricchioni.TabIndex = 20;
            this.btn_nascondiricchioni.Text = "nascondi";
            this.btn_nascondiricchioni.UseVisualStyleBackColor = true;
            this.btn_nascondiricchioni.Visible = false;
            this.btn_nascondiricchioni.Click += new System.EventHandler(this.btn_nascondiricchioni_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(730, 399);
            this.Controls.Add(this.btn_nascondiricchioni);
            this.Controls.Add(this.lbl_ricchioni);
            this.Controls.Add(this.btn_visualizzaricchione);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.lbl_media);
            this.Controls.Add(this.btn_nascondi_M);
            this.Controls.Add(this.btn_visualizza_M);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btn_nascondi_poveri);
            this.Controls.Add(this.lbl_poveri);
            this.Controls.Add(this.btn_poveri);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btn_controllo);
            this.Controls.Add(this.lbl_saldo);
            this.Controls.Add(this.lbl_numero);
            this.Controls.Add(this.lbl_nome);
            this.Controls.Add(this.txt_importo);
            this.Controls.Add(this.txt_numero);
            this.Controls.Add(this.txt_nome);
            this.Controls.Add(this.lbl_1);
            this.Controls.Add(this.cmb_dato);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cmb_dato;
        private System.Windows.Forms.Label lbl_1;
        private System.Windows.Forms.TextBox txt_nome;
        private System.Windows.Forms.TextBox txt_numero;
        private System.Windows.Forms.TextBox txt_importo;
        private System.Windows.Forms.Label lbl_nome;
        private System.Windows.Forms.Label lbl_numero;
        private System.Windows.Forms.Label lbl_saldo;
        private System.Windows.Forms.Button btn_controllo;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btn_poveri;
        private System.Windows.Forms.Label lbl_poveri;
        private System.Windows.Forms.Button btn_nascondi_poveri;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btn_nascondi_M;
        private System.Windows.Forms.Button btn_visualizza_M;
        private System.Windows.Forms.Label lbl_media;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btn_visualizzaricchione;
        private System.Windows.Forms.Label lbl_ricchioni;
        private System.Windows.Forms.Button btn_nascondiricchioni;
    }
}

