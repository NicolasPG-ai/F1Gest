namespace F1GestGUI
{
    partial class InvestigateEventForm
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
            this.cmbRaces = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbEvents = new System.Windows.Forms.ComboBox();
            this.chkSanctionRequired = new System.Windows.Forms.CheckBox();
            this.grpSanctionDetails = new System.Windows.Forms.GroupBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.cmbParticipants = new System.Windows.Forms.ComboBox();
            this.cmbApplication = new System.Windows.Forms.ComboBox();
            this.cmbPenaltyType = new System.Windows.Forms.ComboBox();
            this.btnConfirm = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.grpSanctionDetails.SuspendLayout();
            this.SuspendLayout();
            // 
            // cmbRaces
            // 
            this.cmbRaces.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRaces.FormattingEnabled = true;
            this.cmbRaces.Location = new System.Drawing.Point(430, 60);
            this.cmbRaces.Name = "cmbRaces";
            this.cmbRaces.Size = new System.Drawing.Size(236, 33);
            this.cmbRaces.TabIndex = 0;
            this.cmbRaces.SelectedIndexChanged += new System.EventHandler(this.cmbRaces_SelectedIndexChanged_1);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(183, 63);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(90, 25);
            this.label1.TabIndex = 1;
            this.label1.Text = "Carrera:";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(183, 135);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(201, 25);
            this.label2.TabIndex = 2;
            this.label2.Text = "Evento investigado:";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // cmbEvents
            // 
            this.cmbEvents.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEvents.FormattingEnabled = true;
            this.cmbEvents.Location = new System.Drawing.Point(430, 132);
            this.cmbEvents.Name = "cmbEvents";
            this.cmbEvents.Size = new System.Drawing.Size(236, 33);
            this.cmbEvents.TabIndex = 3;
            this.cmbEvents.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // chkSanctionRequired
            // 
            this.chkSanctionRequired.AutoSize = true;
            this.chkSanctionRequired.Location = new System.Drawing.Point(321, 200);
            this.chkSanctionRequired.Name = "chkSanctionRequired";
            this.chkSanctionRequired.Size = new System.Drawing.Size(215, 29);
            this.chkSanctionRequired.TabIndex = 5;
            this.chkSanctionRequired.Text = "¿Merece castigo?";
            this.chkSanctionRequired.UseVisualStyleBackColor = true;
            this.chkSanctionRequired.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // grpSanctionDetails
            // 
            this.grpSanctionDetails.Controls.Add(this.cmbPenaltyType);
            this.grpSanctionDetails.Controls.Add(this.cmbApplication);
            this.grpSanctionDetails.Controls.Add(this.cmbParticipants);
            this.grpSanctionDetails.Controls.Add(this.label5);
            this.grpSanctionDetails.Controls.Add(this.label4);
            this.grpSanctionDetails.Controls.Add(this.label3);
            this.grpSanctionDetails.Location = new System.Drawing.Point(188, 260);
            this.grpSanctionDetails.Name = "grpSanctionDetails";
            this.grpSanctionDetails.Size = new System.Drawing.Size(490, 225);
            this.grpSanctionDetails.TabIndex = 6;
            this.grpSanctionDetails.TabStop = false;
            this.grpSanctionDetails.Text = "Datos del castigo";
            this.grpSanctionDetails.Enter += new System.EventHandler(this.grpSanctionDetails_Enter);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(15, 61);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(169, 25);
            this.label3.TabIndex = 0;
            this.label3.Text = "Piloto implicado:";
            this.label3.Click += new System.EventHandler(this.label3_Click_1);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(15, 117);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(117, 25);
            this.label4.TabIndex = 7;
            this.label4.Text = "Aplicación:";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(15, 173);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(171, 25);
            this.label5.TabIndex = 7;
            this.label5.Text = "Tipo de sanción:";
            // 
            // cmbParticipants
            // 
            this.cmbParticipants.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbParticipants.FormattingEnabled = true;
            this.cmbParticipants.Location = new System.Drawing.Point(242, 61);
            this.cmbParticipants.Name = "cmbParticipants";
            this.cmbParticipants.Size = new System.Drawing.Size(236, 33);
            this.cmbParticipants.TabIndex = 8;
            // 
            // cmbApplication
            // 
            this.cmbApplication.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbApplication.FormattingEnabled = true;
            this.cmbApplication.Location = new System.Drawing.Point(242, 109);
            this.cmbApplication.Name = "cmbApplication";
            this.cmbApplication.Size = new System.Drawing.Size(236, 33);
            this.cmbApplication.TabIndex = 9;
            // 
            // cmbPenaltyType
            // 
            this.cmbPenaltyType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPenaltyType.FormattingEnabled = true;
            this.cmbPenaltyType.Location = new System.Drawing.Point(242, 165);
            this.cmbPenaltyType.Name = "cmbPenaltyType";
            this.cmbPenaltyType.Size = new System.Drawing.Size(236, 33);
            this.cmbPenaltyType.TabIndex = 10;
            // 
            // btnConfirm
            // 
            this.btnConfirm.Location = new System.Drawing.Point(287, 500);
            this.btnConfirm.Name = "btnConfirm";
            this.btnConfirm.Size = new System.Drawing.Size(249, 41);
            this.btnConfirm.TabIndex = 7;
            this.btnConfirm.Text = "Resolver investigación";
            this.btnConfirm.UseVisualStyleBackColor = true;
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(552, 500);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(114, 41);
            this.btnCancel.TabIndex = 8;
            this.btnCancel.Text = "Cancelar";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.button2_Click);
            // 
            // InvestigateEventForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(897, 573);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnConfirm);
            this.Controls.Add(this.grpSanctionDetails);
            this.Controls.Add(this.chkSanctionRequired);
            this.Controls.Add(this.cmbEvents);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cmbRaces);
            this.Name = "InvestigateEventForm";
            this.Text = "InvestigateEventForm";
            this.grpSanctionDetails.ResumeLayout(false);
            this.grpSanctionDetails.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cmbRaces;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbEvents;
        private System.Windows.Forms.CheckBox chkSanctionRequired;
        private System.Windows.Forms.GroupBox grpSanctionDetails;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cmbPenaltyType;
        private System.Windows.Forms.ComboBox cmbApplication;
        private System.Windows.Forms.ComboBox cmbParticipants;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnConfirm;
        private System.Windows.Forms.Button btnCancel;
    }
}