namespace RealEstateManagement
{
    partial class PropertyForm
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            idTextBox = new TextBox();
            sizeNumBox = new NumericUpDown();
            ownerTextBox = new TextBox();
            priceNumBox = new NumericUpDown();
            addressRichTextBox = new RichTextBox();
            typeComboBox = new ComboBox();
            addButton = new Button();
            saveButton = new Button();
            dataGridView = new DataGridView();
            searchButton = new Button();
            ((System.ComponentModel.ISupportInitialize)sizeNumBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)priceNumBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Dock = DockStyle.Top;
            label1.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(1083, 59);
            label1.TabIndex = 1;
            label1.Text = "Properties";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(76, 99);
            label2.Name = "label2";
            label2.Size = new Size(30, 25);
            label2.TabIndex = 3;
            label2.Text = "ID";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(57, 160);
            label3.Name = "label3";
            label3.Size = new Size(49, 25);
            label3.TabIndex = 4;
            label3.Text = "Type";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(57, 222);
            label4.Name = "label4";
            label4.Size = new Size(43, 25);
            label4.TabIndex = 5;
            label4.Text = "Size";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(42, 281);
            label5.Name = "label5";
            label5.Size = new Size(64, 25);
            label5.TabIndex = 6;
            label5.Text = "Owner";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(51, 336);
            label6.Name = "label6";
            label6.Size = new Size(49, 25);
            label6.TabIndex = 7;
            label6.Text = "Price";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(29, 399);
            label7.Name = "label7";
            label7.Size = new Size(77, 25);
            label7.TabIndex = 8;
            label7.Text = "Address";
            // 
            // idTextBox
            // 
            idTextBox.Location = new Point(144, 96);
            idTextBox.Name = "idTextBox";
            idTextBox.Size = new Size(270, 31);
            idTextBox.TabIndex = 9;
            // 
            // sizeNumBox
            // 
            sizeNumBox.Location = new Point(144, 222);
            sizeNumBox.Maximum = new decimal(new int[] { 1410065408, 2, 0, 0 });
            sizeNumBox.Name = "sizeNumBox";
            sizeNumBox.Size = new Size(270, 31);
            sizeNumBox.TabIndex = 10;
            // 
            // ownerTextBox
            // 
            ownerTextBox.Location = new Point(144, 278);
            ownerTextBox.Name = "ownerTextBox";
            ownerTextBox.Size = new Size(142, 31);
            ownerTextBox.TabIndex = 11;
            // 
            // priceNumBox
            // 
            priceNumBox.Location = new Point(144, 334);
            priceNumBox.Maximum = new decimal(new int[] { 1410065408, 2, 0, 0 });
            priceNumBox.Name = "priceNumBox";
            priceNumBox.Size = new Size(270, 31);
            priceNumBox.TabIndex = 12;
            // 
            // addressRichTextBox
            // 
            addressRichTextBox.Location = new Point(144, 396);
            addressRichTextBox.Name = "addressRichTextBox";
            addressRichTextBox.Size = new Size(270, 144);
            addressRichTextBox.TabIndex = 13;
            addressRichTextBox.Text = "";
            // 
            // typeComboBox
            // 
            typeComboBox.FormattingEnabled = true;
            typeComboBox.Items.AddRange(new object[] { "Residential", "Commercial", "Industrial", "Land" });
            typeComboBox.Location = new Point(144, 157);
            typeComboBox.Name = "typeComboBox";
            typeComboBox.Size = new Size(270, 33);
            typeComboBox.TabIndex = 14;
            // 
            // addButton
            // 
            addButton.Location = new Point(459, 506);
            addButton.Name = "addButton";
            addButton.Size = new Size(112, 34);
            addButton.TabIndex = 15;
            addButton.Text = "Add";
            addButton.UseVisualStyleBackColor = true;
            addButton.Click += addButton_Click;
            // 
            // saveButton
            // 
            saveButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            saveButton.Location = new Point(928, 506);
            saveButton.Name = "saveButton";
            saveButton.Size = new Size(112, 34);
            saveButton.TabIndex = 16;
            saveButton.Text = "Save";
            saveButton.UseVisualStyleBackColor = true;
            saveButton.Click += saveButton_Click;
            // 
            // dataGridView
            // 
            dataGridView.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView.Location = new Point(459, 96);
            dataGridView.Name = "dataGridView";
            dataGridView.RowHeadersWidth = 62;
            dataGridView.Size = new Size(581, 383);
            dataGridView.TabIndex = 17;
            // 
            // searchButton
            // 
            searchButton.Location = new Point(302, 276);
            searchButton.Name = "searchButton";
            searchButton.Size = new Size(112, 34);
            searchButton.TabIndex = 18;
            searchButton.Text = "Search";
            searchButton.UseVisualStyleBackColor = true;
            searchButton.Click += searchButton_Click;
            // 
            // PropertyForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Linen;
            ClientSize = new Size(1083, 589);
            Controls.Add(searchButton);
            Controls.Add(dataGridView);
            Controls.Add(saveButton);
            Controls.Add(addButton);
            Controls.Add(typeComboBox);
            Controls.Add(addressRichTextBox);
            Controls.Add(priceNumBox);
            Controls.Add(ownerTextBox);
            Controls.Add(sizeNumBox);
            Controls.Add(idTextBox);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "PropertyForm";
            Text = "PropertyForm";
            Load += PropertyForm_Load;
            ((System.ComponentModel.ISupportInitialize)sizeNumBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)priceNumBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private TextBox idTextBox;
        private NumericUpDown sizeNumBox;
        private TextBox ownerTextBox;
        private NumericUpDown priceNumBox;
        private RichTextBox addressRichTextBox;
        private ComboBox typeComboBox;
        private Button addButton;
        private Button saveButton;
        private DataGridView dataGridView;
        private Button searchButton;
    }
}