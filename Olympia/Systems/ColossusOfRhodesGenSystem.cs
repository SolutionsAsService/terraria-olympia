using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Generation;
using Terraria.ID;
using Terraria.IO;
using Terraria.ModLoader;
using Terraria.WorldBuilding;

namespace Olympia.Systems
{
    /// <summary>Adds ColossusOfRhodes to world generation (site: coast) and stocks its chests by role. The layout is ColossusOfRhodesBlueprint.</summary>
    public class ColossusOfRhodesGenSystem : ModSystem
    {
        private static readonly int[][] ChestCells = new int[][]
        {
            new int[] { 16, 10 },
            new int[] { 9, 68 },
            new int[] { 29, 68 },
        };

        private static readonly string[] ChestRoles = new string[] { "crown", "feet", "feet" };

        public override void ModifyWorldGenTasks(List<GenPass> tasks, ref double totalWeight)
        {
            int index = tasks.FindIndex(pass => pass.Name.Equals("Pyramids"));
            if (index == -1)
            {
                index = tasks.Count - 1;
            }
            tasks.Insert(index + 1, new PassLegacy("ColossusOfRhodes", GenerateColossusOfRhodes));
        }

        /// <summary>True for a solid tile that belongs to a floating island: below its solid run there is open sky for 30 tiles.</summary>
        private static bool Floating(int x, int y)
        {
            int yy = y;
            while (yy < Main.maxTilesY - 1 && Main.tile[x, yy].HasTile && Main.tileSolid[Main.tile[x, yy].TileType])
            {
                yy++;
            }
            for (int k = 0; k < 30 && yy + k < Main.maxTilesY - 1; k++)
            {
                if (Main.tile[x, yy + k].HasTile && Main.tileSolid[Main.tile[x, yy + k].TileType])
                {
                    return false;
                }
            }
            return true;
        }

        private static int SurfaceY(int x)
        {
            for (int y = 60; y < (int)Main.worldSurface; y++)
            {
                Tile tile = Main.tile[x, y];
                if (tile.HasTile && Main.tileSolid[tile.TileType] && !Floating(x, y))
                {
                    return y;
                }
            }
            return -1;
        }

        private static bool IsSand(int type)
        {
            return type == TileID.Sand || type == TileID.HardenedSand || type == TileID.Sandstone;
        }

        private static bool IsSnow(int type)
        {
            return type == TileID.SnowBlock || type == TileID.IceBlock || type == TileID.Slush;
        }

        private static void Put(Chest chest, ref int slot, int type, int stack)
        {
            if (slot < 40)
            {
                chest.item[slot].SetDefaults(type);
                chest.item[slot].stack = stack;
                slot++;
            }
        }

