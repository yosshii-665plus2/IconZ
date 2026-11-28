namespace IconZ
{
    public partial class Form1 : Form
    {
        animation? opening = new animation();
        main? Main;
        bool in_opening = true;
        public Form1()
        {
            InitializeComponent();
            opening.endsine += anime_end;
            this.Controls.Add(opening);
        }

        public void Form1_Load(object? sender, EventArgs e)
        {

        }
        private void anime_end()
        {
            if (opening != null)
            {
                in_opening = false;
                opening.Dispose();
                Main = new main();
            }
        }
    }
}