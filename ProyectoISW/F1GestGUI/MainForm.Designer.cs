namespace F1GestGUI
{
    partial class MainForm
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.grpAdministrator = new System.Windows.Forms.GroupBox();
            this.btnListPenalties = new System.Windows.Forms.Button();
            this.btnRegistration = new System.Windows.Forms.Button();
            this.btnHireDriver = new System.Windows.Forms.Button();
            this.btnNewDriver = new System.Windows.Forms.Button();
            this.grpSteward = new System.Windows.Forms.GroupBox();
            this.btnPenalizeEvent = new System.Windows.Forms.Button();
            this.btnInvestigateEvent = new System.Windows.Forms.Button();
            this.btnReviewEvent = new System.Windows.Forms.Button();
            this.btnAddEvent = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.grpAdministrator.SuspendLayout();
            this.grpSteward.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 28.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.Red;
            this.lblTitle.Location = new System.Drawing.Point(335, 10);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(175, 62);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "F1Gest";
            this.lblTitle.Click += new System.EventHandler(this.label1_Click);
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtitle.ForeColor = System.Drawing.Color.DimGray;
            this.lblSubtitle.Location = new System.Drawing.Point(260, 65);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(349, 28);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Gestión de campeonatos de Fórmula 1";
            // 
            // grpAdministrator
            // 
            this.grpAdministrator.Controls.Add(this.btnListPenalties);
            this.grpAdministrator.Controls.Add(this.btnRegistration);
            this.grpAdministrator.Controls.Add(this.btnHireDriver);
            this.grpAdministrator.Controls.Add(this.btnNewDriver);
            this.grpAdministrator.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpAdministrator.Location = new System.Drawing.Point(40, 110);
            this.grpAdministrator.Name = "grpAdministrator";
            this.grpAdministrator.Size = new System.Drawing.Size(360, 290);
            this.grpAdministrator.TabIndex = 2;
            this.grpAdministrator.TabStop = false;
            this.grpAdministrator.Text = "Administrador";
            // 
            // btnListPenalties
            // 
            this.btnListPenalties.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnListPenalties.Location = new System.Drawing.Point(30, 215);
            this.btnListPenalties.Name = "btnListPenalties";
            this.btnListPenalties.Size = new System.Drawing.Size(300, 40);
            this.btnListPenalties.TabIndex = 3;
            this.btnListPenalties.Text = "Listado de sanciones";
            this.btnListPenalties.UseVisualStyleBackColor = true;
            this.btnListPenalties.Click += new System.EventHandler(this.btnListPenalties_Click);
            // 
            // btnRegistration
            // 
            this.btnRegistration.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRegistration.Location = new System.Drawing.Point(30, 155);
            this.btnRegistration.Name = "btnRegistration";
            this.btnRegistration.Size = new System.Drawing.Size(300, 40);
            this.btnRegistration.TabIndex = 2;
            this.btnRegistration.Text = "Inscribir o quitar piloto";
            this.btnRegistration.UseVisualStyleBackColor = true;
            this.btnRegistration.Click += new System.EventHandler(this.btnRegistration_Click);
            // 
            // btnHireDriver
            // 
            this.btnHireDriver.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHireDriver.Location = new System.Drawing.Point(30, 95);
            this.btnHireDriver.Name = "btnHireDriver";
            this.btnHireDriver.Size = new System.Drawing.Size(300, 40);
            this.btnHireDriver.TabIndex = 1;
            this.btnHireDriver.Text = "Contratar piloto";
            this.btnHireDriver.UseVisualStyleBackColor = true;
            this.btnHireDriver.Click += new System.EventHandler(this.btnHireDriver_Click);
            // 
            // btnNewDriver
            // 
            this.btnNewDriver.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNewDriver.Location = new System.Drawing.Point(30, 35);
            this.btnNewDriver.Name = "btnNewDriver";
            this.btnNewDriver.Size = new System.Drawing.Size(300, 40);
            this.btnNewDriver.TabIndex = 0;
            this.btnNewDriver.Text = "Nuevo piloto";
            this.btnNewDriver.UseVisualStyleBackColor = true;
            this.btnNewDriver.Click += new System.EventHandler(this.btnNewDriver_Click);
            // 
            // grpSteward
            // 
            this.grpSteward.Controls.Add(this.btnPenalizeEvent);
            this.grpSteward.Controls.Add(this.btnInvestigateEvent);
            this.grpSteward.Controls.Add(this.btnReviewEvent);
            this.grpSteward.Controls.Add(this.btnAddEvent);
            this.grpSteward.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpSteward.Location = new System.Drawing.Point(435, 110);
            this.grpSteward.Name = "grpSteward";
            this.grpSteward.Size = new System.Drawing.Size(360, 290);
            this.grpSteward.TabIndex = 3;
            this.grpSteward.TabStop = false;
            this.grpSteward.Text = "Comisario";
            // 
            // btnPenalizeEvent
            // 
            this.btnPenalizeEvent.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPenalizeEvent.Location = new System.Drawing.Point(30, 215);
            this.btnPenalizeEvent.Name = "btnPenalizeEvent";
            this.btnPenalizeEvent.Size = new System.Drawing.Size(300, 40);
            this.btnPenalizeEvent.TabIndex = 3;
            this.btnPenalizeEvent.Text = "Penalizar evento";
            this.btnPenalizeEvent.UseVisualStyleBackColor = true;
            this.btnPenalizeEvent.Click += new System.EventHandler(this.btnPenalizeEvent_Click);
            // 
            // btnInvestigateEvent
            // 
            this.btnInvestigateEvent.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnInvestigateEvent.Location = new System.Drawing.Point(30, 155);
            this.btnInvestigateEvent.Name = "btnInvestigateEvent";
            this.btnInvestigateEvent.Size = new System.Drawing.Size(300, 40);
            this.btnInvestigateEvent.TabIndex = 2;
            this.btnInvestigateEvent.Text = "Investigar evento";
            this.btnInvestigateEvent.UseVisualStyleBackColor = true;
            this.btnInvestigateEvent.Click += new System.EventHandler(this.btnInvestigateEvent_Click);
            // 
            // btnReviewEvent
            // 
            this.btnReviewEvent.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReviewEvent.Location = new System.Drawing.Point(30, 95);
            this.btnReviewEvent.Name = "btnReviewEvent";
            this.btnReviewEvent.Size = new System.Drawing.Size(300, 40);
            this.btnReviewEvent.TabIndex = 1;
            this.btnReviewEvent.Text = "Revisar evento";
            this.btnReviewEvent.UseVisualStyleBackColor = true;
            this.btnReviewEvent.Click += new System.EventHandler(this.btnReviewEvent_Click);
            // 
            // btnAddEvent
            // 
            this.btnAddEvent.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddEvent.Location = new System.Drawing.Point(30, 35);
            this.btnAddEvent.Name = "btnAddEvent";
            this.btnAddEvent.Size = new System.Drawing.Size(300, 40);
            this.btnAddEvent.TabIndex = 0;
            this.btnAddEvent.Text = "Añadir evento";
            this.btnAddEvent.UseVisualStyleBackColor = true;
            this.btnAddEvent.Click += new System.EventHandler(this.btnAddEvent_Click);
            // 
            // btnExit
            // 
            this.btnExit.Location = new System.Drawing.Point(695, 415);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(100, 35);
            this.btnExit.TabIndex = 4;
            this.btnExit.Text = "Salir";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(832, 453);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.grpSteward);
            this.Controls.Add(this.grpAdministrator);
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "F1Gest - Menú principal";
            this.grpAdministrator.ResumeLayout(false);
            this.grpSteward.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.GroupBox grpAdministrator;
        private System.Windows.Forms.Button btnListPenalties;
        private System.Windows.Forms.Button btnRegistration;
        private System.Windows.Forms.Button btnHireDriver;
        private System.Windows.Forms.Button btnNewDriver;
        private System.Windows.Forms.GroupBox grpSteward;
        private System.Windows.Forms.Button btnPenalizeEvent;
        private System.Windows.Forms.Button btnInvestigateEvent;
        private System.Windows.Forms.Button btnReviewEvent;
        private System.Windows.Forms.Button btnAddEvent;
        private System.Windows.Forms.Button btnExit;
    }
}

