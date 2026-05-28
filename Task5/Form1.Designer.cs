namespace CustomDescendingOrder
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
            groupBox1 = new GroupBox();
            label1 = new Label();
            txtInput = new TextBox();
            listBoxResults1 = new ListBox();
            listBoxResults2 = new ListBox();
            groupBox2 = new GroupBox();
            label2 = new Label();
            btnSort = new Button();
            btnClear = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(txtInput);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(454, 125);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Array Input";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 36);
            label1.Name = "label1";
            label1.Size = new Size(226, 20);
            label1.TabIndex = 1;
            label1.Text = "Enter comma-separated integers";
            // 
            // txtInput
            // 
            txtInput.ForeColor = SystemColors.InactiveCaptionText;
            txtInput.Location = new Point(6, 64);
            txtInput.Name = "txtInput";
            txtInput.PlaceholderText = "e.g., 1, 3, 5, 7, 9";
            txtInput.Size = new Size(439, 27);
            txtInput.TabIndex = 0;
            txtInput.TabStop = false;
            // 
            // listBoxResults1
            // 
            listBoxResults1.FormattingEnabled = true;
            listBoxResults1.Location = new Point(5, 61);
            listBoxResults1.Name = "listBoxResults1";
            listBoxResults1.Size = new Size(207, 144);
            listBoxResults1.TabIndex = 1;
            // 
            // listBoxResults2
            // 
            listBoxResults2.FormattingEnabled = true;
            listBoxResults2.Location = new Point(237, 61);
            listBoxResults2.Name = "listBoxResults2";
            listBoxResults2.Size = new Size(207, 144);
            listBoxResults2.TabIndex = 1;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(label2);
            groupBox2.Controls.Add(listBoxResults1);
            groupBox2.Controls.Add(listBoxResults2);
            groupBox2.Location = new Point(13, 198);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(454, 224);
            groupBox2.TabIndex = 2;
            groupBox2.TabStop = false;
            groupBox2.Text = "Output ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 36);
            label2.Name = "label2";
            label2.Size = new Size(62, 20);
            label2.TabIndex = 2;
            label2.Text = "Original";
            label2.Click += label2_Click;
            // 
            // btnSort
            // 
            btnSort.BackColor = Color.FromArgb(0, 192, 0);
            btnSort.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSort.ForeColor = SystemColors.ButtonHighlight;
            btnSort.Location = new Point(171, 143);
            btnSort.Name = "btnSort";
            btnSort.Size = new Size(137, 49);
            btnSort.TabIndex = 3;
            btnSort.Text = "SORT";
            btnSort.UseVisualStyleBackColor = false;
            btnSort.Click += btnSort_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.Red;
            btnClear.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClear.ForeColor = Color.White;
            btnClear.Location = new Point(171, 427);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(137, 49);
            btnClear.TabIndex = 3;
            btnClear.Text = "CLEAR";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(479, 488);
            Controls.Add(btnClear);
            Controls.Add(btnSort);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Task 5 - Custom Descending Order";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Label label1;
        private TextBox txtInput;
        private ListBox listBoxResults1;
        private ListBox listBoxResults2;
        private GroupBox groupBox2;
        private Label label2;
        private Button btnSort;
        private Button btnClear;
    }
}
