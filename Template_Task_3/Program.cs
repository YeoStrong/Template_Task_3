using Template_Task_3.DemoClasses;
using Template_Task_3.Helpers;
using Template_Task_3.StackAndHeap;

namespace Template_Task_3;

internal class Program
{
    // Dictionary: snabb uppslagning av produkter via produktkod (key = kod, value = produkt)
    static Dictionary<string, Product> products = new Dictionary<string, Product>();

    // List: enkel logg över vad som hänt i programmet — ordnad och växer dynamiskt
    static List<string> logMessages = new List<string>();

    // Queue: FIFO — kunder betjänas i den ordning de ställde sig i kön
    static Queue<Customer> customerQueue = new Queue<Customer>();

    // Stack: LIFO — används för att kunna ångra den senaste försäljningen
    static Stack<Sale> saleHistory = new Stack<Sale>();

    static string ReadLine => Console.ReadLine() ?? string.Empty;

    static void Main(string[] args)
    {
        //ToDo implementera 
        SeedProducts();

        bool running = true;

       do
        {
            PrintMenu();

            Console.Write("Välj: ");
            string choice = ReadLine;

            Console.WriteLine();

            switch (choice)
            {
                case MenuConstants.ShowProducts:
                    PrintProducts();
                    break;

                case MenuConstants.FindProduct:
                    FindProduct();
                    break;

                case MenuConstants.AddProduct:
                    AddProduct();
                    break;

                case MenuConstants.ChangeStock:
                    ChangeStock();
                    break;

                case MenuConstants.GetBetterPrice:
                    Console.Write("Ange produktkod: ");
                    GetPriceBetter(ReadLine.ToUpper());
                    break;

                case MenuConstants.AddCustomerToQueue:
                    AddCustomerToQueue();
                    break;

                case MenuConstants.ServeNextCustomer:
                    ServeNextCustomer();
                    break;

                case MenuConstants.PrintCustomerQueue:
                    PrintCustomerQueue();
                    break;

                case MenuConstants.SellProduct:
                    SellProduct();
                    break;

                case MenuConstants.UndoLastSale:
                    UndoLastSale();
                    break;

                case MenuConstants.PrintLog:
                    PrintLog();
                    break;

                case MenuConstants.ArrayLab:
                    ArrayLab();
                    break;

                case MenuConstants.ListLab:
                    ListLab();
                    break;

                case MenuConstants.ReverseTextLab:
                    ReverseTextLab();
                    break;

                case MenuConstants.WordCountLab:
                    WordCountLab();
                    break;

                case MenuConstants.ParenthesesLab:
                    ParenthesesLab();
                    break;

                case MenuConstants.MemoryLab:
                    MemoryLab();
                    break;

                case MenuConstants.RecursionLab:
                    RecursionLab();
                    break;

                case MenuConstants.SaveLogToFile:
                    SaveLogToFile();
                    break;

                case MenuConstants.Exit:
                    running = false;
                    break;

                default:
                    Console.WriteLine("Felaktigt val.");
                    break;
            }

            Console.WriteLine();
            Console.WriteLine("Tryck på valfri tangent för att fortsätta...");
            Console.ReadKey();
            Console.Clear();
        }
        while(running);
    }

    static void PrintMenu()
    {
        Console.WriteLine(MenuConstants.Title);
        Console.WriteLine();

        foreach (MenuItem item in MenuConstants.Items)
        {
            Console.WriteLine(item);
        }

        Console.WriteLine();
    }

    #region Dictionary

    // ============================================================
    // DEL 1 - PRODUKTER OCH DICTIONARY
    // ============================================================

    static void SeedProducts()
    {
        // Exempel på hur du lägger till en produkt i dictionaryn:
        // products["KAFFE"] = new Product("KAFFE", "Kaffe", 15.00m, 50);
        //
        // TODO:
        // Lägg till minst 10 produkter i products-dictionaryn.
        // Välj egna koder, namn, priser och lagersaldon.
        products["KAFFE"] = new Product("KAFFE", "Kaffe", 15.00m, 50);
        products["TE"] = new Product("TE", "Te", 12.00m, 30);
        products["BUL"] = new Product("BUL", "Buljong", 18.00m, 20);
        products["MCK"] = new Product("MCK", "Macka", 35.00m, 10);
        products["MJÖLK"] = new Product("MJÖLK", "Mjölk", 10.00m, 25);
        products["BRÖD"] = new Product("BRÖD", "Bröd", 20.00m, 15);
        products["OST"] = new Product("OST", "Ost", 25.00m, 12);
        products["SMÖR"] = new Product("SMÖR", "Smör", 30.00m, 8);
        products["ÄGG"] = new Product("ÄGG", "Ägg", 5.00m, 50);
        products["FRUKT"] = new Product("FRUKT", "Frukt", 7.00m, 40);



    }

