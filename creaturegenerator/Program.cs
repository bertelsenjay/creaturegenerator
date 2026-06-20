// See https://aka.ms/new-console-template for more information
using System.Data;

Console.WriteLine("RANDOM CREATURE");

// Random Categories that can be called upon in nouns and adjectives
string[] eaters = { "Femur", "Brain", "Skull", "Clavicle", "Dura", "People", "Liver", "Eyeball", "Heart", "Heel", "Intestine", "Spleen", "Spine" };
string[] drinkers = { "Cerebrospinal fluid", "Blood", "Bile", "Yolk", "Rain", "Sludge" };
string[] cats = { "Lion", "Tiger", "Cat", };
string[] spiders = { "Widow", "Recluse", "Spider"};
string[] heads = {"Headless", "Two-Headed", "Three-Headed", "Four-Headed", "Five-Headed", "Six-Headed", "Seven-Headed"};
string[] apes = { "Ape", "Monkey", "Gorilla" };
string[] colors = { "Black", "White", "Red", "Yellow", "Blue", "Alabaster", "Griseous", "Crimson", "Iron", "Silver", "Golden" };
string[] colorDescriptors = { "Bone", "Glowing", "Bleached", };
string[] fiends = { "Devil", "Demon", "Fiend" };
string[] warmColors = { "Burning Red", "Burning White" };
string[] animals = { "Eel", "Serpent", "Ape", "Monkey", "Gorilla", "Bat", "Spider", "Hawk", "Eagle", "Owl", "Bear", "Boar", "Lion", "Tiger", "Cat", "Elk", "Deer", "Hound" };
string[] descriptorSolidNouns = { "Villain", "Shambler", "Tail", "Ghoul", "Worm", "Bat", "Spirit", "Hound", "Trampler", "Beast", "Devil", "Man", "Woman", "Maw", "Brute", "Wock", "King", "Titan", "Monster", "Thing", "Breaker" };

Random rand = new Random();

// Calls upon random categorical words
string eater = eaters[rand.Next(eaters.Length)];
string drinker = drinkers[rand.Next(drinkers.Length)];
string cat = cats[rand.Next(cats.Length)];
string spider = spiders[rand.Next(spiders.Length)];
string descriptorSolidNoun = descriptorSolidNouns[rand.Next(descriptorSolidNouns.Length)];
string ape = apes[rand.Next(apes.Length)];
string color = colors[rand.Next(colors.Length)];
string animal = animals[rand.Next(animals.Length)];
string head = heads[rand.Next(heads.Length)];
string colorDescriptor = colorDescriptors[rand.Next(colorDescriptors.Length)];
string warmColor = warmColors[rand.Next(rand.Next(warmColors.Length))];
string fiend = fiends[rand.Next(fiends.Length)];

// Creates phrases that can be used in the noun and adjective generator
string eat = $"{eater}";
string drink = $"{drinker}";
string feline = $"{cat}";
string arachnid = $"{spider}";
string descriptorSolidName = $"{descriptorSolidNoun}";
string animalHybrid = $"{animal}-{animal}";

string[] mythicalAdjectives = { };
string[] mythicalNouns = { };

string[] monstrousAdjectives = { "Spindly", $"{color}" , "Bogswamp", "Winged" , $"{colorDescriptor} {color}" , "Jumping", $"{warmColor} and Lapis-hot", "Mangy" , $"{head}", "Crocodilian", "Barnacled", "Abyssal", "Antlered", "Bone", "Warp", "Maned", "Iron", "Clouded", "Forest", "Desert", "Plains", "Thundering", "Chimera", "Velvet-dark", "Nuck", "Horned", "Hedge", "Dire", "Ocular", "Croaking", "Great", "Lesser", "Greater", "Silky", "Hackled","Vile", "Feathered", };
string[] monstrousNouns = { "Villain", "Shambler", "Ghoul", "Stalker", "Worm", "Mound", "Creeper", "Bat", "Tyrant", "Trampler", "Beast", "Ooze", $"{fiend}", "Vermin", "Maw", "Brute", "Wock", "King", "Titan", $"{eat}-eater", $"{drink}-drinker", $"{arachnid}", $"{drink}-Monster", $"{eat}-{descriptorSolidNoun}", $"{animal}-{descriptorSolidNoun}", $"{animal}-{fiend}" };


string monsterAdjective = monstrousAdjectives[rand.Next(monstrousAdjectives.Length)];
string monsterNoun = monstrousNouns[rand.Next(monstrousNouns.Length)];


//Combine the words into a full beast title
string monster = $"{monsterAdjective} {monsterNoun}";
string mythicalBeast = $"{color} {animal}";

// $"{mythicalBeast}"

string[] creatureGenerator = { $"{monster}",  };

string monsterMaker = creatureGenerator[rand.Next(creatureGenerator.Length)];


// Display it
Console.WriteLine($"NAME: {monsterMaker}");

