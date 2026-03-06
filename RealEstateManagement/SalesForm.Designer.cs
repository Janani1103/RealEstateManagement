namespace RealEstateManagement
{
    partial class SalesForm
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
            saleIdTextBox = new TextBox();
            propertyIdTextBox = new TextBox();
            clientIdTextBox = new TextBox();
            sellingPriceNumBox = new NumericUpDown();
            dateTimePicker = new DateTimePicker();
            searchPropertyButton = new Button();
            searchClientButton = new Button();
            dataGridView = new DataGridView();
            addButton = new Button();
            saveButton = new Button();
            ((System.ComponentModel.ISupportInitialize)sellingPriceNumBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(33, 106);
            label1.Name = "label1";
            label1.Size = new Size(67, 25);
            label1.TabIndex = 0;
            label1.Text = "Sale ID";
            // 
            // label2
            // 
            label2.Dock = DockStyle.Top;
            label2.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(0, 0);
            label2.Name = "label2";
            label2.Size = new Size(953, 59);
            label2.TabIndex = 2;
            label2.Text = "Sales";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(33, 203);
            label3.Name = "label3";
            label3.Size = new Size(103, 25);
            label3.TabIndex = 3;
            label3.Text = "Property ID";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(33, 296);
            label4.Name = "label4";
            label4.Size = new Size(79, 25);
            label4.TabIndex = 4;
            label4.Text = "Client ID";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(798, 170);
            label5.Name = "label5";
            label5.Size = new Size(106, 25);
            label5.TabIndex = 5;
            label5.Text = "Selling Price";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(855, 59);
            label6.Name = "label6";
            label6.Size = new Size(49, 25);
            label6.TabIndex = 6;
            label6.Text = "Date";
            // 
            // saleIdTextBox
            // 
            saleIdTextBox.Location = new Point(152, 103);
            saleIdTextBox.Name = "saleIdTextBox";
            saleIdTextBox.Size = new Size(180, 31);
            saleIdTextBox.TabIndex = 7;
            // 
            // propertyIdTextBox
            // 
            propertyIdTextBox.Location = new Point(152, 198);
            propertyIdTextBox.Name = "propertyIdTextBox";
            propertyIdTextBox.Size = new Size(180, 31);
            propertyIdTextBox.TabIndex = 8;
            // 
            // clientIdTextBox
            // 
            clientIdTextBox.Location = new Point(152, 290);
            clientIdTextBox.Name = "clientIdTextBox";
            clientIdTextBox.Size = new Size(180, 31);
            clientIdTextBox.TabIndex = 9;
            // 
            // sellingPriceNumBox
            // 
            sellingPriceNumBox.Location = new Point(724, 203);
            sellingPriceNumBox.Name = "sellingPriceNumBox";
            sellingPriceNumBox.Size = new Size(180, 31);
            sellingPriceNumBox.TabIndex = 10;
            // 
            // dateTimePicker
            // 
            dateTimePicker.Location = new Point(534, 103);
            dateTimePicker.Name = "dateTimePicker";
            dateTimePicker.Size = new Size(370, 31);
            dateTimePicker.TabIndex = 11;
            // 
            // searchPropertyButton
            // 
            searchPropertyButton.Location = new Point(359, 198);
            searchPropertyButton.Name = "searchPropertyButton";
            searchPropertyButton.Size = new Size(163, 34);
            searchPropertyButton.TabIndex = 12;
            searchPropertyButton.Text = "Search Property";
            searchPropertyButton.UseVisualStyleBackColor = true;
            searchPropertyButton.Click += searchPropertyButton_Click;
            // 
            // searchClientButton
            // 
            searchClientButton.Location = new Point(359, 288);
            searchClientButton.Name = "searchClientButton";
            searchClientButton.Size = new Size(163, 34);
            searchClientButton.TabIndex = 13;
            searchClientButton.Text = "Search Client";
            searchClientButton.UseVisualStyleBackColor = true;
            searchClientButton.Click += searchClientButton_Click;
            // 
            // dataGridView
            // 
            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView.Location = new Point(29, 358);
            dataGridView.Name = "dataGridView";
            dataGridView.RowHeadersWidth = 62;
            dataGridView.Size = new Size(892, 234);
            dataGridView.TabIndex = 14;
            // 
            // addButton
            // 
            addButton.Location = new Point(792, 287);
            addButton.Name = "addButton";
            addButton.Size = new Size(112, 34);
            addButton.TabIndex = 15;
            addButton.Text = "Add";
            addButton.UseVisualStyleBackColor = true;
            addButton.Click += addButton_Click;
            // 
            // saveButton
            // 
            saveButton.Location = new Point(792, 621);
            saveButton.Name = "saveButton";
            saveButton.Size = new Size(112, 34);
            saveButton.TabIndex = 16;
            saveButton.Text = "Save";
            saveButton.UseVisualStyleBackColor = true;
            saveButton.Click += saveButton_Click;
            // 
            // SalesForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(953, 667);
            Controls.Add(saveButton);
            Controls.Add(addButton);
            Controls.Add(dataGridView);
            Controls.Add(searchClientButton);
            Controls.Add(searchPropertyButton);
            Controls.Add(dateTimePicker);
            Controls.Add(sellingPriceNumBox);
            Controls.Add(clientIdTextBox);
            Controls.Add(propertyIdTextBox);
            Controls.Add(saleIdTextBox);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "SalesForm";
            Text = "Sales Form";
            Load += SalesForm_Load;
            ((System.ComponentModel.ISupportInitialize)sellingPriceNumBox).EndInit();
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
        private TextBox saleIdTextBox;
        private TextBox propertyIdTextBox;
        private TextBox clientIdTextBox;
        private NumericUpDown sellingPriceNumBox;
        private DateTimePicker dateTimePicker;
        private Button searchPropertyButton;
        private Button searchClientButton;
        private DataGridView dataGridView;
        private Button addButton;
        private Button saveButton;
    }
}