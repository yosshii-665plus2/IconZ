namespace IconZ
{
    public partial class Animation : UserControl
    {
        private readonly System.Windows.Forms.Timer anime_timer;
        private double time = 0;
        private int a = 0;
        private int b = 0;

        public Action endsine = () => { };

        public Animation()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            components ??= new System.ComponentModel.Container();
            anime_timer = new System.Windows.Forms.Timer(components)
            {
                Interval = 16
            };
            anime_timer.Tick += anime_timer_Tick;
            anime_timer.Start();

            var slider1 = new TrackBar { Minimum = -1000, Maximum = 1000, Value = 0, Width = 200 };
            slider1.Scroll += (_, __) =>
            {
                a = slider1.Value;
                this.Invalidate();
            };
            this.Controls.Add(slider1);

            var slider2 = new TrackBar { Minimum = -1000, Maximum = 1000, Value = 0, Location = new Point(200, 20) };
            slider2.Scroll += (_, __) =>
            {
                b = slider2.Value;
                this.Invalidate();
            };
            this.Controls.Add(slider2);
        }


        protected override void OnPaint(PaintEventArgs e)
        {
            var dots = make_dots(-0.03f, 150, 200, 45);

            using (var brush = new SolidBrush(Color.Black))
            {
                e.Graphics.FillPolygon(brush, dots);
            }


            base.OnPaint(e);
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            using (var font = new Font("Meiryo UI", 12f, FontStyle.Bold))
            using (var brush = new SolidBrush(Color.Black))
            {
                e.Graphics.DrawString(a.ToString() + " " + b.ToString(), font, brush, 10f, 250f);
            }
        }
        private PointF[] make_dots(float curve, float x_0, float y_0, float theta)
        {
            const int dot_Quan = 100;
            float wide_coef(int i)
            {
                float a = 1 - (i / (float)dot_Quan);
                return a * 25;
            }


            List<PointF> dots = [];
            bool go = false;
            float f(float i)
            {
                float ans = curve / 10 * i * i;
                return ans;
            }
            double f_dassh_cross_arg(float i)
            {
                if (curve == 0 || i == 0) return Math.Atan2(double.PositiveInfinity, double.Epsilon);
                double a = curve / 10 * 2 * i;
                double ans = -1 / a;
                return Math.Atan2(-1, a);
            }
            do
            {

                go = !go;
                for (int i = (go ? 0 : dot_Quan - 1); go ? (i < dot_Quan) : (i >= 0); i = (go ? i + 1 : i - 1))
                {
                    PointF dot = new PointF(x_0, y_0);

                    dot.X += i*2 * (float)Math.Cos(2 * Math.PI * theta / 360) + f(i) * (float)Math.Sin(2 * Math.PI * theta / 360);
                    dot.Y += f(i) * (float)Math.Cos(2 * Math.PI * theta / 360) + i*2 * (float)Math.Sin(2 * Math.PI * theta / 360);

                    dot.X += (go ? 1 : -1) * wide_coef(i) * (float)Math.Cos(2 * Math.PI * theta / 360 + f_dassh_cross_arg(i));
                    dot.Y += (go ? 1 : -1) * wide_coef(i) * (float)Math.Sin(2 * Math.PI * theta / 360 + f_dassh_cross_arg(i));
                    dots.Add(dot);
                }

            } while (go);
            for (int i = 0; i < 180; i++)
            {
                PointF dot = new PointF(x_0, y_0);
                dot.X += -1 * wide_coef(0) * (float)Math.Cos(2 * Math.PI * (theta + i+90) / 360);
                dot.Y += -1 * wide_coef(0) * (float)Math.Sin(2 * Math.PI * (theta + i+90) / 360);
                dots.Add(dot);
            }
            return dots.ToArray();
        }

        private void Animation_Load(object sender, EventArgs e)
        {
        }

        private void anime_timer_Tick(object? sender, EventArgs e)
        {
            //time += 0.016;
            this.Invalidate();
            if (time > 1.6) endsine.Invoke();
        }
    }
}
