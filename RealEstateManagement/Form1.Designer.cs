namespace RealEstateManagement
{
    partial class HomePage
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HomePage));
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            propertyButton = new Button();
            ownerButton = new Button();
            clientButton = new Button();
            saleButton = new Button();
            reportButton = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top;
            label1.AutoSize = true;
            label1.BackColor = SystemColors.MenuHighlight;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(242, 7);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(474, 41);
            label1.TabIndex = 0;
            label1.Text = "Real Estate Management System";
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            label2.BackColor = SystemColors.ActiveCaption;
            label2.Location = new Point(-2, 47);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(164, 467);
            label2.TabIndex = 1;
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label3.BackColor = SystemColors.MenuHighlight;
            label3.Location = new Point(-2, -3);
            label3.Margin = new Padding(2, 0, 2, 0);
            label3.Name = "label3";
            label3.Size = new Size(862, 50);
            label3.TabIndex = 2;
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // propertyButton
            // 
            propertyButton.BackColor = SystemColors.ActiveCaption;
            propertyButton.Location = new Point(10, 77);
            propertyButton.Margin = new Padding(2, 2, 2, 2);
            propertyButton.Name = "propertyButton";
            propertyButton.Size = new Size(143, 54);
            propertyButton.TabIndex = 3;
            propertyButton.Text = "Property";
            propertyButton.UseVisualStyleBackColor = false;
            propertyButton.Click += propertyButton_Click;
            // 
            // ownerButton
            // 
            ownerButton.BackColor = SystemColors.ActiveCaption;
            ownerButton.Location = new Point(10, 154);
            ownerButton.Margin = new Padding(2, 2, 2, 2);
            ownerButton.Name = "ownerButton";
            ownerButton.Size = new Size(143, 59);
            ownerButton.TabIndex = 4;
            ownerButton.Text = "Owner";
            ownerButton.UseVisualStyleBackColor = false;
            ownerButton.Click += ownerButton_Click;
            // 
            // clientButton
            // 
            clientButton.BackColor = SystemColors.ActiveCaption;
            clientButton.Location = new Point(10, 235);
            clientButton.Margin = new Padding(2, 2, 2, 2);
            clientButton.Name = "clientButton";
            clientButton.Size = new Size(143, 55);
            clientButton.TabIndex = 5;
            clientButton.Text = "Client";
            clientButton.UseVisualStyleBackColor = false;
            clientButton.Click += clientButton_Click;
            // 
            // saleButton
            // 
            saleButton.BackColor = SystemColors.ActiveCaption;
            saleButton.Location = new Point(10, 314);
            saleButton.Margin = new Padding(2, 2, 2, 2);
            saleButton.Name = "saleButton";
            saleButton.Size = new Size(143, 58);
            saleButton.TabIndex = 6;
            saleButton.Text = "Sale";
            saleButton.UseVisualStyleBackColor = false;
            saleButton.Click += saleButton_Click;
            // 
            // reportButton
            // 
            reportButton.BackColor = SystemColors.ActiveCaption;
            reportButton.Location = new Point(10, 397);
            reportButton.Margin = new Padding(2, 2, 2, 2);
            reportButton.Name = "reportButton";
            reportButton.Size = new Size(143, 58);
            reportButton.TabIndex = 7;
            reportButton.Text = "View Report";
            reportButton.UseVisualStyleBackColor = false;
            reportButton.Click += reportButton_Click;
            // 
            // HomePage
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(862, 515);
            Controls.Add(reportButton);
            Controls.Add(saleButton);
            Controls.Add(clientButton);
            Controls.Add(ownerButton);
            Controls.Add(propertyButton);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(label3);
            Margin = new Padding(2, 2, 2, 2);
            Name = "HomePage";
            Text = "Home";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Button propertyButton;
        private Button ownerButton;
        private Button clientButton;
        private Button saleButton;
        private Button reportButton;
    }
}
