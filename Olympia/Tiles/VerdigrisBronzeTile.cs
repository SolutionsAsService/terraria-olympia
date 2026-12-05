using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace Olympia.Tiles
{
    public class VerdigrisBronzeTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = true;
            Main.tileMergeDirt[Type] = true;
            Main.tileBlockLight[Type] = true;
            AddMapEntry(new Color(63, 154, 138));
            DustType = DustID.Copper;
            HitSound = new SoundStyle("Olympia/Sounds/chisel_tink", 3) { MaxInstances = 3 };
            MineResist = 3.0f;
            MinPick = 0;
        }
    }
}
