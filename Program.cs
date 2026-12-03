namespace Lab4_Sharp;

class Program
{
    static void Main(string[] args)
    {
        ILab lab = new Lab4();
        MenuTUI menu = new MenuTUI(lab.AllActions());

        menu.Run();
    }
}