using System;
using System.IO;

namespace SportsEquipmentApp
{
    class Program
    {
        private static BidirectionalList _list = new BidirectionalList();
        private static readonly string SerializationFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "sports_equipment.json");

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            InitializeDefaultItems();

            bool exit = false;
            while (!exit)
            {
                PrintMenu();
                int choice = ReadInt("Select an option (0-12): ", 0, 12);
                SafeClear();

                try
                {
                    switch (choice)
                    {
                        case 1:
                            AddManualItem(inMiddle: false);
                            break;
                        case 2:
                            AddManualItem(inMiddle: true);
                            break;
                        case 3:
                            RemoveItem();
                            break;
                        case 4:
                            GetItemByIndex();
                            break;
                        case 5:
                            SetItemByIndex();
                            break;
                        case 6:
                            PrintListTable();
                            break;
                        case 7:
                            PrintListBackwards();
                            break;
                        case 8:
                            SortListByWeight();
                            break;
                        case 9:
                            SearchTennisEquipment();
                            break;
                        case 10:
                            SerializeList();
                            break;
                        case 11:
                            DeserializeList();
                            break;
                        case 12:
                            _list.Clear();
                            PrintSuccess("List cleared successfully.");
                            PrintListTable();
                            break;
                        case 0:
                            exit = true;
                            Console.WriteLine("Exiting program. Goodbye!");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    PrintError($"Error: {ex.Message}");
                }

                if (!exit)
                {
                    Console.WriteLine("\nPress any key to return to the menu...");
                    if (Console.IsInputRedirected)
                    {
                        Console.ReadLine();
                    }
                    else
                    {
                        Console.ReadKey(true);
                    }
                    SafeClear();
                }
            }
        }

        private static void InitializeDefaultItems()
        {
            // Preset values for demo
            _list.AddLast(new SportsEquipment(SportType.Tennis, 0.35, true));      // Matches search criteria
            _list.AddLast(new SportsEquipment(SportType.Football, 0.43, false));
            _list.AddLast(new SportsEquipment(SportType.Tennis, 1.20, true));      // Matches sport & grade, too heavy
            _list.AddLast(new SportsEquipment(SportType.Basketball, 0.62, true));
            _list.AddLast(new SportsEquipment(SportType.Tennis, 0.28, true));      // Matches search criteria
            _list.AddLast(new SportsEquipment(SportType.Golf, 0.045, false));
            _list.AddLast(new SportsEquipment(SportType.Tennis, 0.31, false));     // Matches sport & weight, amateur
        }

        private static void PrintMenu()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=================================================================");
            Console.WriteLine("           SPORTS EQUIPMENT BIDIRECTIONAL LIST MANAGER           ");
            Console.WriteLine("=================================================================");
            Console.ResetColor();

