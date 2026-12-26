namespace TrabPIG06
{
    partial class FormNovoJogo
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
            this.nudMinimo = new System.Windows.Forms.NumericUpDown();
            this.nudMaximo = new System.Windows.Forms.NumericUpDown();
            this.btnCriarJogo = new System.Windows.Forms.Button();
            this.btnCancelarJogo = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.nudMinimo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMaximo)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(171, 118);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(198, 24);
            this.label1.TabIndex = 0;
            this.label1.Text = "Minimo de Obstáculos";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(446, 118);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(203, 24);
            this.label2.TabIndex = 1;
            this.label2.Text = "Máximo de Obstáculos";
            // 
            // nudMinimo
            // 
            this.nudMinimo.Location = new System.Drawing.Point(221, 184);
            this.nudMinimo.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.nudMinimo.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudMinimo.Name = "nudMinimo";
            this.nudMinimo.Size = new System.Drawing.Size(74, 20);
            this.nudMinimo.TabIndex = 2;
            this.nudMinimo.Value = new decimal(new int[] {
            3,
            0,
            0,
            0});
            // 
            // nudMaximo
            // 
            this.nudMaximo.Location = new System.Drawing.Point(511, 184);
            this.nudMaximo.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.nudMaximo.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudMaximo.Name = "nudMaximo";
            this.nudMaximo.Size = new System.Drawing.Size(65, 20);
            this.nudMaximo.TabIndex = 3;
            this.nudMaximo.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // btnCriarJogo
            // 
            this.btnCriarJogo.Location = new System.Drawing.Point(287, 263);
            this.btnCriarJogo.Name = "btnCriarJogo";
            this.btnCriarJogo.Size = new System.Drawing.Size(98, 34);
            this.btnCriarJogo.TabIndex = 4;
            this.btnCriarJogo.Text = "Criar Jogo";
            this.btnCriarJogo.UseVisualStyleBackColor = true;
            this.btnCriarJogo.Click += new System.EventHandler(this.btnCriarJogo_Click);
            // 
            // btnCancelarJogo
            // 
            this.btnCancelarJogo.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancelarJogo.Location = new System.Drawing.Point(402, 263);
            this.btnCancelarJogo.Name = "btnCancelarJogo";
            this.btnCancelarJogo.Size = new System.Drawing.Size(98, 35);
            this.btnCancelarJogo.TabIndex = 5;
            this.btnCancelarJogo.Text = "Cancelar";
            this.btnCancelarJogo.UseVisualStyleBackColor = true;
            // 
            // FormNovoJogo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnCancelarJogo);
            this.Controls.Add(this.btnCriarJogo);
            this.Controls.Add(this.nudMaximo);
            this.Controls.Add(this.nudMinimo);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "FormNovoJogo";
            this.Text = "FormNovoJogo";
            ((System.ComponentModel.ISupportInitialize)(this.nudMinimo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMaximo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown nudMinimo;
        private System.Windows.Forms.NumericUpDown nudMaximo;
        private System.Windows.Forms.Button btnCriarJogo;
        private System.Windows.Forms.Button btnCancelarJogo;
    }
}