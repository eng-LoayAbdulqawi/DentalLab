using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
namespace dental_lab
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }


        SqlConnection conn = new SqlConnection();
       SqlCommand cmd;


        //دالة تعبئة قائمة الاشهر
       private void LoadMonths()
       {
           string[] months =
    {
        "الكل",
        "يناير",
        "فبراير",
        "مارس",
        "أبريل",
        "مايو",
        "يونيو",
        "يوليو",
        "أغسطس",
        "سبتمبر",
        "أكتوبر",
        "نوفمبر",
        "ديسمبر"
    };

           cmbMonth.Items.AddRange(months);

           // تحديد الشهر الحالي
           cmbMonth.SelectedIndex = DateTime.Today.Month;
       }



        //دالة الرسم البياني وتحميل البيانات من قاعدة البيانات

        private void LoadDoctorsChart()
{
    try
    {
        int year = dtpYear.Value.Year;
        int month = cmbMonth.SelectedIndex;

        DateTime startDate;
        DateTime endDate;

        if (month == 0)
        {
            // جميع أشهر السنة
            startDate = new DateTime(year, 1, 1);
            endDate = startDate.AddYears(1);
        }
        else
        {
            // الشهر المحدد
            startDate = new DateTime(year, month, 1);
            endDate = startDate.AddMonths(1);
        }

        string query = @"
            SELECT
                d.Doctor_Name,
                ISNULL(SUM(c.Case_Number), 0) AS TotalCases

            FROM Doctors d

            LEFT JOIN Cases c
                ON d.Doctor_ID = c.Doctor_ID
                AND c.Receive_Date >= @StartDate
                AND c.Receive_Date < @EndDate

            GROUP BY
                d.Doctor_ID,
                d.Doctor_Name

            ORDER BY
                d.Doctor_ID;
        ";

        using (SqlConnection conn = new SqlConnection(@"Data Source=DESKTOP-M1162CL;Initial Catalog=DentalLab;Integrated Security=True"))
        using (SqlCommand cmd = new SqlCommand(query, conn))
        {
            cmd.Parameters.Add("@StartDate", SqlDbType.Date).Value = startDate;
            cmd.Parameters.Add("@EndDate", SqlDbType.Date).Value = endDate;

            conn.Open();

            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                chartDoctors.Series.Clear();

                Series series = new Series("عدد الحالات");

                series.ChartType = SeriesChartType.Column;
                series.IsValueShownAsLabel = true;
                series.LabelFormat = "N0";

                while (reader.Read())
                {
                    string doctorName =
                        reader["Doctor_Name"].ToString();

                    int totalCases =
                        Convert.ToInt32(reader["TotalCases"]);

                    series.Points.AddXY(doctorName, totalCases);
                }

                chartDoctors.Series.Add(series);

                chartDoctors.ChartAreas[0].AxisX.Title = "اسم الدكتور";
                chartDoctors.ChartAreas[0].AxisY.Title = "عدد الحالات";
                chartDoctors.ChartAreas[0].AxisY.Minimum = 0;

                chartDoctors.Titles.Clear();

                string period;

                if (month == 0)
                {
                    period = string.Format("جميع الأشهر - {0}", year);
                }
                else
                {
                    period = string.Format("{0} - {1}", cmbMonth.Text, year);
                }

                chartDoctors.Titles.Clear();

                chartDoctors.Titles.Add(
                    string.Format("عدد الحالات لكل دكتور ({0})", period)
                );
            }
        }
    }
    catch (SqlException)
    {
        MessageBox.Show(
            "تعذر الاتصال بقاعدة البيانات. يرجى التحقق من الاتصال والمحاولة مجدداً.",
            "خطأ في قاعدة البيانات",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error
        );
    }
    catch (Exception ex)
    {
        MessageBox.Show(
            "حدث خطأ أثناء تحميل الإحصائيات:\n" + ex.Message,
            "خطأ",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error
        );
    }
}

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
   
        LoadMonths();

        LoadDoctorsChart();

         string   query = @"select isnull(SUM(Case_Number) ,0) from Cases";
         using (conn = new SqlConnection(@"Data Source=DESKTOP-M1162CL;Initial Catalog=DentalLab;Integrated Security=True"))
            using (cmd = new SqlCommand(query, conn))
            {
                conn.Open();
                object result = cmd.ExecuteScalar();
                case_total.Text = result.ToString();
            }

            
           string query2 = @"select isnull(SUM(Case_Number) ,0) from Cases where Receive_Date = @today";

           using (conn = new SqlConnection(@"Data Source=DESKTOP-M1162CL;Initial Catalog=DentalLab;Integrated Security=True"))
            using (cmd = new SqlCommand(query2, conn))
            {
               SqlParameter p = cmd.Parameters.Add("@today",SqlDbType.Date);
                p.Value = DateTime.Today;
                conn.Open();
                object result = cmd.ExecuteScalar();
                 today_total.Text = result.ToString();
            }


           string query3 = @"select isnull(SUM(Price) ,0) from Cases";
           using (conn = new SqlConnection(@"Data Source=DESKTOP-M1162CL;Initial Catalog=DentalLab;Integrated Security=True"))
           using (cmd = new SqlCommand(query3,conn))
           {
               conn.Open();
               object result = cmd.ExecuteScalar();
               price_total.Text = result.ToString();

           }


           string query4 = @"select isnull(SUM(Amount_Paid) ,0) from Cases";
           using (conn = new SqlConnection(@"Data Source=DESKTOP-M1162CL;Initial Catalog=DentalLab;Integrated Security=True"))
           using (cmd = new SqlCommand(query4, conn))
           {
               conn.Open();
               object result = cmd.ExecuteScalar();
               total_paid.Text = result.ToString();

           }


        }

        private void cmbMonth_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadDoctorsChart();
        }

        private void dtpYear_ValueChanged(object sender, EventArgs e)
        {
            LoadDoctorsChart();
        }
    }
}