            Console.WriteLine("1.  Add new sports equipment to the end");
            Console.WriteLine("2.  Add new sports equipment in the MIDDLE");
            Console.WriteLine("3.  Remove equipment at specific index");
            Console.WriteLine("4.  Get equipment by index (Indexer read)");
            Console.WriteLine("5.  Set equipment by index (Indexer write)");
            Console.WriteLine("6.  Show current list (Table)");
            Console.WriteLine("7.  Show current list iterating BACKWARDS (Tail -> Head)");
            Console.WriteLine("8.  Sort list by Weight (Bubble Sort ascending)");
            Console.WriteLine("9.  Search for tennis equipment (< 1.0 kg, Professional)");
            Console.WriteLine("10. Serialize list to file");
            Console.WriteLine("11. Deserialize list from file");
            Console.WriteLine("12. Clear list");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("0.  Exit");
            Console.ResetColor();
            Console.WriteLine("-----------------------------------------------------------------");
        }

        private static void PrintListTable(BidirectionalList? listToPrint = null, string title = "CURRENT LIST STATE")
        {
            var targetList = listToPrint ?? _list;

            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine($"\n--- {title} (Length: {targetList.Count}) ---");
            Console.ResetColor();

            if (targetList.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.WriteLine("[List is empty]");
                Console.ResetColor();
                return;
            }

            Console.WriteLine("┌───────┬──────────────┬──────────────┬──────────────────┐");
            Console.WriteLine("│ Index │ Sport Type   │ Weight       │ Pro Grade        │");
            Console.WriteLine("├───────┼──────────────┼──────────────┼──────────────────┤");

            for (int i = 0; i < targetList.Count; i++)
            {
                var item = targetList[i];
                Console.WriteLine($"│ {i,-5} │ {item.SportType,-12} │ {item.Weight,8:F3} kg │ {(item.IsProfessional ? "Professional" : "Amateur"),-16} │");
            }
            Console.WriteLine("└───────┴──────────────┴──────────────┴──────────────────┘");
        }

        private static void AddManualItem(bool inMiddle)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine(inMiddle ? "--- Adding Item in Middle ---" : "--- Adding Item to End ---");
            Console.ResetColor();

            SportType sport = ReadEnum<SportType>("Enter Sport Type:\n" + GetEnumMenu<SportType>());
            double weight = ReadDouble("Enter Weight in kg (e.g. 0.45): ", 0.001, 1000.0);
            bool isPro = ReadBool("Is it professional grade? (y/n): ");

            var equipment = new SportsEquipment(sport, weight, isPro);

            if (inMiddle)
            {
                _list.AddInMiddle(equipment);
                PrintSuccess($"Added {sport} equipment in the middle of the list.");
            }
            else
            {
                _list.AddLast(equipment);
                PrintSuccess($"Added {sport} equipment to the end of the list.");
            }

            PrintListTable();
        }

        private static void RemoveItem()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("--- Remove Item ---");
            Console.ResetColor();

            if (_list.Count == 0)
            {
                PrintError("Cannot remove from an empty list.");
                return;
            }

            int index = ReadInt($"Enter index to remove (0-{_list.Count - 1}): ", 0, _list.Count - 1);
            _list.RemoveAt(index);
            PrintSuccess($"Successfully removed item at index {index}.");

            PrintListTable();
        }

        private static void GetItemByIndex()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("--- Get Item via Indexer ---");
            Console.ResetColor();

            if (_list.Count == 0)
            {
                PrintError("List is empty.");
                return;
            }

            int index = ReadInt($"Enter index (0-{_list.Count - 1}): ", 0, _list.Count - 1);
            var item = _list[index];
            PrintSuccess($"Value at index {index}: Sport={item.SportType}, Weight={item.Weight}kg, Pro={item.IsProfessional}");
        }

        private static void SetItemByIndex()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("--- Set Item via Indexer ---");
            Console.ResetColor();

            if (_list.Count == 0)
            {
                PrintError("List is empty.");
                return;
            }

            int index = ReadInt($"Enter index to modify (0-{_list.Count - 1}): ", 0, _list.Count - 1);

            SportType sport = ReadEnum<SportType>("Enter new Sport Type:\n" + GetEnumMenu<SportType>());
            double weight = ReadDouble("Enter new Weight in kg (e.g. 0.45): ", 0.001, 1000.0);
            bool isPro = ReadBool("Is it professional grade? (y/n): ");

            var equipment = new SportsEquipment(sport, weight, isPro);
            _list[index] = equipment;

            PrintSuccess($"Successfully updated item at index {index}.");
            PrintListTable();
        }

        private static void PrintListBackwards()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("--- Iterating Backwards (Tail to Head) ---");
            Console.ResetColor();

            if (_list.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.WriteLine("[List is empty]");
                Console.ResetColor();
                return;
            }

            int count = 0;
            Console.WriteLine("┌──────────────┬──────────────┬──────────────────┐");
            Console.WriteLine("│ Sport Type   │ Weight       │ Pro Grade        │");
            Console.WriteLine("├──────────────┼──────────────┼──────────────────┤");

            var item = _list.GetIteratorStart();
            Console.WriteLine($"│ {item.SportType,-12} │ {item.Weight,8:F3} kg │ {(item.IsProfessional ? "Professional" : "Amateur"),-16} │");
            count++;

            while (_list.GetIteratorNext(out var nextVal))
            {
                if (nextVal != null)
                {
                    Console.WriteLine($"│ {nextVal.SportType,-12} │ {nextVal.Weight,8:F3} kg │ {(nextVal.IsProfessional ? "Professional" : "Amateur"),-16} │");
                    count++;
                }
            }
            Console.WriteLine("└──────────────┴──────────────┴──────────────────┘");
            PrintSuccess($"Iterated through {count} elements.");
        }

        private static void SortListByWeight()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("--- Sorting List (Bubble Sort) ---");
            Console.ResetColor();

            _list.BubbleSort();
            PrintSuccess("List sorted by Weight in ascending order.");
            PrintListTable();
        }

        private static void SearchTennisEquipment()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("--- Searching List ---");
            Console.WriteLine("Criteria: Professional Tennis Equipment weighing less than 1.0 kg");
            Console.ResetColor();

            // Run search using custom predicate
            var searchResults = _list.Search(item => 
                item.SportType == SportType.Tennis && 
                item.IsProfessional && 
                item.Weight < 1.0
            );

            PrintListTable(searchResults, "SEARCH RESULTS");
        }

        private static void SerializeList()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"--- Serializing to JSON ---");
            Console.ResetColor();

            _list.Serialize(SerializationFile);
            PrintSuccess($"List values serialized to {SerializationFile}");
        }

        private static void DeserializeList()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"--- Deserializing from JSON ---");
            Console.ResetColor();

            _list.Deserialize(SerializationFile);
            PrintSuccess($"List values deserialized successfully from {SerializationFile}");
            PrintListTable();
        }

        #region Input Helpers and Console Coloring

        private static void PrintSuccess(string message)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n[SUCCESS] {message}");
            Console.ResetColor();
        }

        private static void PrintError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n[ERROR] {message}");
            Console.ResetColor();
        }

        private static void SafeClear()
        {
            try
            {
                if (!Console.IsOutputRedirected)
                {
                    Console.Clear();
                }
            }
            catch (IOException)
            {
                // Ignore clear exceptions in redirected contexts
            }
        }

        private static int ReadInt(string prompt, int min, int max)
        {
            int val;
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();
                if (input == null)
                {
                    Console.WriteLine("\nStandard input closed. Exiting.");
                    Environment.Exit(0);
                }
                if (int.TryParse(input, out val) && val >= min && val <= max)
                {
                    return val;
                }
                PrintError($"Invalid input. Please enter an integer between {min} and {max}.");
            }
        }

        private static double ReadDouble(string prompt, double min, double max)
        {
            double val;
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();
                if (input == null)
                {
                    Console.WriteLine("\nStandard input closed. Exiting.");
                    Environment.Exit(0);
                }
                if (double.TryParse(input, out val) && val >= min && val <= max)
                {
                    return val;
                }
                PrintError($"Invalid input. Please enter a real number between {min} and {max}.");
            }
        }

        private static bool ReadBool(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();
                if (input == null)
                {
                    Console.WriteLine("\nStandard input closed. Exiting.");
                    Environment.Exit(0);
                }
                string trimmed = input.Trim().ToLower();
                if (trimmed == "y" || trimmed == "yes" || trimmed == "true" || trimmed == "1")
                {
                    return true;
                }
                if (trimmed == "n" || trimmed == "no" || trimmed == "false" || trimmed == "0")
                {
                    return false;
                }
                PrintError("Invalid input. Please enter 'y' for Yes or 'n' for No.");
            }
        }

        private static T ReadEnum<T>(string prompt) where T : struct, Enum
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();
                if (input == null)
                {
                    Console.WriteLine("\nStandard input closed. Exiting.");
                    Environment.Exit(0);
                }
                string trimmed = input.Trim();
                if (Enum.TryParse<T>(trimmed, true, out var result) && Enum.IsDefined(typeof(T), result))
                {
                    return result;
                }
                PrintError("Invalid selection. Please choose one of the available enum names or corresponding integer values.");
            }
        }

        private static string GetEnumMenu<T>() where T : struct, Enum
        {
            var names = Enum.GetNames(typeof(T));
            var values = (T[])Enum.GetValues(typeof(T));
            string menu = "";
            for (int i = 0; i < names.Length; i++)
            {
                menu += $"  - {values[i]} (or enter {(int)(object)values[i]})\n";
            }
            return menu;
        }

        #endregion
    }
}
