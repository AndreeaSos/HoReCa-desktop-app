namespace HoReCa_Reservations
{
    partial class RoomsTablesForm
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
            nrLabel = new Label();
            nrBox = new TextBox();
            typeLabel = new Label();
            typeCombo = new ComboBox();
            addBtn = new Button();
            priceBox = new TextBox();
            priceLabel = new Label();
            SuspendLayout();
            // 
            // nrLabel
            // 
            nrLabel.AutoSize = true;
            nrLabel.Location = new Point(25, 22);
            nrLabel.Margin = new Padding(2, 0, 2, 0);
            nrLabel.Name = "nrLabel";
            nrLabel.Size = new Size(129, 26);
            nrLabel.TabIndex = 0;
            nrLabel.Text = "Room/Table Nr";
            // 
            // nrBox
            // 
            nrBox.Location = new Point(25, 51);
            nrBox.Margin = new Padding(2, 3, 2, 3);
            nrBox.Name = "nrBox";
            nrBox.Size = new Size(178, 34);
            nrBox.TabIndex = 1;
            // 
            // typeLabel
            // 
            typeLabel.AutoSize = true;
            typeLabel.Location = new Point(25, 100);
            typeLabel.Margin = new Padding(2, 0, 2, 0);
            typeLabel.Name = "typeLabel";
            typeLabel.Size = new Size(49, 26);
            typeLabel.TabIndex = 2;
            typeLabel.Text = "Type";
            // 
            // typeCombo
            // 
            typeCombo.FormattingEnabled = true;
            typeCombo.Location = new Point(25, 129);
            typeCombo.Margin = new Padding(2, 3, 2, 3);
            typeCombo.Name = "typeCombo";
            typeCombo.Size = new Size(178, 34);
            typeCombo.TabIndex = 3;
            // 
            // addBtn
            // 
            addBtn.Location = new Point(25, 313);
            addBtn.Margin = new Padding(2, 3, 2, 3);
            addBtn.Name = "addBtn";
            addBtn.Size = new Size(176, 35);
            addBtn.TabIndex = 4;
            addBtn.Text = "Add";
            addBtn.UseVisualStyleBackColor = true;
            addBtn.Click += addBtn_Click;
            // 
            // priceBox
            // 
            priceBox.Location = new Point(25, 209);
            priceBox.Margin = new Padding(2, 3, 2, 3);
            priceBox.Name = "priceBox";
            priceBox.Size = new Size(178, 34);
            priceBox.TabIndex = 6;
            // 
            // priceLabel
            // 
            priceLabel.AutoSize = true;
            priceLabel.Location = new Point(25, 180);
            priceLabel.Margin = new Padding(2, 0, 2, 0);
            priceLabel.Name = "priceLabel";
            priceLabel.Size = new Size(111, 26);
            priceLabel.TabIndex = 5;
            priceLabel.Text = "Price / night";
            // 
            // RoomsTablesForm
            // 
            AutoScaleDimensions = new SizeF(10F, 26F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Lavender;
            ClientSize = new Size(246, 369);
            Controls.Add(priceBox);
            Controls.Add(priceLabel);
            Controls.Add(addBtn);
            Controls.Add(typeCombo);
            Controls.Add(typeLabel);
            Controls.Add(nrBox);
            Controls.Add(nrLabel);
            Font = new Font("Segoe Print", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ForeColor = Color.SteelBlue;
            Margin = new Padding(2, 3, 2, 3);
            Name = "RoomsTablesForm";
            Text = "AddForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label nrLabel;
        private TextBox nrBox;
        private Label typeLabel;
        private ComboBox typeCombo;
        private Button addBtn;
        private TextBox priceBox;
        private Label priceLabel;
    }
}