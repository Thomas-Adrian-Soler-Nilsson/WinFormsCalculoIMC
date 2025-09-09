namespace WinFormsCalculoIMC
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            LBL1 = new Label();
            label2 = new Label();
            label3 = new Label();
            TXTPeso = new TextBox();
            TXTAltura = new TextBox();
            LBLRes = new Label();
            BTNVerificar = new Button();
            BTNLimpar = new Button();
            BTNSair = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Comic Sans MS", 27.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(289, 76);
            label1.Name = "label1";
            label1.Size = new Size(222, 52);
            label1.TabIndex = 0;
            label1.Text = "Calculo INC";
            // 
            // LBL1
            // 
            LBL1.AutoSize = true;
            LBL1.Font = new Font("Comic Sans MS", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LBL1.Location = new Point(30, 248);
            LBL1.Name = "LBL1";
            LBL1.Size = new Size(281, 38);
            LBL1.TabIndex = 1;
            LBL1.Text = "Digite sua altura (m):";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Comic Sans MS", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(30, 168);
            label2.Name = "label2";
            label2.Size = new Size(273, 38);
            label2.TabIndex = 1;
            label2.Text = "Digite seu Peso (Kg):";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Comic Sans MS", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(30, 320);
            label3.Name = "label3";
            label3.Size = new Size(79, 38);
            label3.TabIndex = 1;
            label3.Text = "IMC:";
            // 
            // TXTPeso
            // 
            TXTPeso.Font = new Font("Comic Sans MS", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            TXTPeso.Location = new Point(309, 172);
            TXTPeso.Name = "TXTPeso";
            TXTPeso.Size = new Size(391, 37);
            TXTPeso.TabIndex = 2;
            // 
            // TXTAltura
            // 
            TXTAltura.Font = new Font("Comic Sans MS", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            TXTAltura.Location = new Point(309, 252);
            TXTAltura.Name = "TXTAltura";
            TXTAltura.Size = new Size(391, 37);
            TXTAltura.TabIndex = 3;
            // 
            // LBLRes
            // 
            LBLRes.AutoSize = true;
            LBLRes.Font = new Font("Comic Sans MS", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LBLRes.Location = new Point(115, 320);
            LBLRes.Name = "LBLRes";
            LBLRes.Size = new Size(0, 38);
            LBLRes.TabIndex = 1;
            // 
            // BTNVerificar
            // 
            BTNVerificar.AutoSize = true;
            BTNVerificar.Font = new Font("Comic Sans MS", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BTNVerificar.Location = new Point(30, 380);
            BTNVerificar.Name = "BTNVerificar";
            BTNVerificar.Size = new Size(126, 43);
            BTNVerificar.TabIndex = 4;
            BTNVerificar.Tag = "";
            BTNVerificar.Text = "Verificar";
            BTNVerificar.UseVisualStyleBackColor = true;
            BTNVerificar.Click += BTNVerificar_Click;
            // 
            // BTNLimpar
            // 
            BTNLimpar.AutoSize = true;
            BTNLimpar.Font = new Font("Comic Sans MS", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BTNLimpar.Location = new Point(162, 380);
            BTNLimpar.Name = "BTNLimpar";
            BTNLimpar.Size = new Size(126, 43);
            BTNLimpar.TabIndex = 4;
            BTNLimpar.Tag = "";
            BTNLimpar.Text = "Limpar";
            BTNLimpar.UseVisualStyleBackColor = true;
            BTNLimpar.Click += BTNLimpar_Click;
            // 
            // BTNSair
            // 
            BTNSair.AutoSize = true;
            BTNSair.Font = new Font("Comic Sans MS", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BTNSair.Location = new Point(294, 380);
            BTNSair.Name = "BTNSair";
            BTNSair.Size = new Size(126, 43);
            BTNSair.TabIndex = 4;
            BTNSair.Tag = "";
            BTNSair.Text = "Sair";
            BTNSair.UseVisualStyleBackColor = true;
            BTNSair.Click += BTNSair_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(BTNSair);
            Controls.Add(BTNLimpar);
            Controls.Add(BTNVerificar);
            Controls.Add(TXTAltura);
            Controls.Add(TXTPeso);
            Controls.Add(label2);
            Controls.Add(LBLRes);
            Controls.Add(label3);
            Controls.Add(LBL1);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label LBL1;
        private Label label2;
        private Label label3;
        private TextBox TXTPeso;
        private TextBox TXTAltura;
        private Label LBLRes;
        private Button BTNVerificar;
        private Button BTNLimpar;
        private Button BTNSair;
    }
}
