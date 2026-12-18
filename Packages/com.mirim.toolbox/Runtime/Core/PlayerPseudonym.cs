namespace Mirim.Toolbox.Core
{
    public static class PlayerPseudonym
    {
        private const string k_fallbackName = "Player";

        private static readonly string[] k_adjectives =
        {
            "Amber", "Brave", "Bright", "Bubbly", "Calm", "Cheerful", "Clever", "Cosmic",
            "Cozy", "Crafty", "Curious", "Dapper", "Daring", "Dizzy", "Dreamy", "Eager",
            "Fancy", "Feisty", "Fluffy", "Fuzzy", "Gentle", "Giddy", "Glowing", "Golden",
            "Happy", "Hasty", "Hidden", "Humble", "Jolly", "Keen", "Lively", "Lucky",
            "Merry", "Mellow", "Mighty", "Misty", "Nimble", "Noble", "Peppy", "Playful",
            "Plucky", "Polite", "Quaint", "Quiet", "Quirky", "Rapid", "Rosy", "Rustic",
            "Sandy", "Shiny", "Silly", "Sleepy", "Snappy", "Snug", "Speedy", "Spotted",
            "Sunny", "Swift", "Tidy", "Tiny", "Velvet", "Witty", "Wobbly", "Zesty"
        };

        private static readonly string[] k_nouns =
        {
            "Acorn", "Anchor", "Badger", "Beacon", "Beetle", "Bobbin", "Bottle", "Button",
            "Cactus", "Candle", "Comet", "Compass", "Crayon", "Cricket", "Doodle", "Ember",
            "Falcon", "Feather", "Ferret", "Finch", "Gecko", "Ginger", "Goblin", "Gopher",
            "Hazel", "Heron", "Kettle", "Kitten", "Lantern", "Lemur", "Lichen", "Lobster",
            "Magpie", "Marble", "Mitten", "Muffin", "Newt", "Otter", "Owlet", "Pebble",
            "Penguin", "Pepper", "Pickle", "Pigeon", "Pinecone", "Puffin", "Pumpkin", "Quill",
            "Raccoon", "Radish", "Ribbon", "Robin", "Satchel", "Sparrow", "Sprout", "Squid",
            "Sundial", "Teapot", "Thimble", "Toucan", "Turnip", "Walnut", "Weasel", "Whistle"
        };

        private static readonly int[] k_blockedNumbers = { 14, 18, 69, 88 };

        public static string FromPlayerId(string p_playerId)
        {
            if (string.IsNullOrEmpty(p_playerId)) return k_fallbackName;

            ulong l_hash = Hash(p_playerId);

            string l_adjective = k_adjectives[(int)(l_hash % (ulong)k_adjectives.Length)];
            string l_noun = k_nouns[(int)((l_hash >> 21) % (ulong)k_nouns.Length)];
            ulong l_numberSeed = l_hash >> 47;

            switch ((int)((l_hash >> 42) % 8))
            {
                case 0: return $"{l_adjective}{l_noun}";
                case 1: return $"{l_adjective}{l_noun}{ShortNumber(l_numberSeed)}";
                case 2: return $"{l_adjective.ToLowerInvariant()}{l_noun.ToLowerInvariant()}";
                case 3: return $"{l_adjective.ToLowerInvariant()}{l_noun.ToLowerInvariant()}{ShortNumber(l_numberSeed)}";
                case 4: return $"{l_adjective}_{l_noun}";
                case 5: return $"{l_adjective.ToLowerInvariant()}_{l_noun.ToLowerInvariant()}{ShortNumber(l_numberSeed)}";
                case 6: return $"{l_adjective.ToUpperInvariant()}{l_noun}";
                default: return $"{l_adjective}{l_noun}{YearNumber(l_numberSeed)}";
            }
        }

        public static string GetDiscriminator(string p_playerId)
        {
            if (string.IsNullOrEmpty(p_playerId)) return "00";

            return ((Hash(p_playerId) >> 33) & 0xFF).ToString("X2");
        }

        private static int ShortNumber(ulong p_seed)
        {
            int l_value = 10 + (int)(p_seed % 90);

            while (IsBlockedNumber(l_value))
                l_value = 10 + ((l_value - 9) % 90);

            return l_value;
        }

        private static int YearNumber(ulong p_seed)
        {
            return 1990 + (int)(p_seed % 26);
        }

        private static bool IsBlockedNumber(int p_value)
        {
            for (int i = 0; i < k_blockedNumbers.Length; i++)
                if (k_blockedNumbers[i] == p_value) return true;

            return false;
        }

        private static ulong Hash(string p_value)
        {
            ulong l_hash = 14695981039346656037;

            for (int i = 0; i < p_value.Length; i++)
            {
                l_hash ^= p_value[i];
                l_hash *= 1099511628211;
            }

            // FNV-1a alone barely spreads the low bits for similar ids; the Murmur3 finalizer fixes that.
            l_hash ^= l_hash >> 33;
            l_hash *= 0xff51afd7ed558ccd;
            l_hash ^= l_hash >> 33;
            l_hash *= 0xc4ceb9fe1a85ec53;
            l_hash ^= l_hash >> 33;

            return l_hash;
        }
    }
}
