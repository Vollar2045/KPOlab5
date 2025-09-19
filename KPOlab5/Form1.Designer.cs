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
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            btnEdit = new Button();
            btnClear2 = new Button();
            btnSearch = new Button();
            txtGrades = new TextBox();
            txtGroupNumber = new TextBox();
            txtLastName = new TextBox();
            dataGridViewStudents = new DataGridView();
            btnRemoveBad = new Button();
            btnSortByGroup = new Button();
            btnSortByName = new Button();
            btnAdd2 = new Button();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewStudents).BeginInit();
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
            txtInput.KeyPress += txtInput_KeyPress;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(label3);
            tabPage2.Controls.Add(label2);
            tabPage2.Controls.Add(label1);
            tabPage2.Controls.Add(btnEdit);
            tabPage2.Controls.Add(btnClear2);
            tabPage2.Controls.Add(btnSearch);
            tabPage2.Controls.Add(txtGrades);
            tabPage2.Controls.Add(txtGroupNumber);
            tabPage2.Controls.Add(txtLastName);
            tabPage2.Controls.Add(dataGridViewStudents);
            tabPage2.Controls.Add(btnRemoveBad);
            tabPage2.Controls.Add(btnSortByGroup);
            tabPage2.Controls.Add(btnSortByName);
            tabPage2.Controls.Add(btnAdd2);
            tabPage2.Location = new Point(4, 24);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(792, 533);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Задание 2";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Top;
            label3.AutoSize = true;
            label3.Location = new Point(159, 78);
            label3.Name = "label3";
            label3.Size = new Size(49, 15);
            label3.TabIndex = 13;
            label3.Text = "Оценки";
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top;
            label2.AutoSize = true;
            label2.Location = new Point(119, 49);
            label2.Name = "label2";
            label2.Size = new Size(89, 15);
            label2.TabIndex = 12;
            label2.Text = "Номер группы";
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top;
            label1.AutoSize = true;
            label1.Location = new Point(150, 22);
            label1.Name = "label1";
            label1.Size = new Size(58, 15);
            label1.TabIndex = 11;
            label1.Text = "Фамилия";
            // 
            // btnEdit
            // 
            btnEdit.Anchor = AnchorStyles.Top;
            btnEdit.Location = new Point(445, 133);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(118, 23);
            btnEdit.TabIndex = 10;
            btnEdit.Text = "Редактирование";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnClear2
            // 
            btnClear2.Anchor = AnchorStyles.Top;
            btnClear2.Location = new Point(445, 104);
            btnClear2.Name = "btnClear2";
            btnClear2.Size = new Size(118, 23);
            btnClear2.TabIndex = 9;
            btnClear2.Text = "Очистка";
            btnClear2.UseVisualStyleBackColor = true;
            btnClear2.Click += btnClear2_Click;
            // 
            // btnSearch
            // 
            btnSearch.Anchor = AnchorStyles.Top;
            btnSearch.Location = new Point(321, 133);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(118, 23);
            btnSearch.TabIndex = 8;
            btnSearch.Text = "Поиск";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // txtGrades
            // 
            txtGrades.Anchor = AnchorStyles.Top;
            txtGrades.Location = new Point(214, 75);
            txtGrades.Name = "txtGrades";
            txtGrades.Size = new Size(304, 23);
            txtGrades.TabIndex = 7;
            // 
            // txtGroupNumber
            // 
            txtGroupNumber.Anchor = AnchorStyles.Top;
            txtGroupNumber.Location = new Point(214, 46);
            txtGroupNumber.Name = "txtGroupNumber";
            txtGroupNumber.Size = new Size(304, 23);
            txtGroupNumber.TabIndex = 6;
            // 
            // txtLastName
            // 
            txtLastName.Anchor = AnchorStyles.Top;
            txtLastName.Location = new Point(214, 19);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(304, 23);
            txtLastName.TabIndex = 5;
            // 
            // dataGridViewStudents
            // 
            dataGridViewStudents.Anchor = AnchorStyles.Top;
            dataGridViewStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewStudents.Location = new Point(51, 171);
            dataGridViewStudents.Name = "dataGridViewStudents";
            dataGridViewStudents.Size = new Size(677, 354);
            dataGridViewStudents.TabIndex = 4;
            // 
            // btnRemoveBad
            // 
            btnRemoveBad.Anchor = AnchorStyles.Top;
            btnRemoveBad.Location = new Point(321, 104);
            btnRemoveBad.Name = "btnRemoveBad";
            btnRemoveBad.Size = new Size(118, 23);
            btnRemoveBad.TabIndex = 3;
            btnRemoveBad.Text = "Удаление";
            btnRemoveBad.UseVisualStyleBackColor = true;
            btnRemoveBad.Click += btnRemoveBad_Click;
            // 
            // btnSortByGroup
            // 
            btnSortByGroup.Anchor = AnchorStyles.Top;
            btnSortByGroup.Location = new Point(159, 133);
            btnSortByGroup.Name = "btnSortByGroup";
            btnSortByGroup.Size = new Size(156, 23);
            btnSortByGroup.TabIndex = 2;
            btnSortByGroup.Text = "Сортировка по группе";
            btnSortByGroup.UseVisualStyleBackColor = true;
            btnSortByGroup.Click += btnSortByGroup_Click;
            // 
            // btnSortByName
            // 
            btnSortByName.Anchor = AnchorStyles.Top;
            btnSortByName.Location = new Point(159, 104);
            btnSortByName.Name = "btnSortByName";
            btnSortByName.Size = new Size(156, 23);
            btnSortByName.TabIndex = 1;
            btnSortByName.Text = "Сортировка по фамилии";
            btnSortByName.UseVisualStyleBackColor = true;
            btnSortByName.Click += btnSortByName_Click;
            // 
            // btnAdd2
            // 
            btnAdd2.Anchor = AnchorStyles.Top;
            btnAdd2.Location = new Point(524, 78);
            btnAdd2.Name = "btnAdd2";
            btnAdd2.Size = new Size(118, 23);
            btnAdd2.TabIndex = 0;
            btnAdd2.Text = "Подтвердить ввод";
            btnAdd2.UseVisualStyleBackColor = true;
            btnAdd2.Click += btnAdd2_Click;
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
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewStudents).EndInit();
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
        private Button btnRemoveBad;
        private Button btnSortByGroup;
        private Button btnSortByName;
        private Button btnAdd2;
        private Label label3;
        private Label label2;
        private Label label1;
        private Button btnEdit;
        private Button btnClear2;
        private Button btnSearch;
        private TextBox txtGrades;
        private TextBox txtGroupNumber;
        private TextBox txtLastName;
        private DataGridView dataGridViewStudents;
    }
}
