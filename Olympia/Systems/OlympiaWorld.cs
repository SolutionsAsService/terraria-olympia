using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace Olympia.Systems
{
    /// <summary>World state: which bosses have fallen, and where each generated structure stands (tile coordinates).</summary>
    public class OlympiaWorld : ModSystem
    {
        public static bool downedMinotaur;
        public static bool downedMedusa;
        public static bool downedZeus;
        public static bool downedCerberus;
        public static bool downedHydra;
        public static Rectangle TempleOfOlympusArea;
        public static Rectangle LabyrinthOfTheMinotaurArea;
        public static Rectangle ColossusOfRhodesArea;
        public static Rectangle OracleShrineArea;
        public static Rectangle PharosLighthouseArea;
        public static Rectangle MarbleArchArea;
        public static Rectangle CryptOfHadesArea;

        public static bool InArea(Player player, Rectangle area)
        {
            return area.Width > 0 && area.Contains(player.Center.ToTileCoordinates());
        }

        public override void ClearWorld()
        {
            downedMinotaur = false;
            downedMedusa = false;
            downedZeus = false;
            downedCerberus = false;
            downedHydra = false;
            TempleOfOlympusArea = Rectangle.Empty;
            LabyrinthOfTheMinotaurArea = Rectangle.Empty;
            ColossusOfRhodesArea = Rectangle.Empty;
            OracleShrineArea = Rectangle.Empty;
            PharosLighthouseArea = Rectangle.Empty;
            MarbleArchArea = Rectangle.Empty;
            CryptOfHadesArea = Rectangle.Empty;
        }

        public override void SaveWorldData(TagCompound tag)
        {
            if (downedMinotaur) { tag["downedMinotaur"] = true; }
            if (downedMedusa) { tag["downedMedusa"] = true; }
            if (downedZeus) { tag["downedZeus"] = true; }
            if (downedCerberus) { tag["downedCerberus"] = true; }
            if (downedHydra) { tag["downedHydra"] = true; }
            tag["TempleOfOlympusX"] = TempleOfOlympusArea.X;
            tag["TempleOfOlympusY"] = TempleOfOlympusArea.Y;
            tag["TempleOfOlympusW"] = TempleOfOlympusArea.Width;
            tag["TempleOfOlympusH"] = TempleOfOlympusArea.Height;
            tag["LabyrinthOfTheMinotaurX"] = LabyrinthOfTheMinotaurArea.X;
            tag["LabyrinthOfTheMinotaurY"] = LabyrinthOfTheMinotaurArea.Y;
            tag["LabyrinthOfTheMinotaurW"] = LabyrinthOfTheMinotaurArea.Width;
            tag["LabyrinthOfTheMinotaurH"] = LabyrinthOfTheMinotaurArea.Height;
            tag["ColossusOfRhodesX"] = ColossusOfRhodesArea.X;
            tag["ColossusOfRhodesY"] = ColossusOfRhodesArea.Y;
            tag["ColossusOfRhodesW"] = ColossusOfRhodesArea.Width;
            tag["ColossusOfRhodesH"] = ColossusOfRhodesArea.Height;
            tag["OracleShrineX"] = OracleShrineArea.X;
            tag["OracleShrineY"] = OracleShrineArea.Y;
            tag["OracleShrineW"] = OracleShrineArea.Width;
            tag["OracleShrineH"] = OracleShrineArea.Height;
            tag["PharosLighthouseX"] = PharosLighthouseArea.X;
            tag["PharosLighthouseY"] = PharosLighthouseArea.Y;
            tag["PharosLighthouseW"] = PharosLighthouseArea.Width;
            tag["PharosLighthouseH"] = PharosLighthouseArea.Height;
            tag["MarbleArchX"] = MarbleArchArea.X;
            tag["MarbleArchY"] = MarbleArchArea.Y;
            tag["MarbleArchW"] = MarbleArchArea.Width;
            tag["MarbleArchH"] = MarbleArchArea.Height;
            tag["CryptOfHadesX"] = CryptOfHadesArea.X;
            tag["CryptOfHadesY"] = CryptOfHadesArea.Y;
            tag["CryptOfHadesW"] = CryptOfHadesArea.Width;
            tag["CryptOfHadesH"] = CryptOfHadesArea.Height;
        }

        public override void LoadWorldData(TagCompound tag)
        {
            downedMinotaur = tag.ContainsKey("downedMinotaur");
            downedMedusa = tag.ContainsKey("downedMedusa");
            downedZeus = tag.ContainsKey("downedZeus");
            downedCerberus = tag.ContainsKey("downedCerberus");
            downedHydra = tag.ContainsKey("downedHydra");
            TempleOfOlympusArea = new Rectangle(tag.GetInt("TempleOfOlympusX"), tag.GetInt("TempleOfOlympusY"), tag.GetInt("TempleOfOlympusW"), tag.GetInt("TempleOfOlympusH"));
            LabyrinthOfTheMinotaurArea = new Rectangle(tag.GetInt("LabyrinthOfTheMinotaurX"), tag.GetInt("LabyrinthOfTheMinotaurY"), tag.GetInt("LabyrinthOfTheMinotaurW"), tag.GetInt("LabyrinthOfTheMinotaurH"));
            ColossusOfRhodesArea = new Rectangle(tag.GetInt("ColossusOfRhodesX"), tag.GetInt("ColossusOfRhodesY"), tag.GetInt("ColossusOfRhodesW"), tag.GetInt("ColossusOfRhodesH"));
            OracleShrineArea = new Rectangle(tag.GetInt("OracleShrineX"), tag.GetInt("OracleShrineY"), tag.GetInt("OracleShrineW"), tag.GetInt("OracleShrineH"));
            PharosLighthouseArea = new Rectangle(tag.GetInt("PharosLighthouseX"), tag.GetInt("PharosLighthouseY"), tag.GetInt("PharosLighthouseW"), tag.GetInt("PharosLighthouseH"));
            MarbleArchArea = new Rectangle(tag.GetInt("MarbleArchX"), tag.GetInt("MarbleArchY"), tag.GetInt("MarbleArchW"), tag.GetInt("MarbleArchH"));
            CryptOfHadesArea = new Rectangle(tag.GetInt("CryptOfHadesX"), tag.GetInt("CryptOfHadesY"), tag.GetInt("CryptOfHadesW"), tag.GetInt("CryptOfHadesH"));
        }

        public override void NetSend(BinaryWriter writer)
        {
            writer.Write(downedMinotaur);
            writer.Write(downedMedusa);
            writer.Write(downedZeus);
            writer.Write(downedCerberus);
            writer.Write(downedHydra);
            writer.Write(TempleOfOlympusArea.X);
            writer.Write(TempleOfOlympusArea.Y);
            writer.Write(TempleOfOlympusArea.Width);
            writer.Write(TempleOfOlympusArea.Height);
            writer.Write(LabyrinthOfTheMinotaurArea.X);
            writer.Write(LabyrinthOfTheMinotaurArea.Y);
            writer.Write(LabyrinthOfTheMinotaurArea.Width);
            writer.Write(LabyrinthOfTheMinotaurArea.Height);
            writer.Write(ColossusOfRhodesArea.X);
            writer.Write(ColossusOfRhodesArea.Y);
            writer.Write(ColossusOfRhodesArea.Width);
            writer.Write(ColossusOfRhodesArea.Height);
            writer.Write(OracleShrineArea.X);
            writer.Write(OracleShrineArea.Y);
            writer.Write(OracleShrineArea.Width);
            writer.Write(OracleShrineArea.Height);
            writer.Write(PharosLighthouseArea.X);
            writer.Write(PharosLighthouseArea.Y);
            writer.Write(PharosLighthouseArea.Width);
            writer.Write(PharosLighthouseArea.Height);
            writer.Write(MarbleArchArea.X);
            writer.Write(MarbleArchArea.Y);
            writer.Write(MarbleArchArea.Width);
            writer.Write(MarbleArchArea.Height);
            writer.Write(CryptOfHadesArea.X);
            writer.Write(CryptOfHadesArea.Y);
            writer.Write(CryptOfHadesArea.Width);
            writer.Write(CryptOfHadesArea.Height);
        }

        public override void NetReceive(BinaryReader reader)
        {
            downedMinotaur = reader.ReadBoolean();
            downedMedusa = reader.ReadBoolean();
            downedZeus = reader.ReadBoolean();
            downedCerberus = reader.ReadBoolean();
            downedHydra = reader.ReadBoolean();
            TempleOfOlympusArea = new Rectangle(reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32());
            LabyrinthOfTheMinotaurArea = new Rectangle(reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32());
            ColossusOfRhodesArea = new Rectangle(reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32());
            OracleShrineArea = new Rectangle(reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32());
            PharosLighthouseArea = new Rectangle(reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32());
            MarbleArchArea = new Rectangle(reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32());
            CryptOfHadesArea = new Rectangle(reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32());
        }
    }
}
