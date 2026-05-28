namespace Linq
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] countries = {"Ukraine", "Scotland", "Spain", "Finland", "Belgium", "Finland", "Scotland" };
            string[] countries1 = {"Netherlands", "France", "Spain", "Ukraine", "Sweden" };
            string[] c = { };

            string[] riz = countries.Except(countries1).ToArray();

            foreach (string h in riz)
            {
                Console.WriteLine(h);
            }

            Console.WriteLine("---------------------");


            var intersection = countries.Intersect(countries1);

            foreach (var i in intersection)
            {
                Console.WriteLine(i);
            }
            Console.WriteLine("---------------------");

            var res = countries.Union(countries1);

            foreach (var r in res)
            {
                Console.WriteLine(r);
            }

            Console.WriteLine("--------------------");


            var diff = countries.Distinct().ToArray();

            foreach (var d in diff)
            {
                Console.WriteLine(d);
            }

        }
    }
}
