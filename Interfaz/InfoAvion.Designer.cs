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
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInfo)).BeginInit();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(1049, 418);
            this.button1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(86, 33);
            this.button1.TabIndex = 10;
            this.button1.Text = "Cerrar";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // dgvInfo
            // 
            this.dgvInfo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvInfo.Location = new System.Drawing.Point(41, 32);
            this.dgvInfo.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvInfo.Name = "dgvInfo";
            this.dgvInfo.RowHeadersWidth = 62;
            this.dgvInfo.RowTemplate.Height = 28;
            this.dgvInfo.Size = new System.Drawing.Size(1056, 270);
            this.dgvInfo.TabIndex = 11;
            // 
            // velocidadBtn
            // 
            this.velocidadBtn.Location = new System.Drawing.Point(41, 326);
            this.velocidadBtn.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.velocidadBtn.Name = "velocidadBtn";
            this.velocidadBtn.Size = new System.Drawing.Size(172, 85);
            this.velocidadBtn.TabIndex = 12;
            this.velocidadBtn.Text = "Cambiar Velocidad";
            this.velocidadBtn.UseVisualStyleBackColor = true;
            this.velocidadBtn.Click += new System.EventHandler(this.velocidadBtn_Click);
            // 
            // velocidadNueva
            // 
            this.velocidadNueva.Location = new System.Drawing.Point(244, 370);
            this.velocidadNueva.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.velocidadNueva.Multiline = true;
            this.velocidadNueva.Name = "velocidadNueva";
            this.velocidadNueva.Size = new System.Drawing.Size(204, 42);
            this.velocidadNueva.TabIndex = 13;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(290, 343);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(112, 16);
            this.label1.TabIndex = 14;
            this.label1.Text = "Nueva Velocidad";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(523, 364);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(502, 16);
            this.label2.TabIndex = 15;
            this.label2.Text = "La nueva velocidad no reiniciara la simulacion. Aplicara los cambios en tiempo re" +
    "al";
            // 
            // InfoAvion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1146, 460);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.velocidadNueva);
            this.Controls.Add(this.velocidadBtn);
            this.Controls.Add(this.dgvInfo);
            this.Controls.Add(this.button1);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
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
        private System.Windows.Forms.Label label2;
    }
}