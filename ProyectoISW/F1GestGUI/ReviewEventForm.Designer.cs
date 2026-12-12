namespace F1GestGUI
{
    partial class ReviewEventForm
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
            this.lblEvents = new System.Windows.Forms.Label();
            this.cmbRaces = new System.Windows.Forms.ComboBox();
            this.lblDescription = new System.Windows.Forms.Label();
            this.dgvEvents = new System.Windows.Forms.DataGridView();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.txtParticipants = new System.Windows.Forms.TextBox();
            this.lblParticipants = new System.Windows.Forms.Label();
            this.lblDecision = new System.Windows.Forms.Label();
            this.btnInvestigate = new System.Windows.Forms.Button();
            this.btnNotInvestigate = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEvents)).BeginInit();
            this.SuspendLayout();
            // 
            // lblRace
            // 
            this.lblRace.AutoSize = true;
            this.lblRace.Location = new System.Drawing.Point(27, 22);
            this.lblRace.Name = "lblRace";
            this.lblRace.Size = new System.Drawing.Size(128, 16);
            this.lblRace.TabIndex = 0;
            this.lblRace.Text = "Seleccionar carrera:";
            
            // 
            // lblEvents
            // 
            this.lblEvents.AutoSize = true;
            this.lblEvents.Location = new System.Drawing.Point(27, 94);
            this.lblEvents.Name = "lblEvents";
            this.lblEvents.Size = new System.Drawing.Size(198, 16);
            this.lblEvents.TabIndex = 1;
            this.lblEvents.Text = "Eventos pendientes de revisión:";
            // 
            // cmbRaces
            // 
            this.cmbRaces.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRaces.FormattingEnabled = true;
            this.cmbRaces.Location = new System.Drawing.Point(30, 50);
            this.cmbRaces.Name = "cmbRaces";
            this.cmbRaces.Size = new System.Drawing.Size(722, 24);
            this.cmbRaces.TabIndex = 2;
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.Location = new System.Drawing.Point(27, 299);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(148, 16);
            this.lblDescription.TabIndex = 3;
            this.lblDescription.Text = "Descripción del evento:";
            // 
            // dgvEvents
            // 
            this.dgvEvents.AllowUserToAddRows = false;
            this.dgvEvents.AllowUserToDeleteRows = false;
            this.dgvEvents.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvEvents.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvEvents.Location = new System.Drawing.Point(30, 128);
            this.dgvEvents.MultiSelect = false;
            this.dgvEvents.Name = "dgvEvents";
            this.dgvEvents.ReadOnly = true;
            this.dgvEvents.RowHeadersWidth = 51;
            this.dgvEvents.RowTemplate.Height = 24;
            this.dgvEvents.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvEvents.Size = new System.Drawing.Size(722, 150);
            this.dgvEvents.TabIndex = 4;
            // 
            // txtDescription
            // 
            this.txtDescription.Location = new System.Drawing.Point(30, 331);
            this.txtDescription.Multiline = true;
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.ReadOnly = true;
            this.txtDescription.Size = new System.Drawing.Size(722, 22);
            this.txtDescription.TabIndex = 5;
            // 
            // txtParticipants
            // 
            this.txtParticipants.Location = new System.Drawing.Point(30, 408);
            this.txtParticipants.Name = "txtParticipants";
            this.txtParticipants.Size = new System.Drawing.Size(722, 22);
            this.txtParticipants.TabIndex = 7;
            // 
            // lblParticipants
            // 
            this.lblParticipants.AutoSize = true;
            this.lblParticipants.Location = new System.Drawing.Point(27, 373);
            this.lblParticipants.Name = "lblParticipants";
            this.lblParticipants.Size = new System.Drawing.Size(131, 16);
            this.lblParticipants.TabIndex = 6;
            this.lblParticipants.Text = "Pilotos involucrados:";
            // 
            // lblDecision
            // 
            this.lblDecision.AutoSize = true;
            this.lblDecision.Location = new System.Drawing.Point(27, 449);
            this.lblDecision.Name = "lblDecision";
            this.lblDecision.Size = new System.Drawing.Size(202, 16);
            this.lblDecision.TabIndex = 8;
            this.lblDecision.Text = "¿Debe investigarse el incidente?";
            // 
            // btnInvestigate
            // 
            this.btnInvestigate.Enabled = false;
            this.btnInvestigate.Location = new System.Drawing.Point(203, 485);
            this.btnInvestigate.Name = "btnInvestigate";
            this.btnInvestigate.Size = new System.Drawing.Size(92, 23);
            this.btnInvestigate.TabIndex = 11;
            this.btnInvestigate.Text = "Investigar";
            this.btnInvestigate.UseVisualStyleBackColor = true;
            // 
            // btnNotInvestigate
            // 
            this.btnNotInvestigate.AccessibleDescription = "";
            this.btnNotInvestigate.Enabled = false;
            this.btnNotInvestigate.Location = new System.Drawing.Point(310, 485);
            this.btnNotInvestigate.Name = "btnNotInvestigate";
            this.btnNotInvestigate.Size = new System.Drawing.Size(121, 23);
            this.btnNotInvestigate.TabIndex = 12;
            this.btnNotInvestigate.Text = "No investigar";
            this.btnNotInvestigate.UseVisualStyleBackColor = true;
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(450, 485);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(89, 23);
            this.btnCancel.TabIndex = 13;
            this.btnCancel.Text = "Cerrar";
            this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // ReviewEventForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(782, 553);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnNotInvestigate);
            this.Controls.Add(this.btnInvestigate);
            this.Controls.Add(this.lblDecision);
            this.Controls.Add(this.txtParticipants);
            this.Controls.Add(this.lblParticipants);
            this.Controls.Add(this.txtDescription);
            this.Controls.Add(this.dgvEvents);
            this.Controls.Add(this.lblDescription);
            this.Controls.Add(this.cmbRaces);
            this.Controls.Add(this.lblEvents);
            this.Controls.Add(this.lblRace);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ReviewEventForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Revisar evento";
            this.Load += new System.EventHandler(this.ReviewEventForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvEvents)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblRace;
        private System.Windows.Forms.Label lblEvents;
        private System.Windows.Forms.ComboBox cmbRaces;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.DataGridView dgvEvents;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.TextBox txtParticipants;
        private System.Windows.Forms.Label lblParticipants;
        private System.Windows.Forms.Label lblDecision;
        private System.Windows.Forms.Button btnInvestigate;
        private System.Windows.Forms.Button btnNotInvestigate;
        private System.Windows.Forms.Button btnCancel;
    }
}