    static void PrintProducts()
    {
        Console.WriteLine("=== Produkter ===");

        // TODO:
        // Loopa igenom dictionaryn products.
        // Skriv ut varje produkt.
        // Räkna även ut totalt lagervärde.
        // Lagervärde för en produkt:
        // product.Price * product.Stock

        decimal totalValue = 0;

        foreach (var item in products)
        {
            Console.WriteLine(item.Value);

            totalValue += item.Value.Price * item.Value.Stock;
        }

        Console.WriteLine($"Totalt lagervärde: {totalValue}kr");


        // Fråga:
        // Varför passar Dictionary bra för ett produktregister?
        Console.WriteLine("Svar: // Svar: Det ger en snabb uppslagning av produkter med hjälp av en unik produktkod, vilket gör att vi slipper loopa igenom hela listan varje gång.");
    }

    static void FindProduct()
    {
        Console.Write("Ange produktkod: ");
        

        // TODO:
        // Hämta produktens code
        // Gör koden till stora bokstäver med .ToUpper()
        // Slå upp produkten med TryGetValue
        // Om produkten finns, skriv ut den.
        // Om produkten saknas, skriv ett felmeddelande.
        string code = Console.ReadLine().ToUpper();

        if (products.TryGetValue(code, out Product product))
        {
            Console.WriteLine(product);
        }
        else
        {
            Console.WriteLine($"Produkten med kod {code} finns inte.");
        }

        // Fråga:
        // Varför är TryGetValue bättre än att skriva products[code] direkt?
        Console.WriteLine("Svar: Om produktkoden inte finns i systemet kraschar programmet om man använder direkt indexering");
    }

    static void AddProduct()
    {
        Console.Write("Ange ny produktkod: ");
        string code = Console.ReadLine().ToUpper();

        if (products.ContainsKey(code))
        {
            Console.WriteLine($"Fel: En produkt med koden '{code}' finns redan.");
            return;
        }

        string name = InputHelpers.ReadString("Ange produktnamn: ");

        decimal price = InputHelpers.ReadDecimal("Ange pris: ");

        int stock = InputHelpers.ReadInt("Ange lagersaldo: ");

        Product newProduct = new Product(code, name, price, stock);
        products[code] = newProduct;

        string logText = $"Produkten '{name}' med kod '{code}' har lagts till.";
        Console.WriteLine(logText);
        logMessages.Add(logText);
        // TODO:
        // Läs in produktkod.
        // Gör produktkoden till stora bokstäver med .ToUpper().
        // Kontrollera om koden redan finns i products — skriv felmeddelande om den gör det.
        // Läs in namn.
        // Läs in pris (använd InputHelpers.ReadDecimal).
        // Läs in lagersaldo (använd InputHelpers.ReadInt).
        // Skapa ett Product-objekt.
        // Lägg till produkten i products-dictionaryn.
        // Lägg till ett loggmeddelande i logMessages.

        // Fråga:
        // Vad är nyckeln och vad är värdet i products?
        Console.WriteLine("Svar: Nyckeln är produktkoden (en string, t.ex. 'FRUKT') och värdet är själva produktobjektet (Product).");
    }

    static void ChangeStock()
    {
        Console.Write("Ange produktkod för lagerändring: ");
        string code = Console.ReadLine().ToUpper();

        if (!products.TryGetValue(code, out Product product))
        {
            Console.WriteLine($"Fel: Produkten med kod '{code}' finns inte.");
            return;
        }

        int amount = InputHelpers.ReadInt("Ange mängd att ändra (t.ex. 10 eller -5): ");

        product.Stock += amount;

        string logText = $"Ändrade lager för {product.Name} ({code}) med {amount}. Nytt lager: {product.Stock}.";
        logMessages.Add(logText);
        Console.WriteLine(logText);
        // TODO:
        // Läs in produktkod.
        // Slå upp produkten med TryGetValue.
        // Läs in nytt lagersaldo från användaren.
        // Validera
        // Ändra produktens Stock. Validera även i product
        // 
        // Logga ändringen.

    }

    static decimal GetPriceBad(string code)
    {
        if (code == "KAF")
        {
            return 15;
        }
        else if (code == "TE")
        {
            return 12;
        }
        else if (code == "BUL")
        {
            return 18;
        }
        else if (code == "MCK")
        {
            return 35;
        }
        else
        {
            return -1;
        }
    }

    static decimal GetPriceBetter(string code)
    {
        Dictionary<string, decimal> prices = new Dictionary<string, decimal>()
        {
            { "KAF", 15m },
            { "TE", 12m },
            { "BUL", 18m },
            { "MCK", 35m }
        };

        if (prices.TryGetValue(code.ToUpper(), out decimal price))
        {
            return price;
        }
        // TODO:
        // Skriv om GetPriceBad med en lokal Dictionary istället för if/else.
        // Samma fyra produkter och priser som i GetPriceBad ska finnas.
        // Använd TryGetValue för att slå upp priset.
        // Returnera priset om koden finns, annars -1.
        //
        // Jämför sedan de två metoderna — vad händer om du behöver lägga till
        // en femte produkt? Vilken metod är enklare att utöka?

        // Fråga:
        // Varför är Dictionary-lösningen bättre än många if/else-satser?
        Console.WriteLine("Svar: Med if/else måste vi skriva mer kod varje gång det kommer en ny produkt, men med en Dictionary behöver vi bara lägga till produkten i listan utan att ändra på själva koden.");

        return -1;
    }

