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
            panelTop = new Panel();
            panelBottom = new Panel();
            splitContainerMain = new SplitContainer();
            ((System.ComponentModel.ISupportInitialize)dataGridViewBooks_BEA).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chartYear_BEA).BeginInit();
            panelTop.SuspendLayout();
            panelBottom.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainerMain).BeginInit();
            splitContainerMain.Panel1.SuspendLayout();
            splitContainerMain.Panel2.SuspendLayout();
            splitContainerMain.SuspendLayout();
            SuspendLayout();
            // 
            // buttonLoad_BEA
            // 
            buttonLoad_BEA.Image = Tyuiu.BayazitovEA.Sprint7.Project.V4.Properties.Resources.page_white_magnify;
            buttonLoad_BEA.Location = new Point(31, 3);
            buttonLoad_BEA.Name = "buttonLoad_BEA";
            buttonLoad_BEA.Size = new Size(52, 29);
            buttonLoad_BEA.TabIndex = 0;
            buttonLoad_BEA.Click += buttonLoad_BEA_Click;
            // 
            // buttonSave_BEA
            // 
            buttonSave_BEA.Image = Tyuiu.BayazitovEA.Sprint7.Project.V4.Properties.Resources.page_white_put;
            buttonSave_BEA.Location = new Point(89, 3);
            buttonSave_BEA.Name = "buttonSave_BEA";
            buttonSave_BEA.Size = new Size(55, 29);
            buttonSave_BEA.TabIndex = 1;
            buttonSave_BEA.Click += buttonSave_BEA_Click;
            // 
            // buttonAdd_BEA
            // 
            buttonAdd_BEA.Location = new Point(206, 2);
            buttonAdd_BEA.Name = "buttonAdd_BEA";
            buttonAdd_BEA.Size = new Size(80, 29);
            buttonAdd_BEA.TabIndex = 2;
            buttonAdd_BEA.Text = "Добавить";
            buttonAdd_BEA.Click += buttonAdd_BEA_Click;
            // 
            // buttonSearch_BEA
            // 
            buttonSearch_BEA.Location = new Point(206, 36);
            buttonSearch_BEA.Name = "buttonSearch_BEA";
            buttonSearch_BEA.Size = new Size(80, 25);
            buttonSearch_BEA.TabIndex = 3;
            buttonSearch_BEA.Text = "Найти";
            buttonSearch_BEA.Click += buttonSearch_BEA_Click;
            // 
            // buttonSortAuthor_BEA
            // 
            buttonSortAuthor_BEA.Location = new Point(319, 6);
            buttonSortAuthor_BEA.Name = "buttonSortAuthor_BEA";
            buttonSortAuthor_BEA.Size = new Size(80, 25);
            buttonSortAuthor_BEA.TabIndex = 4;
            buttonSortAuthor_BEA.Text = "Автор";
            buttonSortAuthor_BEA.Click += buttonSortAuthor_BEA_Click;
            // 
            // buttonSortYear_BEA
            // 
            buttonSortYear_BEA.Location = new Point(405, 5);
            buttonSortYear_BEA.Name = "buttonSortYear_BEA";
            buttonSortYear_BEA.Size = new Size(80, 25);
            buttonSortYear_BEA.TabIndex = 5;
            buttonSortYear_BEA.Text = "Год";
            buttonSortYear_BEA.Click += buttonSortYear_BEA_Click;
            // 
            // buttonSortPrice_BEA
            // 
            buttonSortPrice_BEA.Location = new Point(491, 6);
            buttonSortPrice_BEA.Name = "buttonSortPrice_BEA";
            buttonSortPrice_BEA.Size = new Size(80, 25);
            buttonSortPrice_BEA.TabIndex = 6;
            buttonSortPrice_BEA.Text = "Цена";
            buttonSortPrice_BEA.Click += buttonSortPrice_BEA_Click;
            // 
            // buttonCharts_BEA
            // 
            buttonCharts_BEA.Location = new Point(610, 34);
            buttonCharts_BEA.Name = "buttonCharts_BEA";
            buttonCharts_BEA.Size = new Size(80, 25);
            buttonCharts_BEA.TabIndex = 7;
            buttonCharts_BEA.Text = "График";
            buttonCharts_BEA.Click += buttonCharts_BEA_Click;
            // 
            // buttonStats_BEA
            // 
            buttonStats_BEA.Location = new Point(696, 34);
            buttonStats_BEA.Name = "buttonStats_BEA";
            buttonStats_BEA.Size = new Size(80, 25);
            buttonStats_BEA.TabIndex = 8;
            buttonStats_BEA.Text = "Статистика";
            buttonStats_BEA.Click += buttonStats_BEA_Click;
            // 
            // buttonClear_BEA
            // 
            buttonClear_BEA.Location = new Point(292, 36);
            buttonClear_BEA.Name = "buttonClear_BEA";
            buttonClear_BEA.Size = new Size(80, 25);
            buttonClear_BEA.TabIndex = 9;
            buttonClear_BEA.Text = "Очистить";
            buttonClear_BEA.Click += buttonClear_BEA_Click;
            // 
            // buttonHelp_BEA
            // 
            buttonHelp_BEA.Location = new Point(930, 6);
            buttonHelp_BEA.Name = "buttonHelp_BEA";
            buttonHelp_BEA.Size = new Size(92, 42);
            buttonHelp_BEA.TabIndex = 10;
            buttonHelp_BEA.Text = "О программе";
            buttonHelp_BEA.Click += buttonHelp_BEA_Click;
            // 
            // dataGridViewBooks_BEA
            // 
            dataGridViewBooks_BEA.Dock = DockStyle.Fill;
            dataGridViewBooks_BEA.Location = new Point(0, 0);
            dataGridViewBooks_BEA.Name = "dataGridViewBooks_BEA";
            dataGridViewBooks_BEA.RowHeadersVisible = false;
            dataGridViewBooks_BEA.Size = new Size(514, 329);
            dataGridViewBooks_BEA.TabIndex = 12;
            // 
            // textBoxSearch_BEA
            // 
            textBoxSearch_BEA.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            textBoxSearch_BEA.Location = new Point(0, 38);
            textBoxSearch_BEA.Name = "textBoxSearch_BEA";
            textBoxSearch_BEA.Size = new Size(200, 23);
            textBoxSearch_BEA.TabIndex = 13;
            // 
            // labelCount_BEA
            // 
            labelCount_BEA.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            labelCount_BEA.Location = new Point(209, 6);
            labelCount_BEA.Name = "labelCount_BEA";
            labelCount_BEA.Size = new Size(100, 23);
            labelCount_BEA.TabIndex = 14;
            labelCount_BEA.Text = "Книг: 0";
            // 
            // chartYear_BEA
            // 
            chartYear_BEA.Dock = DockStyle.Fill;
            chartYear_BEA.Location = new Point(0, 0);
            chartYear_BEA.Name = "chartYear_BEA";
            chartYear_BEA.Size = new Size(516, 329);
            chartYear_BEA.TabIndex = 14;
            // 
            // panelTop
            // 
            panelTop.Controls.Add(textBoxSearch_BEA);
            panelTop.Controls.Add(buttonLoad_BEA);
            panelTop.Controls.Add(buttonSave_BEA);
            panelTop.Controls.Add(buttonAdd_BEA);
            panelTop.Controls.Add(buttonSearch_BEA);
            panelTop.Controls.Add(buttonSortAuthor_BEA);
            panelTop.Controls.Add(buttonSortYear_BEA);
            panelTop.Controls.Add(buttonSortPrice_BEA);
            panelTop.Controls.Add(buttonCharts_BEA);
            panelTop.Controls.Add(buttonStats_BEA);
            panelTop.Controls.Add(buttonClear_BEA);
            panelTop.Controls.Add(buttonHelp_BEA);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(1034, 67);
            panelTop.TabIndex = 15;
            // 
            // panelBottom
            // 
            panelBottom.Controls.Add(labelCount_BEA);
            panelBottom.Dock = DockStyle.Bottom;
            panelBottom.Location = new Point(0, 396);
            panelBottom.Name = "panelBottom";
            panelBottom.Size = new Size(1034, 30);
            panelBottom.TabIndex = 16;
            // 
            // splitContainerMain
            // 
            splitContainerMain.Dock = DockStyle.Fill;
            splitContainerMain.Location = new Point(0, 67);
            splitContainerMain.Name = "splitContainerMain";
            // 
            // splitContainerMain.Panel1
            // 
            splitContainerMain.Panel1.Controls.Add(dataGridViewBooks_BEA);
            // 
            // splitContainerMain.Panel2
            // 
            splitContainerMain.Panel2.Controls.Add(chartYear_BEA);
            splitContainerMain.Size = new Size(1034, 329);
            splitContainerMain.SplitterDistance = 514;
            splitContainerMain.TabIndex = 17;
            // 
            // FormMain
            // 
            ClientSize = new Size(1034, 426);
            Controls.Add(splitContainerMain);
            Controls.Add(panelBottom);
            Controls.Add(panelTop);
            MinimumSize = new Size(800, 400);
            Name = "FormMain";
            Text = "Библиотека";
            Load += FormMain_Load;
            Resize += FormMain_Resize;
            ((System.ComponentModel.ISupportInitialize)dataGridViewBooks_BEA).EndInit();
            ((System.ComponentModel.ISupportInitialize)chartYear_BEA).EndInit();
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            panelBottom.ResumeLayout(false);
            splitContainerMain.Panel1.ResumeLayout(false);
            splitContainerMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainerMain).EndInit();
            splitContainerMain.ResumeLayout(false);
            ResumeLayout(false);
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
        private Panel panelTop;
        private Panel panelBottom;
        private SplitContainer splitContainerMain;
    }
}