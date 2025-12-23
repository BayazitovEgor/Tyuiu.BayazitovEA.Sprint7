using System.Windows.Forms.DataVisualization.Charting;

namespace LibraryApp
{
    partial class FormMain
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            buttonLoad_BEA = new Button();
            buttonSave_BEA = new Button();
            buttonAdd_BEA = new Button();
            buttonSearch_BEA = new Button();
            buttonSortAuthor_BEA = new Button();
            buttonSortYear_BEA = new Button();
            buttonSortPrice_BEA = new Button();
            buttonCharts_BEA = new Button();
            buttonStats_BEA = new Button();
            buttonClear_BEA = new Button();
            buttonHelp_BEA = new Button();
            openFileDialogLoad_BEA = new OpenFileDialog();
            saveFileDialogSave_BEA = new SaveFileDialog();
            dataGridViewBooks_BEA = new DataGridView();
            textBoxSearch_BEA = new TextBox();
            labelCount_BEA = new Label();
            chartYear_BEA = new Chart();
            ((System.ComponentModel.ISupportInitialize)dataGridViewBooks_BEA).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chartYear_BEA).BeginInit();
            SuspendLayout();
            // 
            // buttonLoad_BEA
            // 
            buttonLoad_BEA.Image = Tyuiu.BayazitovEA.Sprint7.Project.V4.Properties.Resources.page_white_magnify;
            buttonLoad_BEA.Location = new Point(12, 3);
            buttonLoad_BEA.Name = "buttonLoad_BEA";
            buttonLoad_BEA.Size = new Size(57, 34);
            buttonLoad_BEA.TabIndex = 0;
            buttonLoad_BEA.Click += buttonLoad_BEA_Click;
            // 
            // buttonSave_BEA
            // 
            buttonSave_BEA.Image = Tyuiu.BayazitovEA.Sprint7.Project.V4.Properties.Resources.page_white_put;
            buttonSave_BEA.Location = new Point(75, 3);
            buttonSave_BEA.Name = "buttonSave_BEA";
            buttonSave_BEA.Size = new Size(50, 34);
            buttonSave_BEA.TabIndex = 1;
            buttonSave_BEA.Click += buttonSave_BEA_Click;
            // 
            // buttonAdd_BEA
            // 
            buttonAdd_BEA.Location = new Point(184, 12);
            buttonAdd_BEA.Name = "buttonAdd_BEA";
            buttonAdd_BEA.Size = new Size(80, 25);
            buttonAdd_BEA.TabIndex = 2;
            buttonAdd_BEA.Text = "Добавить";
            buttonAdd_BEA.Click += buttonAdd_BEA_Click;
            // 
            // buttonSearch_BEA
            // 
            buttonSearch_BEA.Image = (Image)resources.GetObject("buttonSearch_BEA.Image");
            buttonSearch_BEA.Location = new Point(218, 43);
            buttonSearch_BEA.Name = "buttonSearch_BEA";
            buttonSearch_BEA.Size = new Size(54, 25);
            buttonSearch_BEA.TabIndex = 3;
            buttonSearch_BEA.Click += buttonSearch_BEA_Click;
            // 
            // buttonSortAuthor_BEA
            // 
            buttonSortAuthor_BEA.Location = new Point(384, 12);
            buttonSortAuthor_BEA.Name = "buttonSortAuthor_BEA";
            buttonSortAuthor_BEA.Size = new Size(80, 25);
            buttonSortAuthor_BEA.TabIndex = 4;
            buttonSortAuthor_BEA.Text = "Автор";
            buttonSortAuthor_BEA.Click += buttonSortAuthor_BEA_Click;
            // 
            // buttonSortYear_BEA
            // 
            buttonSortYear_BEA.Location = new Point(470, 12);
            buttonSortYear_BEA.Name = "buttonSortYear_BEA";
            buttonSortYear_BEA.Size = new Size(80, 25);
            buttonSortYear_BEA.TabIndex = 5;
            buttonSortYear_BEA.Text = "Год";
            buttonSortYear_BEA.Click += buttonSortYear_BEA_Click;
            // 
            // buttonSortPrice_BEA
            // 
            buttonSortPrice_BEA.Location = new Point(556, 12);
            buttonSortPrice_BEA.Name = "buttonSortPrice_BEA";
            buttonSortPrice_BEA.Size = new Size(80, 25);
            buttonSortPrice_BEA.TabIndex = 6;
            buttonSortPrice_BEA.Text = "Цена";
            buttonSortPrice_BEA.Click += buttonSortPrice_BEA_Click;
            // 
            // buttonCharts_BEA
            // 
            buttonCharts_BEA.Location = new Point(633, 39);
            buttonCharts_BEA.Name = "buttonCharts_BEA";
            buttonCharts_BEA.Size = new Size(80, 25);
            buttonCharts_BEA.TabIndex = 7;
            buttonCharts_BEA.Text = "График";
            buttonCharts_BEA.Click += buttonCharts_BEA_Click;
            // 
            // buttonStats_BEA
            // 
            buttonStats_BEA.Location = new Point(719, 39);
            buttonStats_BEA.Name = "buttonStats_BEA";
            buttonStats_BEA.Size = new Size(80, 25);
            buttonStats_BEA.TabIndex = 8;
            buttonStats_BEA.Text = "Статистика";
            buttonStats_BEA.Click += buttonStats_BEA_Click;
            // 
            // buttonClear_BEA
            // 
            buttonClear_BEA.Location = new Point(270, 12);
            buttonClear_BEA.Name = "buttonClear_BEA";
            buttonClear_BEA.Size = new Size(80, 25);
            buttonClear_BEA.TabIndex = 9;
            buttonClear_BEA.Text = "Очистить";
            buttonClear_BEA.Click += buttonClear_BEA_Click;
            // 
            // buttonHelp_BEA
            // 
            buttonHelp_BEA.Location = new Point(954, 12);
            buttonHelp_BEA.Name = "buttonHelp_BEA";
            buttonHelp_BEA.Size = new Size(84, 25);
            buttonHelp_BEA.TabIndex = 10;
            buttonHelp_BEA.Text = "О создателе";
            buttonHelp_BEA.Click += buttonHelp_BEA_Click;
            // 
            // dataGridViewBooks_BEA
            // 
            dataGridViewBooks_BEA.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewBooks_BEA.Location = new Point(12, 70);
            dataGridViewBooks_BEA.Name = "dataGridViewBooks_BEA";
            dataGridViewBooks_BEA.RowHeadersVisible = false;
            dataGridViewBooks_BEA.Size = new Size(600, 300);
            dataGridViewBooks_BEA.TabIndex = 12;
            // 
            // textBoxSearch_BEA
            // 
            textBoxSearch_BEA.Location = new Point(12, 43);
            textBoxSearch_BEA.Name = "textBoxSearch_BEA";
            textBoxSearch_BEA.Size = new Size(200, 23);
            textBoxSearch_BEA.TabIndex = 13;
            // 
            // labelCount_BEA
            // 
            labelCount_BEA.Location = new Point(512, 46);
            labelCount_BEA.Name = "labelCount_BEA";
            labelCount_BEA.Size = new Size(100, 23);
            labelCount_BEA.TabIndex = 15;
            labelCount_BEA.Text = "Книг: 0";
            // 
            // chartYear_BEA
            // 
            chartYear_BEA.Location = new Point(618, 70);
            chartYear_BEA.Name = "chartYear_BEA";
            chartYear_BEA.Size = new Size(420, 300);
            chartYear_BEA.TabIndex = 14;
            // 
            // FormMain
            // 
            ClientSize = new Size(1050, 380);
            Controls.Add(chartYear_BEA);
            Controls.Add(labelCount_BEA);
            Controls.Add(textBoxSearch_BEA);
            Controls.Add(dataGridViewBooks_BEA);
            Controls.Add(buttonHelp_BEA);
            Controls.Add(buttonClear_BEA);
            Controls.Add(buttonStats_BEA);
            Controls.Add(buttonCharts_BEA);
            Controls.Add(buttonSortPrice_BEA);
            Controls.Add(buttonSortYear_BEA);
            Controls.Add(buttonSortAuthor_BEA);
            Controls.Add(buttonSearch_BEA);
            Controls.Add(buttonAdd_BEA);
            Controls.Add(buttonSave_BEA);
            Controls.Add(buttonLoad_BEA);
            Name = "FormMain";
            Text = "Библиотека";
            ((System.ComponentModel.ISupportInitialize)dataGridViewBooks_BEA).EndInit();
            ((System.ComponentModel.ISupportInitialize)chartYear_BEA).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Button buttonLoad_BEA;
        private Button buttonSave_BEA;
        private Button buttonAdd_BEA;
        private Button buttonSearch_BEA;
        private Button buttonSortAuthor_BEA;
        private Button buttonSortYear_BEA;
        private Button buttonSortPrice_BEA;
        private Button buttonCharts_BEA;
        private Button buttonStats_BEA;
        private Button buttonClear_BEA;
        private Button buttonHelp_BEA;
        private OpenFileDialog openFileDialogLoad_BEA;
        private SaveFileDialog saveFileDialogSave_BEA;
        private DataGridView dataGridViewBooks_BEA;
        private TextBox textBoxSearch_BEA;
        private Label labelCount_BEA;
        private Chart chartYear_BEA;
    }
}