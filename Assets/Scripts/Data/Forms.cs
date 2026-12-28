using System.Collections.Generic;

namespace Evo
{
    /// <summary>The place a form lives in. It decides scenery, colours and who else is around.</summary>
    public enum Realm { Soup, Cell, Sea, Land }

    public enum Diet { Any, Plants, Meat }

    /// <summary>How collected pieces are arranged on a microscopic form.</summary>
    public enum Layout
    {
        Grow,       // pieces stick where they touch
        Coil,       // pieces join a chain that coils up
        Ring,       // lipids close into a ring, the rest goes inside
        Inside      // pieces pass through the membrane
    }

    public class Need
    {
        public string item;
        public int count;
    }

    /// <summary>One step of evolution, from a single atom to an apex species.</summary>
    public class Form
    {
        public string id, name, era, blurb;
        public int tier;
        public Realm realm;
        public string[] next = { };

        // Microscopic forms: collect the recipe. "size" is the radius of the core.
        public Need[] needs;
        public Layout layout;

        // Animals: eat until "goal". "size" is the length.
        public float size, speed, hp, bite, goal;
        public Diet diet;

        public bool Micro => needs != null;
        public bool Apex => next.Length == 0;
    }

    /// <summary>The whole evolution tree. Add a species here and give it a body in Models.Animal.</summary>
    public static class Forms
    {
        public const string First = "atom";
        public static readonly List<Form> All = new List<Form>();
        static readonly Dictionary<string, Form> byId = new Dictionary<string, Form>();

        public static Form Get(string id) => id != null && byId.TryGetValue(id, out var f) ? f : null;

        static void Micro(string id, string name, int tier, Realm realm, Layout layout, float radius, string era, string blurb, string recipe, params string[] next)
        {
            var needs = new List<Need>();
            foreach (var part in recipe.Split(' '))
            {
                var kv = part.Split(':');
                needs.Add(new Need { item = kv[0], count = int.Parse(kv[1]) });
            }
            Add(new Form
            {
                id = id, name = name, tier = tier, realm = realm, layout = layout, size = radius, speed = 5.2f,
                era = era, blurb = blurb, needs = needs.ToArray(), next = next
            });
        }

        static void Animal(string id, string name, int tier, Realm realm, Diet diet, float size, float speed, float hp, float bite, float goal,
            string era, string blurb, params string[] next) => Add(new Form
        {
            id = id, name = name, tier = tier, realm = realm, diet = diet, size = size, speed = speed, hp = hp, bite = bite, goal = goal,
            era = era, blurb = blurb, next = next
        });

        static void Add(Form f)
        {
            All.Add(f);
            byId.Add(f.id, f);
        }

