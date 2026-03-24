namespace Oglasnik
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtNaslov = new TextBox();
            txtOpis = new RichTextBox();
            dtpDatum = new DateTimePicker();
            cbVideo = new CheckBox();
            cbSlika = new CheckBox();
            txtSlikaUrl = new TextBox();
            txtVideoUrl = new TextBox();
            btnDodaj = new Button();
            lstOglasi = new ListBox();
            toolStrip1 = new ToolStrip();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            SuspendLayout();
            // 
            // txtNaslov
            // 
            txtNaslov.BackColor = SystemColors.Info;
            txtNaslov.Location = new Point(44, 34);
            txtNaslov.Name = "txtNaslov";
            txtNaslov.Size = new Size(195, 23);
            txtNaslov.TabIndex = 0;
            // 
            // txtOpis
            // 
            txtOpis.BackColor = SystemColors.Info;
            txtOpis.Location = new Point(44, 117);
            txtOpis.Name = "txtOpis";
            txtOpis.Size = new Size(195, 146);
            txtOpis.TabIndex = 1;
            txtOpis.Text = "";
            txtOpis.TextChanged += txtOpis_TextChanged;
            // 
            // dtpDatum
            // 
            dtpDatum.CalendarMonthBackground = SystemColors.Info;
            dtpDatum.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 238);
            dtpDatum.Location = new Point(378, 504);
            dtpDatum.Name = "dtpDatum";
            dtpDatum.Size = new Size(262, 23);
            dtpDatum.TabIndex = 3;
            // 
            // cbVideo
            // 
            cbVideo.AutoSize = true;
            cbVideo.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 238);
            cbVideo.Location = new Point(44, 376);
            cbVideo.Name = "cbVideo";
            cbVideo.Size = new Size(91, 19);
            cbVideo.TabIndex = 4;
            cbVideo.Text = "Video Oglas";
            cbVideo.UseVisualStyleBackColor = true;
            // 
            // cbSlika
            // 
            cbSlika.AutoSize = true;
            cbSlika.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 238);
            cbSlika.Location = new Point(44, 298);
            cbSlika.Name = "cbSlika";
            cbSlika.Size = new Size(103, 19);
            cbSlika.TabIndex = 5;
            cbSlika.Text = "Slikovni Oglas";
            cbSlika.UseVisualStyleBackColor = true;
            cbSlika.CheckedChanged += cbSlika_CheckedChanged;
            // 
            // txtSlikaUrl
            // 
            txtSlikaUrl.BackColor = SystemColors.Info;
            txtSlikaUrl.Location = new Point(44, 323);
            txtSlikaUrl.Name = "txtSlikaUrl";
            txtSlikaUrl.Size = new Size(195, 23);
            txtSlikaUrl.TabIndex = 6;
            // 
            // txtVideoUrl
            // 
            txtVideoUrl.BackColor = SystemColors.Info;
            txtVideoUrl.Location = new Point(44, 402);
            txtVideoUrl.Name = "txtVideoUrl";
            txtVideoUrl.Size = new Size(195, 23);
            txtVideoUrl.TabIndex = 7;
            txtVideoUrl.TextChanged += txtVideoUrl_TextChanged;
            // 
            // btnDodaj
            // 
            btnDodaj.BackColor = SystemColors.Info;
            btnDodaj.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 238);
            btnDodaj.Location = new Point(44, 473);
            btnDodaj.Name = "btnDodaj";
            btnDodaj.Size = new Size(195, 54);
            btnDodaj.TabIndex = 8;
            btnDodaj.Text = "Dodaj Oglas";
            btnDodaj.UseVisualStyleBackColor = false;
            btnDodaj.Click += btnDodaj_Click;
            // 
            // lstOglasi
            // 
            lstOglasi.BackColor = SystemColors.Info;
            lstOglasi.FormattingEnabled = true;
            lstOglasi.Location = new Point(378, 49);
            lstOglasi.Name = "lstOglasi";
            lstOglasi.Size = new Size(262, 424);
            lstOglasi.TabIndex = 9;
            // 
            // toolStrip1
            // 
            toolStrip1.Location = new Point(0, 0);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(744, 25);
            toolStrip1.TabIndex = 10;
            toolStrip1.Text = "toolStrip1";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 238);
            label1.Location = new Point(44, 16);
            label1.Name = "label1";
            label1.Size = new Size(85, 15);
            label1.TabIndex = 11;
            label1.Text = "Naslov Oglasa:";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 238);
            label2.Location = new Point(44, 82);
            label2.Name = "label2";
            label2.Size = new Size(79, 15);
            label2.TabIndex = 12;
            label2.Text = "Tekst Oglasa:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 238);
            label3.Location = new Point(378, 16);
            label3.Name = "label3";
            label3.Size = new Size(43, 15);
            label3.TabIndex = 13;
            label3.Text = "Oglasi:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(744, 616);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(toolStrip1);
            Controls.Add(lstOglasi);
            Controls.Add(btnDodaj);
            Controls.Add(txtVideoUrl);
            Controls.Add(txtSlikaUrl);
            Controls.Add(cbSlika);
            Controls.Add(cbVideo);
            Controls.Add(dtpDatum);
            Controls.Add(txtOpis);
            Controls.Add(txtNaslov);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtNaslov;
        private RichTextBox txtOpis;
        private DateTimePicker dtpDatum;
        private CheckBox cbVideo;
        private CheckBox cbSlika;
        private TextBox txtSlikaUrl;
        private TextBox txtVideoUrl;
        private Button btnDodaj;
        private ListBox lstOglasi;
        private ToolStrip toolStrip1;
        private Label label1;
        private Label label2;
        private Label label3;
    }
}
