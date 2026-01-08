using System.Runtime.CompilerServices;

public class Fisk
{

public int antalFisk = 0;
public List<string> namnFisk = ["Grasshug", "Brinche", "Bornosourus", "Scorote", "Morris"];
public int xp = 0;
public Dictionary<string, int> fiskar = new Dictionary<string, int>();
public string name = "";
public int maxFisk = 2;



public void Fishes()
{
    fiskar.Add("Grasshug", 10);
    fiskar.Add("Brinche", 50);
    fiskar.Add("bornosourus", 5);
    fiskar.Add("Scorote", 20);
    fiskar.Add("Morris", 15);
}



public void fiskeSpö1()
    {
        
    }

public void levelUp()
    {
        if(xp > 5)
        {
            Console.WriteLine("Du låste upp fiskespö nummer 2!");
            maxFisk = 4;
        }
    }

public void xpAdd(int numbOfFish)
    {
        xp += numbOfFish;
    }

}