    #endregion

    #region Queue

    // ============================================================
    // DEL 2 - QUEUE
    // ============================================================

    static void AddCustomerToQueue()
    {
        string name = InputHelpers.ReadString("Ange kundens namn: ");

        Customer newCustomer = new Customer(name);

        customerQueue.Enqueue(newCustomer);

        int queuePosition = customerQueue.Count;
        string logText = $"Kunden {name} har lagts till i kön på plats nummer {queuePosition}.";
        Console.WriteLine(logText);
        logMessages.Add(logText);

        // TODO:
        // Läs in kundens namn (använd InputHelpers.ReadString).
        // Skapa ett Customer-objekt med namnet.
        // Lägg kunden i customerQueue med Enqueue.
        // Skriv ut att kunden lagts till och vilken plats i kön de har.
        // Lägg till ett loggmeddelande i logMessages.

        // Fråga:
        // Vad betyder FIFO?
        Console.WriteLine("Svar: FIFO betyder First In, First Out. Det innebär att den första som hamnar i kön också är den första som blir betjänad. Samma som ICA eller Willys gör.");
    }

    static void ServeNextCustomer()
    {
        if (customerQueue.Count == 0)
        {
            Console.WriteLine("Kön är tom.");
            return;
        }

        Customer nextCustomer = customerQueue.Dequeue();

        string logText = $"Kunden {nextCustomer.Name} blev betjänad och lämnade kön.";
        Console.WriteLine(logText);
        logMessages.Add(logText);

        // TODO:
        // Kontrollera om customerQueue är tom — skriv meddelande om den är det.
        // Om den inte är tom:
        // Använd Dequeue för att ta bort och hämta den första kunden.
        // Skriv ut vilken kund som blev betjänad.
        // Lägg till ett loggmeddelande i logMessages.

        // Fråga:
        // Varför passar Queue bättre än Stack för en kundkö?
        Console.WriteLine("Svar: En Queue använder FIFO (först in, först ut) vilket är rättvist. Om vi använder en Stack istället, får den som kom sist hjälp först, och då blir kunderna som har väntat länge jättearga!");
    }

    static void PrintCustomerQueue()
    {
        Console.WriteLine("=== Kundkö ===");

        if (customerQueue.Count == 0) 
        {
            Console.WriteLine("Kön är tom.");
            return;
        }

        int queuePosition = 1;

        foreach (Customer customer in customerQueue)
        {
            Console.WriteLine($"{queuePosition}. {customer.Name} ({customer.AddedAt})");

            queuePosition++;
        }

        // TODO:
        // Om customerQueue är tom, skriv att kön är tom.
        // Annars: loopa igenom customerQueue med en räknare.
        // Skriv ut platsnummer, namn och tidsstämpel för varje kund.
        //
        // Exempel:
        // 1. Kalle (2026-05-26 10:01)
        // 2. Greta (2026-05-26 10:02)
        // 3. Stina (2026-05-26 10:03)
        //
        // Tips: foreach fungerar på Queue utan att ta bort elementen.
    }

    #endregion

    #region Stack

    // ============================================================
    // DEL 3 - STACK OCH FÖRSÄLJNING
    // ============================================================

    static void SellProduct()
    {
        // TODO:
        // Kontrollera om customerQueue är tom — skriv meddelande om den är det.
        // Använd Peek för att se vilken kund som står först (utan att ta bort dem).
        // Läs in produktkod.
        // Slå upp produkten med TryGetValue.
        // Kontrollera att produkten finns i lager (Stock > 0).
        // Minska produktens Stock med 1.
        // Skapa ett Sale-objekt med produktinfo och kundens namn.
        // Lägg Sale-objektet på saleHistory med Push.
        // Lägg till ett loggmeddelande i logMessages.
        //
        // Extra:
        // Bestäm om kunden ska tas bort från kön efter köp eller inte.
        // Motivera ditt val i kommentar.

        if (customerQueue.Count == 0)
        {
            Console.WriteLine("Kön är tom. Ingen kund att sälja till.");
            return;
        }

        Customer currentCustomer = customerQueue.Peek();
        string code = InputHelpers.ReadString("Ange produktkod för köp: ").ToUpper();

        if (!products.TryGetValue(code, out Product product))
        {
            Console.WriteLine($"Fel: Produkten med kod '{code}' finns inte.");
            return;
        } 

        if (product.Stock <= 0)
        {
            Console.WriteLine($"Fel: '{product.Name}' är slut i lager.");
            return;
        }

        product.Stock--;
        
        Sale newSale = new Sale(product.Code, product.Name, product.Price, currentCustomer.Name);

        saleHistory.Push(newSale);

        string logText = $"{currentCustomer.Name} köpte {product.Name} ({code}).";
        Console.WriteLine(logText);
        logMessages.Add(logText);

        // Jag väljer att ta bort kunden från kön (Dequeue) efter köpet eftersom kunden har redan slutfört sitt köp, betalat och fått sin produkt.
        customerQueue.Dequeue();

        // Fråga:
        // Varför sparar vi försäljningar i en Stack?
        Console.WriteLine("Svar: Vi använder en Stack eftersom vi vill kunna ångra det senaste köpet först (Undo-funktion). Stacken gör det väldigt smidigt att hämta den absolut senaste händelsen.");
    }

