using System.Net.Http.Headers;

namespace CSharp_17_LINQ
{

    internal class Program
    {
        // Define record types as provided in the document
        record City(string Name, long Population);
        record Country(string Name, double Area, long Population, List<City> Cities);
        record Product(string Name, string Category);
        record Student(string Name, int Year, List<int> ExamScores); // Added for subquery example

        // Static readonly data sources as provided
        static readonly City[] cities = [
            new City("Tokyo", 37_833_000),
            new City("Delhi", 30_290_000),
            new City("Shanghai", 27_110_000),
            new City("São Paulo", 22_043_000),
            new City("Mumbai", 20_412_000),
            new City("Beijing", 20_384_000),
            new City("Cairo", 18_772_000),
            new City("Dhaka", 17_598_000),
            new City("Osaka", 19_281_000),
            new City("New York-Newark", 18_604_000),
            new City("Karachi", 16_094_000),
            new City("Chongqing", 15_872_000),
            new City("Istanbul", 15_029_000),
            new City("Buenos Aires", 15_024_000),
            new City("Kolkata", 14_850_000),
            new City("Lagos", 14_368_000),
            new City("Kinshasa", 14_342_000),
            new City("Manila", 13_923_000),
            new City("Rio de Janeiro", 13_374_000),
            new City("Tianjin", 13_215_000)
        ];

        static readonly Country[] countries = [
            new Country ("Vatican City", 0.44, 526, [new City("Vatican City", 826)]),
            new Country ("Monaco", 2.02, 38_000, [new City("Monte Carlo", 38_000)]),
            new Country ("Nauru", 21, 10_900, [new City("Yaren", 1_100)]),
            new Country ("Tuvalu", 26, 11_600, [new City("Funafuti", 6_200)]),
            new Country ("San Marino", 61, 33_900, [new City("San Marino", 4_500)]),
            new Country ("Liechtenstein", 160, 38_000, [new City("Vaduz", 5_200)]),
            new Country ("Marshall Islands", 181, 58_000, [new City("Majuro", 28_000)]),
            new Country ("Saint Kitts & Nevis", 261, 53_000, [new City("Basseterre", 13_000)]),
             // Adding some larger countries for better query examples
            new Country ("India", 3_287_590, 1_400_000_000, [new City("Mumbai", 20_412_000), new City("Delhi", 30_290_000), new City("Kolkata", 14_850_000)]),
            new Country ("United States", 9_833_520, 330_000_000, [new City("New York-Newark", 18_604_000)]),
            new Country ("China", 9_596_961, 1_410_000_000, [new City("Shanghai", 27_110_000), new City("Beijing", 20_384_000), new City("Chongqing", 15_872_000), new City("Tianjin", 13_215_000)]),
            new Country ("Brazil", 8_515_767, 215_000_000, [new City("São Paulo", 22_043_000), new City("Rio de Janeiro", 13_374_000)])
        ];

        static readonly Product[] products = [
            new Product("Laptop", "Electronics"),
            new Product("Mouse", "Electronics"),
            new Product("Keyboard", "Electronics"),
            new Product("Desk Chair", "Furniture"),
            new Product("Monitor", "Electronics"),
            new Product("Bookshelf", "Furniture"),
            new Product("Pen", "Stationery"),
            new Product("Notebook", "Stationery"),
            new Product("Sofa", "Furniture"),
            new Product("Headphones", "Electronics")
        ];

        static readonly Student[] students = [
            new Student("Arjun", 2023, [85, 90, 88]),
            new Student("Priya", 2024, [70, 75, 80]),
            new Student("Rohan", 2023, [92, 95, 91]),
            new Student("Sneha", 2024, [60, 65, 70]),
            new Student("Kabir", 2023, [78, 80, 82])
        ];
        static void Main(string[] args)
        {
            //1. Querying the subset without transformation ( Select asme type)
            Console.WriteLine("1. Cities with population > 20M , order decending:");
            IEnumerable<City> majorCitiesQueryMethod = cities
                                                      .Where(city => city.Population > 2000000)
                                                       .OrderByDescending(city => city.Population)
                                                       .Select(city => city);

            
            foreach(var city in majorCitiesQueryMethod)
            {
                Console.WriteLine($"- { city.Name} { city.Population}");
            }

            //2. Querying and transform to an new type (Projection)
            Console.WriteLine("2. Major cities names and formatted Populations");
            var cityNamesAndPopMethod = cities
                                        .Where(city => city.Population > 1500000)
                                        .OrderByDescending(city => city.Name)
                                        .Select(city => new
                                        {
                                            CityName = city.Name,
                                            PopInMillions = $"{city.Population / 1000000} Millions"

                                        });

            foreach(var item in cityNamesAndPopMethod)
            {
                Console.WriteLine($"{item.CityName}: {item.PopInMillions}");
            }

            //3.. retrieve a singleton value (count)
            Console.WriteLine("\n3. Count of countries with population > 10M");

            var singleCountCountries = countries
                                        .Where(country => country.Population > 1000000)
                                        .Count();
            Console.WriteLine($"Number of large countries is {singleCountCountries}");

            //4. Multiplr from clauses (Falttening nested collections)
            Console.WriteLine("\n4. All cities with population > 1M from all contries");
            var allLargeCityPopMethod = countries.SelectMany(country => country.Cities)
                                        .Where(city => city.Population > 1000000)
                                        .OrderByDescending(city => city.Population)
                                        .Select(city => new
                                        {
                                            countryName = countries.First(c => c.Cities.Contains(city)).Name,
                                            CityName = city.Name,
                                            CityPopulation = city.Population,
                                        });
                                         


        }
    }
}
