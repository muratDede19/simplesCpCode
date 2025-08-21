using System;
using System.Data;
using System.Diagnostics.Tracing;
using System.Reflection;

namespace SimpexCPCode
{
    public partial class Form1 : Form
    {
        const int CMAX = 10;
        const int VMAX = 10;
        public int NC, NV, NOPTIMAL, P1, P2, XERR;
        //    public int NC, NV, isOptimal, pivotRow, pivotColumn, errorIndicator;
        public double[,] tableau = new double[CMAX, VMAX];
        public Form1()
        {
            InitializeComponent();
        }
        void Data()
        {
            double coefficient1, coefficient2;
            char maximizeOption;
            Console.WriteLine("\n SIMPLEX METHOD\n");
            Console.Write(" MAXIMIZE (Y/N) ? ");
            maximizeOption = Console.ReadKey().KeyChar;
            Console.WriteLine();
            Console.Write("\n NUMBER OF VARIABLES OF THE FUNCTION ? ");
            NC = int.Parse(textBox1.Text);// int.Parse(Console.ReadLine());

            Console.Write("\n NUMBER OF CONSTRAINTS ? ");
            NC = int.Parse(textBox2.Text);// int.Parse(Console.ReadLine());

            coefficient1 = (maximizeOption == 'Y' || maximizeOption == 'y') ? 1.0 : -1.0;

            Console.WriteLine("\n INPUT COEFFICIENTS OF THE FUNCTION:");
            for (int j = 1; j <= NV; j++)
            {
                Console.Write($" #{j} ? ");
                coefficient2 = double.Parse(Console.ReadLine());
                tableau[1, j + 1] = coefficient2 * coefficient1;
            }

            Console.Write(" Right hand side ? ");
            coefficient2 = double.Parse(Console.ReadLine());
            tableau[1, 1] = coefficient2 * coefficient1;

            for (int i = 1; i <= NC; i++)
            {
                Console.Write($"\n CONSTRAINT #{i}:\n");
                for (int j = 1; j <= NV; j++)
                {
                    Console.Write($" #{j} ? ");
                    coefficient2 = double.Parse(Console.ReadLine());
                    tableau[i + 1, j + 1] = -coefficient2;
                }
                Console.Write(" Right hand side ? ");
                tableau[i + 1, 1] = double.Parse(Console.ReadLine());
            }

            Console.WriteLine("\n\n RESULTS:\n");
            for (int j = 1; j <= NV; j++) tableau[0, j + 1] = j;
            for (int i = NC + 1; i <= NC + NC; i++) tableau[i - NC + 1, 0] = i;
        }


        void Pivot()
        {
            double rap, v, xMax;
            int i, j;
            xMax = 0.0;
            for (j = 2; j <= NC + 1; j++)
            {
                if (tableau[1, j] > 0.0 && tableau[1, j] > xMax)
                {
                    xMax = tableau[1, j];
                    P2 = j;
                }
            }
            rap = 999999.0;
            for (i = 2; i <= NC + 1; i++)
            {
                if (tableau[i, P2] >= 0.0) goto e10;
                v = Math.Abs(tableau[i, 1] / tableau[i, P2]);
                if (v < rap)
                {
                    rap = v;
                    P1 = i;
                }
                e10:;
            }
            v = tableau[0, P2];
            tableau[0, P2] = tableau[P1, 0];
            tableau[P1, 0] = v;
        }
        void Formula()
        {
            int I, J;
            for (I = 1; I <= NC + 1; I++)
            {
                if (I == P1) goto e70;
                for (J = 1; J <= NC + 1; J++)
                {
                    if (J == P2) goto e60;
                    tableau[I, J] -= tableau[P1, J] * tableau[I, P2] / tableau[P1, P2];
                    e60:;
                }
                e70:;
            }
            tableau[P1, P2] = 1.0 / tableau[P1, P2];
            for (J = 1; J <= NC + 1; J++)
            {
                if (J == P2) goto e100;
                tableau[P1, J] *= Math.Abs(tableau[P1, P2]);
                e100:;
            }
            for (I = 1; I <= NC + 1; I++)
            {
                if (I == P1) goto e110;
                tableau[I, P2] *= tableau[P1, P2];
                e110:;
            }
        }



        void Simplex()
        {
            //e10:
            Pivot();
            Formula();
            Optimize();
            //if (isOptimal == 1) goto e10;
        }
        void Optimize()
        {
            int I, J;
            for (I = 2; I <= NC + 1; I++)
                if (tableau[I, 1] < 0.0) XERR = 1;
            NOPTIMAL = 0;
            if (XERR == 1) return;
            for (J = 2; J <= NV + 1; J++)
                if (tableau[1, J] > 0.0) NOPTIMAL = 1;
        }
        void Results()
        {
            int i, j;
            if (XERR == 0) goto e30;
            Console.WriteLine(" NO SOLUTION.");
            goto e100;
            e30:
            for (i = 1; i <= NV; i++)
                for (j = 2; j <= NC + 1; j++)
                {
                    if (tableau[j, 0] != 1.0 * i) goto e70;
                    Console.WriteLine($" VARIABLE #{i}: {tableau[j, 1]}");
                    e70:;
                }
            Console.WriteLine($"\n ECONOMIC FUNCTION: {tableau[1, 1]}");
            e100:
            Console.WriteLine();
        }
        void CreateMatrix()
        {

            //if (checkBox2.Checked)
            //{

            //}

           DataTable SimplexTable = new DataTable("Simplex");
            //employeesTable.Columns.Add("ID", typeof(int));
            int intRow = int.Parse(textBox1.Text);
            int intColunm = int.Parse(textBox2.Text);
            DataRow ? dataRow;
            for (int i = 0; i < intColunm; i++)
            {
                // dataRow.ItemArray[i] = 0;
                SimplexTable.Columns.Add("ID" + i.ToString(), typeof(int));

            }

           // DataTable dt = new DataTable("Employees");
            for (int i = 0; i < intColunm; i++)
            {
                dataRow= SimplexTable.NewRow();
                SimplexTable.Rows.Add(dataRow);
                //  dr[dc.ColumnName] = o.GetType().GetProperty(dc.ColumnName).GetValue(o, null);
                // dr.Columns.Add(new DataColumn());
            }

            dataGridView1.DataSource = SimplexTable;
            button2.Visible = true;
            //foreach (DataColumn dc in )
            //{

            //    dr[dc.ColumnName] = o.GetType().GetProperty(dc.ColumnName).GetValue(o, null);

            //}

            //dt.Rows.Add(dr);

            //foreach (PropertyInfo pi in t.GetProperties())
            //{

            //    dt.Columns.Add(new DataColumn(pi.Name));

            //}

            //foreach (var o in objects)

            //{

            //    DataRow dr = dt.NewRow();

            //    foreach (DataColumn dc in dt.Columns)

            //    {

            //        dr[dc.ColumnName] = o.GetType().GetProperty(dc.ColumnName).GetValue(o, null);

            //    }

            //    dt.Rows.Add(dr);

            //}

            //  return dt;
        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            CreateMatrix();
         //   Data();
        }
    

        private void button1_Click(object sender, EventArgs e)
        {
            CreateMatrix();
        }
    }

}