    static void UndoLastSale()
    {
        if (saleHistory.Count == 0)
        {
            Console.WriteLine("Inga försäljningar att ångra.");
            return;
        }

        Sale lastSale = saleHistory.Pop();

        if (products.TryGetValue(lastSale.ProductCode, out Product product))
        {
            product.Stock++;
        }
        else
        {
            Console.WriteLine($"Fel: Produkten med kod '{lastSale.ProductCode}' finns inte i systemet.");
        }

        string logText = $"Köp ångrat: {lastSale.CustomerName}s köp av {lastSale.ProductName} har annullerats.";
        Console.WriteLine(logText);
        logMessages.Add(logText);

        // TODO:
        // Kontrollera om saleHistory är tom — skriv meddelande om den är det.
        // Om den inte är tom:
        // Använd Pop för att hämta och ta bort senaste försäljningen.
        // Slå upp produkten i products med försäljningens ProductCode.
        // Öka produktens Stock med 1.
        // Logga vad som ångrades i logMessages.

        // Fråga:
        // Vad betyder LIFO?
        Console.WriteLine("Svar: LIFO betyder Last In, First Out. Det är motsatsen till FIFO och innebär att det sista elementet som läggs till är det första som tas bort.");
    }

    static void ReverseTextLab()
    {
        Console.WriteLine("=== Stack-labb: vänd text ===");
        string input = InputHelpers.ReadString("Skriv en text som du vill vända: ");

        Stack<char> charStack = new Stack<char>();

        foreach (char c in input)
        {
            charStack.Push(c);
        }

        Console.Write("Texten bakofram: ");

        while (charStack.Count > 0)
        {
            Console.Write(charStack.Pop());
        }
        Console.WriteLine();
        // TODO:
        // Läs in en text från användaren.
        // Skriv ut texten bakofram använd en lämplig collektion.
    }

    #endregion

    #region List

    // ============================================================
    // DEL 4 - LIST
    // ============================================================

    static void PrintLog()
    {
        Console.WriteLine("=== Logg ===");

        if (logMessages.Count == 0)
        {
            Console.WriteLine("Inga loggmeddelanden finns.");
            return;
        }

        foreach (string log in logMessages)
        {
            Console.WriteLine(log);
        }

        // TODO:
        // Om logMessages är tom, skriv "Inga loggmeddelanden finns."
        // Annars: loopa igenom logMessages och skriv ut varje meddelande.


        // Fråga:
        // Varför passar List bra för loggmeddelanden?
        Console.WriteLine("Svar: En List passar bra eftersom vi inte vet i förväg hur många loggmeddelanden som kommer att skapas. Listan växer automatiskt och sparar allt i kronologisk ordning.");
    }

    static void ListLab()
    {
        Console.WriteLine("=== List-labb ===");

        List<string> shoppingList = new List<string>();

        PrintListInfo(shoppingList, "Start");

        shoppingList.Add("Mjölk");
        PrintListInfo(shoppingList, "Efter Mjölk");

        shoppingList.Add("Bröd");
        PrintListInfo(shoppingList, "Efter Bröd");

        shoppingList.Add("Smör");
        PrintListInfo(shoppingList, "Efter Smör");

        shoppingList.Add("Ost");
        PrintListInfo(shoppingList, "Efter Ost");

        shoppingList.Add("Yoghurt");
        PrintListInfo(shoppingList, "Efter Yoghurt");

        shoppingList.Remove("Smör");
        PrintListInfo(shoppingList, "Efter Remove");

        string[] myItems = { "Kimchi", "Kimbap", "Bibimbap", "Bulgogi" };
        foreach (string item in myItems)
        {
            shoppingList.Add(item);
            PrintListInfo(shoppingList, $"Efter {item}");
        }

        Console.WriteLine("\n--- Hela shoppinglistan ---");
        foreach (string item in shoppingList)
        {
            Console.WriteLine($"- {item}");
        }
        Console.WriteLine("-----------------------------\n");
    
        // TODO:
        // Lägg till minst 4 egna varor med en loop.
        // Skriv ut hela listan.

        // Fråga 1:
        // Vad betyder Count?
        Console.WriteLine("Svar 1: Count betyder det faktiska antalet element som finns i listan just nu.");

        // Fråga 2:
        // Vad betyder Capacity?
        Console.WriteLine("Svar 2: Capacity betyder den totala storleken på den interna arrayen, alltså hur många element listan kan hålla innan den måste förstoras.");

        // Fråga 3:
        // Varför ökar inte Capacity med exakt 1 varje gång?
        Console.WriteLine("Svar 3: För att det är prestandakrävande att förstora minnet varje gång. Listan dubblerar istället sin Capacity för att vara effektiv och slippa ändra storlek så ofta.");

        // Fråga 4:
        // Minskar Capacity automatiskt när element tas bort?
        Console.WriteLine("Svar 4: Nej, den minskar inte automatiskt. Minnet behålls för att undvika onödigt arbete om man skulle lägga till nya element igen.");
    }

