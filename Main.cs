namespace ClassCOS
{
    public partial class Main : Form
    {
        public Main()
        {
            InitializeComponent();
        }

        private void Start_Click(object sender, EventArgs e)
        {
            Start ShowStart = new Start();
            ShowStart.ShowDialog();
        }
    }
}
