using System;
using System.IO;
using System.Windows.Forms;
using Tyuiu.GusevaAS.Sprint6.Task5.V27.Lib;

namespace Tyuiu.GusevaAS.Sprint6.Task5.V27
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        DataService ds = new DataService();

        string path = @"C:\Users\alice\source\repos\Tyuiu.GusevaAS.Sprint6\Tyuiu.GusevaAS.Sprint6.Task5.V27\bin\Debug\net8.0-windows\InPutDataFileTask5V27.txt";


        private void buttonDone_Click(object sender, EventArgs e)
        {
            try
            {
                dataGridViewNums.ColumnCount = 2;
                dataGridViewNums.Columns[0].Width = 30;
                dataGridViewNums.Columns[1].Width = 60;

                if (this.chartDiag.ChartAreas.Count == 0)
                {
                    this.chartDiag.ChartAreas.Add(new System.Windows.Forms.DataVisualization.Charting.ChartArea("ChartArea1"));
                }
                if (this.chartDiag.Series.Count == 0)
                {
                    this.chartDiag.Series.Add(new System.Windows.Forms.DataVisualization.Charting.Series("Series1"));
                }

                this.chartDiag.ChartAreas[0].AxisX.Title = "Ось X";
                this.chartDiag.ChartAreas[0].AxisY.Title = "Ось Y";

                chartDiag.Series[0].Points.Clear();
                dataGridViewNums.Rows.Clear();

                double[] numsMass = ds.LoadFromDataFile(path);

                for (int i = 0; i < numsMass.Length; i++)
                {
                    dataGridViewNums.Rows.Add(Convert.ToString(i), Convert.ToString(numsMass[i]));
                    chartDiag.Series[0].Points.AddXY(i, numsMass[i]);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonOpenFile_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process txt = new System.Diagnostics.Process();
            txt.StartInfo.FileName = "notepad.exe";
            txt.StartInfo.Arguments = path;
            txt.Start();
        }

        private void buttonHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 5 выполнила студентка группы РППб-26-1 Гусева Алиса Степановна", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
