namespace F1GestGUI
{
    partial class AddEventForm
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
            this.lblParticipants = new System.Windows.Forms.Label();
            this.cmbRaces = new System.Windows.Forms.ComboBox();
            this.clbParticipants = new System.Windows.Forms.CheckedListBox();
            this.lblLap = new System.Windows.Forms.Label();
            this.nudLap = new System.Windows.Forms.NumericUpDown();
            this.lblIncidentType = new System.Windows.Forms.Label();
            this.cmbIncidentType = new System.Windows.Forms.ComboBox();
            this.lblTimeStamp = new System.Windows.Forms.Label();
            this.dtpTimeStamp = new System.Windows.Forms.DateTimePicker();
            this.lblDescription = new System.Windows.Forms.Label();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.nudLap)).BeginInit();
            this.SuspendLayout();
            // 
            // lblRace
            // 
            this.lblRace.AutoSize = true;
            this.lblRace.Location = new System.Drawing.Point(20, 15);
            this.lblRace.Name = "lblRace";
            this.lblRace.Size = new System.Drawing.Size(131, 16);
            this.lblRace.TabIndex = 0;
            this.lblRace.Text = "Seleccionar carrera :";
            // 
            // lblParticipants
            // 
            this.lblParticipants.AutoSize = true;
            this.lblParticipants.Location = new System.Drawing.Point(20, 81);
            this.lblParticipants.Name = "lblParticipants";
            this.lblParticipants.Size = new System.Drawing.Size(131, 16);
            this.lblParticipants.TabIndex = 1;
            this.lblParticipants.Text = "Pilotos involucrados:";
            // 
            // cmbRaces
            // 
            this.cmbRaces.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRaces.FormattingEnabled = true;
            this.cmbRaces.Location = new System.Drawing.Point(22, 46);
            this.cmbRaces.Name = "cmbRaces";
            this.cmbRaces.Size = new System.Drawing.Size(726, 24);
            this.cmbRaces.TabIndex = 2;
            // 
            // clbParticipants
            // 
            this.clbParticipants.CheckOnClick = true;
            this.clbParticipants.FormattingEnabled = true;
            this.clbParticipants.Location = new System.Drawing.Point(23, 111);
            this.clbParticipants.Name = "clbParticipants";
            this.clbParticipants.Size = new System.Drawing.Size(274, 191);
            this.clbParticipants.TabIndex = 3;
            // 
            // lblLap
            // 
            this.lblLap.AutoSize = true;
            this.lblLap.Location = new System.Drawing.Point(379, 87);
            this.lblLap.Name = "lblLap";
            this.lblLap.Size = new System.Drawing.Size(48, 16);
            this.lblLap.TabIndex = 4;
            this.lblLap.Text = "Vuelta:";
            // 
            // nudLap
            // 
            this.nudLap.Location = new System.Drawing.Point(382, 117);
            this.nudLap.Name = "nudLap";
            this.nudLap.Size = new System.Drawing.Size(120, 22);
            this.nudLap.TabIndex = 5;
            // 
            // lblIncidentType
            // 
            this.lblIncidentType.AutoSize = true;
            this.lblIncidentType.Location = new System.Drawing.Point(379, 154);
            this.lblIncidentType.Name = "lblIncidentType";
            this.lblIncidentType.Size = new System.Drawing.Size(114, 16);
            this.lblIncidentType.TabIndex = 6;
            this.lblIncidentType.Text = "Tipo de incidente:";
            // 
            // cmbIncidentType
            // 
            this.cmbIncidentType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbIncidentType.FormattingEnabled = true;
            this.cmbIncidentType.Location = new System.Drawing.Point(382, 182);
            this.cmbIncidentType.Name = "cmbIncidentType";
            this.cmbIncidentType.Size = new System.Drawing.Size(121, 24);
            this.cmbIncidentType.TabIndex = 7;
            // 
            // lblTimeStamp
            // 
            this.lblTimeStamp.AutoSize = true;
            this.lblTimeStamp.Location = new System.Drawing.Point(379, 237);
            this.lblTimeStamp.Name = "lblTimeStamp";
            this.lblTimeStamp.Size = new System.Drawing.Size(88, 16);
            this.lblTimeStamp.TabIndex = 8;
            this.lblTimeStamp.Text = "Fecha y hora:";
            // 
            // dtpTimeStamp
            // 
            this.dtpTimeStamp.CustomFormat = "dd/MM/yyyy HH:mm:ss";
            this.dtpTimeStamp.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTimeStamp.Location = new System.Drawing.Point(382, 275);
            this.dtpTimeStamp.Name = "dtpTimeStamp";
            this.dtpTimeStamp.Size = new System.Drawing.Size(260, 22);
            this.dtpTimeStamp.TabIndex = 9;
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.Location = new System.Drawing.Point(20, 324);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(148, 16);
            this.lblDescription.TabIndex = 10;
            this.lblDescription.Text = "Descripción del evento:";
            // 
            // txtDescription
            // 
            this.txtDescription.Location = new System.Drawing.Point(23, 357);
            this.txtDescription.Multiline = true;
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDescription.Size = new System.Drawing.Size(725, 69);
            this.txtDescription.TabIndex = 11;
            // 
            // btnSave
            // 
            this.btnSave.Enabled = false;
            this.btnSave.Location = new System.Drawing.Point(648, 458);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(87, 33);
            this.btnSave.TabIndex = 12;
            this.btnSave.Text = "Guardar evento";
            this.btnSave.UseVisualStyleBackColor = true;
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(537, 458);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(83, 33);
            this.btnCancel.TabIndex = 13;
            this.btnCancel.Text = "Cancelar";
            this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // AddEventForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(782, 503);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.txtDescription);
            this.Controls.Add(this.lblDescription);
            this.Controls.Add(this.dtpTimeStamp);
            this.Controls.Add(this.lblTimeStamp);
            this.Controls.Add(this.cmbIncidentType);
            this.Controls.Add(this.lblIncidentType);
            this.Controls.Add(this.nudLap);
            this.Controls.Add(this.lblLap);
            this.Controls.Add(this.clbParticipants);
            this.Controls.Add(this.cmbRaces);
            this.Controls.Add(this.lblParticipants);
            this.Controls.Add(this.lblRace);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AddEventForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Añadir evento";
            ((System.ComponentModel.ISupportInitialize)(this.nudLap)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblRace;
        private System.Windows.Forms.Label lblParticipants;
        private System.Windows.Forms.ComboBox cmbRaces;
        private System.Windows.Forms.CheckedListBox clbParticipants;
        private System.Windows.Forms.Label lblLap;
        private System.Windows.Forms.NumericUpDown nudLap;
        private System.Windows.Forms.Label lblIncidentType;
        private System.Windows.Forms.ComboBox cmbIncidentType;
        private System.Windows.Forms.Label lblTimeStamp;
        private System.Windows.Forms.DateTimePicker dtpTimeStamp;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
    }
}