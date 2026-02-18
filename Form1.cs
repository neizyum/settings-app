using System;
using System.Diagnostics.CodeAnalysis;
using System.Security.Cryptography.X509Certificates;

namespace settings_app
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e) { }

        /// <summary>0. any <br/>1. x=0 <br/> 2. x=-c/b (bx+c) <br/> 3. sqrt(-c/a) (ax^2+c) <br/> 4. -b/a (x(ax+b)) <br/> 5:D <br/> no roots <br/> -1(cx=0) -3(sqrt-) -5(D-)</summary>
        ///<returns>тип уравнения</returns>
        static int Type(double a, double b, double c)
        {
            if (a == 0 && b == 0 && c == 0) return 0;
            if ((a != 0 && b == 0 && c == 0) || (a == 0 && b != 0 && c == 0)) return 1;
            if (a == 0 && b == 0 && c != 0) return -1;
            if (a == 0 && b != 0 && c != 0) return 2;
            if (a != 0 && b == 0 && c != 0) return 3;
            if (a != 0 && b != 0 && c == 0) return 4;
            return 5;
        }
        /// <summary>все расчеты в зависимости от типа уравнения тут</summary>
        /// <returns>[type,x1,x2,D] <br/>если тайп отрицательный - нет корней </returns>
        static double[] calc(double a, double b, double c)
        {
            double[] re = new double[4];
            re[0] = Type(a, b, c);
            switch (re[0])
            {
                case 2:
                    re[1] = -c / b;
                    break;
                case 3:
                    if (-c / a >= 0)
                    {
                        re[1] = Math.Sqrt(-c / a);
                    }
                    else re[0] = -3;
                    break;
                case 4:
                    re[2] = -b / a;
                    break;
                case 5:
                    double D = b * b - 4 * a * c;
                    re[3] = D;
                    if (D >= 0)
                    {
                        re[1] = -b + Math.Sqrt(D) / 2.0;
                        re[2] = -b - Math.Sqrt(D) / 2.0;
                    }
                    else re[0] = -5;
                    break;
            }
            re[1] = Math.Round(re[1], 2);
            re[2] = Math.Round(re[2], 2);
            re[3] = Math.Round(re[3], 2); //тут проще округлить чтоб потом не возиться

            return re;
        }
        /// <summary>проверит положительное число нет и вернет его со знаком для отображения </summary>
        static string tos(double a)
        {
            if (a >= 0) return $"+{a}";
            return $"{a}";
        }
        /// <summary>для работы фишки что пустая строка = 0 и сразу вернет дробь правильным форматом</summary>
        static double check(string a)
        {
            if (a == "") return 0;
            return double.Parse(a.Replace(',', '.'));
        }
        /// <summary>вся телега с изменением текстбокса, возвращает исходные состояния и проверки тутже на число</summary>
        private void check(TextBox tb)
        {
            button1.Enabled = true;
            tb.ForeColor = Color.Black;
            Ansver.Text = "Enter numbers . . .";
            label1.Text = "ax²+bx+c=0";
            info.Visible = false;

            if (tb.Text != "")
            {
                try { double.Parse(tb.Text); }
                catch (FormatException)
                {
                    button1.Enabled = false;
                    tb.ForeColor = Color.Red;
                }
            }

        }
        private void button1_Click_1(object sender, EventArgs e)
        {
            double a = check(TBA.Text);
            double b = check(TBB.Text);
            double c = check(TBC.Text);
            double[] cc = calc(a, b, c);
            string sb = tos(b);
            string sc = tos(c);

            if (cc[0] < 0) Ansver.Text = $"No roots"; // если нет корней
            switch (cc[0]) // в зависимости от типа уравнения выводится инфа
            {
                case 0:
                    label1.Text = "0x=0";
                    Ansver.Text = "Any x";
                    break;
                case 1:
                    label1.Text = $"{a}x²{sb}x{sc}=0";
                    Ansver.Text = "x = 0";
                    break;
                case 2:
                    label1.Text = $"{b}x{sc}=0";
                    Ansver.Text = $"x = {cc[1]}";
                    break;
                case 3:
                    label1.Text = $"{a}x²{sc}=0";
                    Ansver.Text = $"x1 = {cc[1]}\nx2 = -{cc[1]}";
                    break;
                case 4:
                    label1.Text = $"x({a}x{sb})=0";
                    Ansver.Text = $"x1 = 0\nx2 = {cc[2]}";
                    break;
                case 5:
                    label1.Text = $"{a}x²{sb}x{sc}=0";
                    Ansver.Text = $"x1 = {cc[1]}\nx2 = {cc[2]}";
                    info.Text = $"D = {cc[3]}";
                    info.Visible = true;
                    break;
                case -1:
                    label1.Text = $"{c}x=0";
                    break;
                case -3:
                    label1.Text = $"{a}x²{sc}=0";
                    break;
                case -5:
                    label1.Text = $"{a}x²{sb}x{sc}=0";
                    info.Text = $"D = {cc[3]}";
                    info.Visible = true;
                    break;
            }
        }
        private void TBA_TextChanged(object sender, EventArgs e)
        { check((TextBox)sender); }
        private void TBB_TextChanged(object sender, EventArgs e)
        { check((TextBox)sender); }
        private void TBC_TextChanged(object sender, EventArgs e)
        { check((TextBox)sender); }
    }
}
