namespace KPOlab5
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
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            lblSorted = new Label();
            lblOriginal = new Label();
            lstSorted = new ListBox();
            lstOriginal = new ListBox();
            btnClear = new Button();
            btnSort = new Button();
            btnAdd = new Button();
            txtInput = new TextBox();
            tabPage2 = new TabPage();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(0, 0);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(800, 561);
            tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(lblSorted);
            tabPage1.Controls.Add(lblOriginal);
            tabPage1.Controls.Add(lstSorted);
            tabPage1.Controls.Add(lstOriginal);
            tabPage1.Controls.Add(btnClear);
            tabPage1.Controls.Add(btnSort);
            tabPage1.Controls.Add(btnAdd);
            tabPage1.Controls.Add(txtInput);
            tabPage1.Location = new Point(4, 24);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(792, 533);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Задание 1";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // lblSorted
            // 
            lblSorted.Anchor = AnchorStyles.Top;
            lblSorted.AutoSize = true;
            lblSorted.Location = new Point(446, 163);
            lblSorted.Name = "lblSorted";
            lblSorted.Size = new Size(135, 15);
            lblSorted.TabIndex = 7;
            lblSorted.Text = "Отсортированный стек";
            // 
            // lblOriginal
            // 
            lblOriginal.Anchor = AnchorStyles.Top;
            lblOriginal.AutoSize = true;
            lblOriginal.Location = new Point(23, 163);
            lblOriginal.Name = "lblOriginal";
            lblOriginal.Size = new Size(109, 15);
            lblOriginal.TabIndex = 6;
            lblOriginal.Text = "Изначальный стек";
            // 
            // lstSorted
            // 
            lstSorted.Anchor = AnchorStyles.Top;
            lstSorted.FormattingEnabled = true;
            lstSorted.ItemHeight = 15;
            lstSorted.Location = new Point(446, 181);
            lstSorted.Name = "lstSorted";
            lstSorted.Size = new Size(291, 289);
            lstSorted.TabIndex = 5;
            // 
            // lstOriginal
            // 
            lstOriginal.Anchor = AnchorStyles.Top;
            lstOriginal.FormattingEnabled = true;
            lstOriginal.ItemHeight = 15;
            lstOriginal.Location = new Point(23, 181);
            lstOriginal.Name = "lstOriginal";
            lstOriginal.Size = new Size(291, 289);
            lstOriginal.TabIndex = 4;
            // 
            // btnClear
            // 
            btnClear.Anchor = AnchorStyles.Top;
            btnClear.Location = new Point(284, 117);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(177, 23);
            btnClear.TabIndex = 3;
            btnClear.Text = "Очистить стек";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnSort
            // 
            btnSort.Anchor = AnchorStyles.Top;
            btnSort.Location = new Point(284, 88);
            btnSort.Name = "btnSort";
            btnSort.Size = new Size(177, 23);
            btnSort.TabIndex = 2;
            btnSort.Text = "Отсортировать по убыванию";
            btnSort.UseVisualStyleBackColor = true;
            btnSort.Click += btnSort_Click;
            // 
            // btnAdd
            // 
            btnAdd.Anchor = AnchorStyles.Top;
            btnAdd.Location = new Point(284, 59);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(177, 23);
            btnAdd.TabIndex = 1;
            btnAdd.Text = "Подтвердить ввод";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // txtInput
            // 
            txtInput.Anchor = AnchorStyles.Top;
            txtInput.Location = new Point(242, 23);
            txtInput.Name = "txtInput";
            txtInput.Size = new Size(256, 23);
            txtInput.TabIndex = 0;
            this.txtInput.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtInput_KeyPress);
            // 
            // tabPage2
            // 
            tabPage2.Location = new Point(4, 24);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(792, 422);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Задание 2";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 561);
            Controls.Add(tabControl1);
            MinimumSize = new Size(816, 600);
            Name = "Form1";
            Text = "Form1";
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private Label lblSorted;
        private Label lblOriginal;
        private ListBox lstSorted;
        private ListBox lstOriginal;
        private Button btnClear;
        private Button btnSort;
        private Button btnAdd;
        private TextBox txtInput;
    }
}
