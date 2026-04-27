
using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace AutomationPlus.Content.Tiles.Functional;

public abstract class DummyEntity : ModTileEntity
{
    public float armRotation { get; private set; }
    private float animationTimer = 0f;
    protected bool isWorking = false;
    protected int heldItemType = 0;

    protected bool HasItem => heldItemType != 0;

    protected float workSpeed = 1f;

    public override void OnInventoryDraw(Player player, SpriteBatch spriteBatch)
    {
        var texture = ModContent.Request<Texture2D>("AutomationPlus/Content/Tiles/Functional/DummyEntity").Value;
        Vector2 drawPos = player.Center - Main.screenPosition - new Vector2(texture.Width / 2, texture.Height / 2);
    }
    public override void Update()
    {
        UpdateAnimation();
    }
    public virtual void UpdateAnimation()
    {
        if (isWorking)
        {
            animationTimer += workSpeed;
            armRotation = (float)MathF.Sin(animationTimer / 10f) * 0.5f;
        }
        else
        {
            armRotation = 0f;
        }
    }
}