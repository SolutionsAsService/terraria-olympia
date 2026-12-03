using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace Olympia.Items
{
    [AutoloadEquip(EquipType.Head)]
    public class HoplitesHelm : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 26;
            Item.height = 26;
            Item.rare = ItemRarityID.Green;
            Item.value = 20000;
            Item.defense = 4;
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Generic) += 0.06f;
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
            CreateRecipe().AddIngredient(ModContent.ItemType<Items.BronzeBar>(), 10).AddTile(TileID.Anvils).Register();
        }
    }
}