    static void PrintListInfo(List<string> list, string message)
    {
        Console.WriteLine($"{message}: Count = {list.Count}, Capacity = {list.Capacity}");
    }

    #endregion

    #region Array

    // ============================================================
    // DEL 5 - ARRAY
    // ============================================================

    static void ArrayLab()
    {
        Console.WriteLine("=== Array-labb ===");

        string[] weekdays = ["Måndag", "Tisdag", "Onsdag", "Torsdag", "Fredag"];

        Console.WriteLine("--- Utskrift med for-loop ---");
        for (int i = 0; i < weekdays.Length; i++) 
        {
            Console.WriteLine($"- {weekdays[i]}");
        }

        Console.WriteLine("\n--- Utskrift med foreach ---");
        foreach (string day in weekdays)
        {
            Console.WriteLine(day);
        }
        Console.WriteLine();

        // TODO:
        // Skriv ut alla veckodagar med en for-loop.
        // Tips: använd weekdays.Length för att veta hur många element det finns.

        // TODO:
        // Skriv ut alla veckodagar med foreach.

        // Fråga 1:
        // När passar en array bättre än en List?
        Console.WriteLine("Svar 1: En array passar bättre när vi vet exakt hur många element vi behöver i förväg och storleken aldrig kommer att ändras (t.ex. veckodagar eller årets månader). Det är mer minneseffektivt än en List.");

        // Fråga 2:
        // Vad händer om du försöker skriva weekdays[5]?
        Console.WriteLine("Svar 2: Programmet kraschar och vi får ett undantag som heter 'IndexOutOfRangeException', eftersom index 5 inte existerar.");

        // Fråga 3:
        // Varför måste arrayens storlek anges från början?
        Console.WriteLine("Svar 3: Eftersom en array tilldelas ett sammanhängande block i datorns minne (RAM) när den skapas. Systemet måste veta exakt hur mycket minne som ska reserveras i förväg.");
    }

    #endregion

    #region Blandat_Stack_Heap_mm

    // ============================================================
    // DEL 6 - DICTIONARY SOM RÄKNARE
    // ============================================================

    static void WordCountLab()
    {
        Console.WriteLine("=== Dictionary-labb: räkna ord ===");

        Console.WriteLine("Skriv en mening:");
        string text = ReadLine;

        //ToDo: Skriv koden för CountWords
        Dictionary<string, int> wordCounts = CountWords(text);

        Console.WriteLine("Resultat:");

        foreach (KeyValuePair<string, int> pair in wordCounts)
        {
            Console.WriteLine($"{pair.Key}: {pair.Value}");
        }

        // Fråga:
        // Varför passar Dictionary bra när vi ska räkna ord?
        Console.WriteLine("Svar: Eftersom ett Dictionary har unika nycklar. Vi kan använda själva ordet som nyckel och snabbt slå upp, lägga till eller uppdatera dess antal utan att behöva leta igenom hela listan varje gång.");
    }

    static Dictionary<string, int> CountWords(string text)
    {
        Dictionary<string, int> wordCounts = new Dictionary<string, int>();

        string[] words = text.Split(new char[] { ' ', '.', '!', '?', ':', ';' },
                                           StringSplitOptions.RemoveEmptyEntries);

        foreach (string word in words)
        {
            string lowerWord = word.ToLower();

            if (wordCounts.ContainsKey(lowerWord))
            {
                wordCounts[lowerWord]++;
            }
            else
            {
                wordCounts.Add(lowerWord, 1);
            }
        }
        // TODO:
        // Dela upp text i ord med string.Split.
        // Separera på: mellanslag (ett eller flera), punkt, !, ?, :, ;
        // Tips: string[] words = text.Split(new char[] { ' ', '.', '!', '?', ':', ';' },
        //                                   StringSplitOptions.RemoveEmptyEntries);
        //
        // Loopa igenom orden.
        // Gör varje ord till gemener med .ToLower() så att "Hej" och "hej" räknas som samma.
        // Om ordet redan finns i wordCounts → öka värdet med 1.
        // Annars → lägg till ordet med värdet 1.

        // Fråga:
        // Vad är nyckeln och vad är värdet i wordCounts?
        Console.WriteLine("Svar: Nyckeln är själva ordet (string) i gemener, och värdet är antalet gånger (int) som ordet förekommer i texten.");

        return wordCounts;
    }

    // ============================================================
    // DEL 7 - PARENTESKONTROLL - Använd lämpliga datastrukturer
    // ============================================================

