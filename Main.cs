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
            SetShow SetShow_Show = new SetShow();
            SetShow_Show.ShowDialog();
        }

        private void Ch_Click(object sender, EventArgs e)
        {
            var f = Application.OpenForms.OfType<ShowSeat>().FirstOrDefault();
            f?.Close();
            Click.Visible = false;
        }

        private void OTimer_Tick(object sender, EventArgs e)
        {
            if (Application.OpenForms.OfType<ShowSeat>().Any())
            {
                Global.ShowSeatIsOpen = true;
                Click.Visible = true;
            }
            else
            {
                Global.ShowSeatIsOpen = false;
                Click.Visible = false;
            }
        }

        private void Main_Load(object sender, EventArgs e)
        {
            OTimer.Start();
        }
    }
}
