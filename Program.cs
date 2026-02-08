using System.Security;

Rando idk = new();                            //Skapar instans av spelare och random klassen
Fiskare spelare = new Fiskare();

Console.WriteLine("Välkommen till Elis Fiskespel! Du ska fånga så många och ovanliga fiskar du kan!");
Console.WriteLine("Tryck på enter för att starta spelet.");
Console.ReadLine();

Console.WriteLine("Vad vill du heta?");
spelare.name = Console.ReadLine() ?? string.Empty;
Console.WriteLine($"Tjena {spelare.name} trevligt att träffas!");
Console.WriteLine("Nu när spelet har börjat, du har ett nybrjar fiskespö och kan fångamellan 1-2 fiskar. Hur många vill du dra upp.");


while(true)    //en loop så man kan fiska flera gånger
 {
  
    spelare.antalFisk = 0;
    while(true)
    
    {

       if (int.TryParse(Console.ReadLine(), out spelare.antalFisk)
            && (spelare.antalFisk > 0 )                                   //måste skriva en siffra mellan 0 och max antalet fiskar
            && (spelare.antalFisk <= spelare.maxFisk))
       {

        break;

       }

        Console.WriteLine("Try again!");
        
    
    }
    idk.Rnd();
    spelare.xpAdd(spelare.antalFisk);
    Console.WriteLine($"Nice {spelare.name}, du fångade {spelare.antalFisk} fiskar! och fick därför {spelare.antalFisk} XP, din totala xp är {spelare.xp}");
    spelare.levelUp();
    Console.WriteLine("hur många fiskar vill du fånga denna gång?");

}