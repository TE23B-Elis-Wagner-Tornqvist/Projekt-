public class Fiskare
{
    public int antalFisk = 0;
     public int xp = 0;
     public int maxFisk = 2;
     public string name = "";
      public List<string> namnFisk = ["Grasshug", "Brinche", "Bornosourus", "Scorote", "Morris"];    //lista med fisk namn

    public void levelUp()
    {
        if (xp > 5)
        {
            Console.WriteLine("Du låste upp fiskespö nummer 2! Du kan nu fånga max 4 fiskar.");    //lvl up fiskespö
            maxFisk = 4;
        }
    }

    public void xpAdd(int numbOfFish)
    {
        xp += numbOfFish;       //Hur mycket xp man får
    }





}
