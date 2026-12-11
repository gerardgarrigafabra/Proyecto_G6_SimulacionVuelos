namespace Interfaz
{
    partial class InfoAvion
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
            this.button1 = new System.Windows.Forms.Button();
            this.dgvInfo = new System.Windows.Forms.DataGridView();
            this.velocidadBtn = new System.Windows.Forms.Button();
            this.velocidadNueva = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInfo)).BeginInit();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(1180, 522);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(97, 41);
            this.button1.TabIndex = 10;
            this.button1.Text = "Cerrar";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // dgvInfo
            // 
            this.dgvInfo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvInfo.Location = new System.Drawing.Point(46, 40);
            this.dgvInfo.Name = "dgvInfo";
            this.dgvInfo.RowHeadersWidth = 62;
            this.dgvInfo.RowTemplate.Height = 28;
            this.dgvInfo.Size = new System.Drawing.Size(1188, 338);
            this.dgvInfo.TabIndex = 11;
            // 
            // velocidadBtn
            // 
            this.velocidadBtn.Location = new System.Drawing.Point(46, 408);
            this.velocidadBtn.Name = "velocidadBtn";
            this.velocidadBtn.Size = new System.Drawing.Size(193, 106);
            this.velocidadBtn.TabIndex = 12;
            this.velocidadBtn.Text = "Cambiar Velocidad";
            this.velocidadBtn.UseVisualStyleBackColor = true;
            this.velocidadBtn.Click += new System.EventHandler(this.velocidadBtn_Click);
            // 
            // velocidadNueva
            // 
            this.velocidadNueva.Location = new System.Drawing.Point(274, 462);
            this.velocidadNueva.Multiline = true;
            this.velocidadNueva.Name = "velocidadNueva";
            this.velocidadNueva.Size = new System.Drawing.Size(229, 52);
            this.velocidadNueva.TabIndex = 13;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(326, 429);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(128, 20);
            this.label1.TabIndex = 14;
            this.label1.Text = "Nueva Velocidad";
            // 
            // InfoAvion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1289, 575);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.velocidadNueva);
            this.Controls.Add(this.velocidadBtn);
            this.Controls.Add(this.dgvInfo);
            this.Controls.Add(this.button1);
            this.Name = "InfoAvion";
            this.Text = "InfoAvion";
            this.Load += new System.EventHandler(this.InfoAvion_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvInfo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.DataGridView dgvInfo;
        private System.Windows.Forms.Button velocidadBtn;
        private System.Windows.Forms.TextBox velocidadNueva;
        private System.Windows.Forms.Label label1;
    }
}