using System.Security;

Rando idk = new();
Fisk spelare = new Fisk();

Console.WriteLine("Välkommen till Elis Fiskespel! Du ska fånga så många och ovanliga fiskar du kan!");
Console.WriteLine("Tryck på enter för att starta spelet.");
Console.ReadLine();

Console.WriteLine("Vad vill du heta?");
spelare.name = Console.ReadLine() ?? string.Empty;
Console.WriteLine($"Tjena {spelare.name} trevligt att träffas!");
Console.WriteLine("Nu när spelet har börjat, du har ett nybrjar fiskespö och kan fångamellan 1-2 fiskar. Hur många vill du dra upp.");


while(true)
 {
  
    int numbOfFish = 0;
    while(true)
    
    {

       if (int.TryParse(Console.ReadLine(), out numbOfFish)
            && (numbOfFish == 1 || numbOfFish == 2))
       {
            
        break;

       }

        Console.WriteLine("Try again!");
        
    
    }

    spelare.xpAdd(numbOfFish);
    Console.WriteLine($"Nice {spelare.name}, du fångade {numbOfFish} fiskar! och fick därför {numbOfFish} XP, din totala xp är {spelare.xp}");
    spelare.levelUp();
    Console.WriteLine("hur många fiskar vill du fånga denna gång?");

    // idk.Rnd();
}