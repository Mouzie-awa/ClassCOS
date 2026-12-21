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

        private void Setting_Click(object sender, EventArgs e)
        {
            Setting ShowSetting = new Setting();
            ShowSetting.ShowDialog();
        }

        private void Show_Click(object sender, EventArgs e)
        {

        }
    }
}
