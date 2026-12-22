


// {
//     Character c1 = new Character();
//     Warrior   w1 = new Warrior();
//     Mage m1 = new Mage();
 
//     c1.Attack ();
//     w1.Attack ();
//     m1.Attack ();
// }


// interface Itflyable {public void fly();}


// class Character : Itflyable
// {public void fly(){Console.WriteLine("Character can fly");}

// public virtual void Attack(){Console.WriteLine("Character attacks") ;}
// }

// class Warrior:Character{
//     public override void Attack(){Console.WriteLine("Warrior attacks");}
// }
// class Mage : Character {
// public override void Attack() 
//    { Console.WriteLine("mage attacks");}
//      public void fly(){Console.WriteLine("mage can fly");}
// }

// int[4] marks = new int[4];
// marks[0] = 60;
// marks[1] =70;
// marks[2] = 80;
// marks[3] = 90;
// Console.WriteLine($"First student mark: {marks[0]}");
// Console.WriteLine($"Fisrt student mark: {marks.length}");


int [] prices = {450,120, 890,300};

Array.Sort(prices);

Array.Reverse(prices);
foreach(int price in prices) 

{
    Console.WriteLine($"{price},");
//also have to find highet value array element     
}


var studentScores = new Dictionary<string, int>
{
    {"Aarav", 88},
    {"Aarav",89},//shows that dictionary cannot aggign two values to one variable, remove it to make code work
    {"Priya",94}
};
foreach (var entry in studentScores)
{
    Console.WriteLine($"{entry.Key}: {entry.Value}");

}