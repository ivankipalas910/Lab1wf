using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab1wf
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }


        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                // Зчитуємо значення з текстбоксів
                double xn = Convert.ToDouble(textBox1.Text); // початок
                double xk = Convert.ToDouble(textBox2.Text); // кінець
                double h = Convert.ToDouble(textBox3.Text);  // крок

                // Очищаємо таблицю та графік
                dataGridView1.Rows.Clear();
                chart1.Series.Clear();

                // Створюємо 3 серії для графіка
                chart1.Series.Add("F1(x)");
                chart1.Series.Add("F2(x)");
                chart1.Series.Add("F3(x)");

                chart1.Series["F1(x)"].ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
                chart1.Series["F2(x)"].ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
                chart1.Series["F3(x)"].ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;

                // Цикл для обчислення значень функцій
                for (double x = xn; x <= xk; x += h)
                {
                    double y1 = MathCalc.F1(x);
                    double y2 = MathCalc.F2(x);
                    double y3 = MathCalc.F3(x);

                    // Додаємо рядок у таблицю
                    dataGridView1.Rows.Add(Math.Round(x, 2), Math.Round(y1, 4), Math.Round(y2, 4), Math.Round(y3, 4));

                    // Додаємо точки на графік
                    chart1.Series["F1(x)"].Points.AddXY(x, y1);
                    chart1.Series["F2(x)"].Points.AddXY(x, y2);
                    chart1.Series["F3(x)"].Points.AddXY(x, y3);
                }
            }
            catch
            {
                MessageBox.Show("Перевірте введені дані!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void chart1_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
    }
}
