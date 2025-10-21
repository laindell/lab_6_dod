using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lab6
{
    public partial class Form1 : Form
    {
        int N = 1; // розмірність системи
        int i = 0;
        int j = 0;
        int Change;
        double[,] A = new double[6, 6]; // матриця А
        double[] B = new double[6]; // вектор правої частини СЛАР
        double[] X = new double[6]; // вектор розв'язку СЛАР

        bool Gauss(double[,] A, double[] B, int N, double[] X, ref double det)
        {
            double temp, R;
            //прямий хід
            for (int Y_number = 1; Y_number < N; Y_number++) //обходимо всі рядки, окрім останнього (позначимо відповідний рядок за Y)
            {
                //Робимо так, щоб елемент головної діагоналі рядка Y (позначимо його за y) був 1
                temp = A[Y_number, Y_number];
                B[Y_number] /= temp;
                for (int i = 1; i <= N; i++)   //ділимо елементи Y на y
                {
                    A[Y_number, i] /= temp;
                }
                //дії з наступними рядками після Y
                for (int i = Y_number + 1; i <= N; i++)
                {
                    temp = A[i, Y_number];
                    B[i] = (B[Y_number] * temp) - B[i];
                    for (int j = 1; j <= N; j++)
                    {
                        /*множимо відповідний Y[j] на
                        елемент A[y], віднімаємо від цього
                        відповідний елемент рядка і записуємо це
                        фінальне значення на його місце*/

                        A[i, j] = (A[Y_number, j] * temp) - A[i, j];
                    }
                }
            }
            //знаходження рангу матриці
            double rangA = 0;
            for (int i = 0; i < N; i++)
            {
                for (int j = 0; j < N; j++)
                    if (A[i + 1, j + 1] != 0)
                    {
                        rangA++;
                        break;
                    }
            }
            //пошук визначника
            det = A[1, 1];
            for (int i = 2; i <= N; i++)
                det *= A[i, i];
            //перевірка на безліч розв'язків
            if (rangA < N)
            {
                MessageBox.Show("Система має безліч розв'язків!");
                return false;
            }
            //перевірка на виродженість
            if (Math.Abs(det) <= 1E-7)
            {
                MessageBox.Show("Система вироджена!");
                return false;
            }
            //зворотній хід
            X[N] = B[N] / A[N, N];
            for (int i = N - 1; i >= 1; i--)
            {
                R = B[i];
                for (int j = i + 1; j <= N; j++)
                    R -= A[i, j] * X[j];
                X[i] = R;
            }

            return true;
        }
        private void Decomp(int N, ref int Change)
        {
            int i, j, k, imax;
            double max, temp;

            Change = 1;

            // --- Пошук максимального елемента у першому стовпці ---
            max = Math.Abs(A[1, 1]);
            imax = 1;
            for (i = 2; i <= N; i++)
            {
                if (Math.Abs(A[i, 1]) > max)
                {
                    max = Math.Abs(A[i, 1]);
                    imax = i;
                }
            }

            // Якщо потрібно — переставляємо рядки
            if (imax != 1)
            {
                for (j = 1; j <= N; j++)
                {
                    temp = A[1, j];
                    A[1, j] = A[imax, j];
                    A[imax, j] = temp;
                }
                Change = imax; // запам’ятовуємо номер перестановки
            }

            // --- Формуємо перший стовпець L та перший рядок U ---
            for (i = 1; i <= N; i++)
                A[i, 1] = A[i, 1]; // L(і,1) = A(і,1)

            for (j = 2; j <= N; j++)
                A[1, j] = A[1, j] / A[1, 1]; // U(1,j) = A(1,j)/A(1,1)

            // --- Основний цикл LU-розкладу ---
            for (i = 2; i <= N; i++)
            {
                // Формуємо i-й стовпець L
                for (k = i; k <= N; k++)
                {
                    double sum = 0;
                    for (j = 1; j <= i - 1; j++)
                        sum += A[k, j] * A[j, i];
                    A[k, i] = A[k, i] - sum;
                }

                // Формуємо i-й рядок U
                for (k = i + 1; k <= N; k++)
                {
                    double sum = 0;
                    for (j = 1; j <= i - 1; j++)
                        sum += A[i, j] * A[j, k];
                    A[i, k] = (A[i, k] - sum) / A[i, i];
                }
            }

            // Вивід результату LU-розкладу в таблицю C
            for (i = 0; i < N; i++)
                for (j = 0; j < N; j++)
                    C_matrix_dgv.Rows[i].Cells[j].Value = Convert.ToString(Math.Round(A[i + 1, j + 1], 4));
        }// завершення тіла методу Decomp

        private void Solve(int Change, int N)
        {
            int i, j;
            double sum;

            double[] Y = new double[N + 1];

            // Якщо ми переставляли рядки у Decomp — теж переставляємо B
            if (Change != 1)
            {
                double temp = B[1];
                B[1] = B[Change];
                B[Change] = temp;
            }

            // --- Прямий хід (L * Y = B) ---
            Y[1] = B[1] / A[1, 1];
            for (i = 2; i <= N; i++)
            {
                sum = 0;
                for (j = 1; j <= i - 1; j++)
                    sum += A[i, j] * Y[j];
                Y[i] = (B[i] - sum) / A[i, i];
            }

            // --- Зворотний хід (U * X = Y) ---
            X[N] = Y[N];
            for (i = N - 1; i >= 1; i--)
            {
                sum = 0;
                for (j = i + 1; j <= N; j++)
                    sum += A[i, j] * X[j];
                X[i] = Y[i] - sum;
            }
            //
        }


        public Form1()
        {
            InitializeComponent();
        }

        private void BСreateGrid_Click(object sender, EventArgs e)
        {
            bool exc_A = false;
            bool exc_B = false;
            for (i = 1; i <= N; i++)
                for (j = 1; j <= N; j++)
                {
                    try
                    {
                        A[i, j] = Convert.ToDouble(A_matrix_dgv[j - 1, i - 1].Value);
                    }
                    catch
                    {
                        A_matrix_dgv[j - 1, i - 1].Style.ForeColor = Color.Red;
                        exc_A = true;
                    }
                }
            for (j = 0; j < N; j++)
            {
                try
                {
                    B[j + 1] = Convert.ToDouble(B_vector_dgv[0, j].Value);
                }
                catch
                {
                    B_vector_dgv[0, j].Style.ForeColor = Color.Red;
                    exc_B = true;
                }
            }
            if (exc_A || exc_B)
            {
                MessageBox.Show("Помилка введення!");
                return;
            }
            
            switch (comboBox1.SelectedIndex)
            {
                case 0:
                    {
                        Decomp(N, ref Change); // виклик методу Decomp
                        Solve(Change, N); // виклик методу Solve
                        {
                            for (i = 0; i < N; i++)
                                X_vector_dgv[0, i].Value = X[i + 1].ToString();
                            MessageBox.Show("Розв'язок знайдено");
                        }
                    }
                    break;
                case 1:
                    {
                        double det = -1;
                        bool isSolved = Gauss(A, B, N, X, ref det);
                        if (isSolved)
                        {
                            for (i = 0; i < N; i++)
                                X_vector_dgv[0, i].Value = X[i + 1].ToString();
                            MessageBox.Show("Розв'язок знайдено");
                        }
                        else
                            MessageBox.Show("Розв'язок не знайдено!");
                        
                    }
                    break;
                default:
                    MessageBox.Show("Виберіть перше!");
                    break;
            }
        }


        private void Form1_Load(object sender, EventArgs e)
        {
            X_vector_dgv.ReadOnly = true; // заборона введення даних у стовпець розв'язків
                                          // Заборона додавати рядки у гріди матриці А та векторів В та Х.
            A_matrix_dgv.AllowUserToAddRows = false;
            B_vector_dgv.AllowUserToAddRows = false;
            X_vector_dgv.AllowUserToAddRows = false;
            // Кількість стовпців і рядків матриці та векторів встановимо = 1
            A_matrix_dgv.ColumnCount = 1;
            A_matrix_dgv.RowCount = 1;
            X_vector_dgv.ColumnCount = 1;
            X_vector_dgv.RowCount = 1;
            B_vector_dgv.ColumnCount = 1;
            B_vector_dgv.RowCount = 1;
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void NUD_rozmir_ValueChanged(object sender, EventArgs e)
        {
            N = Convert.ToInt16(NUD_rozmir.Value);
            A_matrix_dgv.RowCount = N;
            A_matrix_dgv.ColumnCount = N;
            X_vector_dgv.RowCount = N;
            B_vector_dgv.RowCount = N;
            C_matrix_dgv.RowCount = N;
            C_matrix_dgv.ColumnCount = N;
        }

        private void BClear_Click_1(object sender, EventArgs e)
        {
            for (i = 0; i < N; i++)
                for (j = 0; j < N; j++)
                {
                    A_matrix_dgv[j, i].Value = "";
                    C_matrix_dgv[j, i].Value = "";
                }
            for (j = 0; j < N; j++)
            {
                B_vector_dgv[0, j].Value = "";
                X_vector_dgv[0, j].Value = "";
            }
        }

        private void A_matrix_dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            A_matrix_dgv.CurrentCell.Style.ForeColor = Color.Black;
        }

        private void B_vector_dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            B_vector_dgv.CurrentCell.Style.ForeColor = Color.Black;
        }

        private void X_vector_dgv_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void BClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
