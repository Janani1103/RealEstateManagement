namespace RealEstateManagement
{
    partial class ClientForm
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
            saveButton = new Button();
            dataGridView = new DataGridView();
            addButton = new Button();
            addressRichTextBox = new RichTextBox();
            emailTextBox = new TextBox();
            phoneTextBox = new TextBox();
            nameTextBox = new TextBox();
            idTextBox = new TextBox();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
            SuspendLayout();
            // 
            // saveButton
            // 
            saveButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            saveButton.Location = new Point(751, 442);
            saveButton.Name = "saveButton";
            saveButton.Size = new Size(112, 34);
            saveButton.TabIndex = 28;
            saveButton.Text = "Save";
            saveButton.UseVisualStyleBackColor = true;
            saveButton.Click += saveButton_Click;
            // 
            // dataGridView
            // 
            dataGridView.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView.Location = new Point(336, 64);
            dataGridView.Name = "dataGridView";
            dataGridView.RowHeadersWidth = 62;
            dataGridView.Size = new Size(527, 333);
            dataGridView.TabIndex = 27;
            // 
            // addButton
            // 
            addButton.Location = new Point(173, 442);
            addButton.Name = "addButton";
            addButton.Size = new Size(112, 34);
            addButton.TabIndex = 26;
            addButton.Text = "Add";
            addButton.UseVisualStyleBackColor = true;
            addButton.Click += addButton_Click;
            // 
            // addressRichTextBox
            // 
            addressRichTextBox.Location = new Point(135, 293);
            addressRichTextBox.Name = "addressRichTextBox";
            addressRichTextBox.Size = new Size(150, 104);
            addressRichTextBox.TabIndex = 25;
            addressRichTextBox.Text = "";
            // 
            // emailTextBox
            // 
            emailTextBox.Location = new Point(135, 231);
            emailTextBox.Name = "emailTextBox";
            emailTextBox.Size = new Size(150, 31);
            emailTextBox.TabIndex = 24;
            // 
            // phoneTextBox
            // 
            phoneTextBox.Location = new Point(135, 175);
            phoneTextBox.Name = "phoneTextBox";
            phoneTextBox.Size = new Size(150, 31);
            phoneTextBox.TabIndex = 23;
            // 
            // nameTextBox
            // 
            nameTextBox.Location = new Point(135, 116);
            nameTextBox.Name = "nameTextBox";
            nameTextBox.Size = new Size(150, 31);
            nameTextBox.TabIndex = 22;
            // 
            // idTextBox
            // 
            idTextBox.Location = new Point(135, 64);
            idTextBox.Name = "idTextBox";
            idTextBox.Size = new Size(150, 31);
            idTextBox.TabIndex = 21;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(7, 293);
            label6.Name = "label6";
            label6.Size = new Size(77, 25);
            label6.TabIndex = 20;
            label6.Text = "Address";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(25, 234);
            label5.Name = "label5";
            label5.Size = new Size(54, 25);
            label5.TabIndex = 19;
            label5.Text = "Email";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(25, 178);
            label4.Name = "label4";
            label4.Size = new Size(62, 25);
            label4.TabIndex = 18;
            label4.Text = "Phone";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(25, 119);
            label3.Name = "label3";
            label3.Size = new Size(59, 25);
            label3.TabIndex = 17;
            label3.Text = "Name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(54, 67);
            label2.Name = "label2";
            label2.Size = new Size(30, 25);
            label2.TabIndex = 16;
            label2.Text = "ID";
            // 
            // label1
            // 
            label1.Dock = DockStyle.Top;
            label1.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(896, 59);
            label1.TabIndex = 15;
            label1.Text = "Clients";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // ClientForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Linen;
            ClientSize = new Size(896, 510);
            Controls.Add(saveButton);
            Controls.Add(dataGridView);
            Controls.Add(addButton);
            Controls.Add(addressRichTextBox);
            Controls.Add(emailTextBox);
            Controls.Add(phoneTextBox);
            Controls.Add(nameTextBox);
            Controls.Add(idTextBox);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "ClientForm";
            Text = "ClientForm";
            Load += ClientForm_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button saveButton;
        private DataGridView dataGridView;
        private Button addButton;
        private RichTextBox addressRichTextBox;
        private TextBox emailTextBox;
        private TextBox phoneTextBox;
        private TextBox nameTextBox;
        private TextBox idTextBox;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
    }
}