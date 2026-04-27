using System;
using System.Reflection.Metadata.Ecma335;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace AutomationPlus.Content.Tiles.Functional
{
    public class MiningDummy : DummyTile
    {
        public override void PlaceInWorld(int i, int j, Item item)
        {
            var tile = Main.tile[i, j];
            var originX = i - tile.TileFrameX / 18;
            var originY = j - tile.TileFrameY / 18;
            TileEntity.PlaceEntityNet(originX, originY, ModContent.TileEntityType<MiningDummyEntity>());
        }

        public override bool PreDrawPlacementPreview(int i, int j, SpriteBatch spriteBatch, ref Rectangle frame, ref Vector2 position, ref Color color, bool validPlacement, ref SpriteEffects spriteEffects)
        {
            var texture = ModContent.Request<Texture2D>("AutomationPlus/Content/Tiles/Functional/MiningDummy").Value;
            var drawPos = new Vector2(i * 16 - Main.screenPosition.X, j * 16 - Main.screenPosition.Y);
            spriteBatch.Draw(texture, drawPos, Color.White);
            return false;
        }

        public override void KillMultiTile(int i, int j, int frameX, int frameY)
        {
            var originX = i - frameX / 18;
            var originY = j - frameY / 18;
            if (TileEntity.ByPosition.TryGetValue(new Point16(originX, originY), out TileEntity entity) && entity is MiningDummyEntity myEntity)
            {
                myEntity.Kill(originX, originY);
            }
        }
    }
    public class MiningDummyEntity : DummyEntity
    {
        public override bool IsTileValidForEntity(int x, int y)
        {
            var tile = Main.tile[x, y];
            return
                tile.TileType == ModContent.TileType<MiningDummy>() &&
                tile.TileFrameX == 0 &&
                tile.TileFrameY == 0;
        }
        public override void OnNetPlace()
        {
            isWorking = true;
        }
    }
}