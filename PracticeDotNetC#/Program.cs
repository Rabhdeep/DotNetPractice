using System;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Data.SQLite;
using System.Data;
namespace PracticeDotNetC_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            //UseOfAggregate();
            //UseOfAll();
            //UseOfAnyEx2();
            //UseOfAppend();
            //UseOfAsEnumerableEx1();
            //UseOfAverage();
            //UseOfCast();
            //UseOfChunk();
            //UseOfConcat();
            //UseOfCount();
            //UseOfDefaultIfEmpty();
            //UseOfDistinct();
            //UseOfElementAt();\
            UseOfSQLite();
            Console.ReadLine();
        }

        #region LINQS
        private static void UseOfAggregate()
        {
            string[] fruits = { "apple", "mango", "orange", "passionfruit", "grape" };
            string longestName = fruits.Aggregate("banana", (longest, next) =>
            {
                Console.WriteLine("####Iteration Started####");
                Console.WriteLine(next);
                Console.WriteLine(longest);
                if (next.Length > longest.Length)
                    return next;
                else return longest;
            }, fruit => {
                Console.WriteLine(fruit);
                return fruit.ToUpper();
                });
            Console.WriteLine(longestName);

            string str = "Quick Brown Fox Jumps Over The Lazy Dog";
            Console.WriteLine(str);
            Console.WriteLine(str.Split(' ').Aggregate((sentence, next) =>
            {
                Console.WriteLine($"###{sentence}###");
                return next + " " + sentence;
            }));

            int[] ints = { 4, 8, 8, 3, 9, 0, 7, 8, 2 };

            // Count the even numbers in the array, using a seed value of 0.
            Console.WriteLine(ints.Aggregate(0, (initialCount, next) =>
            {
                if (next % 2 == 0)
                    return initialCount + 1;
                return initialCount;
            }));
        }
        class Pet
        {
            public string? Name { get; set; }
            public int? Age { get; set; }
        }
        class Person
        {
            public string? LastName { get; set; }
            public Pet[] Pets { get; set; }
            public override string ToString()
            {
                return "LastName is " + LastName;
            }
        }
        private static void UseOfAll()
        {
            Pet[] pets = { new Pet { Name = "Barley", Age = 10 }, new Pet { Name = "Boots", Age = 4 }, new Pet { Name = "Whiskers", Age = 6 } };
            Console.WriteLine(pets.All(Pet =>
            {
                if (Pet != null && !String.IsNullOrEmpty(Pet.Name))
                    if (Pet.Name.StartsWith('B'))
                    {
                        Console.WriteLine("Processed for true");
                        return true;
                    }
                Console.WriteLine("Processed for false");
                return false;
            }));
        }
        private static void UseOfAnyEx2()
        {
            List<Person> people = new List<Person>{
                new Person { LastName = "Haas",
                               Pets = new Pet[] { new Pet { Name="Barley", Age=10 },
                                                  new Pet { Name="Boots", Age=14 },
                                                  new Pet { Name="Whiskers", Age=6 }}},
                  new Person { LastName = "Fakhouri",
                               Pets = new Pet[] { new Pet { Name = "Snowball", Age = 1}}},
                  new Person { LastName = "Antebi",
                               Pets = new Pet[] { }},
                  new Person { LastName = "Philips",
                               Pets = new Pet[] { new Pet { Name = "Sweetie", Age = 2},
                                                  new Pet { Name = "Rover", Age = 13}} }
            };

            // Determine which people have a non-empty Pet array.
            IEnumerable<string> names = from person in people
                                        where person.Pets.Any()
                                        select person.ToString();

            foreach (string name in names)
            {
                Console.WriteLine(name);
            }
        }

        private static void UseOfAppend()
        {
            List<int> numbers = new List<int>() { 1, 2, 3, 4};
            numbers.Append(5);
            foreach (int number in numbers)
            {
                Console.WriteLine(number);
            }
            Console.WriteLine(String.Join(",", numbers.Append(5)));
            foreach(int number in numbers.Append(6).ToList())
            { Console.WriteLine(number); }
        }
        
        class Clump<T> : List<T> // Custom class implementing a List 
        {
            // Custom implementation of Where().
            public IEnumerable<T> Where(Func<T, bool> predicate)
            {
                Console.WriteLine("In Clump's implementation of Where().");
                return Enumerable.Where(this, predicate);
            }
        }

        private static void UseOfAsEnumerableEx1()
        {
            Clump<string> fruitClump =
                new Clump<string> { "apple", "passionfruit", "banana",
            "mango", "orange", "blueberry", "grape", "strawberry" };

            IEnumerable<string> query1 =
                fruitClump.Where(fruit => fruit.Contains("o"));

            Console.WriteLine("query1 has been created.\n");

            IEnumerable<string> query2 =
                fruitClump.AsEnumerable().Where(fruit => fruit.Contains("o"));

            // Display the output.
            Console.WriteLine("query2 has been created.");
        }
        private static void UseOfAverage()
        {
            string[] fruits = { "apple", "banana", "mango", "orange", "passionfruit", "grape" };
            Console.WriteLine(fruits.Average(fruit=>fruit.Length));

        }
        private static void UseOfCast()
        {
            System.Collections.ArrayList fruits = new System.Collections.ArrayList();
            fruits.Add("mango");
            fruits.Add("apple");
            fruits.Add("lemon");
            var query = fruits.Cast<string>().OrderBy(fruit => fruit).Select(fruit=>fruit);
            foreach(string fruit in query)
            {
                Console.WriteLine(fruit);
            }
        }
        private static void UseOfChunk()
        {
            List<string> list = new List<string> { "apple", "mango", "pineapple", "banana", "pomegranate" };
            var query = list.AsEnumerable().Chunk(2);
            foreach(var q in query)
            {
                Console.WriteLine(q.FirstOrDefault());
            }
        }
        class Cat
        {
            [Length(0,2,ErrorMessage ="Length Allowed is 2 only")]
            public string? Name { get; set; }
            public int Age { get; set; }
        }
        class Dog
        {
            public string? Name { get; set; }
            public int Age { get; set; }
        }
        private static void UseOfConcat()
        {
            var cats = new List<Cat>()
            {
                new Cat(){ Name="Barley", Age=1},
                new Cat(){ Name="Boots", Age=2},
                new Cat(){ Name="Whiskers", Age=3},
            };
            var dogs = new List<Dog>
            {
                new Dog{Name="Bounder", Age=13},
                new Dog{Name="Snoopy", Age=14},
                new Dog{Name="Fido", Age=15},
            };
            var query = cats.Select(cat => cat.Name).Concat(dogs.Select(dog => dog.Name));
            foreach (var result in query)
            {
                Console.WriteLine(result);
            }
        }
        private static void UseOfCount()
        {
            string[] fruits = { "apple", "mango", "banana", "pomegranate", "malta", "mousambi" };
            Console.WriteLine(fruits.Count());
        }
        private static void UseOfDefaultIfEmpty()
        {
            var cats = new List<Cat>() { };
            Console.WriteLine(cats.DefaultIfEmpty().ToList()[0]?.Age);
        }
        public class CatComparer : IEqualityComparer<Cat>
        {
            bool IEqualityComparer<Cat>.Equals(Cat? x, Cat? y)
            {
                if(x?.Name==y?.Name)
                    return true;
                return false;
            }

            int IEqualityComparer<Cat>.GetHashCode(Cat cat)
            {
                //Check whether the object is null
                if (Object.ReferenceEquals(cat, null)) return 0;

                //Get hash code for the Name field if it is not null.
                int hashCatName = cat.Name == null ? 0 : cat.Name.GetHashCode();

                //Get hash code for the Code field.
                int hashCatCode = cat.Age.GetHashCode();

                //Calculate the hash code for the cat.
                return hashCatName ^ hashCatCode;
            }
        }
        private static void UseOfDistinct()
        {
            var cats = new List<Cat> { new Cat { Name = "C", Age = 1 }, new Cat { Name = "C", Age = 1 }
                , new Cat { Name = "C", Age = 1 }
            };
            foreach(var cat in cats.Distinct(new CatComparer()).ToList())
            {
                Console.WriteLine(cat.Name);
            }
        }
        private static void UseOfElementAt()
        {
            var cats = new List<Cat>() {
                new Cat { Name = "C", Age= 1 },
                new Cat{ Name = "D", Age= 2 },
                new Cat{ Name = "E", Age = 3 }
            };
            Console.WriteLine(cats.ElementAt(new Random().Next(0,3)).Name);
        }
        #endregion
        /// <summary>
        /// Use of SQLite in Console Application
        /// </summary>
        private static void UseOfSQLite()
        {
            try
            {
                var conn = new SQLiteConnection(@"Data Source=/Users/rabhdeepsingh/Repository/SQLiteDatabases/DemoDatabase.db");
                SQLitePCL.raw.SetProvider(new SQLitePCL.SQLite3Provider_e_sqlite3());
                #region NewConn
                conn.Open();
                DataTable dt = new DataTable("Employee");
                dt.Columns.Add("ID", typeof(int));
                dt.Columns.Add("Name", typeof(string));
                dt.Columns.Add("Salary", typeof(decimal));
                dt.Columns.Add("Department", typeof(string));
                SQLiteCommand cmd = conn.CreateCommand();
                cmd.CommandText = @"
                    BEGIN TRANSACTION;
                    UPDATE Employee SET Department='IT' WHERE Department='Tech';
                    SELECT * FROM Employee ORDER BY ID;
                    ROLLBACK TRANSACTION;
                ";
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    DataRow row = dt.NewRow();
                    row["ID"] = reader[0];
                    row["Name"] = reader[1];
                    row["Salary"] = reader[2];
                    row["Department"] = reader[3];
                    dt.Rows.Add(row);
                    //row.Delete();
                    //Console.WriteLine(reader[0] + "," + reader[1] + "," + reader[2] + "," + reader[3]);

                }
                conn.Close();
                #endregion
                #region NewConn2
                conn.Open();
                SQLiteCommand cmd1 = conn.CreateCommand();
                cmd1.CommandText = @"
                    SELECT * FROM Employee ORDER BY ID;
                ";
                var reader1 = cmd1.ExecuteReader();
                while (reader1.Read())
                {
                    DataRow row = dt.NewRow();
                    row["ID"] = reader1[0];
                    row["Name"] = reader1[1];
                    row["Salary"] = reader1[2];
                    row["Department"] = reader1[3];
                    dt.Rows.Add(row);
                    //Console.WriteLine(reader1[0] + "," + reader1[1] + "," + reader1[2] + "," + reader1[3]);

                }
                conn.Close();
                #endregion
                #region Display
                Console.WriteLine("--------------------------------------------------------------------------------------------------------------");
                // Print column headers
                foreach (DataColumn col in dt.Columns)
                {
                    Console.Write("|");
                    Console.Write($"{col.ColumnName,-14}"); // Adjust padding as needed
                    
                }
                Console.WriteLine();
                Console.WriteLine("--------------------------------------------------------------------------------------------------------------");

                // Print data rows
                foreach (DataRow row in dt.Rows)
                {
                    
                    foreach (DataColumn col in dt.Columns)
                    {
                        Console.Write("|");
                        Console.Write($"{row[col.ColumnName],-15}"); // Adjust padding as needed
                    }
                    Console.WriteLine();
                }
                Console.WriteLine("--------------------------------------------------------------------------------------------------------------");
                #endregion

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

        }
    }
}
