using AutomationPlus.Content.Tiles.Functional;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace AutomationPlus.Content.Tiles.Functional;

public abstract class DummyTile : ModTile
{
    public override void SetStaticDefaults()
    {
        Main.tileSolid[Type] = false;
        Main.tileBlockLight[Type] = true;
        Main.tileLighted[Type] = true;
        Main.tileFrameImportant[Type] = true;

        TileObjectData.newTile.Width = 2;
        TileObjectData.newTile.Height = 3;
        TileObjectData.newTile.DrawYOffset = 2;
        TileObjectData.newTile.CoordinateWidth = 16;
        TileObjectData.newTile.CoordinateHeights = [16, 16, 16];
        TileObjectData.newTile.Origin = new Point16(1, 2);
        TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile, TileObjectData.newTile.Width, 0);
        TileObjectData.newTile.CoordinatePadding = 2;
        TileObjectData.newTile.Direction = TileObjectDirection.PlaceLeft;
        TileObjectData.newTile.LavaDeath = true;
        TileObjectData.addTile(Type);

        AddMapEntry(new Color(200, 200, 200));
    }
    public override void PostDraw(int i, int j, SpriteBatch spriteBatch)
    {
        DrawWorkArm(spriteBatch, i, j);
        base.PostDraw(i, j, spriteBatch);
    }
    public virtual void DrawWorkArm(SpriteBatch spriteBatch, int i, int j)
    {
        Tile tile = Main.tile[i, j];

        if (tile.TileFrameX == 0 && tile.TileFrameY == 0)
        {
            Vector2 zero = Main.drawToScreen ? Vector2.Zero : new Vector2(Main.offScreenRange);
            if (!TileEntity.ByPosition.TryGetValue(new Point16(i, j), out TileEntity entity) || entity is not DummyEntity myEntity)
                return;

            Vector2 drawPos = new Vector2(i * 16, j * 16) - Main.screenPosition;
            var armTexture = ModContent.Request<Texture2D>("AutomationPlus/Content/Tiles/Functional/DummyArm").Value;
            var offset = new Vector2(16, 18) + zero;
            Vector2 armDrawPos = drawPos + offset;
            Rectangle source = new(0, 0, armTexture.Width, armTexture.Height);
            Vector2 origin = Vector2.One * 2f;
            var rotation = myEntity.armRotation;
            spriteBatch.Draw(armTexture, armDrawPos, source, Color.White, rotation, origin, 1f, SpriteEffects.None, 0f);
        }
    }
}