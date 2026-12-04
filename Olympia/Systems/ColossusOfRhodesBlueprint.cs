namespace Olympia.Systems
{
    /// <summary>The ColossusOfRhodes blueprint, drawn one character per tile and run-length encoded (generated from content/structures.json by shadw-mod; do not edit).
    /// 41 wide, 73 tall, the ground at row 62.</summary>
    public static class ColossusOfRhodesBlueprint
    {
        public const int Width = 41;
        public const int Height = 73;
        public const int GroundRow = 62;

        public static readonly string[] Rows = new string[]
        {
            " 15G1 1G1 1G1 1G1 1G1 1G1 15",
            " 15G1 1G1 1G1 1G1 1G1 1G1 15",
            " 14G13 14",
            " 14B13 14",
            " 14B2.9B2 14",
            " 14B2.9B2 5H5 4",
            " 14B2T1.7T1B2 5H5 4",
            " 14B2.9B2 4G7 3",
            " 14B2.9B2 4G7 3",
            " 14B2.9B2 5B4 5",
            " 14B2C1c1.7B2 5B4 5",
            " 14B2c2.2R1.4B2 5B4 5",
            " 14B5.1R1.1B5 5B4 5",
            " 14B5.1R1.1B5 5B4 5",
            " 17B2.1R1.1B2 8B4 5",
            " 9B10.1R1.1B14 5",
            " 9B2.9R1.9B6 5",
            " 4B7.9R1.9B6 5",
            " 4B5G2.9R1.9G2B4 5",
            " 4B7.9R1.9B6 5",
            " 4B7.2T1.6R1.6T1.2B6 5",
            " 4B7.9R1.9B6 5",
            " 4B5G2.9R1.9G2B4 5",
            " 4B7.9R1.9B6 5",
            " 4B7.9R1.9B6 5",
            " 4B7.9R1.9B6 5",
            " 4B15.1R1.1B10 9",
            " 4B15.1R1.1B10 9",
            " 4B5 1B9.1R1.1B9 10",
            " 4B5 1B2.8R1.8B2 10",
            " 4B5 1B2.8R1.8B2 10",
            " 4B5 1B2.8R1.8B2 10",
            " 4B5 1B2.1T1.6R1.6T1.1B2 10",
            " 10G2.8R1.8G2 10",
            " 10B2.2R1.14B2 10",
            " 10B4R1B16 10",
            " 11B2.1R1.2B2 3B2.4B2 11",
            " 11B2.1R1.2B2 3B2.4B2 11",
            " 11B2.1R1.2B2 3B2.4B2 11",
            " 11B2.1R1.2B2 3B2.4B2 11",
            " 11B2.1R1.2B2 3B2.4B2 11",
            " 11B2.1R1.2B2 3B2.4B2 11",
            " 11B2.1R1.2B2 3B2.4B2 11",
            " 11B2.1R1.2B2 3B2.4B2 11",
            " 11B2.1R1.2B2 3B2.4B2 11",
            " 11B2.1R1.2B2 3B2.4B2 11",
            " 11B2.1R1.2B2 3B2.4B2 11",
            " 11B2.1R1.2B2 3B2.4B2 11",
            " 11B2.1R1.2B2 3B2.4B2 11",
            " 11B2.1R1.2B2 3B2.4B2 11",
            " 11B2.1R1.2B2 3B2.4B2 11",
            " 11B2.1R1.2B2 3B2.4B2 11",
            " 11B2.1R1.2B2 3B2.4B2 11",
            " 11B2.1R1.2B2 3B2.4B2 11",
            " 11B2.1R1.2B2 3B2.4B2 11",
            " 11B2.1R1.2B2 3B2.4B2 11",
            " 7B6.1R1.2B17 7",
            " 7B6.1R1.2B17 7",
            " 7.7R1.2H17 7",
            " 7.7R1.2B17 7",
            " 7.7R1.2B17 7",
            " 7.7R1.2B17 7",
            "B13.1R1.2B24",
            "B13.1R1.2B24",
            "B13.1R1.2B24",
            " 6B7.1R1.2B18 6",
            " 6B2.25B2 6",
            " 6B2.2T1.19T1.2B2 6",
            " 6B2.1C1c1.18C1c1.2B2 6",
            " 6B2.1c2.18c2.2B2 6",
            " 6B29 6",
            " 6B29 6",
            " 41"
        };

        /// <summary>Row r as one character per tile.</summary>
        public static string Decode(int r)
        {
            string s = Rows[r];
            var sb = new System.Text.StringBuilder();
            int i = 0;
            while (i < s.Length)
            {
                char c = s[i++];
                int n = 0;
                while (i < s.Length && char.IsDigit(s[i]))
                {
                    n = n * 10 + (s[i++] - '0');
                }
                sb.Append(c, n);
            }
            return sb.ToString();
        }
    }
}
