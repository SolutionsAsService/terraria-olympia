using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

using Microsoft.Xna.Framework.Graphics;
namespace Olympia.NPCs
{
    /// <summary>A part of Medusa: follows it, can be shot, and wounds it when it dies.</summary>
    public class MedusaViperRight : ModNPC
    {
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 1;
        }

        public override void SetDefaults()
        {
            NPC.width = 52;
            NPC.height = 42;
            NPC.damage = 36;
            NPC.defense = 6;
            NPC.lifeMax = 500;
            NPC.HitSound = new SoundStyle("Olympia/Sounds/hit_flesh", 3) { Volume = 0.9f, MaxInstances = 4 };
            NPC.DeathSound = new SoundStyle("Olympia/Sounds/death_grunt", 2) { MaxInstances = 3 };
            NPC.knockBackResist = 0f;
            NPC.value = 0f;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.aiStyle = -1;
        }

        public override void AI()
        {
            int pi = (int)NPC.ai[0];
            if (pi < 0 || pi >= Main.maxNPCs || !Main.npc[pi].active || Main.npc[pi].type != ModContent.NPCType<Medusa>())
            {
                NPC.active = false;
                return;
            }
            NPC boss = Main.npc[pi];
            bool enraged = boss.life < boss.lifeMax * 0.5f;
            NPC.TargetClosest(true);
            Player target = Main.player[NPC.target];
            NPC.ai[1] += 1f;
            float t = NPC.ai[1];
            Vector2 goal = boss.Center + new Vector2(115.0f, -120.0f);
            goal.X += (float)System.Math.Sin(t * 0.06f + 3.0f) * 18.0f;
            goal.Y += (float)System.Math.Cos(t * 0.08399999999999999f + 3.0f) * 14.0f;
            NPC.Center = Vector2.Lerp(NPC.Center, goal, 0.12f);
            NPC.velocity = Vector2.Zero;
            NPC.spriteDirection = target.Center.X > NPC.Center.X ? 1 : -1;
            if (Main.netMode != NetmodeID.MultiplayerClient && t > 60f && (t + 60f) % (enraged ? 84f : 120f) == 0f)
            {
                Vector2 aim = (target.Center - NPC.Center).SafeNormalize(Vector2.UnitY);
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, aim * 8.0f, ModContent.ProjectileType<Projectiles.SnakeSpit>(), 26, 0f, Main.myPlayer);
                SoundEngine.PlaySound(new SoundStyle("Olympia/Sounds/fire_burst", 3) { MaxInstances = 3 }, NPC.Center);
            }
        }

        public override void OnKill()
        {
            int pi = (int)NPC.ai[0];
            if (Main.netMode != NetmodeID.MultiplayerClient && pi >= 0 && pi < Main.maxNPCs && Main.npc[pi].active && Main.npc[pi].type == ModContent.NPCType<Medusa>())
            {
                NPC boss = Main.npc[pi];
                boss.SimpleStrikeNPC((int)(boss.lifeMax * 0.04f) + boss.defense, 0);
            }
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            int pi = (int)NPC.ai[0];
            if (pi < 0 || pi >= Main.maxNPCs || !Main.npc[pi].active)
            {
                return true;
            }
            Texture2D tex = ModContent.Request<Texture2D>("Olympia/NPCs/MedusaViperRight_Neck").Value;
            Vector2 a = Main.npc[pi].Center + new Vector2(40.0f, -62.0f);
            Vector2 b = NPC.Center;
            Vector2 c = new Vector2(a.X, b.Y);
            float len = (b - a).Length() + System.Math.Abs(b.Y - a.Y);
            int n = (int)(len / 9.0f) + 2;
            Vector2 half = new Vector2(tex.Width, tex.Height) * 0.5f;
            for (int i = 0; i <= n; i++)
            {
                float u = i / (float)n;
                float v = 1f - u;
                Vector2 pos = a * (v * v) + c * (2f * v * u) + b * (u * u);
                float scale = 1f - 0.28f * u;
                Main.EntitySpriteDraw(tex, pos - screenPos, null, Lighting.GetColor((int)(pos.X / 16f), (int)(pos.Y / 16f)), 0f, half, scale, SpriteEffects.None, 0f);
            }
            return true;
        }
    }
}
