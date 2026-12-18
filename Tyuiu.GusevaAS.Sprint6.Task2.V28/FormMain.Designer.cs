namespace Tyuiu.GusevaAS.Sprint6.Task2.V28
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
            pictureBox1 = new PictureBox();
            label1 = new Label();
            groupBox2 = new GroupBox();
            buttonDone = new Button();
            buttonHelp = new Button();
            label3 = new Label();
            textBoxStopStep = new TextBox();
            textBoxStartStep = new TextBox();
            label2 = new Label();
            groupBox3 = new GroupBox();
            dataGridViewFunction = new DataGridView();
            X = new DataGridViewTextBoxColumn();
            F = new DataGridViewTextBoxColumn();
            label4 = new Label();
            chartFunction = new System.Windows.Forms.DataVisualization.Charting.Chart();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewFunction).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chartFunction).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(pictureBox1);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(5, 22);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(379, 214);
            groupBox1.TabIndex = 3;
            groupBox1.TabStop = false;
            groupBox1.Text = "Условие";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources._3primer;
            pictureBox1.Location = new Point(6, 95);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(334, 68);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 19);
            label1.Name = "label1";
            label1.Size = new Size(359, 30);
            label1.TabIndex = 0;
            label1.Text = "Протабулировать функцию f(x) на заданном диапазоне.\r\nРезультат вывести в DataGridView и построить график функции.";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(buttonDone);
            groupBox2.Controls.Add(buttonHelp);
            groupBox2.Controls.Add(label3);
            groupBox2.Controls.Add(textBoxStopStep);
            groupBox2.Controls.Add(textBoxStartStep);
            groupBox2.Controls.Add(label2);
            groupBox2.Location = new Point(5, 242);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(379, 115);
            groupBox2.TabIndex = 4;
            groupBox2.TabStop = false;
            groupBox2.Text = "Ввод данных";
            // 
            // buttonDone
            // 
            buttonDone.BackColor = Color.Green;
            buttonDone.FlatStyle = FlatStyle.Flat;
            buttonDone.Location = new Point(270, 37);
            buttonDone.Name = "buttonDone";
            buttonDone.Size = new Size(96, 38);
            buttonDone.TabIndex = 5;
            buttonDone.Text = "Выполнить";
            buttonDone.UseVisualStyleBackColor = false;
            buttonDone.Click += buttonDone_Click;
            buttonDone.MouseDown += buttonDone_MouseDown;
            buttonDone.MouseEnter += buttonDone_MouseEnter;
            buttonDone.MouseLeave += buttonDone_MouseLeave;
            // 
            // buttonHelp
            // 
            buttonHelp.BackColor = SystemColors.Highlight;
            buttonHelp.FlatStyle = FlatStyle.Flat;
            buttonHelp.Location = new Point(279, 81);
            buttonHelp.Name = "buttonHelp";
            buttonHelp.Size = new Size(77, 28);
            buttonHelp.TabIndex = 4;
            buttonHelp.Text = "Справка";
            buttonHelp.UseVisualStyleBackColor = false;
            buttonHelp.Click += buttonHelp_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(117, 19);
            label3.Name = "label3";
            label3.Size = new Size(75, 15);
            label3.TabIndex = 3;
            label3.Text = "Конец шага:";
            // 
            // textBoxStopStep
            // 
            textBoxStopStep.Location = new Point(117, 49);
            textBoxStopStep.Name = "textBoxStopStep";
            textBoxStopStep.Size = new Size(100, 23);
            textBoxStopStep.TabIndex = 2;
            textBoxStopStep.Text = "5";
            // 
            // textBoxStartStep
            // 
            textBoxStartStep.Location = new Point(6, 49);
            textBoxStartStep.Name = "textBoxStartStep";
            textBoxStartStep.Size = new Size(100, 23);
            textBoxStartStep.TabIndex = 1;
            textBoxStartStep.Text = "-5";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 19);
            label2.Name = "label2";
            label2.Size = new Size(72, 15);
            label2.TabIndex = 0;
            label2.Text = "Старт шага:";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(chartFunction);
            groupBox3.Controls.Add(dataGridViewFunction);
            groupBox3.Controls.Add(label4);
            groupBox3.Location = new Point(390, 22);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(527, 335);
            groupBox3.TabIndex = 5;
            groupBox3.TabStop = false;
            groupBox3.Text = "Вывод данных";
            // 
            // dataGridViewFunction
            // 
            dataGridViewFunction.AllowUserToAddRows = false;
            dataGridViewFunction.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewFunction.Columns.AddRange(new DataGridViewColumn[] { X, F });
            dataGridViewFunction.Location = new Point(6, 37);
            dataGridViewFunction.Name = "dataGridViewFunction";
            dataGridViewFunction.ReadOnly = true;
            dataGridViewFunction.RowHeadersVisible = false;
            dataGridViewFunction.Size = new Size(203, 292);
            dataGridViewFunction.TabIndex = 1;
            // 
            // X
            // 
            X.HeaderText = "X";
            X.Name = "X";
            X.ReadOnly = true;
            // 
            // F
            // 
            F.HeaderText = "F(x)";
            F.Name = "F";
            F.ReadOnly = true;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(6, 19);
            label4.Name = "label4";
            label4.Size = new Size(63, 15);
            label4.TabIndex = 0;
            label4.Text = "Результат:";
            // 
            // chartFunction
            // 
            chartArea2.Name = "ChartArea1";
            chartFunction.ChartAreas.Add(chartArea2);
            chartFunction.Location = new Point(215, 37);
            chartFunction.Name = "chartFunction";
            series2.ChartArea = "ChartArea1";
            series2.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Spline;
            series2.Name = "Series1";
            chartFunction.Series.Add(series2);
            chartFunction.Size = new Size(300, 292);
            chartFunction.TabIndex = 2;
            chartFunction.Text = "chart1";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(925, 367);
            Controls.Add(groupBox1);
            Controls.Add(groupBox2);
            Controls.Add(groupBox3);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 2 | Вариант 28 | Гусева А. С.";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewFunction).EndInit();
            ((System.ComponentModel.ISupportInitialize)chartFunction).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private PictureBox pictureBox1;
        private Label label1;
        private GroupBox groupBox2;
        private Button buttonDone;
        private Button buttonHelp;
        private Label label3;
        private TextBox textBoxStopStep;
        private TextBox textBoxStartStep;
        private Label label2;
        private GroupBox groupBox3;
        private Label label4;
        private DataGridView dataGridViewFunction;
        private DataGridViewTextBoxColumn X;
        private DataGridViewTextBoxColumn F;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartFunction;
    }
}
