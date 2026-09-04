// ==============================
// ARRAYS
// ==============================

// En array används för att lagra flera värden av samma datatyp.
//
// Exempel:
// string city = "Stockholm";


// ==============================
// CREATING AN ARRAY
// ==============================

// Keyword new används för att skapa ett nytt objekt.
// Här skapar vi en ny string[] (string-array).
//
// När en array skapas måste längden bestämmas.
// Exempel:
// new string[3]
// eller
// new string[] { "A", "B", "C" }
//
// Längden på en array kan inte ändras efter att den skapats.
// Man kan alltså inte lägga till eller ta bort element.
//
// Däremot kan man ändra värdet på befintliga element
// genom att använda deras index.

string[] cities = new string[]
{
    "Stockholm",
    "Göteborg",
    "Malmö",
    "Västerås",
    "Uppsala",
    "Jönköping",
    "Alingsås"
};


// ==============================
// INDEXING
// ==============================

// Array-index börjar alltid på 0.
//
// cities[0] = första elementet
// cities[1] = andra elementet
// cities[2] = tredje elementet

// Vi kan både läsa och ändra värden med hjälp av index.

// Här får elementet på index 2 samma värde
// som elementet på index 0.

cities[2] = cities[0];

// Skriver ut värdet på index 2.

Console.WriteLine(cities[2]);


// ==============================
// CHANGING ARRAY VALUES
// ==============================

// Uppdaterar värdet på index 1.

cities[1] = "Alingsås";


// ==============================
// PRINTING AN ARRAY
// ==============================

// Om man skriver ut själva arrayvariabeln direkt
// får man inte ut alla dess värden.
//
// Detta skriver istället ut information om objektets typ.

Console.WriteLine(cities);

// String.Join() kan användas för att slå ihop
// alla element i arrayen till en enda string.
//
// Första argumentet anger vad som ska ligga mellan värdena.

Console.WriteLine(string.Join(", ", cities));


// ==============================
// ARRAY LENGTH
// ==============================

// .Length används för att få reda på
// hur många element en array innehåller.

Console.WriteLine("\nArray length: " + cities.Length);


// ==============================
// FOR LOOP WITH ARRAYS
// ==============================

// Med en for-loop får vi tillgång till varje elements index.
//
// Eftersom vi använder index kan vi både läsa
// och ändra värden i arrayen.

Console.WriteLine("\nUse a for-loop to print all elements of an array:");

for (int i = 0; i < cities.Length; i++)
{
    if (cities[i] != "Alingsås")
    {
        Console.WriteLine(cities[i]);
    }
    else
    {
        Console.WriteLine("****");

        // Ändrar värdet på det aktuella elementet.

        cities[i] = "xxxx";
    }
}


// ==============================
// FOREACH LOOP WITH ARRAYS
// ==============================

// En foreach-loop används för att gå igenom
// alla element i en array.
//
// Variabeln city innehåller värdet för det aktuella elementet.
//
// Vi kan läsa värdet via city,
// men vi kan inte ändra själva arrayelementet
// genom att tilldela ett nytt värde till city.

Console.WriteLine("\nUse a foreach-loop to print all elements of an array:");

foreach (string city in cities)
{
    Console.WriteLine(city);
}


// ==============================
// ARRAYS WITH OTHER DATA TYPES
// ==============================

// Arrayer kan innehålla olika typer av data,
// men alla element i en och samma array
// måste ha samma datatyp.
//
// Här skapar vi en int[],
// alltså en array som innehåller int-värden.

int[] numbers = new int[]
{
    5,
    58,
    103,
    281
};


// ==============================
// FOREACH WITH CALCULATIONS
// ==============================

// Exempel där vi går igenom alla tal
// och skriver ut varje värde multiplicerat med 2.

Console.WriteLine("\nUse foreach to print double numbers:");

foreach (int number in numbers)
{
    Console.WriteLine(number * 2);
}