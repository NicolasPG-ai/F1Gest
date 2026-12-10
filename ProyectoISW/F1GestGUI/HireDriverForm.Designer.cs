namespace F1GestGUI
{
    partial class HireDriverForm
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblTeams = new System.Windows.Forms.Label();
            this.lstTeams = new System.Windows.Forms.ListBox();
            this.lblDrivers = new System.Windows.Forms.Label();
            this.lstDrivers = new System.Windows.Forms.ListBox();
            this.btnNewDriver = new System.Windows.Forms.Button();
            this.grpContract = new System.Windows.Forms.GroupBox();
            this.lblStart = new System.Windows.Forms.Label();
            this.dtpStart = new System.Windows.Forms.DateTimePicker();
            this.lblEnd = new System.Windows.Forms.Label();
            this.dtpEnd = new System.Windows.Forms.DateTimePicker();
            this.lblRole = new System.Windows.Forms.Label();
            this.cmbRole = new System.Windows.Forms.ComboBox();
            this.btnHire = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.grpContract.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(20, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(170, 25);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Contratar piloto";
            // 
            // lblTeams
            // 
            this.lblTeams.AutoSize = true;
            this.lblTeams.Location = new System.Drawing.Point(22, 55);
            this.lblTeams.Name = "lblTeams";
            this.lblTeams.Size = new System.Drawing.Size(48, 13);
            this.lblTeams.TabIndex = 1;
            this.lblTeams.Text = "Equipos:";
            // 
            // lstTeams
            // 
            this.lstTeams.FormattingEnabled = true;
            this.lstTeams.Location = new System.Drawing.Point(25, 75);
            this.lstTeams.Name = "lstTeams";
            this.lstTeams.Size = new System.Drawing.Size(260, 160);
            this.lstTeams.TabIndex = 2;
            // 
            // lblDrivers
            // 
            this.lblDrivers.AutoSize = true;
            this.lblDrivers.Location = new System.Drawing.Point(305, 55);
            this.lblDrivers.Name = "lblDrivers";
            this.lblDrivers.Size = new System.Drawing.Size(125, 13);
            this.lblDrivers.TabIndex = 3;
            this.lblDrivers.Text = "Pilotos sin equipo hoy:";
            // 
            // lstDrivers
            // 
            this.lstDrivers.FormattingEnabled = true;
            this.lstDrivers.Location = new System.Drawing.Point(308, 75);
            this.lstDrivers.Name = "lstDrivers";
            this.lstDrivers.Size = new System.Drawing.Size(260, 160);
            this.lstDrivers.TabIndex = 4;
            // 
            // btnNewDriver
            // 
            this.btnNewDriver.Location = new System.Drawing.Point(468, 241);
            this.btnNewDriver.Name = "btnNewDriver";
            this.btnNewDriver.Size = new System.Drawing.Size(100, 26);
            this.btnNewDriver.TabIndex = 5;
            this.btnNewDriver.Text = "Nuevo piloto...";
            this.btnNewDriver.UseVisualStyleBackColor = true;
            // 
            // grpContract
            // 
            this.grpContract.Controls.Add(this.lblStart);
            this.grpContract.Controls.Add(this.dtpStart);
            this.grpContract.Controls.Add(this.lblEnd);
            this.grpContract.Controls.Add(this.dtpEnd);
            this.grpContract.Controls.Add(this.lblRole);
            this.grpContract.Controls.Add(this.cmbRole);
            this.grpContract.Location = new System.Drawing.Point(25, 280);
            this.grpContract.Name = "grpContract";
            this.grpContract.Size = new System.Drawing.Size(543, 120);
            this.grpContract.TabIndex = 6;
            this.grpContract.TabStop = false;
            this.grpContract.Text = "Datos del contrato";
            // 
            // lblStart
            // 
            this.lblStart.AutoSize = true;
            this.lblStart.Location = new System.Drawing.Point(15, 28);
            this.lblStart.Name = "lblStart";
            this.lblStart.Size = new System.Drawing.Size(83, 13);
            this.lblStart.TabIndex = 0;
            this.lblStart.Text = "Fecha de inicio:";
            // 
            // dtpStart
            // 
            this.dtpStart.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpStart.Location = new System.Drawing.Point(130, 24);
            this.dtpStart.Name = "dtpStart";
            this.dtpStart.Size = new System.Drawing.Size(120, 20);
            this.dtpStart.TabIndex = 1;
            // 
            // lblEnd
            // 
            this.lblEnd.AutoSize = true;
            this.lblEnd.Location = new System.Drawing.Point(15, 58);
            this.lblEnd.Name = "lblEnd";
            this.lblEnd.Size = new System.Drawing.Size(73, 13);
            this.lblEnd.TabIndex = 2;
            this.lblEnd.Text = "Fecha de fin:";
            // 
            // dtpEnd
            // 
            this.dtpEnd.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpEnd.Location = new System.Drawing.Point(130, 54);
            this.dtpEnd.Name = "dtpEnd";
            this.dtpEnd.Size = new System.Drawing.Size(120, 20);
            this.dtpEnd.TabIndex = 3;
            // 
            // lblRole
            // 
            this.lblRole.AutoSize = true;
            this.lblRole.Location = new System.Drawing.Point(15, 88);
            this.lblRole.Name = "lblRole";
            this.lblRole.Size = new System.Drawing.Size(26, 13);
            this.lblRole.TabIndex = 4;
            this.lblRole.Text = "Rol:";
            // 
            // cmbRole
            // 
            this.cmbRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRole.FormattingEnabled = true;
            this.cmbRole.Location = new System.Drawing.Point(130, 84);
            this.cmbRole.Name = "cmbRole";
            this.cmbRole.Size = new System.Drawing.Size(120, 21);
            this.cmbRole.TabIndex = 5;
            // 
            // btnHire
            // 
            this.btnHire.Location = new System.Drawing.Point(392, 415);
            this.btnHire.Name = "btnHire";
            this.btnHire.Size = new System.Drawing.Size(85, 28);
            this.btnHire.TabIndex = 7;
            this.btnHire.Text = "Contratar";
            this.btnHire.UseVisualStyleBackColor = true;
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(483, 415);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(85, 28);
            this.btnCancel.TabIndex = 8;
            this.btnCancel.Text = "Cerrar";
            this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // HireDriverForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(594, 461);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnHire);
            this.Controls.Add(this.grpContract);
            this.Controls.Add(this.btnNewDriver);
            this.Controls.Add(this.lstDrivers);
            this.Controls.Add(this.lblDrivers);
            this.Controls.Add(this.lstTeams);
            this.Controls.Add(this.lblTeams);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "HireDriverForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "F1Gest - Contratar piloto";
            this.grpContract.ResumeLayout(false);
            this.grpContract.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblTeams;
        private System.Windows.Forms.ListBox lstTeams;
        private System.Windows.Forms.Label lblDrivers;
        private System.Windows.Forms.ListBox lstDrivers;
        private System.Windows.Forms.Button btnNewDriver;
        private System.Windows.Forms.GroupBox grpContract;
        private System.Windows.Forms.Label lblStart;
        private System.Windows.Forms.DateTimePicker dtpStart;
        private System.Windows.Forms.Label lblEnd;
        private System.Windows.Forms.DateTimePicker dtpEnd;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.ComboBox cmbRole;
        private System.Windows.Forms.Button btnHire;
        private System.Windows.Forms.Button btnCancel;
    }
}