namespace lab2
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
            lblSumResult = new Label();
            btnCalculateSum = new Button();
            txtArrayInput = new TextBox();
            label1 = new Label();
            groupBox2 = new GroupBox();
            txtExponent = new TextBox();
            btnCalculatePower = new Button();
            label3 = new Label();
            lblPowerResult = new Label();
            txtBase = new TextBox();
            label2 = new Label();
            groupBox3 = new GroupBox();
            btnFindFibonacci = new Button();
            lblFibonacciResult = new Label();
            txtFibonacciInput = new TextBox();
            label8 = new Label();
            groupBox4 = new GroupBox();
            btnCalculateFactorial = new Button();
            txtFactorialInput = new TextBox();
            label9 = new Label();
            lblResult = new Label();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            groupBox4.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(lblSumResult);
            groupBox1.Controls.Add(btnCalculateSum);
            groupBox1.Controls.Add(txtArrayInput);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(305, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(281, 349);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Task 2 - Sum of Array Elements using Recursion";
            // 
            // lblSumResult
            // 
            lblSumResult.AutoSize = true;
            lblSumResult.Location = new Point(75, 282);
            lblSumResult.Name = "lblSumResult";
            lblSumResult.Size = new Size(132, 20);
            lblSumResult.TabIndex = 3;
            lblSumResult.Text = "[Total Sum: Result]";
            // 
            // btnCalculateSum
            // 
            btnCalculateSum.Location = new Point(58, 201);
            btnCalculateSum.Name = "btnCalculateSum";
            btnCalculateSum.Size = new Size(161, 29);
            btnCalculateSum.TabIndex = 2;
            btnCalculateSum.Text = "Calculate Sum";
            btnCalculateSum.UseVisualStyleBackColor = true;
            btnCalculateSum.Click += btnCalculateSum_Click;
            // 
            // txtArrayInput
            // 
            txtArrayInput.Location = new Point(22, 84);
            txtArrayInput.Name = "txtArrayInput";
            txtArrayInput.PlaceholderText = "e.g., 10, 5, 20, 3";
            txtArrayInput.Size = new Size(236, 27);
            txtArrayInput.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F);
            label1.Location = new Point(22, 62);
            label1.Name = "label1";
            label1.Size = new Size(240, 20);
            label1.TabIndex = 0;
            label1.Text = "Input numbers (comma-separated)";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(txtExponent);
            groupBox2.Controls.Add(btnCalculatePower);
            groupBox2.Controls.Add(label3);
            groupBox2.Controls.Add(lblPowerResult);
            groupBox2.Controls.Add(txtBase);
            groupBox2.Controls.Add(label2);
            groupBox2.Location = new Point(305, 367);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(281, 349);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Task 3.2 - Recursive Power Calculation";
            // 
            // txtExponent
            // 
            txtExponent.Location = new Point(21, 135);
            txtExponent.Name = "txtExponent";
            txtExponent.PlaceholderText = "n";
            txtExponent.Size = new Size(237, 27);
            txtExponent.TabIndex = 1;
            // 
            // btnCalculatePower
            // 
            btnCalculatePower.Location = new Point(58, 201);
            btnCalculatePower.Name = "btnCalculatePower";
            btnCalculatePower.Size = new Size(161, 29);
            btnCalculatePower.TabIndex = 2;
            btnCalculatePower.Text = "Calculate x^n";
            btnCalculatePower.UseVisualStyleBackColor = true;
            btnCalculatePower.Click += btnCalculatePower_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(21, 111);
            label3.Name = "label3";
            label3.Size = new Size(134, 20);
            label3.TabIndex = 0;
            label3.Text = "Enter Exponent (n):";
            // 
            // lblPowerResult
            // 
            lblPowerResult.AutoSize = true;
            lblPowerResult.Location = new Point(83, 285);
            lblPowerResult.Name = "lblPowerResult";
            lblPowerResult.Size = new Size(106, 20);
            lblPowerResult.TabIndex = 0;
            lblPowerResult.Text = "[Result of x^n]";
            // 
            // txtBase
            // 
            txtBase.Location = new Point(21, 66);
            txtBase.Name = "txtBase";
            txtBase.PlaceholderText = "x";
            txtBase.Size = new Size(237, 27);
            txtBase.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(21, 42);
            label2.Name = "label2";
            label2.Size = new Size(102, 20);
            label2.TabIndex = 0;
            label2.Text = "Enter Base (x):";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(btnFindFibonacci);
            groupBox3.Controls.Add(lblFibonacciResult);
            groupBox3.Controls.Add(txtFibonacciInput);
            groupBox3.Controls.Add(label8);
            groupBox3.Location = new Point(12, 367);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(281, 349);
            groupBox3.TabIndex = 1;
            groupBox3.TabStop = false;
            groupBox3.Text = "Task 3.1 - Fibonacci Sequence";
            // 
            // btnFindFibonacci
            // 
            btnFindFibonacci.Location = new Point(58, 201);
            btnFindFibonacci.Name = "btnFindFibonacci";
            btnFindFibonacci.Size = new Size(161, 29);
            btnFindFibonacci.TabIndex = 2;
            btnFindFibonacci.Text = "Find nth Fibonacci";
            btnFindFibonacci.UseVisualStyleBackColor = true;
            btnFindFibonacci.Click += btnFindFibonacci_Click;
            // 
            // lblFibonacciResult
            // 
            lblFibonacciResult.AutoSize = true;
            lblFibonacciResult.Location = new Point(58, 284);
            lblFibonacciResult.Name = "lblFibonacciResult";
            lblFibonacciResult.Size = new Size(151, 20);
            lblFibonacciResult.TabIndex = 0;
            lblFibonacciResult.Text = "[nth Fibonacci Result]";
            // 
            // txtFibonacciInput
            // 
            txtFibonacciInput.Location = new Point(21, 66);
            txtFibonacciInput.Name = "txtFibonacciInput";
            txtFibonacciInput.PlaceholderText = "n";
            txtFibonacciInput.Size = new Size(237, 27);
            txtFibonacciInput.TabIndex = 1;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(21, 42);
            label8.Name = "label8";
            label8.Size = new Size(125, 20);
            label8.TabIndex = 0;
            label8.Text = "Enter a number n:";
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(btnCalculateFactorial);
            groupBox4.Controls.Add(txtFactorialInput);
            groupBox4.Controls.Add(label9);
            groupBox4.Controls.Add(lblResult);
            groupBox4.Location = new Point(12, 12);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(281, 349);
            groupBox4.TabIndex = 0;
            groupBox4.TabStop = false;
            groupBox4.Text = "Task 1 - Recursive Factorial Implementation";
            // 
            // btnCalculateFactorial
            // 
            btnCalculateFactorial.Location = new Point(58, 201);
            btnCalculateFactorial.Name = "btnCalculateFactorial";
            btnCalculateFactorial.Size = new Size(161, 29);
            btnCalculateFactorial.TabIndex = 2;
            btnCalculateFactorial.Text = "Calculate Factorial";
            btnCalculateFactorial.UseVisualStyleBackColor = true;
            btnCalculateFactorial.Click += btnCalculateFactorial_Click;
            // 
            // txtFactorialInput
            // 
            txtFactorialInput.Location = new Point(22, 84);
            txtFactorialInput.Name = "txtFactorialInput";
            txtFactorialInput.Size = new Size(236, 27);
            txtFactorialInput.TabIndex = 1;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 8F);
            label9.Location = new Point(22, 62);
            label9.Name = "label9";
            label9.Size = new Size(188, 19);
            label9.TabIndex = 0;
            label9.Text = "Enter a non-negative integer:";
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Location = new Point(76, 282);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(119, 20);
            lblResult.TabIndex = 0;
            lblResult.Text = "[Factorial Result]";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(598, 772);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox4);
            Controls.Add(groupBox1);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Task1-3";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Label label1;
        private TextBox txtArrayInput;
        private Button btnCalculateSum;
        private GroupBox groupBox2;
        private Label label2;
        private TextBox txtBase;
        private TextBox txtExponent;
        private Label label3;
        private Button btnCalculatePower;
        private Label lblPowerResult;
        private GroupBox groupBox3;
        private Button btnFindFibonacci;
        private Label lblFibonacciResult;
        private TextBox txtFibonacciInput;
        private Label label8;
        private GroupBox groupBox4;
        private Button btnCalculateFactorial;
        private TextBox txtFactorialInput;
        private Label label9;
        private Label lblResult;
        private Label lblSumResult;
    }
}
