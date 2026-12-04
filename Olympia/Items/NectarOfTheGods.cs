using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace Olympia.Items
{
    public class NectarOfTheGods : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 20;
        }

        public override void SetDefaults()
        {
            Item.width = 22;
            Item.height = 30;
            Item.rare = ItemRarityID.Lime;
            Item.value = 9000;
            Item.maxStack = 30;
            Item.useAnimation = 17;
            Item.useTime = 17;
            Item.useStyle = ItemUseStyleID.DrinkLiquid;
            Item.UseSound = new SoundStyle("Olympia/Sounds/gulp_nectar", 2) { MaxInstances = 3 };
            Item.consumable = true;
            Item.buffType = ModContent.BuffType<Buffs.OlympianBlessing>();
            Item.buffTime = 28800;
        }

        public override void AddRecipes()
        {
            CreateRecipe().AddIngredient(ModContent.ItemType<Items.AmbrosiaFlower>(), 1).AddIngredient(ItemID.Daybloom, 1).AddIngredient(ItemID.BottledWater, 1).AddTile(TileID.Bottles).Register();
        }
    }
}
