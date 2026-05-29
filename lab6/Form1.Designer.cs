namespace lab6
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
            txtAuthorName = new TextBox();
            txtBookTitle = new TextBox();
            label1 = new Label();
            label2 = new Label();
            btnAddBook = new Button();
            txtBookID = new TextBox();
            label3 = new Label();
            groupBox1 = new GroupBox();
            groupBox2 = new GroupBox();
            label5 = new Label();
            label4 = new Label();
            txtNewAuthorName = new TextBox();
            txtNewBookTitle = new TextBox();
            btnUpdateBook = new Button();
            groupBox3 = new GroupBox();
            progressBar1 = new ProgressBar();
            label7 = new Label();
            btnFetchWithProgress = new Button();
            txtSearchTitle = new TextBox();
            btnFetchBooks = new Button();
            btnSearch = new Button();
            listBoxBooks = new ListBox();
            groupBox4 = new GroupBox();
            label6 = new Label();
            txtDeleteBookID = new TextBox();
            btnDeleteBook = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            groupBox4.SuspendLayout();
            SuspendLayout();
            // 
            // txtAuthorName
            // 
            txtAuthorName.Location = new Point(132, 27);
            txtAuthorName.Name = "txtAuthorName";
            txtAuthorName.Size = new Size(170, 27);
            txtAuthorName.TabIndex = 0;
            // 
            // txtBookTitle
            // 
            txtBookTitle.Location = new Point(132, 70);
            txtBookTitle.Name = "txtBookTitle";
            txtBookTitle.Size = new Size(170, 27);
            txtBookTitle.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(14, 30);
            label1.Name = "label1";
            label1.Size = new Size(98, 20);
            label1.TabIndex = 3;
            label1.Text = "Author Name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(14, 73);
            label2.Name = "label2";
            label2.Size = new Size(76, 20);
            label2.TabIndex = 4;
            label2.Text = "Book Title";
            // 
            // btnAddBook
            // 
            btnAddBook.Location = new Point(106, 156);
            btnAddBook.Name = "btnAddBook";
            btnAddBook.Size = new Size(94, 29);
            btnAddBook.TabIndex = 5;
            btnAddBook.Text = "Add Book";
            btnAddBook.UseVisualStyleBackColor = true;
            btnAddBook.Click += btnAddBook_Click;
            // 
            // txtBookID
            // 
            txtBookID.Location = new Point(132, 31);
            txtBookID.Name = "txtBookID";
            txtBookID.Size = new Size(170, 27);
            txtBookID.TabIndex = 0;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(14, 38);
            label3.Name = "label3";
            label3.Size = new Size(62, 20);
            label3.TabIndex = 4;
            label3.Text = "Book ID";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtBookTitle);
            groupBox1.Controls.Add(txtAuthorName);
            groupBox1.Controls.Add(btnAddBook);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(label2);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(321, 209);
            groupBox1.TabIndex = 7;
            groupBox1.TabStop = false;
            groupBox1.Text = "Create";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(label3);
            groupBox2.Controls.Add(txtNewAuthorName);
            groupBox2.Controls.Add(txtNewBookTitle);
            groupBox2.Controls.Add(txtBookID);
            groupBox2.Controls.Add(btnUpdateBook);
            groupBox2.Location = new Point(12, 227);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(321, 336);
            groupBox2.TabIndex = 8;
            groupBox2.TabStop = false;
            groupBox2.Text = "Update";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(14, 116);
            label5.Name = "label5";
            label5.Size = new Size(88, 20);
            label5.TabIndex = 4;
            label5.Text = "New Author";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(14, 79);
            label4.Name = "label4";
            label4.Size = new Size(72, 20);
            label4.TabIndex = 4;
            label4.Text = "New Title";
            // 
            // txtNewAuthorName
            // 
            txtNewAuthorName.Location = new Point(132, 113);
            txtNewAuthorName.Name = "txtNewAuthorName";
            txtNewAuthorName.Size = new Size(170, 27);
            txtNewAuthorName.TabIndex = 0;
            // 
            // txtNewBookTitle
            // 
            txtNewBookTitle.Location = new Point(132, 72);
            txtNewBookTitle.Name = "txtNewBookTitle";
            txtNewBookTitle.Size = new Size(170, 27);
            txtNewBookTitle.TabIndex = 0;
            // 
            // btnUpdateBook
            // 
            btnUpdateBook.Location = new Point(106, 211);
            btnUpdateBook.Name = "btnUpdateBook";
            btnUpdateBook.Size = new Size(94, 29);
            btnUpdateBook.TabIndex = 5;
            btnUpdateBook.Text = "Update Book";
            btnUpdateBook.UseVisualStyleBackColor = true;
            btnUpdateBook.Click += btnUpdateBook_Click;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(progressBar1);
            groupBox3.Controls.Add(label7);
            groupBox3.Controls.Add(btnFetchWithProgress);
            groupBox3.Controls.Add(txtSearchTitle);
            groupBox3.Controls.Add(btnFetchBooks);
            groupBox3.Controls.Add(btnSearch);
            groupBox3.Controls.Add(listBoxBooks);
            groupBox3.Location = new Point(339, 130);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(321, 433);
            groupBox3.TabIndex = 9;
            groupBox3.TabStop = false;
            groupBox3.Text = "Search and Fetch";
            // 
            // progressBar1
            // 
            progressBar1.Location = new Point(96, 361);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(125, 29);
            progressBar1.TabIndex = 2;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(26, 36);
            label7.Name = "label7";
            label7.Size = new Size(38, 20);
            label7.TabIndex = 3;
            label7.Text = "Title";
            // 
            // btnFetchWithProgress
            // 
            btnFetchWithProgress.Location = new Point(68, 326);
            btnFetchWithProgress.Name = "btnFetchWithProgress";
            btnFetchWithProgress.Size = new Size(176, 29);
            btnFetchWithProgress.TabIndex = 1;
            btnFetchWithProgress.Text = "Fetch with Progress";
            btnFetchWithProgress.UseVisualStyleBackColor = true;
            btnFetchWithProgress.Click += btnFetchWithProgress_Click;
            // 
            // txtSearchTitle
            // 
            txtSearchTitle.Location = new Point(133, 33);
            txtSearchTitle.Name = "txtSearchTitle";
            txtSearchTitle.Size = new Size(170, 27);
            txtSearchTitle.TabIndex = 0;
            // 
            // btnFetchBooks
            // 
            btnFetchBooks.Location = new Point(99, 263);
            btnFetchBooks.Name = "btnFetchBooks";
            btnFetchBooks.Size = new Size(111, 29);
            btnFetchBooks.TabIndex = 1;
            btnFetchBooks.Text = "Fetch Books";
            btnFetchBooks.UseVisualStyleBackColor = true;
            btnFetchBooks.Click += btnFetchBooks_Click;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(116, 78);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(94, 29);
            btnSearch.TabIndex = 5;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // listBoxBooks
            // 
            listBoxBooks.FormattingEnabled = true;
            listBoxBooks.Location = new Point(26, 113);
            listBoxBooks.Name = "listBoxBooks";
            listBoxBooks.Size = new Size(277, 144);
            listBoxBooks.TabIndex = 0;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(label6);
            groupBox4.Controls.Add(txtDeleteBookID);
            groupBox4.Controls.Add(btnDeleteBook);
            groupBox4.Location = new Point(339, 12);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(321, 112);
            groupBox4.TabIndex = 10;
            groupBox4.TabStop = false;
            groupBox4.Text = "Delete";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(26, 30);
            label6.Name = "label6";
            label6.Size = new Size(62, 20);
            label6.TabIndex = 3;
            label6.Text = "Book ID";
            // 
            // txtDeleteBookID
            // 
            txtDeleteBookID.Location = new Point(133, 23);
            txtDeleteBookID.Name = "txtDeleteBookID";
            txtDeleteBookID.Size = new Size(170, 27);
            txtDeleteBookID.TabIndex = 0;
            // 
            // btnDeleteBook
            // 
            btnDeleteBook.Location = new Point(116, 70);
            btnDeleteBook.Name = "btnDeleteBook";
            btnDeleteBook.Size = new Size(94, 29);
            btnDeleteBook.TabIndex = 5;
            btnDeleteBook.Text = "Delete Book";
            btnDeleteBook.UseVisualStyleBackColor = true;
            btnDeleteBook.Click += btnDeleteBook_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(672, 570);
            Controls.Add(groupBox4);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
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

        private TextBox txtAuthorName;
        private TextBox txtBookTitle;
        private Label label1;
        private Label label2;
        private Button btnAddBook;
        private TextBox txtBookID;
        private Label label3;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private GroupBox groupBox4;
        private Button btnUpdateBook;
        private Label label5;
        private Label label4;
        private TextBox txtNewAuthorName;
        private TextBox txtNewBookTitle;
        private Label label6;
        private TextBox txtDeleteBookID;
        private Button btnDeleteBook;
        private Label label7;
        private TextBox txtSearchTitle;
        private Button btnSearch;
        private Button btnFetchBooks;
        private ListBox listBoxBooks;
        private ProgressBar progressBar1;
        private Button btnFetchWithProgress;
    }
}
