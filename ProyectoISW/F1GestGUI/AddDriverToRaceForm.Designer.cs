namespace F1GestGUI
{
    partial class AddDriverToRaceForm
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
            this.lblRace = new System.Windows.Forms.Label();
            this.cmbRace = new System.Windows.Forms.ComboBox();
            this.lblEligibleDrivers = new System.Windows.Forms.Label();
            this.lblRegisteredDrivers = new System.Windows.Forms.Label();
            this.lstEligibleDrivers = new System.Windows.Forms.ListBox();
            this.lstRegisteredDrivers = new System.Windows.Forms.ListBox();
            this.btnRemove = new System.Windows.Forms.Button();
            this.btnRegister = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblRace
            // 
            this.lblRace.AutoSize = true;
            this.lblRace.Location = new System.Drawing.Point(25, 20);
            this.lblRace.Name = "lblRace";
            this.lblRace.Size = new System.Drawing.Size(153, 16);
            this.lblRace.TabIndex = 0;
            this.lblRace.Text = "Seleccionar una carrera:";
            // 
            // cmbRace
            // 
            this.cmbRace.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRace.FormattingEnabled = true;
            this.cmbRace.Location = new System.Drawing.Point(25, 45);
            this.cmbRace.Name = "cmbRace";
            this.cmbRace.Size = new System.Drawing.Size(730, 24);
            this.cmbRace.TabIndex = 1;
            // 
            // lblEligibleDrivers
            // 
            this.lblEligibleDrivers.AutoSize = true;
            this.lblEligibleDrivers.Location = new System.Drawing.Point(25, 95);
            this.lblEligibleDrivers.Name = "lblEligibleDrivers";
            this.lblEligibleDrivers.Size = new System.Drawing.Size(119, 16);
            this.lblEligibleDrivers.TabIndex = 2;
            this.lblEligibleDrivers.Text = "Pilotos inscribibles";
            // 
            // lblRegisteredDrivers
            // 
            this.lblRegisteredDrivers.AutoSize = true;
            this.lblRegisteredDrivers.Location = new System.Drawing.Point(455, 95);
            this.lblRegisteredDrivers.Name = "lblRegisteredDrivers";
            this.lblRegisteredDrivers.Size = new System.Drawing.Size(100, 16);
            this.lblRegisteredDrivers.TabIndex = 3;
            this.lblRegisteredDrivers.Text = "Pilotos inscritos";
            // 
            // lstEligibleDrivers
            // 
            this.lstEligibleDrivers.FormattingEnabled = true;
            this.lstEligibleDrivers.ItemHeight = 16;
            this.lstEligibleDrivers.Location = new System.Drawing.Point(25, 120);
            this.lstEligibleDrivers.Name = "lstEligibleDrivers";
            this.lstEligibleDrivers.Size = new System.Drawing.Size(300, 228);
            this.lstEligibleDrivers.TabIndex = 5;
            // 
            // lstRegisteredDrivers
            // 
            this.lstRegisteredDrivers.FormattingEnabled = true;
            this.lstRegisteredDrivers.ItemHeight = 16;
            this.lstRegisteredDrivers.Location = new System.Drawing.Point(455, 120);
            this.lstRegisteredDrivers.Name = "lstRegisteredDrivers";
            this.lstRegisteredDrivers.Size = new System.Drawing.Size(300, 228);
            this.lstRegisteredDrivers.TabIndex = 6;
            this.lstRegisteredDrivers.SelectedIndexChanged += new System.EventHandler(this.lstRegisteredDrivers_SelectedIndexChanged);
            // 
            // btnRemove
            // 
            this.btnRemove.Enabled = false;
            this.btnRemove.Location = new System.Drawing.Point(340, 230);
            this.btnRemove.Name = "btnRemove";
            this.btnRemove.Size = new System.Drawing.Size(100, 35);
            this.btnRemove.TabIndex = 7;
            this.btnRemove.Text = "Quitar";
            this.btnRemove.UseVisualStyleBackColor = true;
            this.btnRemove.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnRegister
            // 
            this.btnRegister.Enabled = false;
            this.btnRegister.Location = new System.Drawing.Point(340, 180);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new System.Drawing.Size(100, 35);
            this.btnRegister.TabIndex = 8;
            this.btnRegister.Text = "Inscribir";
            this.btnRegister.UseVisualStyleBackColor = true;
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(655, 365);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(100, 30);
            this.btnClose.TabIndex = 9;
            this.btnClose.Text = "Cerrar";
            this.btnClose.UseVisualStyleBackColor = true;
            // 
            // AddDriverToRaceForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(782, 403);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnRegister);
            this.Controls.Add(this.btnRemove);
            this.Controls.Add(this.lstRegisteredDrivers);
            this.Controls.Add(this.lstEligibleDrivers);
            this.Controls.Add(this.lblRegisteredDrivers);
            this.Controls.Add(this.lblEligibleDrivers);
            this.Controls.Add(this.cmbRace);
            this.Controls.Add(this.lblRace);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AddDriverToRaceForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Inscribir o quitar piloto";
            this.Load += new System.EventHandler(this.AddDriverToRaceForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblRace;
        private System.Windows.Forms.ComboBox cmbRace;
        private System.Windows.Forms.Label lblEligibleDrivers;
        private System.Windows.Forms.Label lblRegisteredDrivers;
        private System.Windows.Forms.ListBox lstEligibleDrivers;
        private System.Windows.Forms.ListBox lstRegisteredDrivers;
        private System.Windows.Forms.Button btnRemove;
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.Button btnClose;
    }
}