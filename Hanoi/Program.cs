using System.ComponentModel.Design;
using System.Globalization;
using System.Runtime.Intrinsics.X86;
using System.Security.AccessControl;
using System.Security.Cryptography.X509Certificates;
using Microsoft.VisualBasic;

string mode = args[0].ToLower();

if (!int.TryParse(args[1], out int numberOfDisc)) return;

if (mode == "-recursive")
{
    //define move number so we can track the number of moves it takes to solve the tower
     int moveNumber = 0;
    Recursive(numberOfDisc, 1, 3, ref moveNumber);
    Console.WriteLine($"Solved the towers in {moveNumber} steps.");
}
   
else if (mode == "-iterative")
{
     Iteration(numberOfDisc, 1, 3);
}
   



//Recursive
//Create the fuction and give it a number of discs to use, the starting tower and the end tower.
static void Recursive(int numberOfDisc, int startT, int endT, ref int moveNumber)
{
    int otherT; //Define the "other" tower which is not the starting nor ending position for the finished puzzle.
    
   
    //Function to display the current status of the puzzle via text
     void Status(int numberOfDisc, int startT, int endT, ref int moveNumber)
    {
        Console.WriteLine($"Moved Disc {numberOfDisc} from Tower {startT} to Tower {endT}.");
        moveNumber++;
    }

    //Define the case to solve f(1), the base case, which is also the final move that should be made to solve the puzzle.
    if (numberOfDisc == 1)
    {
        Status(numberOfDisc, startT, endT,ref moveNumber);
        return;
    }
    else
    {
        otherT = 6 - (startT + endT); //Define the "other" Tower by subtracting the sum of the start end end tower, making it possible to define any Tower as start or end point.
        Recursive(numberOfDisc - 1, startT, otherT, ref moveNumber);
        Status(numberOfDisc, startT, endT, ref moveNumber);
        Recursive(numberOfDisc - 1, otherT, endT, ref moveNumber);
    }
   
}

static void Iteration(int numberOfDisc, int startT, int endT)
{
    //Ceate the loop that loops until there are the same amount of discs on the end tower as they were defined when starting.
    int endTDiscs = 0;

    //Creating 3 stack which resemble the towers and pushing our discs in play into it to use First in Last out to compare the sizes of the discs.
    Stack<int> startTower = new Stack<int>();
    Stack<int> endTower = new Stack<int>();
    Stack<int> otherTower = new Stack<int>();

    for (int i = numberOfDisc; i >= 1; i--)
    {
        startTower.Push(i);
    }

    int startPos = startT; //Starting positions for each turn, start and end towers are defined as a base.
    int endPos = endT;
    int otherT = 6 - (startPos + endPos); //other tower which is nor start nor end and acts as a connector

    int moveNumber = 1; //track number of moves to stay on track with the algorithm. Start at one so the algortihm doesnt crash wehen getting moveNumber 0;

    //Algorithm for even number of discs
    void moveDiscEven(int moveNumber, int numberOfDisc, int startPos, int endPos)
    {
        int startTop = GetSafeTop(startTower);
        int otherTop = GetSafeTop(otherTower);
        int endTop = GetSafeTop(endTower);

        //safety check so I can put discs on empty towers, as the code would crash otherwise
        static int GetSafeTop(Stack<int> tower)
        {
            if (tower.Count == 0)
            {
                //return highest possible int so every disc is smaller than it
                return int.MaxValue;
            }

            return tower.Peek();
        }

        if (moveNumber % 3 == 1)
        {
            if (startTop < otherTop)
            {
                int disc = startTower.Pop();
                otherTower.Push(disc);
                Console.WriteLine($"Moved Disc {disc} from Tower {startPos} to Tower {otherT}");
            }
            else
            {
                int disc = otherTower.Pop();
                startTower.Push(disc);
                Console.WriteLine($"Moved Disc {disc} from Tower {otherT} to Tower {startPos}");
            }
        }
        else if (moveNumber % 3 == 2)
        {
            if (startTop < endTop)
            {
                int disc = startTower.Pop();
                endTower.Push(disc);
                Console.WriteLine($"Moved Disc {disc} from Tower {startPos} to Tower {endPos}");
                endTDiscs += 1;
            }
            else
            {
                int disc = endTower.Pop();
                startTower.Push(disc);
                Console.WriteLine($"Moved Disc {disc} from Tower {endPos} to Tower {startPos}");
                endTDiscs -= 1;
            }
            ;
        }
        else if (moveNumber % 3 == 0)
        {
            if (otherTop < endTop)
            {
                int disc = otherTower.Pop();
                endTower.Push(disc);
                Console.WriteLine($"Moved Disc {disc} from Tower {otherT} to Tower {endPos}");
                endTDiscs += 1;
            }
            else
            {
                int disc = endTower.Pop();
                otherTower.Push(disc);
                Console.WriteLine($"Moved Disc {disc} from Tower {endPos} to Tower {otherT}");
                endTDiscs -= 1;
            }
            ;
        }
    }

    //algorithm for odd number of discs

    void moveDiscOdd(int moveNumber, int numberOfDisc, int startPos, int endPos)
    {
        int startTop = GetSafeTop(startTower);
        int otherTop = GetSafeTop(otherTower);
        int endTop = GetSafeTop(endTower);

        static int GetSafeTop(Stack<int> tower)
        {
            if (tower.Count == 0)
            {
                return int.MaxValue;
            }

            return tower.Peek();
        }

        if (moveNumber % 3 == 1)
        {
            if (startTop < endTop)
            {
                int disc = startTower.Pop();
                endTower.Push(disc);
                Console.WriteLine($"Moved Disc {disc} from Tower {startPos} to Tower {endPos}");
                endTDiscs += 1;
            }
            else
            {
                int disc = endTower.Pop();
                startTower.Push(disc);
                Console.WriteLine($"Moved Disc {disc} from Tower {endPos} to Tower {startPos}");
                endTDiscs -= 1;
            }
        }
        else if (moveNumber % 3 == 2)
        {
            if (startTop < otherTop)
            {
                int disc = startTower.Pop();
                otherTower.Push(disc);
                Console.WriteLine($"Moved Disc {disc} from Tower {startPos} to Tower {otherT}");
            }
            else
            {
                int disc = otherTower.Pop();
                startTower.Push(disc);
                Console.WriteLine($"Moved Disc {disc} from Tower {otherT} to Tower {startPos}");
            }
        }
        else if (moveNumber % 3 == 0)
        {
            if (otherTop < endTop)
            {
                int disc = otherTower.Pop();
                endTower.Push(disc);
                Console.WriteLine($"Moved Disc {disc} from Tower {otherT} to Tower {endPos}");
                endTDiscs += 1;
            }
            else
            {
                int disc = endTower.Pop();
                otherTower.Push(disc);
                Console.WriteLine($"Moved Disc {disc} from Tower {endPos} to Tower {otherT}");
                endTDiscs -= 1;
            }
            ;
        }
    }

    //The Loop solving the puzzle
    while (endTDiscs < numberOfDisc)
    {
        if (numberOfDisc % 2 == 0)
        {
            moveDiscEven(moveNumber, numberOfDisc, startPos, endPos);
        }
        else
        {
            moveDiscOdd(moveNumber, numberOfDisc, startPos, endPos);
        }

        moveNumber += 1;
    }
    //-1 to account for already starting to count at 1 instead of 0 moves
    Console.WriteLine($"Solved the towers in {moveNumber - 1} steps.");
}
