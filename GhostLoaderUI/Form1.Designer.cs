namespace GhostLoaderUI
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
            txtSearch = new TextBox();
            btnRefresh = new Button();
            lstProcesses = new ListBox();
            btnInject = new Button();
            btnRestore = new Button();
            lblAuthor = new Label();
            SuspendLayout();
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(22, 22);
            txtSearch.Margin = new Padding(6);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(346, 34);
            txtSearch.TabIndex = 0;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(383, 22);
            btnRefresh.Margin = new Padding(6);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(139, 43);
            btnRefresh.TabIndex = 1;
            btnRefresh.Text = "刷新列表";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // lstProcesses
            // 
            lstProcesses.FormattingEnabled = true;
            lstProcesses.Location = new Point(22, 77);
            lstProcesses.Margin = new Padding(6);
            lstProcesses.Name = "lstProcesses";
            lstProcesses.Size = new Size(496, 592);
            lstProcesses.TabIndex = 2;
            // 
            // btnInject
            // 
            btnInject.Location = new Point(22, 681);
            btnInject.Margin = new Padding(6);
            btnInject.Name = "btnInject";
            btnInject.Size = new Size(240, 82);
            btnInject.TabIndex = 3;
            btnInject.Text = "⚡ 开启隐身";
            btnInject.UseVisualStyleBackColor = true;
            btnInject.Click += btnInject_Click;
            // 
            // btnRestore
            // 
            btnRestore.Location = new Point(282, 681);
            btnRestore.Margin = new Padding(6);
            btnRestore.Name = "btnRestore";
            btnRestore.Size = new Size(240, 82);
            btnRestore.TabIndex = 4;
            btnRestore.Text = "\U0001f6d1 关闭隐身";
            btnRestore.UseVisualStyleBackColor = true;
            btnRestore.Click += btnRestore_Click;
            // 
            // lblAuthor
            // 
            lblAuthor.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            lblAuthor.AutoSize = true;
            lblAuthor.Font = new Font("Segoe Script", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblAuthor.ForeColor = Color.FromArgb(150, 150, 150);
            lblAuthor.Location = new Point(426, 773);
            lblAuthor.Name = "lblAuthor";
            lblAuthor.Size = new Size(107, 46);
            lblAuthor.TabIndex = 5;
            lblAuthor.Text = "scliyu";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(545, 812);
            Controls.Add(lblAuthor);
            Controls.Add(btnRestore);
            Controls.Add(btnInject);
            Controls.Add(lstProcesses);
            Controls.Add(btnRefresh);
            Controls.Add(txtSearch);
            Margin = new Padding(6);
            Name = "Form1";
            Text = "NSS2026";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.ListBox lstProcesses;
        private System.Windows.Forms.Button btnInject;
        private System.Windows.Forms.Button btnRestore;
        private System.Windows.Forms.Label lblAuthor;
    }
}