    static void ParenthesesLab()
    {
        Console.WriteLine("=== Kontrollera parenteser ===");

        // Testfall att prova:
        // ([{}])                         true
        // ({)}                           false
        // List<int> lista = new();       true
        // (]                             false
        // ((()))                         true
        // (()                            false
        // (                              false
        // )                              false
        Console.WriteLine("Skriv en kodrad eller parentessträng:");
        string input = ReadLine;

        //ToDo skriv koden för CheckParantheses
        bool isCorrect = CheckParentheses(input);

        if (isCorrect)
        {
            Console.WriteLine("Strängen är välformad.");
        }
        else
        {
            Console.WriteLine("Strängen är INTE välformad.");
        }

        
    }

    static bool CheckParentheses(string text)
    {
        Dictionary<char, char> matchingBrakets = new Dictionary<char, char>()
        {
            { ')', '(' },
            { '}', '{' },
            { ']', '[' }
        };

        Stack<char> stack = new Stack<char>();

        foreach (char ch in text)
        {
            if (ch == '(' || ch == '{' || ch == '[')
            {
                stack.Push(ch);
            }
            else if (matchingBrakets.ContainsKey(ch))
            {
                if (stack.Count == 0)
                {
                    return false;
                }

                char lastOpen = stack.Pop();

                if (lastOpen != matchingBrakets[ch])
                {
                    return false;
                }
            }
        }
        // TODO:
        // Använd en Stack<char> och en Dictionary<char, char>.
        //
        // Tips Dictionary:
        // Låt dictionaryn mappa varje stängande parentes till sin matchande öppnare.
        // Det gör matchningskontrollen till en enkel uppslagning istället för flera if-satser.
        //
        // Tips Stack:
        // Stacken håller reda på vilka öppnare du sett men ännu inte stängt.
        // Tänk på vad LIFO innebär här — varför är det precis rätt egenskap för det här problemet?
        //
        // Fråga:
        // Varför är Dictionary + Stack bättre än bara Stack med if/else för matchningen?
        Console.WriteLine("Svar: Genom att använda ett Dictionary slipper vi krångliga och långa if-else-satser för varje typ av parentes. Om vi vill lägga till en ny parentestyp i framtiden behöver vi bara lägga till den i vårt Dictionary, vilket gör koden mycket mer skalbar, lättläst och enkel att underhålla.");

        return stack.Count == 0;
    }

    // ============================================================
    // DEL 8 - STACKEN OCH HEAPEN
    // ============================================================

    static void MemoryLab()
    {
        Console.WriteLine("=== Value type: int ===");

        int number1 = 10;
        int number2 = number1;

        number2 = 99;

        Console.WriteLine($"number1: {number1}");
        Console.WriteLine($"number2: {number2}");

        Console.WriteLine();
        Console.WriteLine("=== Value type: struct ===");

        ScoreValue score1 = new ScoreValue(10);
        ScoreValue score2 = score1;

        score2.Points = 99;

        Console.WriteLine($"score1.Points: {score1.Points}");
        Console.WriteLine($"score2.Points: {score2.Points}");

        Console.WriteLine();
        Console.WriteLine("=== Reference type: class ===");

        ScoreReference refScore1 = new ScoreReference(10);
        ScoreReference refScore2 = refScore1;

        refScore2.Points = 99;

        Console.WriteLine($"refScore1.Points: {refScore1.Points}");
        Console.WriteLine($"refScore2.Points: {refScore2.Points}");

        Console.WriteLine();
        Console.WriteLine("=== Reference type: Product ===");

        Product product1 = new Product("KAF", "Kaffe", 15, 20);
        Product product2 = product1;

        product2.Stock = 0;

        Console.WriteLine(product1);
        Console.WriteLine(product2);

        // Fråga 1:
        // Varför ändras inte number1 när number2 ändras?
        Console.WriteLine("Svar 1: Eftersom 'int' är en värdetyp (value type). När vi sätter number2 = number1 skapas en helt oberoende kopia av värdet på stacken. Ändringar i number2 påverkar därför inte number1.");

        // Fråga 2:
        // Varför ändras inte score1.Points när score2.Points ändras?
        Console.WriteLine("Svar 2: Eftersom 'ScoreValue' är en 'struct', vilket också är en värdetyp. Hela strukturen kopieras som ett unikt värde på stacken vid tilldelning.");

        // Fråga 3:
        // Varför ändras product1.Stock när product2.Stock ändras?
        Console.WriteLine("Svar 3: Eftersom 'Product' är en klass, vilket är en referenstyp. Variablerna innehåller bara en referens (address) till samma objekt på heapen, så båda variablerna pekar på och ändrar samma data.");

        // Fråga 4:
        // Är Product en value type eller reference type?
        Console.WriteLine("Svar 4: Product är en referenstyp eftersom den är definierad som en klass.");

        // Fråga 5:
        // Vad ligger på heapen i Product-exemplet?
        Console.WriteLine("Svar 5: Det är själva Product-objektet och dess interna data som ligger lagrat på heapen. Variablerna på stacken håller bara reda på var på heapen detta objekt finns.");

        // Fråga 6:
        // Vad innebär det att två variabler kan peka på samma objekt?
        Console.WriteLine("Svar 6: Det innebär att båda variablerna delar på samma minnesadress på heapen. Om objektet modifieras via den ena variabeln kommer ändringen att synas direkt när man läser via den andra variabeln.");

        // Fråga 7:
        // Vad är skillnaden mellan stacken i minnet och Stack<T> som datastruktur?
        Console.WriteLine("Svar 7: Stacken i minnet är ett fastställt minnesområde i RAM som hanteras automatiskt av runtime-miljön för metodanrop och lokala variabler. Stack<T> är en mjukvarubaserad datastruktur (en klass) som vi utvecklare aktivt väljer att använda i koden för att lagra och hantera data enligt LIFO-principen.");
    }

