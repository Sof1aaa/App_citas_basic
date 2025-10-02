namespace _300925_appcitas
{
    partial class Cita
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btnSalir = new System.Windows.Forms.Button();
            this.rbtTele = new System.Windows.Forms.RadioButton();
            this.rbtPres = new System.Windows.Forms.RadioButton();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.monthCalendar = new System.Windows.Forms.MonthCalendar();
            this.cbPP = new System.Windows.Forms.CheckBox();
            this.cbPed = new System.Windows.Forms.CheckBox();
            this.cbOd = new System.Windows.Forms.CheckBox();
            this.cbMedGe = new System.Windows.Forms.CheckBox();
            this.txtDoc = new System.Windows.Forms.TextBox();
            this.btnSolicitar = new System.Windows.Forms.Button();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.aDMINToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.panel1.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(39, 34);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(62, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Documento";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(54, 128);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(67, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Especialidad";
            // 
            // btnSalir
            // 
            this.btnSalir.Location = new System.Drawing.Point(373, 294);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(93, 40);
            this.btnSalir.TabIndex = 2;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = true;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // rbtTele
            // 
            this.rbtTele.AutoSize = true;
            this.rbtTele.Location = new System.Drawing.Point(57, 81);
            this.rbtTele.Name = "rbtTele";
            this.rbtTele.Size = new System.Drawing.Size(88, 17);
            this.rbtTele.TabIndex = 3;
            this.rbtTele.Text = "Telemedicina";
            this.rbtTele.UseVisualStyleBackColor = true;
            // 
            // rbtPres
            // 
            this.rbtPres.AutoSize = true;
            this.rbtPres.Checked = true;
            this.rbtPres.Location = new System.Drawing.Point(148, 81);
            this.rbtPres.Name = "rbtPres";
            this.rbtPres.Size = new System.Drawing.Size(74, 17);
            this.rbtPres.TabIndex = 3;
            this.rbtPres.TabStop = true;
            this.rbtPres.Text = "Presencial";
            this.rbtPres.UseVisualStyleBackColor = true;
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.dateTimePicker1.Location = new System.Drawing.Point(316, 231);
            this.dateTimePicker1.MaxDate = new System.DateTime(2025, 12, 31, 0, 0, 0, 0);
            this.dateTimePicker1.MinDate = new System.DateTime(2025, 9, 30, 0, 0, 0, 0);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(227, 20);
            this.dateTimePicker1.TabIndex = 4;
            this.dateTimePicker1.Value = new System.DateTime(2025, 9, 30, 10, 25, 23, 0);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.monthCalendar);
            this.panel1.Controls.Add(this.cbPP);
            this.panel1.Controls.Add(this.cbPed);
            this.panel1.Controls.Add(this.cbOd);
            this.panel1.Controls.Add(this.cbMedGe);
            this.panel1.Controls.Add(this.txtDoc);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.dateTimePicker1);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.rbtPres);
            this.panel1.Controls.Add(this.rbtTele);
            this.panel1.Controls.Add(this.btnSolicitar);
            this.panel1.Controls.Add(this.btnSalir);
            this.panel1.Location = new System.Drawing.Point(47, 34);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(556, 367);
            this.panel1.TabIndex = 5;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(313, 34);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(69, 13);
            this.label3.TabIndex = 9;
            this.label3.Text = "Fecha y hora";
            // 
            // monthCalendar
            // 
            this.monthCalendar.Location = new System.Drawing.Point(316, 57);
            this.monthCalendar.Name = "monthCalendar";
            this.monthCalendar.TabIndex = 8;
            // 
            // cbPP
            // 
            this.cbPP.AutoSize = true;
            this.cbPP.Location = new System.Drawing.Point(63, 227);
            this.cbPP.Name = "cbPP";
            this.cbPP.Size = new System.Drawing.Size(140, 17);
            this.cbPP.TabIndex = 7;
            this.cbPP.Text = "Promoción y prevención";
            this.cbPP.UseVisualStyleBackColor = true;
            // 
            // cbPed
            // 
            this.cbPed.AutoSize = true;
            this.cbPed.Location = new System.Drawing.Point(63, 204);
            this.cbPed.Name = "cbPed";
            this.cbPed.Size = new System.Drawing.Size(69, 17);
            this.cbPed.TabIndex = 7;
            this.cbPed.Text = "Pediatría";
            this.cbPed.UseVisualStyleBackColor = true;
            // 
            // cbOd
            // 
            this.cbOd.AutoSize = true;
            this.cbOd.Location = new System.Drawing.Point(63, 181);
            this.cbOd.Name = "cbOd";
            this.cbOd.Size = new System.Drawing.Size(85, 17);
            this.cbOd.TabIndex = 7;
            this.cbOd.Text = "Odontología";
            this.cbOd.UseVisualStyleBackColor = true;
            // 
            // cbMedGe
            // 
            this.cbMedGe.AutoSize = true;
            this.cbMedGe.Location = new System.Drawing.Point(63, 158);
            this.cbMedGe.Name = "cbMedGe";
            this.cbMedGe.Size = new System.Drawing.Size(107, 17);
            this.cbMedGe.TabIndex = 7;
            this.cbMedGe.Text = "Medicina general";
            this.cbMedGe.UseVisualStyleBackColor = true;
            // 
            // txtDoc
            // 
            this.txtDoc.Location = new System.Drawing.Point(107, 31);
            this.txtDoc.Name = "txtDoc";
            this.txtDoc.ReadOnly = true;
            this.txtDoc.Size = new System.Drawing.Size(162, 20);
            this.txtDoc.TabIndex = 6;
            // 
            // btnSolicitar
            // 
            this.btnSolicitar.Location = new System.Drawing.Point(97, 294);
            this.btnSolicitar.Name = "btnSolicitar";
            this.btnSolicitar.Size = new System.Drawing.Size(93, 40);
            this.btnSolicitar.TabIndex = 2;
            this.btnSolicitar.Text = "Solicitar cita";
            this.btnSolicitar.UseVisualStyleBackColor = true;
            this.btnSolicitar.Click += new System.EventHandler(this.btnSolicitar_Click);
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.aDMINToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(653, 24);
            this.menuStrip1.TabIndex = 6;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // aDMINToolStripMenuItem
            // 
            this.aDMINToolStripMenuItem.Name = "aDMINToolStripMenuItem";
            this.aDMINToolStripMenuItem.Size = new System.Drawing.Size(58, 20);
            this.aDMINToolStripMenuItem.Text = "ADMIN";
            this.aDMINToolStripMenuItem.Click += new System.EventHandler(this.aDMINToolStripMenuItem_Click);
            // 
            // Cita
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(653, 435);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Cita";
            this.Text = "Cita";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.RadioButton rbtTele;
        private System.Windows.Forms.RadioButton rbtPres;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox txtDoc;
        private System.Windows.Forms.Button btnSolicitar;
        private System.Windows.Forms.CheckBox cbPP;
        private System.Windows.Forms.CheckBox cbPed;
        private System.Windows.Forms.CheckBox cbOd;
        private System.Windows.Forms.CheckBox cbMedGe;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.MonthCalendar monthCalendar;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem aDMINToolStripMenuItem;
    }
}