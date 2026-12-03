using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace Olympia.Items
{
    [AutoloadEquip(EquipType.Body)]
    public class HoplitesCuirass : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 30;
            Item.rare = ItemRarityID.Green;
            Item.value = 30000;
            Item.defense = 5;
        }

        public override void UpdateEquip(Player player)
        {
            player.statLifeMax2 += 20;
        }

        public override bool IsArmorSet(Item head, Item body, Item legs)
        {
            return head.type == ModContent.ItemType<Items.HoplitesHelm>() && body.type == ModContent.ItemType<Items.HoplitesCuirass>() && legs.type == ModContent.ItemType<Items.HoplitesGreaves>();
        }

        public override void UpdateArmorSet(Player player)
        {
            player.setBonus = "+4 defense, +8% damage. Hold the line.";
            player.GetDamage(DamageClass.Generic) += 0.08f;
            player.statDefense += 4;
        }

        public override void AddRecipes()
        {
            CreateRecipe().AddIngredient(ModContent.ItemType<Items.BronzeBar>(), 16).AddTile(TileID.Anvils).Register();
        }
    }
}