    #endregion

    #region ExtraUppgifter


    // ============================================================
    // DEL 9 - REKURSION OCH ITERATION EXTRA om tid finns
    // ============================================================

    static void RecursionLab()
    {
        Console.WriteLine("=== Rekursion och iteration ===");

        Console.Write("Ange n: ");

        if (!int.TryParse(ReadLine, out int n))
        {
            Console.WriteLine("Du måste skriva ett heltal.");
            return;
        }

        if (n <= 0)
        {
            Console.WriteLine("n måste vara större än 0.");
            return;
        }

        Console.WriteLine();
        Console.WriteLine($"RecursiveOdd({n}) = {RecursiveOdd(n)}");

        // TODO:
        // När du har implementerat metoderna nedan kan du avkommentera raderna.

        // Console.WriteLine($"RecursiveEven({n}) = {RecursiveEven(n)}");
        // Console.WriteLine($"IterativeEven({n}) = {IterativeEven(n)}");
        // Console.WriteLine($"FactorialRecursive({n}) = {FactorialRecursive(n)}");
        // Console.WriteLine($"SumRecursive({n}) = {SumRecursive(n)}");
        // Console.WriteLine($"SumIterative({n}) = {SumIterative(n)}");
        // Console.WriteLine($"FibonacciRecursive({n}) = {FibonacciRecursive(n)}");
        // Console.WriteLine($"FibonacciIterative({n}) = {FibonacciIterative(n)}");

        Console.WriteLine();
        Console.WriteLine("Trace av rekursion:");
        RecursiveOddWithTrace(n);

        Console.WriteLine();
        Console.WriteLine("Trace med indrag (visar rekursionsdjup):");
        RecursiveOddWithDepth(n, 0);

        // Fråga 1:
        // Vad är ett basfall?
        Console.WriteLine("Svar 1: Ett basfall är det villkor i en rekursiv metod som stoppar vidare rekursiva anrop och returnerar ett konkret värde direkt utan att anropa sig själv igen.");

        // Fråga 2:
        // Varför måste en rekursiv metod ha ett basfall?
        Console.WriteLine("Svar 2: Utan ett basfall kommer metoden att anropa sig själv i en oändlig loop. Detta leder till att minnet tar slut och programmet kraschar med en 'StackOverflowException'.");

        // Fråga 3:
        // Vad händer på stacken när en metod anropar sig själv?
        Console.WriteLine("Svar 3: Varje gång metoden anropar sig själv skapas en ny 'stack frame' (aktiveringspost) som läggs till högst upp på minnesstacken. Den innehåller metodens lokala variabler och argument för det specifika anropet.");

        // Fråga 4:
        // Vilken version är mest minnesvänlig: rekursion eller iteration? Varför?
        Console.WriteLine("Svar 4: Iteration (loopar) är mest minnesvänlig. En loop återanvänder samma minnesutrymme, medan rekursion skapar en ny stack frame för varje anrop, vilket drar mycket mer minne och riskerar stack overflow vid stora värden.");
    }

    static int RecursiveOdd(int n)
    {
        if (n <= 0)
        {
            throw new ArgumentException("n måste vara större än 0.");
        }

        if (n == 1)
        {
            return 1;
        }

        return RecursiveOdd(n - 1) + 2;
    }

    static int RecursiveEven(int n)
    {
        if (n <= 0)
        {
            throw new ArgumentException("n måste vara större än 0.");
        }

        if (n == 1)
        {
            return 2;
        }

        return RecursiveEven(n - 1) + 2;
        // TODO:
        // Om n <= 0, kasta ArgumentException med meddelandet "n måste vara större än 0."
        // Om n == 1, returnera 2.
        // Annars returnera RecursiveEven(n - 1) + 2.
        //
        // Exempel:
        // RecursiveEven(1) = 2
        // RecursiveEven(2) = 4
        // RecursiveEven(3) = 6
    }

    static int IterativeEven(int n)
    {
        if (n <= 0)
        {
            throw new ArgumentException("n måste vara större än 0.");
        }

        int result = 0;

        for (int i = 0; i < n; i++)
        {
            result += 2;
        }

        return result;
        // TODO:
        // Om n <= 0, kasta ArgumentException.
        // Använd en for-loop för att räkna fram det n:te jämna talet.
        //
        // Exempel:
        // IterativeEven(1) = 2
        // IterativeEven(2) = 4
        // IterativeEven(3) = 6
    }

