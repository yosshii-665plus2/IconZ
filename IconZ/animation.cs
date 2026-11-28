namespace IconZ
{
    public partial class animation : UserControl
    {
        private readonly System.Windows.Forms.Timer anime_timer;
        private double time = 0;
        private int a = 0;
        private int b = 0;

        public Action endsine;

        public animation()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            this.ClientSize = new Size(600, 500);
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
            var dots = make_dots(0.3f,9,9);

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
        private PointF[] make_dots(float curve, float x_0, float y_0)
        {
            const int t = 100;
            float theta = 45;

            List<PointF> dots = [];
            bool go = false;
            do
            {
                go = !go;
                for (int i = (go ? 0 : t); go ? (i < t) : (i > 0); i = (go ? i + 1 : i - 1))
                {
                    PointF dot = new PointF(x_0, y_0);
                    dot.X += go ? 3f : -3f;
                    dot.Y += go ? 3f : -3f;
                    dots.Add(dot);
                }

            } while (go);
            return dots.ToArray();
        }

        private void UserControl1_Load(object sender, EventArgs e)
        {
        }

        private void anime_timer_Tick(object? sender, EventArgs e)
        {
            if (time > 1000) endsine.Invoke();
        }
    }
}
