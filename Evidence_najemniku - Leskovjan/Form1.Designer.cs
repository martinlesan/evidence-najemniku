namespace Evidence_najemniku___Leskovjan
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
            label2 = new Label();
            rodinatextBox = new TextBox();
            cislobytnumericUpDown = new NumericUpDown();
            nastehovat = new Button();
            vystehovat = new Button();
            zobrazit = new Button();
            zobrazitVse = new Button();
            label3 = new Label();
            najemtextBox = new TextBox();
            zobrazitrodinuanajem = new Button();
            zobrazitnajem = new Button();
            ((System.ComponentModel.ISupportInitialize)cislobytnumericUpDown).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(87, 32);
            label1.TabIndex = 0;
            label1.Text = "Rodina";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(12, 50);
            label2.Name = "label2";
            label2.Size = new Size(120, 32);
            label2.TabIndex = 1;
            label2.Text = "Číslo bytu";
            // 
            // rodinatextBox
            // 
            rodinatextBox.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point);
            rodinatextBox.Location = new Point(145, 5);
            rodinatextBox.Name = "rodinatextBox";
            rodinatextBox.Size = new Size(224, 39);
            rodinatextBox.TabIndex = 2;
            // 
            // cislobytnumericUpDown
            // 
            cislobytnumericUpDown.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point);
            cislobytnumericUpDown.Location = new Point(145, 50);
            cislobytnumericUpDown.Maximum = new decimal(new int[] { 12, 0, 0, 0 });
            cislobytnumericUpDown.Name = "cislobytnumericUpDown";
            cislobytnumericUpDown.Size = new Size(120, 39);
            cislobytnumericUpDown.TabIndex = 3;
            // 
            // nastehovat
            // 
            nastehovat.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point);
            nastehovat.Location = new Point(375, 5);
            nastehovat.Name = "nastehovat";
            nastehovat.Size = new Size(161, 39);
            nastehovat.TabIndex = 4;
            nastehovat.Text = "Nastěhovat";
            nastehovat.UseVisualStyleBackColor = true;
            nastehovat.Click += nastehovat_Click;
            // 
            // vystehovat
            // 
            vystehovat.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point);
            vystehovat.Location = new Point(375, 50);
            vystehovat.Name = "vystehovat";
            vystehovat.Size = new Size(161, 39);
            vystehovat.TabIndex = 5;
            vystehovat.Text = "Vystěhovat";
            vystehovat.UseVisualStyleBackColor = true;
            vystehovat.Click += vystehovat_Click;
            // 
            // zobrazit
            // 
            zobrazit.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point);
            zobrazit.Location = new Point(375, 95);
            zobrazit.Name = "zobrazit";
            zobrazit.Size = new Size(161, 39);
            zobrazit.TabIndex = 6;
            zobrazit.Text = "Zobrazit";
            zobrazit.UseVisualStyleBackColor = true;
            zobrazit.Click += zobrazit_Click;
            // 
            // zobrazitVse
            // 
            zobrazitVse.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point);
            zobrazitVse.Location = new Point(375, 140);
            zobrazitVse.Name = "zobrazitVse";
            zobrazitVse.Size = new Size(161, 39);
            zobrazitVse.TabIndex = 7;
            zobrazitVse.Text = "Zobrazit vše";
            zobrazitVse.UseVisualStyleBackColor = true;
            zobrazitVse.Click += zobrazitVse_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(12, 95);
            label3.Name = "label3";
            label3.Size = new Size(84, 32);
            label3.TabIndex = 8;
            label3.Text = "Nájem";
            // 
            // najemtextBox
            // 
            najemtextBox.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point);
            najemtextBox.Location = new Point(145, 95);
            najemtextBox.Name = "najemtextBox";
            najemtextBox.Size = new Size(224, 39);
            najemtextBox.TabIndex = 9;
            // 
            // zobrazitrodinuanajem
            // 
            zobrazitrodinuanajem.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point);
            zobrazitrodinuanajem.Location = new Point(12, 140);
            zobrazitrodinuanajem.Name = "zobrazitrodinuanajem";
            zobrazitrodinuanajem.Size = new Size(161, 112);
            zobrazitrodinuanajem.TabIndex = 10;
            zobrazitrodinuanajem.Text = "Zobrazit rodinu a nájem";
            zobrazitrodinuanajem.UseVisualStyleBackColor = true;
            zobrazitrodinuanajem.Click += zobrazitrodinuanajem_Click;
            // 
            // zobrazitnajem
            // 
            zobrazitnajem.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point);
            zobrazitnajem.Location = new Point(195, 140);
            zobrazitnajem.Name = "zobrazitnajem";
            zobrazitnajem.Size = new Size(161, 39);
            zobrazitnajem.TabIndex = 11;
            zobrazitnajem.Text = "Změň nájem";
            zobrazitnajem.UseVisualStyleBackColor = true;
            zobrazitnajem.Click += zobrazitnajem_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(547, 262);
            Controls.Add(zobrazitnajem);
            Controls.Add(zobrazitrodinuanajem);
            Controls.Add(najemtextBox);
            Controls.Add(label3);
            Controls.Add(zobrazitVse);
            Controls.Add(zobrazit);
            Controls.Add(vystehovat);
            Controls.Add(nastehovat);
            Controls.Add(cislobytnumericUpDown);
            Controls.Add(rodinatextBox);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)cislobytnumericUpDown).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox rodinatextBox;
        private NumericUpDown cislobytnumericUpDown;
        private Button nastehovat;
        private Button vystehovat;
        private Button zobrazit;
        private Button zobrazitVse;
        private Label label3;
        private TextBox najemtextBox;
        private Button zobrazitrodinuanajem;
        private Button zobrazitnajem;
    }
}