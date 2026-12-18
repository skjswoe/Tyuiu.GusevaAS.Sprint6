namespace Tyuiu.GusevaAS.Sprint6.Task5.V27
{
    partial class FormMain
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            groupBox1 = new GroupBox();
            buttonOpenFile = new Button();
            buttonDone = new Button();
            buttonHelp = new Button();
            label1 = new Label();
            groupBox2 = new GroupBox();
            dataGridViewNums = new DataGridView();
            chartDiag = new System.Windows.Forms.DataVisualization.Charting.Chart();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewNums).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chartDiag).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(buttonOpenFile);
            groupBox1.Controls.Add(buttonDone);
            groupBox1.Controls.Add(buttonHelp);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(638, 115);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Условие";
            // 
            // buttonOpenFile
            // 
            buttonOpenFile.BackColor = SystemColors.MenuHighlight;
            buttonOpenFile.FlatStyle = FlatStyle.Flat;
            buttonOpenFile.Location = new Point(468, 80);
            buttonOpenFile.Name = "buttonOpenFile";
            buttonOpenFile.Size = new Size(124, 23);
            buttonOpenFile.TabIndex = 9;
            buttonOpenFile.Text = "Открыть файл";
            buttonOpenFile.UseVisualStyleBackColor = false;
            // 
            // buttonDone
            // 
            buttonDone.BackColor = Color.Green;
            buttonDone.FlatStyle = FlatStyle.Flat;
            buttonDone.Location = new Point(468, 51);
            buttonDone.Name = "buttonDone";
            buttonDone.Size = new Size(97, 23);
            buttonDone.TabIndex = 8;
            buttonDone.Text = "Выполнить";
            buttonDone.UseVisualStyleBackColor = false;
            buttonDone.Click += buttonDone_Click;
            // 
            // buttonHelp
            // 
            buttonHelp.BackColor = SystemColors.Highlight;
            buttonHelp.FlatStyle = FlatStyle.Flat;
            buttonHelp.Location = new Point(468, 22);
            buttonHelp.Name = "buttonHelp";
            buttonHelp.Size = new Size(75, 23);
            buttonHelp.TabIndex = 7;
            buttonHelp.Text = "Справка";
            buttonHelp.UseVisualStyleBackColor = false;
            buttonHelp.Click += buttonHelp_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 19);
            label1.Name = "label1";
            label1.Size = new Size(282, 45);
            label1.TabIndex = 0;
            label1.Text = "Прочитать данные из файла InPutFileTask5V27.txt. \r\nВывести в dataGridView все числа не кратные 5. \r\nПостроить диаграмму по этим значениям.";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dataGridViewNums);
            groupBox2.Location = new Point(12, 133);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(305, 275);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Вывод данных";
            // 
            // dataGridViewNums
            // 
            dataGridViewNums.AllowUserToAddRows = false;
            dataGridViewNums.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewNums.ColumnHeadersVisible = false;
            dataGridViewNums.Dock = DockStyle.Fill;
            dataGridViewNums.Location = new Point(3, 19);
            dataGridViewNums.Name = "dataGridViewNums";
            dataGridViewNums.RowHeadersVisible = false;
            dataGridViewNums.Size = new Size(299, 253);
            dataGridViewNums.TabIndex = 0;
            // 
            // chartDiag
            // 
            chartDiag.BorderlineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Dash;
            chartArea2.Name = "ChartArea1";
            chartDiag.ChartAreas.Add(chartArea2);
            chartDiag.Location = new Point(329, 138);
            chartDiag.Name = "chartDiag";
            series2.ChartArea = "ChartArea1";
            series2.Color = Color.FromArgb(0, 192, 0);
            series2.Name = "Series1";
            chartDiag.Series.Add(series2);
            chartDiag.Size = new Size(321, 267);
            chartDiag.TabIndex = 2;
            chartDiag.Text = "chart1";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(662, 450);
            Controls.Add(chartDiag);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 5 | Вариант 27 | Гусева А. С.";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewNums).EndInit();
            ((System.ComponentModel.ISupportInitialize)chartDiag).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Label label1;
        private Button buttonOpenFile;
        private Button buttonDone;
        private Button buttonHelp;
        private GroupBox groupBox2;
        private DataGridView dataGridViewNums;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartDiag;
    }
}
