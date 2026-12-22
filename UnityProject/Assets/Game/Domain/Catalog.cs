// Produit par tools/catalog.py. Modifier content/balance.json.
using System.Collections.Generic;

namespace Valley.Domain
{
    public static class Catalog
    {
        public const string SourceHash = "1274af046a4a3618a7b3ce24fe29aac016078bf6c8589432316129db4e0ccc05";
        public const int Limit = 99;
        public static int[] Initial => new int[] { 6, 3, 0 };
        public static readonly int[] Yield = new int[] { 3, 2, 2 };
        public static readonly string[] Resources = { "bois", "pierre", "fibre" };
        public static readonly Dictionary<string,(int gate,int[] cost)> Buildings =
            new Dictionary<string,(int,int[])>
        {
            ["B01"] = (0, new int[] { 4, 2, 0 }),
            ["B02"] = (1, new int[] { 6, 2, 4 }),
            ["B03"] = (2, new int[] { 8, 5, 4 }),
            ["B04"] = (1, new int[] { 3, 1, 2 }),
            ["B05"] = (1, new int[] { 5, 3, 2 }),
            ["B06"] = (2, new int[] { 6, 2, 3 }),
            ["U01"] = (1, new int[] { 3, 2, 2 }),
            ["U02"] = (2, new int[] { 4, 2, 3 }),
            ["U03"] = (3, new int[] { 5, 3, 4 }),
        };
    }
}
