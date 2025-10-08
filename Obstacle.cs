using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace NewGame
{
    class Obstacle : Figure
    {
        public Rectangle rec;
        public Obstacle(Vector2 pos)
        {
            this.pos = pos;
            texture = GameService.Instance.game.Content.Load<Texture2D>("obstacle1");
            this.rec = new Rectangle((int)(pos.X), (int)(pos.Y), texture.Width, texture.Height);
        }

        public void Update(Microsoft.Xna.Framework.GameTime gametime)
        {
            pos = new Vector2(pos.X - 2, pos.Y);
            if (pos.X < 0)
            {
                pos = new Vector2(GameService.Instance.game.GraphicsDevice.Viewport.Width, pos.Y);
            }
            this.rec = new Rectangle((int)(pos.X), (int)(pos.Y), texture.Width, texture.Height);
        }

        public void Draw(Microsoft.Xna.Framework.GameTime gameTime)
        {
            GameService.Instance.game.spriteBatch.Draw(texture, pos, Color.White);
        }


    }
}
