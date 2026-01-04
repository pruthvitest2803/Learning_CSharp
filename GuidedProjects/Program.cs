// Create a C# console application.
// Store application data in a multidimensional string array named ourAnimals.


// The ourAnimals array includes the following "pet characteristics" for each animal:
string petID = 0;
string petSpecies = "";
string petAge = 0;
string petCharacteristics = "";
string petPersonality = "";
string petNickname = "";

int maxPets = 8;
string? readResult;
string menuSelection = "";
string[,] ourAnimals = new string[maxPets, 6];

for (int i=0; i<maxPets; i++)
{
    switch(i)
    {
        case 0:
            petID = "d1";
            petSpecies = "dog";
            petAge = "2";
            petCharacteristics = "medium sized cream colored female golden retriever weighing about 65 pounds. housebroken.";
            petPersonality = "loves to have her belly rubbed and likes to chase her tail. gives lots of kisses.";
            petNickname = "lola";
            break;
        case 1:
            petID = "d2";
            petSpecies = "dog";
            petAge = "9";
            petCharacteristics = "large reddish-brown male golden retriever weighing about 85 pounds. housebroken.  ";
            petPersonality = "loves to have his ears rubbed when he greets you at the door, or at any time! loves to lean-in and give doggy hugs.";
            petNickname = "loki";
            break;
        case 2:
            petID = "c3";
            petSpecies = "cat";
            petAge = "9";
            petCharacteristics = "large reddish-brown male golden retriever weighing about 85 pounds. housebroken.  ";
            petPersonality = "loves to have his ears rubbed when he greets you at the door, or at any time! loves to lean-in and give doggy hugs.";
            petNickname = "loki";
            break;
;    }
}