        static Forms()
        {
            const Realm soup = Realm.Soup, cell = Realm.Cell, sea = Realm.Sea, land = Realm.Land;
            const Diet any = Diet.Any, plants = Diet.Plants, meat = Diet.Meat;

            // ---------------------------------------------------- chemistry
            Micro("atom", "Carbon Atom", 0, soup, Layout.Grow, 0.5f, "4.4 billion years ago",
                "One carbon atom in a warm ocean. Pull other atoms in and bond with them.",
                "H:3 N:1 O:1", "molecule");
            Micro("molecule", "Molecule", 1, soup, Layout.Grow, 0.75f, "4.3 billion years ago",
                "You are formamide, a small molecule that can lead to the building blocks of life.",
                "water:4 methane:4 ammonia:3 cyanide:3", "complex");
            Micro("complex", "Complex Molecule", 2, soup, Layout.Grow, 0.95f, "4.2 billion years ago",
                "Longer carbon chains. Gather the groups every amino acid is made of.",
                "amine:4 carboxyl:4 side:6", "amino");
            Micro("amino", "Amino Acid", 3, soup, Layout.Coil, 0.7f, "4.1 billion years ago",
                "Link up with other amino acids. A long enough chain folds into a protein.",
                "gly:4 ala:4 ser:3 val:3", "protein");
            Micro("protein", "Protein", 4, soup, Layout.Ring, 1.0f, "4 billion years ago",
                "Lipids line up side by side. Pull in enough of them and they close into a membrane.",
                "lipid:12 protein:4 rna:2", "protocell");

            // ---------------------------------------------------- cells
            Micro("protocell", "Protocell", 5, cell, Layout.Inside, 1.9f, "3.8 billion years ago",
                "You have a membrane. Swallow the parts that will become your organelles.",
                "nucleus:1 mito:4 ribo:7 golgi:3", "cell");
            Micro("cell", "Complex Cell", 6, cell, Layout.Grow, 1.2f, "2 billion years ago",
                "A cell with a nucleus. Stick to other cells to live as a group.",
                "sister:16", "colony");
            Micro("colony", "Cell Colony", 7, cell, Layout.Grow, 1.6f, "800 million years ago",
                "Cells begin to specialise. Gather nerves, muscles and bone to build a body.",
                "nerve:6 muscle:7 bone:6", "worm");

            // ---------------------------------------------------- sea
            Animal("worm", "Proto-Worm", 8, sea, any, 1.3f, 4.4f, 24, 4, 31, "560 million years ago",
                "A simple body with nerves, muscles and a stiff rod down its back.", "jelly", "nautiloid", "jawless");
            Animal("jelly", "Jellyfish", 9, sea, any, 1.7f, 4.6f, 38, 7, 45, "500 million years ago",
                "No brain and no bones, but stinging arms. It has barely changed since.", "lionmane");
            Animal("lionmane", "Lion's Mane Jelly", 10, sea, any, 3.4f, 5.4f, 105, 14, 98, "Apex drifter",
                "Tentacles that can grow longer than a blue whale.");
            Animal("nautiloid", "Nautiloid", 9, sea, meat, 1.8f, 4.9f, 46, 6, 45, "480 million years ago",
                "A clever hunter in a long, hard shell.", "squid");
            Animal("squid", "Squid", 10, sea, meat, 2.5f, 7f, 68, 11, 63, "200 million years ago",
                "It gave up the shell for speed.", "kraken");
            Animal("kraken", "Colossal Squid", 11, sea, meat, 5.4f, 7.4f, 170, 24, 119, "Apex of the deep",
                "The heaviest animal without a backbone.");
            Animal("jawless", "Jawless Fish", 9, sea, any, 1.6f, 5.2f, 34, 6, 42, "480 million years ago",
                "An early backbone. Every animal with bones starts here.", "shark", "rayfin", "lobefin");
            Animal("shark", "Reef Shark", 10, sea, meat, 2.7f, 6.8f, 72, 12, 63, "420 million years ago",
                "Jaws, teeth and a light skeleton of cartilage.", "greatwhite");
            Animal("greatwhite", "Great White", 11, sea, meat, 4.2f, 7.7f, 125, 21, 84, "5 million years ago",
                "Warm muscles make it one of the fastest hunters in the sea.", "megalodon");
            Animal("megalodon", "Megalodon", 12, sea, meat, 7.4f, 8.6f, 270, 40, 154, "Apex predator",
                "A shark that hunted whales.");
            Animal("rayfin", "Ray-finned Fish", 10, sea, any, 2.1f, 7f, 58, 9, 59, "400 million years ago",
                "Light, quick, and the most successful plan for a fish.", "leeds", "dolphin");
            Animal("leeds", "Leedsichthys", 11, sea, plants, 6.4f, 6.6f, 260, 12, 126, "Apex grazer",
                "A gentle giant that filtered plankton in the age of dinosaurs.");
            Animal("dolphin", "Dolphin", 11, sea, meat, 3f, 9f, 120, 18, 84, "25 million years ago",
                "A big brain and a powerful tail. Its real ancestors walked on land first, a path you can also take.", "orca", "whale");
            Animal("orca", "Orca", 12, sea, meat, 5.6f, 9.2f, 230, 38, 147, "Apex predator",
                "Even great whites leave when it arrives.");
            Animal("whale", "Blue Whale", 12, sea, plants, 10.5f, 7.6f, 460, 22, 168, "Apex giant",
                "The largest animal known to have lived.");
            Animal("lobefin", "Lobe-finned Fish", 10, sea, any, 2.3f, 6f, 70, 10, 59, "390 million years ago",
                "Bones inside its fins, and lungs for air. The shore is close.", "amphibian");

            // ---------------------------------------------------- land
            Animal("amphibian", "Early Amphibian", 11, land, any, 2.2f, 5f, 85, 13, 63, "365 million years ago",
                "The first steps on land.", "reptile", "mammal");
            Animal("reptile", "Early Reptile", 12, land, any, 2.4f, 6f, 125, 19, 73, "310 million years ago",
                "Dry skin and tough eggs. It can leave the water for good.", "raptor", "plateo", "protocera");
            Animal("raptor", "Raptor", 13, land, meat, 3.2f, 8.8f, 175, 31, 91, "125 million years ago",
                "Fast, feathered and smart.", "trex", "bird");
            Animal("trex", "Tyrannosaurus", 14, land, meat, 7.6f, 8.6f, 440, 66, 168, "Apex predator",
                "One of the strongest bites of any land animal.");
            Animal("bird", "First Bird", 14, land, any, 1.9f, 9.2f, 190, 28, 91, "150 million years ago",
                "Feathers become wings. This branch of the dinosaurs is still here.", "eagle");
            Animal("eagle", "Giant Eagle", 15, land, meat, 3.6f, 11.5f, 330, 54, 154, "Apex of the sky",
                "The sky belongs to the last dinosaurs.");
            Animal("plateo", "Plateosaurus", 13, land, plants, 4.6f, 6.6f, 270, 20, 91, "210 million years ago",
                "A longer neck reaches higher leaves.", "brachio");
            Animal("brachio", "Brachiosaurus", 14, land, plants, 11f, 6.4f, 760, 40, 175, "Apex giant",
                "As tall as a four-storey house.");
            Animal("protocera", "Protoceratops", 13, land, plants, 2.8f, 6.8f, 230, 27, 91, "75 million years ago",
                "Small, stubborn, and armed with a beak.", "trike");
            Animal("trike", "Triceratops", 14, land, plants, 6.2f, 7.4f, 560, 52, 168, "Apex defender",
                "Three horns that even a Tyrannosaurus respects.");
            Animal("mammal", "Early Mammal", 12, land, any, 1.5f, 7f, 100, 17, 70, "200 million years ago",
                "Warm blood, fur, and a habit of staying out of sight.", "wolf", "hoofed", "monkey");
            Animal("wolf", "Wolf", 13, land, meat, 2.7f, 8.8f, 190, 30, 91, "50 million years ago",
                "A tireless hunter on the shore. Whales came from land mammals that went back to the sea.", "sabertooth", "dolphin");
            Animal("sabertooth", "Sabertooth", 14, land, meat, 3.9f, 9.6f, 340, 62, 161, "Apex predator",
                "Canine teeth longer than a human hand.");
            Animal("hoofed", "Early Elephant", 13, land, plants, 2.8f, 6.8f, 260, 23, 91, "37 million years ago",
                "A stout plant eater with the start of a trunk.", "mammoth");
            Animal("mammoth", "Mammoth", 14, land, plants, 6f, 7.2f, 620, 48, 168, "Apex giant",
                "Built for the ice age.");
            Animal("monkey", "Monkey", 13, land, any, 1.8f, 8.6f, 165, 25, 84, "35 million years ago",
                "Grasping hands and eyes that see in depth.", "ape");
            Animal("ape", "Ape", 14, land, any, 2.6f, 7.8f, 300, 42, 98, "15 million years ago",
                "Strong arms and a growing brain.", "human");
            Animal("human", "Human", 15, land, any, 2.5f, 8.2f, 340, 58, 175, "300,000 years ago",
                "Atoms that wonder where they came from.");
        }
    }
}
