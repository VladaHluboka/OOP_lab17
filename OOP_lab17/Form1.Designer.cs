namespace OOP_lab17
{
    partial class Form1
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
            this.lbla1 = new System.Windows.Forms.Label();
            this.lbla2 = new System.Windows.Forms.Label();
            this.lblb1 = new System.Windows.Forms.Label();
            this.lblb2 = new System.Windows.Forms.Label();
            this.txta1 = new System.Windows.Forms.TextBox();
            this.txta2 = new System.Windows.Forms.TextBox();
            this.txtb1 = new System.Windows.Forms.TextBox();
            this.txtb2 = new System.Windows.Forms.TextBox();
            this.buttAdd = new System.Windows.Forms.Button();
            this.buttSub = new System.Windows.Forms.Button();
            this.buttMult = new System.Windows.Forms.Button();
            this.buttDiv = new System.Windows.Forms.Button();
            this.lblFazzy = new System.Windows.Forms.Label();
            this.lblComplex = new System.Windows.Forms.Label();
            this.txtFazzy = new System.Windows.Forms.TextBox();
            this.txtComplex = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // lbla1
            // 
            this.lbla1.AutoSize = true;
            this.lbla1.Location = new System.Drawing.Point(48, 48);
            this.lbla1.Name = "lbla1";
            this.lbla1.Size = new System.Drawing.Size(32, 16);
            this.lbla1.TabIndex = 0;
            this.lbla1.Text = "a1 =";
            // 
            // lbla2
            // 
            this.lbla2.AutoSize = true;
            this.lbla2.Location = new System.Drawing.Point(48, 98);
            this.lbla2.Name = "lbla2";
            this.lbla2.Size = new System.Drawing.Size(32, 16);
            this.lbla2.TabIndex = 1;
            this.lbla2.Text = "a2 =";
            // 
            // lblb1
            // 
            this.lblb1.AutoSize = true;
            this.lblb1.Location = new System.Drawing.Point(51, 150);
            this.lblb1.Name = "lblb1";
            this.lblb1.Size = new System.Drawing.Size(32, 16);
            this.lblb1.TabIndex = 2;
            this.lblb1.Text = "b1 =";
            // 
            // lblb2
            // 
            this.lblb2.AutoSize = true;
            this.lblb2.Location = new System.Drawing.Point(51, 200);
            this.lblb2.Name = "lblb2";
            this.lblb2.Size = new System.Drawing.Size(32, 16);
            this.lblb2.TabIndex = 3;
            this.lblb2.Text = "b2 =";
            // 
            // txta1
            // 
            this.txta1.Location = new System.Drawing.Point(114, 48);
            this.txta1.Name = "txta1";
            this.txta1.Size = new System.Drawing.Size(100, 22);
            this.txta1.TabIndex = 4;
            this.txta1.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtInput_KeyPress);
            // 
            // txta2
            // 
            this.txta2.Location = new System.Drawing.Point(114, 98);
            this.txta2.Name = "txta2";
            this.txta2.Size = new System.Drawing.Size(100, 22);
            this.txta2.TabIndex = 5;
            this.txta2.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtInput_KeyPress);
            // 
            // txtb1
            // 
            this.txtb1.Location = new System.Drawing.Point(114, 147);
            this.txtb1.Name = "txtb1";
            this.txtb1.Size = new System.Drawing.Size(100, 22);
            this.txtb1.TabIndex = 6;
            this.txtb1.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtInput_KeyPress);
            // 
            // txtb2
            // 
            this.txtb2.Location = new System.Drawing.Point(114, 200);
            this.txtb2.Name = "txtb2";
            this.txtb2.Size = new System.Drawing.Size(100, 22);
            this.txtb2.TabIndex = 7;
            this.txtb2.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtInput_KeyPress);
            // 
            // buttAdd
            // 
            this.buttAdd.Location = new System.Drawing.Point(51, 334);
            this.buttAdd.Name = "buttAdd";
            this.buttAdd.Size = new System.Drawing.Size(101, 50);
            this.buttAdd.TabIndex = 8;
            this.buttAdd.Text = "+";
            this.buttAdd.UseVisualStyleBackColor = true;
            this.buttAdd.Click += new System.EventHandler(this.buttAdd_Click);
            // 
            // buttSub
            // 
            this.buttSub.Location = new System.Drawing.Point(230, 334);
            this.buttSub.Name = "buttSub";
            this.buttSub.Size = new System.Drawing.Size(100, 50);
            this.buttSub.TabIndex = 9;
            this.buttSub.Text = "-";
            this.buttSub.UseVisualStyleBackColor = true;
            this.buttSub.Click += new System.EventHandler(this.buttSub_Click);
            // 
            // buttMult
            // 
            this.buttMult.Location = new System.Drawing.Point(51, 422);
            this.buttMult.Name = "buttMult";
            this.buttMult.Size = new System.Drawing.Size(101, 54);
            this.buttMult.TabIndex = 10;
            this.buttMult.Text = "*";
            this.buttMult.UseVisualStyleBackColor = true;
            this.buttMult.Click += new System.EventHandler(this.buttMult_Click);
            // 
            // buttDiv
            // 
            this.buttDiv.Location = new System.Drawing.Point(230, 422);
            this.buttDiv.Name = "buttDiv";
            this.buttDiv.Size = new System.Drawing.Size(101, 51);
            this.buttDiv.TabIndex = 11;
            this.buttDiv.Text = "/";
            this.buttDiv.UseVisualStyleBackColor = true;
            this.buttDiv.Click += new System.EventHandler(this.buttDiv_Click);
            // 
            // lblFazzy
            // 
            this.lblFazzy.AutoSize = true;
            this.lblFazzy.Location = new System.Drawing.Point(579, 67);
            this.lblFazzy.Name = "lblFazzy";
            this.lblFazzy.Size = new System.Drawing.Size(97, 16);
            this.lblFazzy.TabIndex = 12;
            this.lblFazzy.Text = "Fazzynumber =";
            // 
            // lblComplex
            // 
            this.lblComplex.AutoSize = true;
            this.lblComplex.Location = new System.Drawing.Point(579, 147);
            this.lblComplex.Name = "lblComplex";
            this.lblComplex.Size = new System.Drawing.Size(70, 16);
            this.lblComplex.TabIndex = 13;
            this.lblComplex.Text = "Complex =";
            // 
            // txtFazzy
            // 
            this.txtFazzy.Location = new System.Drawing.Point(720, 67);
            this.txtFazzy.Name = "txtFazzy";
            this.txtFazzy.Size = new System.Drawing.Size(100, 22);
            this.txtFazzy.TabIndex = 14;
            // 
            // txtComplex
            // 
            this.txtComplex.Location = new System.Drawing.Point(720, 140);
            this.txtComplex.Name = "txtComplex";
            this.txtComplex.Size = new System.Drawing.Size(100, 22);
            this.txtComplex.TabIndex = 15;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(1162, 509);
            this.Controls.Add(this.txtComplex);
            this.Controls.Add(this.txtFazzy);
            this.Controls.Add(this.lblComplex);
            this.Controls.Add(this.lblFazzy);
            this.Controls.Add(this.buttDiv);
            this.Controls.Add(this.buttMult);
            this.Controls.Add(this.buttSub);
            this.Controls.Add(this.buttAdd);
            this.Controls.Add(this.txtb2);
            this.Controls.Add(this.txtb1);
            this.Controls.Add(this.txta2);
            this.Controls.Add(this.txta1);
            this.Controls.Add(this.lblb2);
            this.Controls.Add(this.lblb1);
            this.Controls.Add(this.lbla2);
            this.Controls.Add(this.lbla1);
            this.Name = "Form1";
            this.Text = "Лабораторна 17, вар 6";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbla1;
        private System.Windows.Forms.Label lbla2;
        private System.Windows.Forms.Label lblb1;
        private System.Windows.Forms.Label lblb2;
        private System.Windows.Forms.TextBox txta1;
        private System.Windows.Forms.TextBox txta2;
        private System.Windows.Forms.TextBox txtb1;
        private System.Windows.Forms.TextBox txtb2;
        private System.Windows.Forms.Button buttAdd;
        private System.Windows.Forms.Button buttSub;
        private System.Windows.Forms.Button buttMult;
        private System.Windows.Forms.Button buttDiv;
        private System.Windows.Forms.Label lblFazzy;
        private System.Windows.Forms.Label lblComplex;
        private System.Windows.Forms.TextBox txtFazzy;
        private System.Windows.Forms.TextBox txtComplex;
    }
}

