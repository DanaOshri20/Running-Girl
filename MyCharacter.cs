using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;

namespace NewGame
{
    class MyCharacter : Figure
    {
        private int Size = 128;
        private Dictionary<int,Rectangle> animations;
        private int frameNumber;
        private double frameElapsed;
        private int frameCount;
        private double speed = 0.55;
        public Rectangle rec;


        public MyCharacter(Vector2 pos)
        {
            this.pos = pos;
            texture = GameService.Instance.game.Content.Load<Texture2D>("walk");
            animations = new  Dictionary<int, Rectangle>();
            for (int i = 0; i < 6; i++)
               animations.Add( i, new Rectangle(i* Size, 0, Size, Size));
            frameNumber = 0;
            frameElapsed = 0.0;
            frameCount = 6;
            this.rec = new Rectangle((int)(pos.X), (int)(pos.Y), texture.Width/6, texture.Height);
        }

        public void Update(Microsoft.Xna.Framework.GameTime gametime, bool up)
        {
            frameElapsed += gametime.ElapsedGameTime.TotalSeconds;
            if (frameElapsed > speed)
            {
                frameNumber = (frameNumber + 1) % frameCount;
                frameElapsed = 0.0;
            }
            float add = 5, dir=0; 
            if (!GameService.Instance.regular )
            {
                if (pos.Y == GameService.Instance.startY - add * 60)
                    GameService.Instance.upDo = false;
                
                dir =  GameService.Instance.upDo ? -1 : 1;
                if ( !GameService.Instance.upDo && pos.Y == GameService.Instance.startY)
                {
                    GameService.Instance.regular = true;
                    dir = 0;
                }
            }
            pos = new Vector2(pos.X , pos.Y + add*dir);
            this.rec = new Rectangle((int)(pos.X), (int)(pos.Y), texture.Width/6, texture.Height);

        }

        public void Draw(Microsoft.Xna.Framework.GameTime gameTime)
        {
            GameService.Instance.game.spriteBatch.Draw(texture,  pos, animations[frameNumber],Color.White );
        }
    }
}
    

