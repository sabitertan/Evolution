using System.Collections.Generic;
using UnityEngine;

namespace Evo
{
    /// <summary>Something loose in the world that can be pulled in: an atom, an organelle, food.</summary>
    public class Item
    {
        public string id, name, symbol;
        public Color color;
        public float radius;

        // Food only.
        public Realm realm;
        public float value;         // 0 = an ingredient, not food
        public bool plant, swims;
        public float weight;        // how often it spawns

        public bool Food => value > 0f;
    }

    public static class Items
    {
        public static readonly List<Item> All = new List<Item>();
        static readonly Dictionary<string, Item> byId = new Dictionary<string, Item>();

        public static Item Get(string id) => byId.TryGetValue(id, out var i) ? i : null;

        static void Part(string id, string symbol, string name, string color, float radius) =>
            Add(new Item { id = id, symbol = symbol, name = name, color = Mats.Hex(color), radius = radius });

        static void Food(string id, Realm realm, string color, float value, bool plant, bool swims, float weight) => Add(new Item
        {
            id = id, name = id, symbol = "", color = Mats.Hex(color), radius = 0.3f,
            realm = realm, value = value, plant = plant, swims = swims, weight = weight
        });

        static void Add(Item i)
        {
            All.Add(i);
            byId.Add(i.id, i);
        }

        static Items()
        {
            Part("H", "H", "Hydrogen", "EAF2FF", 0.3f);
            Part("N", "N", "Nitrogen", "4C7DFF", 0.44f);
            Part("O", "O", "Oxygen", "FF4D4D", 0.42f);

            Part("water", "H2O", "Water", "5FC8FF", 0.45f);
            Part("methane", "CH4", "Methane", "9AA7B8", 0.5f);
            Part("ammonia", "NH3", "Ammonia", "6E8BFF", 0.48f);
            Part("cyanide", "HCN", "Cyanide", "B884FF", 0.5f);

            Part("amine", "NH2", "Amine group", "4C7DFF", 0.45f);
            Part("carboxyl", "COOH", "Acid group", "FF6B57", 0.52f);
            Part("side", "CH3", "Side chain", "FFC24A", 0.48f);

            Part("gly", "Gly", "Glycine", "7CF0C4", 0.45f);
            Part("ala", "Ala", "Alanine", "FFB14A", 0.45f);
            Part("ser", "Ser", "Serine", "FF7FB2", 0.45f);
            Part("val", "Val", "Valine", "A58BFF", 0.45f);

            Part("lipid", "Lipid", "Lipid", "FFD86B", 0.5f);
            Part("protein", "Protein", "Protein", "FF8FA8", 0.5f);
            Part("rna", "RNA", "RNA", "6BE3FF", 0.5f);

            Part("nucleus", "DNA", "Nucleus", "A06BFF", 0.65f);
            Part("mito", "Mito", "Mitochondrion", "FF8A3D", 0.45f);
            Part("ribo", "Ribo", "Ribosome", "5FE0D0", 0.28f);
            Part("golgi", "Golgi", "Golgi body", "FF6FA8", 0.45f);

            Part("sister", "Cell", "Cell", "7BE38B", 0.75f);
            Part("nerve", "Nerve", "Nerve cell", "FFE15A", 0.6f);
            Part("muscle", "Muscle", "Muscle cell", "FF5F5F", 0.6f);
            Part("bone", "Bone", "Bone cell", "F3EBDC", 0.6f);

            Food("plankton", Realm.Sea, "9CFFD0", 1f, true, false, 5f);
            Food("algae", Realm.Sea, "4FC46A", 1.4f, true, false, 3f);
            Food("minnow", Realm.Sea, "B9D8F2", 1.8f, false, true, 4f);
            Food("berry", Realm.Land, "FF4D74", 1.4f, true, false, 3f);
            Food("leaf", Realm.Land, "7ED957", 1f, true, false, 5f);
            Food("bug", Realm.Land, "E0A03C", 1.8f, false, true, 4f);
            Food("meat", Realm.Land, "E8615A", 3f, false, false, 0f);    // only dropped by animals, in any realm
        }
    }
}
