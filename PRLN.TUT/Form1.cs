namespace PRLN.TUT
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int ride = int.Parse(txtRides.Text);
            int show = int.Parse(txtShow.Text);
            int combo = int.Parse(txtCombo.Text);
            }
    }
}
class Funworld
{
    private int show;
    private int ride;
    private int combo;

    public int propShow
    {
        get { return show; }
        set { show = value; }
    }
    public int propRide
    {
        get { return ride; }
        set { ride = value; }

    }
    public int propCombo
    {
        get { return combo; }
        set { combo = value; }
    }
    public Funworld()
    {
        show = 0;
        ride = 0;
        combo = 0;

    }
    public Funworld(int show, int Ride, int Combo)
    {
        show = show;
        ride = ride;
        combo = combo;


    }
    public int calcNumberOfTickets(int x, int y, int z)
    {
        return x + y + z;
    }
    public double calcTotalDue(int x, int y, int z) 
    {
        int price1 = x * 100;
       int price2 = y * 100;
       int price3 = z * 100;

        return price1 + price2 + price3;
    }
           


}



