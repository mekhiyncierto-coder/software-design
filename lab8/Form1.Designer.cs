namespace lab8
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
            txtISBN = new TextBox();
            txtAuthorQuery = new TextBox();
            txtBookDetails = new TextBox();
            listBoxResults = new ListBox();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            label1 = new Label();
            Author = new Label();
            label3 = new Label();
            SuspendLayout();
            // 
            // txtISBN
            // 
            txtISBN.Location = new Point(28, 37);
            txtISBN.Name = "txtISBN";
            txtISBN.Size = new Size(99, 23);
            txtISBN.TabIndex = 0;
            // 
            // txtAuthorQuery
            // 
            txtAuthorQuery.Location = new Point(133, 37);
            txtAuthorQuery.Name = "txtAuthorQuery";
            txtAuthorQuery.Size = new Size(202, 23);
            txtAuthorQuery.TabIndex = 1;
            txtAuthorQuery.TextChanged += txtAuthorQuery_TextChanged;
            // 
            // txtBookDetails
            // 
            txtBookDetails.Location = new Point(341, 37);
            txtBookDetails.Multiline = true;
            txtBookDetails.Name = "txtBookDetails";
            txtBookDetails.Size = new Size(235, 23);
            txtBookDetails.TabIndex = 2;
            // 
            // listBoxResults
            // 
            listBoxResults.FormattingEnabled = true;
            listBoxResults.ItemHeight = 15;
            listBoxResults.Location = new Point(28, 132);
            listBoxResults.Name = "listBoxResults";
            listBoxResults.Size = new Size(743, 259);
            listBoxResults.TabIndex = 3;
            // 
            // button1
            // 
            button1.Location = new Point(28, 95);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 4;
            button1.Text = "Fetch";
            button1.UseVisualStyleBackColor = true;
            button1.Click += btnFetchBook_Click;
            // 
            // button2
            // 
            button2.Location = new Point(28, 66);
            button2.Name = "button2";
            button2.Size = new Size(75, 23);
            button2.TabIndex = 5;
            button2.Text = "Search";
            button2.UseVisualStyleBackColor = true;
            button2.Click += btnSearchAuthor_Click;
            // 
            // button3
            // 
            button3.Location = new Point(696, 397);
            button3.Name = "button3";
            button3.Size = new Size(75, 23);
            button3.TabIndex = 6;
            button3.Text = "Next";
            button3.UseVisualStyleBackColor = true;
            button3.Click += btnNextPage_Click;
            // 
            // button4
            // 
            button4.Location = new Point(28, 397);
            button4.Name = "button4";
            button4.Size = new Size(75, 23);
            button4.TabIndex = 7;
            button4.Text = "Previous";
            button4.UseVisualStyleBackColor = true;
            button4.Click += btnPrevPage_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(28, 19);
            label1.Name = "label1";
            label1.Size = new Size(32, 15);
            label1.TabIndex = 8;
            label1.Text = "ISBN";
            // 
            // Author
            // 
            Author.AutoSize = true;
            Author.Location = new Point(133, 19);
            Author.Name = "Author";
            Author.Size = new Size(44, 15);
            Author.TabIndex = 9;
            Author.Text = "Author";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(341, 19);
            label3.Name = "label3";
            label3.Size = new Size(72, 15);
            label3.TabIndex = 10;
            label3.Text = "Book Details";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label3);
            Controls.Add(Author);
            Controls.Add(label1);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(listBoxResults);
            Controls.Add(txtBookDetails);
            Controls.Add(txtAuthorQuery);
            Controls.Add(txtISBN);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtISBN;
        private TextBox txtAuthorQuery;
        private TextBox txtBookDetails;
        private ListBox listBoxResults;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Label label1;
        private Label Author;
        private Label label3;
    }
}