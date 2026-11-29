namespace IconZ
{
    public partial class Form1 : Form
    {
        Animation? opening = new Animation() { Dock = DockStyle.Fill };
        MainControl? main;
        bool in_opening = true;
        public Form1()
        {
            InitializeComponent();
            opening.endsine += anime_end;
            this.Controls.Add(opening);
        }

        private void anime_end()
        {
            if (opening != null)
            {
                in_opening = false;
                opening.Dispose();
                main = new MainControl() { Dock = DockStyle.Fill };
                this.Controls.Add(main);
            }
        }
    }
}