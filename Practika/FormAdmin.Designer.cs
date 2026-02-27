namespace Practika
{
    partial class FormAdmin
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
            this.buttonExit = new System.Windows.Forms.Button();
            this.panelBarista = new System.Windows.Forms.Panel();
            this.lableName = new System.Windows.Forms.Label();
            this.listBoxZakaz = new System.Windows.Forms.ListBox();
            this.button1 = new System.Windows.Forms.Button();
            this.panelBarista.SuspendLayout();
            this.SuspendLayout();
            // 
            // buttonExit
            // 
            this.buttonExit.BackColor = System.Drawing.Color.Chocolate;
            this.buttonExit.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonExit.Location = new System.Drawing.Point(798, 32);
            this.buttonExit.Name = "buttonExit";
            this.buttonExit.Size = new System.Drawing.Size(167, 53);
            this.buttonExit.TabIndex = 10;
            this.buttonExit.Text = "Выход";
            this.buttonExit.UseVisualStyleBackColor = false;
            this.buttonExit.Click += new System.EventHandler(this.buttonExit_Click_1);
            // 
            // panelBarista
            // 
            this.panelBarista.BackColor = System.Drawing.Color.Chocolate;
            this.panelBarista.Controls.Add(this.buttonExit);
            this.panelBarista.Controls.Add(this.lableName);
            this.panelBarista.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelBarista.Location = new System.Drawing.Point(0, 0);
            this.panelBarista.Name = "panelBarista";
            this.panelBarista.Size = new System.Drawing.Size(998, 106);
            this.panelBarista.TabIndex = 1;
            // 
            // lableName
            // 
            this.lableName.AutoSize = true;
            this.lableName.BackColor = System.Drawing.Color.Chocolate;
            this.lableName.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lableName.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.lableName.Location = new System.Drawing.Point(365, 30);
            this.lableName.Name = "lableName";
            this.lableName.Size = new System.Drawing.Size(176, 46);
            this.lableName.TabIndex = 2;
            this.lableName.Text = "Столовая";
            // 
            // listBoxZakaz
            // 
            this.listBoxZakaz.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.listBoxZakaz.FormattingEnabled = true;
            this.listBoxZakaz.ItemHeight = 36;
            this.listBoxZakaz.Location = new System.Drawing.Point(0, 113);
            this.listBoxZakaz.Name = "listBoxZakaz";
            this.listBoxZakaz.Size = new System.Drawing.Size(662, 580);
            this.listBoxZakaz.TabIndex = 2;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Peru;
            this.button1.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button1.Location = new System.Drawing.Point(708, 344);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(177, 92);
            this.button1.TabIndex = 5;
            this.button1.Text = "Назад";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // FormAdmin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.BurlyWood;
            this.ClientSize = new System.Drawing.Size(998, 709);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.listBoxZakaz);
            this.Controls.Add(this.panelBarista);
            this.Name = "FormAdmin";
            this.Text = "Админ";
            this.Load += new System.EventHandler(this.FormAdmin_Load);
            this.panelBarista.ResumeLayout(false);
            this.panelBarista.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Button buttonExit;
        private Panel panelBarista;
        private Label lableName;
        private ListBox listBoxZakaz;
        private Button button1;
    }
}