using Tyuiu.GusevaAS.Sprint6.Task3.V25.Lib;

namespace Tyuiu.GusevaAS.Sprint6.Task3.V25
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        DataService ds = new DataService();
        int[,] mtrx = new int[5, 5] { {  14,   5,  -9,  18,  21 },
                                      {  -5, -12, -12,   4,  28 },
                                      {  27,  -2, -14,  23,  27 },
                                      { -19, -15,  17,  15,   1 },
                                      {  33,   2,   6,  24,  24 } };

        private void FormMain_Load(object sender, EventArgs e)
        {
            int rows = mtrx.GetUpperBound(0) + 1;
            int columns = mtrx.Length / rows;

            dataGridViewMatrix.ColumnCount = columns;
            dataGridViewMatrix.RowCount = rows;

            for (int i = 0; i < columns; i++)
            {
                dataGridViewMatrix.Columns[i].Width = 35;
            }

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    dataGridViewMatrix.Rows[i].Cells[j].Value = Convert.ToString(mtrx[i, j]);
                }
            }
        }

        private void buttonDone_Click(object sender, EventArgs e)
        {
            int[,] resMatrix = ds.Calculate(mtrx);

            int rows = resMatrix.GetUpperBound(0) + 1;
            int columns = resMatrix.Length / rows;

            dataGridViewResult.ColumnCount = columns;
            dataGridViewResult.RowCount = rows;

            for (int i = 0; i < columns; i++)
            {
                dataGridViewResult.Columns[i].Width = 35;
            }

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    dataGridViewResult.Rows[i].Cells[j].Value = Convert.ToString(resMatrix[i, j]);
                }
            }
        }

        private void buttonHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 3 выполнила студентка группы РППб-26-1 Гусева Алиса Степановна", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