    static int FactorialRecursive(int n)
    {
        if (n < 0)
        {
            throw new ArgumentException("n måste vara 0 eller större.");
        }
        
        if (n == 0 || n == 1)
        {
            return 1;
        }

        return n * FactorialRecursive(n -1);
        // TODO:
        // Fakultet:
        // 5! = 5 * 4 * 3 * 2 * 1 = 120
        //
        // Om n < 0, kasta ArgumentException.
        // Om n == 0 eller n == 1, returnera 1.
        // Annars returnera n * FactorialRecursive(n - 1).
    }

    static int SumRecursive(int n)
    {
        if (n <= 0)
        {
            return 0;
        }

        return n + SumRecursive(n - 1);
        // TODO:
        // Summera alla tal från 1 till n med rekursion.
        //
        // SumRecursive(5)
        // = 5 + 4 + 3 + 2 + 1
        // = 15
    }

    static int SumIterative(int n)
    {
        int result = 0;

        if (n <= 0) 
        {
            return 0;
        }

        for (int i = 1; i <= n; i++)
        {
            result += i;
        }

        return result;
        // TODO:
        // Summera alla tal från 1 till n med en loop.


    }

    static int FibonacciRecursive(int n)
    {
        if (n < 0)
        {
            throw new ArgumentException("n måste vara 0 eller större.");
        }

        if (n == 0)
        {
            return 0;
        }

        if (n == 1)
        {
            return 1;
        }

        return FibonacciRecursive(n - 1) + FibonacciRecursive(n - 2);
        // TODO:
        // Fibonacci:
        // 0, 1, 1, 2, 3, 5, 8, 13 ...
        //
        // Om n < 0, kasta ArgumentException.
        // Om n == 0, returnera 0.
        // Om n == 1, returnera 1.
        // Annars returnera FibonacciRecursive(n - 1) + FibonacciRecursive(n - 2).
    }

    static int FibonacciIterative(int n)
    {
        if (n < 0)
        {
            throw new ArgumentException("n måste vara 0 eller större.");
        }
        if (n == 0) return 0;
        if (n == 1) return 1;
        int f1 = 0;
        int f2 = 1;
        int current = 0;

        for (int i = 2; i <= n; i++)
        {
            current = f1 + f2;
            f1 = f2;
            f2 = current;
        }

        return current;


        // TODO:
        // Implementera Fibonacci med loop.
        // Denna version ska vara mer minnesvänlig än den rekursiva.
    }

    static int RecursiveOddWithTrace(int n)
    {
        Console.WriteLine($"Anropar RecursiveOddWithTrace({n})");

        if (n == 1)
        {
            Console.WriteLine("Basfall nått. Returnerar 1.");
            return 1;
        }

        int result = RecursiveOddWithTrace(n - 1) + 2;

        Console.WriteLine($"RecursiveOddWithTrace({n}) returnerar {result}");

        return result;
    }

    static int RecursiveOddWithDepth(int n, int depth)
    {
        string indentation = new string(' ', depth * 2);

        Console.WriteLine($"{indentation}RecursiveOddWithDepth({n})");

        if (n == 1)
        {
            Console.WriteLine($"{indentation}Basfall nått. Returnerar 1.");
            return 1;
        }

        int result = RecursiveOddWithDepth(n - 1, depth + 1) + 2;

        Console.WriteLine($"{indentation}RecursiveOddWithDepth({n}) returnerar {result}");

        return result;

        // TODO:
        // Lägg till basfall: om n == 1, skriv ut med indrag att basfallet nåtts och returnera 1.
        // Annars: anropa RecursiveOddWithDepth(n - 1, depth + 1) rekursivt.
        // Spara resultatet, skriv ut med indrag vad metoden returnerar, och returnera resultatet.
        // Jämför utskriften med RecursiveOddWithTrace — vad tillför indraget?

    }

    // ============================================================
    // DEL 10 - FILHANTERING, EXTRA
    // ============================================================

    static void SaveLogToFile()
    {
        if (logMessages == null || logMessages.Count == 0)
        {
            Console.WriteLine("Inga loggmeddelanden att spara.");
            return;
        }

        File.WriteAllLines("logg.txt", logMessages);
        
        string fullPath = Path.GetFullPath("logg.txt");

        Console.WriteLine($"Sparade {logMessages.Count} rader till logg.txt");
        Console.WriteLine($"Filen finns här: {fullPath}");
        // TODO:
        // Kontrollera om logMessages är tom — skriv meddelande om den är det.
        // Annars: spara alla loggmeddelanden till en fil som heter "logg.txt".
        // Skriv ut hur många rader som sparades och var filen finns.
        //
        // Tips:
        // File.WriteAllLines("logg.txt", logMessages);
        // Console.WriteLine($"Sparade {logMessages.Count} rader till logg.txt");

    }

    #endregion
}
