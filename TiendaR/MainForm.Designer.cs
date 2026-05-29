namespace LoginDemo
{
    partial class MainForm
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
            ListViewGroup listViewGroup6 = new ListViewGroup("ListViewGroup", HorizontalAlignment.Left);
            ListViewGroup listViewGroup7 = new ListViewGroup("ListViewGroup", HorizontalAlignment.Left);
            ListViewGroup listViewGroup8 = new ListViewGroup("ListViewGroup", HorizontalAlignment.Left);
            ListViewGroup listViewGroup9 = new ListViewGroup("ListViewGroup", HorizontalAlignment.Left);
            ListViewGroup listViewGroup10 = new ListViewGroup("ListViewGroup", HorizontalAlignment.Left);
            ListViewItem listViewItem6 = new ListViewItem(new string[] { "" }, -1, Color.Empty, Color.Empty, new Font("Segoe UI", 14F));
            ListViewItem listViewItem7 = new ListViewItem(new string[] { "" }, -1, Color.Empty, Color.Empty, new Font("Segoe UI", 14F));
            ListViewItem listViewItem8 = new ListViewItem(new string[] { "" }, -1, Color.Empty, Color.Empty, new Font("Segoe UI", 14F));
            ListViewItem listViewItem9 = new ListViewItem(new string[] { "" }, -1, Color.Empty, Color.Empty, new Font("Segoe UI", 14F));
            ListViewItem listViewItem10 = new ListViewItem(new string[] { "" }, -1, Color.Empty, Color.Empty, new Font("Segoe UI", 14F));
            label1 = new Label();
            button1 = new Button();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            tbPrice = new TextBox();
            tbAmount = new TextBox();
            tbDescription = new TextBox();
            ListView = new ListView();
            columnHeader1 = new ColumnHeader();
            columnHeader2 = new ColumnHeader();
            columnHeader3 = new ColumnHeader();
            columnHeader4 = new ColumnHeader();
            tbProduct = new TextBox();
            button2 = new Button();
            button3 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = SystemColors.ActiveCaptionText;
            label1.Location = new Point(91, 64);
            label1.Name = "label1";
            label1.Size = new Size(69, 20);
            label1.TabIndex = 0;
            label1.Text = "Producto";
            // 
            // button1
            // 
            button1.BackColor = SystemColors.ActiveCaption;
            button1.Location = new Point(154, 348);
            button1.Name = "button1";
            button1.Size = new Size(131, 29);
            button1.TabIndex = 1;
            button1.Text = "Agregra";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(91, 119);
            label2.Name = "label2";
            label2.Size = new Size(50, 20);
            label2.TabIndex = 2;
            label2.Text = "Precio";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(91, 176);
            label3.Name = "label3";
            label3.Size = new Size(67, 20);
            label3.TabIndex = 3;
            label3.Text = "cantidad";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(91, 229);
            label4.Name = "label4";
            label4.Size = new Size(87, 20);
            label4.TabIndex = 4;
            label4.Text = "Descripcion";
            // 
            // tbPrice
            // 
            tbPrice.BackColor = SystemColors.HotTrack;
            tbPrice.Location = new Point(211, 119);
            tbPrice.Name = "tbPrice";
            tbPrice.Size = new Size(125, 27);
            tbPrice.TabIndex = 6;
            // 
            // tbAmount
            // 
            tbAmount.BackColor = SystemColors.HotTrack;
            tbAmount.Location = new Point(211, 176);
            tbAmount.Name = "tbAmount";
            tbAmount.Size = new Size(125, 27);
            tbAmount.TabIndex = 7;
            // 
            // tbDescription
            // 
            tbDescription.BackColor = SystemColors.HotTrack;
            tbDescription.Location = new Point(211, 229);
            tbDescription.Name = "tbDescription";
            tbDescription.Size = new Size(125, 27);
            tbDescription.TabIndex = 8;
            // 
            // ListView
            // 
            ListView.BackColor = SystemColors.InactiveCaption;
            ListView.Columns.AddRange(new ColumnHeader[] { columnHeader1, columnHeader2, columnHeader3, columnHeader4 });
            listViewGroup6.Header = "ListViewGroup";
            listViewGroup6.Name = "listViewGroup1";
            listViewGroup7.Header = "ListViewGroup";
            listViewGroup7.Name = "listViewGroup2";
            listViewGroup8.Header = "ListViewGroup";
            listViewGroup8.Name = "listViewGroup3";
            listViewGroup9.Header = "ListViewGroup";
            listViewGroup9.Name = "listViewGroup4";
            listViewGroup10.Header = "ListViewGroup";
            listViewGroup10.Name = "listViewGroup5";
            ListView.Groups.AddRange(new ListViewGroup[] { listViewGroup6, listViewGroup7, listViewGroup8, listViewGroup9, listViewGroup10 });
            ListView.Items.AddRange(new ListViewItem[] { listViewItem6, listViewItem7, listViewItem8, listViewItem9, listViewItem10 });
            ListView.Location = new Point(407, 64);
            ListView.Name = "ListView";
            ListView.Size = new Size(381, 241);
            ListView.TabIndex = 9;
            ListView.UseCompatibleStateImageBehavior = false;
            ListView.View = View.Details;
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "tbProduct";
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "tbPrece";
            // 
            // columnHeader3
            // 
            columnHeader3.Text = "tbAmount";
            // 
            // columnHeader4
            // 
            columnHeader4.Text = "tbDescrition";
            // 
            // tbProduct
            // 
            tbProduct.BackColor = SystemColors.MenuHighlight;
            tbProduct.Location = new Point(211, 64);
            tbProduct.Name = "tbProduct";
            tbProduct.Size = new Size(125, 27);
            tbProduct.TabIndex = 11;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(255, 128, 0);
            button2.Location = new Point(366, 348);
            button2.Name = "button2";
            button2.Size = new Size(140, 29);
            button2.TabIndex = 12;
            button2.Text = "Guardar venta";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.BackColor = SystemColors.ActiveCaption;
            button3.Location = new Point(582, 348);
            button3.Name = "button3";
            button3.Size = new Size(166, 29);
            button3.TabIndex = 13;
            button3.Text = "Ventas Guardadas";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientInactiveCaption;
            ClientSize = new Size(800, 450);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(tbProduct);
            Controls.Add(ListView);
            Controls.Add(tbDescription);
            Controls.Add(tbAmount);
            Controls.Add(tbPrice);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(button1);
            Controls.Add(label1);
            Name = "MainForm";
            Text = "Tienda De Ropa";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button button1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox tbPrice;
        private TextBox tbAmount;
        private TextBox tbDescription;
        private ListView ListView;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
        private ColumnHeader columnHeader3;
        private ColumnHeader columnHeader4;
        private TextBox tbProduct;
        private Button button2;
        private Button button3;
    }
}
