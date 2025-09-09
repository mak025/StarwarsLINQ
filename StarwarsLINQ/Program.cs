using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Starwars
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Planet> planets = LoadData();
            Console.WriteLine("Press SPACE to start");
            Console.ReadKey();
            Console.Clear();

            //TASK 1 - find all planets which starts with the letter M
            Console.WriteLine("TASK 1");
            var planetsStartingWithM = from planet in planets
                                       where planet.Name.StartsWith("M", StringComparison.OrdinalIgnoreCase)
                                       select planet;
            Console.WriteLine("Planets starting with 'M':");
            foreach (var planet in planetsStartingWithM)
            {
                Console.WriteLine(planet.Name);
            }

            Console.ReadKey();
            Console.Clear();
            // TASK 2  -  find all planets which contains a Y in their name
            Console.WriteLine("TASK 2");
            var planetsContainingYInName = from p in planets
                                           where p.Name.IndexOf("y", StringComparison.OrdinalIgnoreCase) >= 0
                                           select p;

            Console.WriteLine("Planets containing 'Y' in their name:");
            foreach (var planet in planetsContainingYInName)
            {
                Console.WriteLine(planet.Name);
            }

            Console.ReadKey();
            Console.Clear();
            //TASK 3 - find all planets name contains more than 9 chars
            Console.WriteLine("TASK 3");
            var planetsWithNamesLongerThan9Chars = from p in planets
                                                   where p.Name.Length > 9
                                                   select p;
            Console.WriteLine("Planets with names longer than 9 characters:");
            foreach (var planet in planetsWithNamesLongerThan9Chars)
            {
                Console.WriteLine(planet.Name);
            }

            Console.ReadKey();
            Console.Clear();

            // TASK 4 - find all planets where the letter is present on index 1 and ends with e
            Console.WriteLine("TASK 4");
            var planetsWithLetterAtIndex1 = from p in planets
                                            where p.Name.Length > 1 && char.ToLower(p.Name[1]) == 'a' && p.Name.EndsWith("e", StringComparison.OrdinalIgnoreCase)
                                            select p;
            foreach (var planet in planetsWithLetterAtIndex1)
            {
                Console.WriteLine(planet.Name);
            }
            Console.ReadKey();
            Console.Clear();

            // TASK 5 - find all planets with a rotation period larger than 40 and sort by rotation period
            Console.WriteLine("TASK 5");
            var planetsWithRotationPeriodGreaterThan40 = from p in planets
                                                         where p.RotationPeriod > 40
                                                         orderby p.RotationPeriod
                                                         select p;
            Console.WriteLine("Planets with rotation period greater than 40, sorted by rotation period:");
            foreach (var planet in planetsWithRotationPeriodGreaterThan40)
            {
                Console.WriteLine($"{planet.Name} - Rotation Period: {planet.RotationPeriod}");
            }
            Console.ReadKey();
            Console.Clear();

            // TASK 6 - find all planets with rotation period larger than 10 and less than 20 and sort by name
            Console.WriteLine("TASK 6");
            var planetsWithRotationPeriodBetween10And20 = from p in planets
                                                          where p.RotationPeriod > 10 && p.RotationPeriod < 20
                                                          orderby p.Name
                                                          select p;
            Console.WriteLine("Planets with rotation period between 10 and 20, sorted by name:");
            foreach (var planet in planetsWithRotationPeriodBetween10And20)
            {
                Console.WriteLine(planet.Name);
            }
            Console.ReadKey();
            Console.Clear();

            // TASK 7 - find all planets with rotation period larger than 30 and sort by name and rotation period
            Console.WriteLine("TASK 7");
            var planetsWithRotationPeriodGreaterThan30 = from p in planets
                                                         where p.RotationPeriod > 30
                                                         orderby p.Name, p.RotationPeriod
                                                         select p;
            Console.WriteLine("Planets with rotation period greater than 30, sorted by name and rotation period:");
            foreach (var planet in planetsWithRotationPeriodGreaterThan30)
            {
                Console.WriteLine($"{planet.Name} - Rotation Period: {planet.RotationPeriod}");
            }
            Console.ReadKey();
            Console.Clear();

            // TASK 8 - find all planets where ((rotation period is less than 30, or surfacewater is larger than 50) and ba is present in the name) - then sort by name, surfacewater and rotation period
            Console.WriteLine("TASK 8");
            var specificPlanets = from p in planets
                                  where (p.RotationPeriod < 30 || p.SurfaceWater > 50) && p.Name.IndexOf("ba", StringComparison.OrdinalIgnoreCase) >= 0
                                  orderby p.Name, p.SurfaceWater, p.RotationPeriod
                                  select p;
            Console.WriteLine("Specific planets matching criteria, sorted by name, surface water, and rotation period:");
            foreach (var planet in specificPlanets)
            {
                Console.WriteLine($"{planet.Name} - Surface Water: {planet.SurfaceWater}, Rotation Period: {planet.RotationPeriod}");
            }
            Console.ReadKey();
            Console.Clear();

            // TASK 9 - find all planets with surfacewater larger than 0 and sort in descending order by surfacewater
            Console.WriteLine("TASK 9");
            var planetsWithSurfaceWaterGreaterThan0 = from p in planets
                                                      where p.SurfaceWater > 0
                                                      orderby p.SurfaceWater descending
                                                      select p;
            Console.WriteLine("Planets with surface water greater than 0, sorted by surface water in descending order:");
            foreach (var planet in planetsWithSurfaceWaterGreaterThan0)
            {
                Console.WriteLine($"{planet.Name} - Surface Water: {planet.SurfaceWater}");
            }
            Console.ReadKey();
            Console.Clear();

            // TASK 10 - find all planets where diameter and population count is known and sort by how much land there is per person (diameter / population)
            Console.WriteLine("TASK 10");
            var planetsWithKnownDiameterAndPopulation = from p in planets
                                                        where p.Diameter > 0 && p.Population > 0
                                                        let landPerPerson = (double)p.Diameter / p.Population
                                                        orderby landPerPerson
                                                        select new { p.Name, LandPerPerson = landPerPerson };
            Console.WriteLine("Planets with known diameter and population, sorted by land per person:");
            foreach (var planet in planetsWithKnownDiameterAndPopulation)
            {
                Console.WriteLine($"{planet.Name} - Land per Person: {planet.LandPerPerson:E6}");
            }
            Console.ReadKey();
            Console.Clear();

            // TASK 11 - print all planets except those with rotation period larger than 0 using except


            // Usage in your code:
            Console.WriteLine("TASK 11");
            var comparer = new PlanetNameComparer();
            var planetsWithNegativeRotationPeriod = planets
                .Except(planets.Where(p => p.RotationPeriod > 0), comparer);

            Console.WriteLine("Planets with rotation period less than or equal to 0:");
            foreach (var planet in planetsWithNegativeRotationPeriod)
            {
                Console.WriteLine(planet.Name);
            }
            Console.ReadKey();
            Console.Clear();

            // TASK 12 - create a list of planets starting with a or ends with s, then a list of planets where terrain is "rainforest" and then combine those lists using UNION
            Console.WriteLine("TASK 12");
            var planetsStartingAndEndingWithS = from p in planets
                                                where p.Name.StartsWith("a", StringComparison.OrdinalIgnoreCase) || p.Name.EndsWith("s", StringComparison.OrdinalIgnoreCase)
                                                select p;
            var planetsWithRainforestTerrain = from p in planets
                                               where p.Terrain != null && p.Terrain.Any(t => t.Equals("rainforests", StringComparison.OrdinalIgnoreCase))
                                               select p;
            var combinedPlanets = planetsStartingAndEndingWithS
                .Union(planetsWithRainforestTerrain, comparer);
            Console.WriteLine("Combined list of planets:");
            foreach (var planet in combinedPlanets)
            {
                Console.WriteLine(planet.Name);
            }
            Console.ReadKey();
            Console.Clear();

            // TASK 13 - find all planets where terrain contains / includes desert
            Console.WriteLine("TASK 13");
            var planetsWithDesertTerrain = from p in planets
                                           where p.Terrain != null && p.Terrain.Any(t => t.IndexOf("desert", StringComparison.OrdinalIgnoreCase) >= 0)
                                           select p;
            Console.WriteLine("Planets with desert terrain:");
            foreach (var planet in planetsWithDesertTerrain)
            {
                Console.WriteLine(planet.Name);
            }
            Console.ReadKey();
            Console.Clear();

            // TASK 14 - find all planets where terrain contains swamps and sort by rotation period and name
            Console.WriteLine("TASK 14");
            var planetsWithSwampTerrain = from p in planets
                                          where p.Terrain != null && p.Terrain.Any(t => t.Equals("swamps", StringComparison.OrdinalIgnoreCase))
                                          orderby p.RotationPeriod, p.Name
                                          select p;
            Console.WriteLine("Planets with swamp terrain, sorted by rotation period and name:");
            foreach (var planet in planetsWithSwampTerrain)
            {
                Console.WriteLine($"{planet.Name} - Rotation Period: {planet.RotationPeriod}");
            }
            Console.ReadKey();
            Console.Clear();

            // Task 15 - return the avarage diameter of all planets
            Console.WriteLine("TASK 15");
            var averageDiameter = planets.Where(p => p.Diameter > 0).Average(p => p.Diameter);
            Console.WriteLine($"Average diameter of all planets: {averageDiameter}");
            Console.ReadKey();
            Console.Clear();

            // Task 16 - return all elements excluding the first 7
            Console.WriteLine("TASK 16");
            var planetsExcludingFirst7 = planets.Skip(7);
            Console.WriteLine("Planets excluding the first 7:");
            foreach (var planet in planetsExcludingFirst7)
            {
                Console.WriteLine(planet.Name);
            }
            Console.ReadKey();
            Console.Clear();

            // Task 17 - return planet with largest population
            Console.WriteLine("TASK 17");
            var planetWithLargestPopulation = planets.Where(p => p.Population > 0).OrderByDescending(p => p.Population).FirstOrDefault();

            Console.WriteLine($"{planetWithLargestPopulation.Name} - Population: " +
                $"{planetWithLargestPopulation.Population}");
            Console.ReadKey();
            Console.Clear();

        }



        public static List<Planet> LoadData()
        {
            List<Planet> planets = new List<Planet>()
            {
                new Planet { Name="Corellia", Terrain= new List<string>{ "plains", "urban", "hills", "forests" },RotationPeriod=25,SurfaceWater=70, Diameter=11000, Population=3000000000},
                new Planet { Name="Rodia", Terrain= new List<string>{ "jungles", "oceans", "urban", "swamps" },RotationPeriod=29,SurfaceWater=60, Diameter=7549, Population=1300000000},
                new Planet { Name="Nal Hutta", Terrain= new List<string>{ "urban", "oceans", "bogs", "swamps" },RotationPeriod=87, Diameter=12150, Population=7000000000},
                new Planet { Name="Dantooine",Terrain= new List<string>{ "savannas", "oceans", "mountains", "grasslands" },RotationPeriod=25, Diameter=9830,Population=1000},
                new Planet { Name="Bestine IV",Terrain= new List<string>{ "rocky islands", "oceans" },RotationPeriod=26,SurfaceWater=98, Diameter=6400,Population=62000000},
                new Planet { Name="Ord Mantell",Terrain= new List<string>{ "plains", "seas","mesas" },RotationPeriod=26,SurfaceWater=10, Diameter=14050, Population=4000000000},
                new Planet { Name="Trandosha",Terrain= new List<string>{ "mountains", "seas","grasslands" ,"deserts"},RotationPeriod=25, Diameter=0, Population=42000000},
                new Planet { Name="Socorro", Terrain= new List<string>{ "mountains", "deserts"},RotationPeriod=20, Population=300000000},
                new Planet { Name="Mon Cala",Terrain= new List<string>{ "oceans", "reefs","islands"},RotationPeriod=21,SurfaceWater=100,Diameter=11030,Population=27000000000},
                new Planet { Name="Chandrila", Terrain= new List<string>{ "plains", "forests"},RotationPeriod=20,SurfaceWater=40,Diameter=13500,Population=1200000000},
                new Planet { Name="Sullust", Terrain= new List<string>{ "mountains", "volcanoes","rocky deserts"},RotationPeriod=20,SurfaceWater=5, Diameter=12780, Population=18500000000},
                new Planet { Name="Toydaria", Terrain= new List<string>{ "swamps", "lakes"},RotationPeriod=21, Diameter=7900, Population=11000000},
                new Planet { Name="Malastare",Terrain= new List<string>{ "swamps", "deserts","jungles","mountains"},RotationPeriod=26, Diameter=18880, Population=2000000000},
                new Planet { Name="Dathomir",Terrain= new List<string>{ "forests", "deserts","savannas"},RotationPeriod=24, Diameter=10480, Population=5200},
                new Planet { Name="Ryloth",Terrain= new List<string>{ "mountains", "valleys","deserts","tundra"},RotationPeriod=30,SurfaceWater=5,Diameter=10600, Population=1500000000 },
                new Planet { Name="Aleen Minor"},
                new Planet { Name="Vulpter",Terrain= new List<string>{ "urban", "barren"} ,RotationPeriod=22, Diameter=14900, Population=421000000},
                new Planet { Name="Troiken",Terrain= new List<string>{ "desert", "tundra","rainforests","mountains"} },
                new Planet { Name="Tund",Terrain= new List<string>{ "barren", "ash"} ,RotationPeriod=48, Diameter=12190},
                new Planet { Name="Haruun Kal",Terrain= new List<string>{ "toxic cloudsea", "plateaus","volcanoes"},RotationPeriod=25,Diameter=10120,Population=705300},
                new Planet { Name="Cerea",Terrain= new List<string>{ "verdant"},RotationPeriod=27,SurfaceWater=20,Population=450000000},
                new Planet { Name="Glee Anselm",Terrain= new List<string>{ "islands","lakes","swamps", "seas"},RotationPeriod=33,SurfaceWater=80, Diameter=15600,Population=500000000},
                new Planet { Name="Iridonia",Terrain= new List<string>{ "rocky canyons","acid pools"},RotationPeriod=29},
                new Planet { Name="Tholoth"},
                new Planet { Name="Iktotch",Terrain= new List<string>{ "rocky"},RotationPeriod=22},
                new Planet { Name="Quermia",},
                new Planet { Name="Dorin",RotationPeriod=22, Diameter=13400},
                new Planet { Name="Champala",Terrain= new List<string>{ "oceans","rainforests","plateaus"},RotationPeriod=27, Population=3500000000},
                new Planet { Name="Mirial",Terrain= new List<string>{ "deserts"}},
                new Planet { Name="Serenno",Terrain= new List<string>{ "rivers","rainforests","mountains"}},
                new Planet { Name="Concord Dawn",Terrain= new List<string>{ "jungles","forests","deserts"}},
                new Planet { Name="Zolan" },
                new Planet { Name="Ojom",Terrain= new List<string>{ "oceans","glaciers"},SurfaceWater=100, Population=500000000},
                new Planet { Name="Skako", Terrain = new List<string>{ "urban","vines"},RotationPeriod=27, Population=500000000000},
                new Planet { Name="Muunilinst",Terrain= new List<string>{ "plains","forests","hills","mountains"} ,RotationPeriod=28,SurfaceWater=25, Diameter=13800, Population=5000000000},
                new Planet { Name="Shili",Terrain= new List<string>{ "cities","savannahs","seas","plains"}},
                new Planet { Name="Kalee",Terrain= new List<string>{ "rainforests","cliffs","seas","canyons"},RotationPeriod=23, Diameter=13850, Population=4000000000},
                new Planet { Name="Umbara"},
                new Planet { Name="Tatooine",Terrain= new List<string>{ "deserts"},RotationPeriod=23,SurfaceWater=1, Diameter=10465, Population=200000 },
                new Planet { Name="Jakku",Terrain= new List<string>{ "deserts"}},
                new Planet { Name="Alderaan",Terrain= new List<string>{ "grasslands","mountains"},RotationPeriod=24,SurfaceWater=40, Diameter=12500, Population= 2000000000},
                new Planet { Name="Yavin IV", Terrain= new List<string>{ "rainforests","jungle"},RotationPeriod=24,SurfaceWater=8,Diameter=10200,Population=     1000},
                new Planet { Name="Hoth", Terrain= new List<string>{ "tundra","ice caves","mountain ranges"},RotationPeriod=23,SurfaceWater=100},
                new Planet { Name="Dagobah",Terrain= new List<string>{ "swamp","jungles"},RotationPeriod=23,SurfaceWater=8},
                new Planet { Name="Bespin",Terrain= new List<string>{ "gas giant"},RotationPeriod=12, Diameter=118000,Population=  6000000},
                new Planet { Name="Endor",Terrain= new List<string>{ "forests","mountains","lakes"},RotationPeriod=18,SurfaceWater=8, Diameter=4900, Population= 30000000},
                new Planet { Name="Naboo",Terrain= new List<string>{ "grassy hills","swamps","forests","mountains"},RotationPeriod=26,SurfaceWater=12, Diameter=12120, Population=  4500000000},
                new Planet { Name="Coruscant",Terrain= new List<string>{ "cityscape","mountains"},RotationPeriod=24,Diameter=12240,Population=1000000000000},
                new Planet { Name="Kamino",Terrain= new List<string>{ "ocean"},RotationPeriod=27,SurfaceWater=100,Diameter=19720, Population=1000000000},
                new Planet { Name="Geonosis",Terrain= new List<string>{ "rock","desert","mountain","barren"},RotationPeriod=30,SurfaceWater=5,Diameter=11370, Population=100000000000},
                new Planet { Name="Utapau",Terrain= new List<string>{ "scrublands","savanna","canyons","sinkholes"},RotationPeriod=27,SurfaceWater=0.9f,Diameter=12900,Population=  95000000},
                new Planet { Name="Mustafar",Terrain= new List<string>{ "volcanoes","lava rivers","mountains","caves"},RotationPeriod=36,  Diameter=4200, Population=20000},
                new Planet { Name="Kashyyyk",Terrain= new List<string>{ "jungle","forests","lakes","rivers"},RotationPeriod=26 ,SurfaceWater=60,Diameter=12765, Population=45000000},
                new Planet { Name="Polis Massa",Terrain= new List<string>{ "airless","asteroid"},RotationPeriod=24, Diameter=0, Population=1000000},
                new Planet { Name="Mygeeto",Terrain= new List<string>{ "glaciers","mountains","ice canyons"},RotationPeriod=12, Diameter=10088, Population=  19000000},
                new Planet { Name="Felucia",Terrain= new List<string>{ "fungus","forests"},RotationPeriod=34, Diameter=9100,Population=8500000},
                new Planet { Name="Cato Neimoidia",Terrain= new List<string>{ "mountains","fields","forests","rock arches"},RotationPeriod=25, Population=10000000},
                new Planet { Name="Saleucami",Terrain= new List<string>{ "caves", "deserts","mountains","volcanoes"},RotationPeriod=26, Population=1400000000, Diameter=14920},
                new Planet { Name="Stewjon",Terrain= new List<string>{ "grass"}},
                new Planet { Name="Eriadu",Terrain= new List<string>{ "cityscape"},RotationPeriod=24, Diameter=13490  , Population= 22000000000},
             };
            return planets;
        }

    }
}
