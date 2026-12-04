using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace Olympia.NPCs
{
    public class GorgonSnake : ModNPC
    {
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 3;
        }

        public override void SetDefaults()
        {
            NPC.width = 34;
            NPC.height = 48;
            NPC.damage = 26;
            NPC.defense = 6;
            NPC.lifeMax = 90;
            NPC.HitSound = new SoundStyle("Olympia/Sounds/snake_hit", 2) { MaxInstances = 3 };
            NPC.DeathSound = new SoundStyle("Olympia/Sounds/snake_death");
            NPC.knockBackResist = 0.5f;
            NPC.value = 160.0f;
            NPC.aiStyle = NPCAIStyleID.Fighter;
            AIType = NPCID.Zombie;
            AnimationType = NPCID.Zombie;
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            if (Systems.OlympiaWorld.InArea(spawnInfo.Player, Systems.OlympiaWorld.LabyrinthOfTheMinotaurArea))
            {
                return 0.7f;
            }
            return 0f;
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<Items.GorgonScale>(), 4, 1, 2));
        }
    }
}
