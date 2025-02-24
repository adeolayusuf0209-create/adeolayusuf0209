// converting interger into a string usinhg Tostring

int adeola = 3;
int sheriff = 4;
string result = adeola.ToString() + sheriff.ToString();
Console.WriteLine(result);

// converting a string to an int using int.parse
string first = "10";
string second = "10";
int answer = int.Parse(first) * int.Parse(second);
Console.WriteLine(answer);

// converting a decimal to an int using cast
decimal firs = 30.99999M;
int secon = (int) firs;
Console.WriteLine(secon);


// arrays 
string [] fir = ["adeola","sjeriff","adewale","james","daniel"];
foreach (string ade in fir) {
    Console.WriteLine(ade);
}

// arrays int 
int [ ] mee = [10,12,12,13,14,14,15,16,17,18];
foreach(var resu in mee) {
   Console.WriteLine(resu);
}


// Array sorting and reverse

string [] adem = ["madeola","abecca","catt","vdogg","yelastic","afirst","bmori"];
    Array.Sort(adem);
foreach(var res in adem) {
    Console.WriteLine(res);
}

// giving space

Console.WriteLine("");

// reverse 

Array.Reverse(adem);
foreach(var re in adem) {
    Console.WriteLine(re);
}


// iterating through items in the array
for(int i = 0; i < 5; i++) { 
    Console.WriteLine($"Hey world {i} ");
}

int mori = 20;
if (mori > 30) {
    Console.WriteLine("hey world");
}

else if (mori == 21) {
    Console.WriteLine("heyy mori");  
}


else {
    Console.WriteLine("heyy boyy");
}


// genrrating otp number

Random dice = new Random();
int shevvy = dice.Next(100000,200000);
Console.WriteLine(shevvy);



// creating a method in c#

sayHello();

void sayHello() {
    Console.WriteLine("Hello, World!");
}

int [] a = { 0, 1, 2, 3, 4, 5};
Console.WriteLine("contexts of arrays");

PrintArrays();

void PrintArrays() { 
    foreach(var x in a) {
   Console.WriteLine($" {x} ");
    }
}


// Displaying random numbers 2 times  

void DisplayRandom() {
    Random random = new Random();
    for(var i = 0; i < 2; i++) {
        Console.WriteLine($" {random.Next(10000,20000)} ");
     }
}

DisplayRandom();


// adding parameter to a method

CountTo(6);

void CountTo(int Max) {
    for (int i = 0; i < Max;i++) {
        Console.WriteLine($" {i} ");
    }
}