        private static void GenerateColossusOfRhodes(GenerationProgress progress, GameConfiguration configuration)
        {
            progress.Message = "Building ColossusOfRhodes";
            int W = ColossusOfRhodesBlueprint.Width;
            int H = ColossusOfRhodesBlueprint.Height;
            int groundRow = ColossusOfRhodesBlueprint.GroundRow;
            int bestX = -1;
            double bestScore = -1000.0;
            for (int attempt = 0; attempt < 400; attempt++)
            {
                int x0 = WorldGen.genRand.Next(Main.maxTilesX / 8, Main.maxTilesX * 7 / 8 - W);
                if (Systems.OlympiaWorld.TempleOfOlympusArea.Width > 0 && x0 < Systems.OlympiaWorld.TempleOfOlympusArea.X + Systems.OlympiaWorld.TempleOfOlympusArea.Width + 12 && x0 + W + 12 > Systems.OlympiaWorld.TempleOfOlympusArea.X)
                {
                    continue;
                }
                if (Systems.OlympiaWorld.OracleShrineArea.Width > 0 && x0 < Systems.OlympiaWorld.OracleShrineArea.X + Systems.OlympiaWorld.OracleShrineArea.Width + 12 && x0 + W + 12 > Systems.OlympiaWorld.OracleShrineArea.X)
                {
                    continue;
                }
                if (Systems.OlympiaWorld.PharosLighthouseArea.Width > 0 && x0 < Systems.OlympiaWorld.PharosLighthouseArea.X + Systems.OlympiaWorld.PharosLighthouseArea.Width + 12 && x0 + W + 12 > Systems.OlympiaWorld.PharosLighthouseArea.X)
                {
                    continue;
                }
                if (Systems.OlympiaWorld.MarbleArchArea.Width > 0 && x0 < Systems.OlympiaWorld.MarbleArchArea.X + Systems.OlympiaWorld.MarbleArchArea.Width + 12 && x0 + W + 12 > Systems.OlympiaWorld.MarbleArchArea.X)
                {
                    continue;
                }
                int sand = 0;
                int snow = 0;
                int ground = 0;
                int count = 0;
                int minY = int.MaxValue;
                int maxY = 0;
                for (int x = x0; x < x0 + W; x += 3)
                {
                    int y = SurfaceY(x);
                    if (y < 0)
                    {
                        continue;
                    }
                    count++;
                    minY = Math.Min(minY, y);
                    maxY = Math.Max(maxY, y);
                    int t = Main.tile[x, y].TileType;
                    if (IsSand(t))
                    {
                        sand++;
                    }
                    else if (IsSnow(t))
                    {
                        snow++;
                    }
                    else if (t == TileID.Grass || t == TileID.Dirt || t == TileID.Stone)
                    {
                        ground++;
                    }
                }
                if (count == 0)
                {
                    continue;
                }
                int waterDist = 200;
                for (int wx = x0 - 90; wx < x0 + W + 90; wx += 3)
                {
                    if (wx < 10 || wx >= Main.maxTilesX - 10)
                    {
                        continue;
                    }
                    int sy = SurfaceY(wx);
                    if (sy > 1 && Main.tile[wx, sy - 1].LiquidAmount > 0)
                    {
                        waterDist = Math.Min(waterDist, wx < x0 ? x0 - wx : (wx >= x0 + W ? wx - (x0 + W) : 0));
                    }
                }
                double score = (waterDist == 0 ? -500.0 : 100.0 - waterDist) - (maxY - minY) * 3.0;
                if (score > bestScore)
                {
                    bestScore = score;
                    bestX = x0;
                }
            }
            if (bestX < 0)
            {
                return;
            }
            List<int> ys = new List<int>();
            for (int x = bestX; x < bestX + W; x += 2)
            {
                int y = SurfaceY(x);
                if (y > 0)
                {
                    ys.Add(y);
                }
            }
            ys.Sort();
            int groundLine = ys[ys.Count / 2];
            int top = groundLine - groundRow;
            for (int x = bestX; x < bestX + W; x++)
            {
                for (int y = top - 2; y < groundLine; y++)
                {
                    Main.tile[x, y].ClearEverything();
                }
                for (int y = groundLine; y < groundLine + 3; y++)
                {
                    WorldGen.PlaceTile(x, y, TileID.Sandstone, true, true);
                }
            }
            Dictionary<char, int> tiles = new Dictionary<char, int>();
            tiles['B'] = ModContent.TileType<Tiles.OlympianMarbleTile>();
            tiles['G'] = ModContent.TileType<Tiles.VerdigrisBronzeTile>();
            tiles['H'] = ModContent.TileType<Tiles.MeanderBrickTile>();
            tiles['L'] = ModContent.TileType<Tiles.BlackMarbleTile>();
            for (int r = 0; r < H; r++)
            {
                progress.Set(r / (float)H);
                string row = ColossusOfRhodesBlueprint.Decode(r);
                for (int c = 0; c < W; c++)
                {
                    char ch = row[c];
                    int x = bestX + c;
                    int y = top + r;
                    if (ch == ' ')
                    {
                        continue;
                    }
                    Tile tile = Main.tile[x, y];
                    tile.ClearEverything();
                    if (ch == '.' || ch == 'c' || ch == 'C' || ch == 'T' || ch == 'p' || ch == 'K' || ch == 'R')
                    {
                        tile.WallType = WallID.GrayBrick;
                    }
                    else if (ch == 'w')
                    {
                        tile.WallType = WallID.GrayBrick;
                    }
                    else
                    {
                        WorldGen.PlaceTile(x, y, tiles[ch], true, true);
                    }
                }
            }
            for (int r = 0; r < H; r++)
            {
                string row = ColossusOfRhodesBlueprint.Decode(r);
                for (int c = 0; c < W; c++)
                {
                    int x = bestX + c;
                    int y = top + r;
                    switch (row[c])
                    {
                        case 'p':
                            WorldGen.PlaceTile(x, y, TileID.Platforms, true, true, -1, 0);
                            break;
                        case 'K':
                            WorldGen.PlaceTile(x, y, TileID.Spikes, true, true);
                            break;
                        case 'T':
                            WorldGen.PlaceTile(x, y, TileID.Torches, true, false, -1, 0);
                            break;
                    }
                }
            }
            int chestsPlaced = 0;
            for (int i = 0; i < ChestCells.Length; i++)
            {
                int cx = bestX + ChestCells[i][0];
                int cy = top + ChestCells[i][1] + 1;   // ChestCells holds the chest's top-left; WorldGen.PlaceChest wants its bottom-left (the tile object's origin), so every chest was rejected (the PLACED log showed chests=0/N)
                int index = WorldGen.PlaceChest(cx, cy, (ushort)TileID.Containers, false, 1);
                if (index < 0)
                {
                    continue;
                }
                chestsPlaced++;
                Chest chest = Main.chest[index];
                int slot = 0;
                switch (ChestRoles[i])
                {
                case "crown":
                    if (WorldGen.genRand.Next(1) == 0) { Put(chest, ref slot, ItemID.GoldCoin, WorldGen.genRand.Next(5, 13)); }
                    if (WorldGen.genRand.Next(2) == 0) { Put(chest, ref slot, ModContent.ItemType<Items.LaurelWreath>(), WorldGen.genRand.Next(1, 2)); }
                    if (WorldGen.genRand.Next(2) == 0) { Put(chest, ref slot, ModContent.ItemType<Items.Ambrosia>(), WorldGen.genRand.Next(1, 3)); }
                    if (WorldGen.genRand.Next(8) == 0) { Put(chest, ref slot, ModContent.ItemType<Items.CloakOfOlympus>(), WorldGen.genRand.Next(1, 2)); }
                    break;
                case "feet":
                    if (WorldGen.genRand.Next(1) == 0) { Put(chest, ref slot, ModContent.ItemType<Items.BronzeBar>(), WorldGen.genRand.Next(5, 13)); }
                    if (WorldGen.genRand.Next(1) == 0) { Put(chest, ref slot, ItemID.GoldCoin, WorldGen.genRand.Next(2, 7)); }
                    if (WorldGen.genRand.Next(4) == 0) { Put(chest, ref slot, ModContent.ItemType<Items.BronzeXiphos>(), WorldGen.genRand.Next(1, 2)); }
                    if (WorldGen.genRand.Next(8) == 0) { Put(chest, ref slot, ModContent.ItemType<Items.AegisShield>(), WorldGen.genRand.Next(1, 2)); }
                    break;
                }
            }
            ModContent.GetInstance<OlympiaMod>().Logger.Info("PLACED ColossusOfRhodes x=" + bestX + " y=" + top + " w=" + W + " h=" + H + " chests=" + chestsPlaced + "/" + ChestCells.Length);
            Systems.OlympiaWorld.ColossusOfRhodesArea = new Rectangle(bestX, top, W, H);
        }
    }
}
