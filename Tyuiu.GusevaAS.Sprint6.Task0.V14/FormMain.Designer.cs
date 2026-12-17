namespace Tyuiu.GusevaAS.Sprint6.Task0.V14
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
            groupBox1 = new GroupBox();
            textBox1 = new TextBox();
            pictureBoxFormula = new PictureBox();
            groupBox2 = new GroupBox();
            textBoxVarX = new TextBox();
            label1 = new Label();
            groupBox3 = new GroupBox();
            label2 = new Label();
            textBoxResult = new TextBox();
            buttonHelp = new Button();
            buttonDone = new Button();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxFormula).BeginInit();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(textBox1);
            groupBox1.Controls.Add(pictureBoxFormula);
            groupBox1.Location = new Point(23, 18);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(520, 155);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Условие";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(6, 22);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.ReadOnly = true;
            textBox1.Size = new Size(354, 60);
            textBox1.TabIndex = 1;
            textBox1.Text = "Дано выражение вычислить его значение при x = 3, результат вывести в TextBox.\r\nОкруглить до трёх знаков после запятой.";
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // pictureBoxFormula
            // 
            pictureBoxFormula.Image = Properties.Resources._1primer;
            pictureBoxFormula.Location = new Point(366, 22);
            pictureBoxFormula.Name = "pictureBoxFormula";
            pictureBoxFormula.Size = new Size(124, 53);
            pictureBoxFormula.SizeMode = PictureBoxSizeMode.AutoSize;
            pictureBoxFormula.TabIndex = 0;
            pictureBoxFormula.TabStop = false;
            pictureBoxFormula.Click += pictureBox1_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(textBoxVarX);
            groupBox2.Controls.Add(label1);
            groupBox2.Location = new Point(23, 179);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(251, 85);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Ввод данных";
            groupBox2.Enter += groupBox1_Enter_1;
            // 
            // textBoxVarX
            // 
            textBoxVarX.Location = new Point(6, 37);
            textBoxVarX.Name = "textBoxVarX";
            textBoxVarX.Size = new Size(96, 23);
            textBoxVarX.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 19);
            label1.Name = "label1";
            label1.Size = new Size(89, 15);
            label1.TabIndex = 0;
            label1.Text = "Переменная X:";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(label2);
            groupBox3.Controls.Add(textBoxResult);
            groupBox3.Location = new Point(280, 179);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(263, 85);
            groupBox3.TabIndex = 2;
            groupBox3.TabStop = false;
            groupBox3.Text = "Вывод данных";
            groupBox3.Enter += groupBox2_Enter;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 19);
            label2.Name = "label2";
            label2.Size = new Size(63, 15);
            label2.TabIndex = 1;
            label2.Text = "Результат:";
            label2.Click += label2_Click;
            // 
            // textBoxResult
            // 
            textBoxResult.Location = new Point(6, 37);
            textBoxResult.Name = "textBoxResult";
            textBoxResult.Size = new Size(100, 23);
            textBoxResult.TabIndex = 0;
            // 
            // buttonHelp
            // 
            buttonHelp.Location = new Point(402, 274);
            buttonHelp.Name = "buttonHelp";
            buttonHelp.Size = new Size(27, 23);
            buttonHelp.TabIndex = 3;
            buttonHelp.Text = "?";
            buttonHelp.UseVisualStyleBackColor = true;
            buttonHelp.Click += buttonHelp_Click;
            // 
            // buttonDone
            // 
            buttonDone.Location = new Point(435, 274);
            buttonDone.Name = "buttonDone";
            buttonDone.Size = new Size(108, 23);
            buttonDone.TabIndex = 4;
            buttonDone.Text = "Выполнить";
            buttonDone.UseVisualStyleBackColor = true;
            buttonDone.Click += buttonDone_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(566, 309);
            Controls.Add(buttonDone);
            Controls.Add(buttonHelp);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 0 | Вариант 14 | Гусева А. С.";
            Load += FormMain_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxFormula).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private TextBox textBox1;
        private PictureBox pictureBoxFormula;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private Label label1;
        private TextBox textBoxVarX;
        private Label label2;
        private TextBox textBoxResult;
        private Button buttonHelp;
        private Button buttonDone;
    }
}
