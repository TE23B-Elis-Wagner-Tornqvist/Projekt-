using System;
using System.Dynamic;


public class Rando : Fisk
{

Random rand = new Random();
int chance;


public void Rnd()
{
    
    int chance = Random.Shared.Next(1, 101);

    

    if(chance <= 10)
        {
            Console.WriteLine($"WOW, du fick en ovanlig fisk! Du fångade {namnFisk[0]} med endast 10% probability");
        }
    if(chance <= 50)
        {
            Console.WriteLine($"Bra fångst, du fick den vanligaste fisken. Du fångade {namnFisk[1]} med 50% probability");
        }
    if(chance <= 5)
        {
            Console.WriteLine($"OMG!, du fick den ovanligaste fisken! Du fångade {namnFisk[2]} med endast 5% probability");
        }
    if(chance <= 20)
        {
            Console.WriteLine($"snyggt du fick en rätt så ovanlig fisk! Du fångade {namnFisk[3]} med endast 20% probability");
        }
    if(chance <= 15)
        {
            Console.WriteLine($"inte dåligt!, Du fångade {namnFisk[4]}, ganska ovanlig ändå! med endast 15% probability");
        }

}

}