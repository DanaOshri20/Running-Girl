using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework.Input;


namespace NewGame
{
    class GameService
    {
        private static GameService instance = null;

        public static GameService Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new GameService();
                }
                return instance;
            }
        }

        Texture2D textureBackground, textureGameOver;
        public Game1 game;
        private MyCharacter myCharacter;
        public List<Obstacle> obstacles;
        public float startY;
        public bool regular;
        public bool upDo;
        SpriteFont font;
        Vector2 Fontpos;
        public bool gameover;
        private GameService()
        {

        }

        public void Initialize(Game1 game)
        {
            this.game = game;
            Fontpos = new Vector2(40, 15);
            obstacles = new List<Obstacle>();
            startY = game.graphics.PreferredBackBufferHeight - 300;
            regular = true;
            myCharacter = new MyCharacter(new Vector2(10, startY));
            for (int i = 0; i < 3; i++)
            {
                obstacles.Add( new Obstacle(new Vector2(400 + i*300, startY + 40)) );
            }
        }

        public void LoadContent()
        {
            textureBackground = GameService.Instance.game.Content.Load<Texture2D>("background");
            textureGameOver = GameService.Instance.game.Content.Load<Texture2D>("GameOver");
        }

        public void UnloadContent()
        {
        }
      

        public void Update(GameTime gametime,bool up)
        {
            if (up && regular)
            {
                regular = false;
                upDo = true;
            }
            myCharacter.Update(gametime, up);
            foreach (Obstacle obstacle in obstacles)
            {
                obstacle.Update(gametime);
                if (obstacle.rec.Intersects(myCharacter.rec))
                {
                    gameover = true;
                }
            }
        }

        public void Draw(GameTime gameTime)
        {
            if (!gameover)
            {
                game.spriteBatch.Draw(textureBackground,
                                  new Rectangle(0, 0, game.graphics.PreferredBackBufferWidth,
                                                     game.graphics.PreferredBackBufferHeight),
                                  Color.White);
                myCharacter.Draw(gameTime);
                foreach (Obstacle obstacle in obstacles)
                    obstacle.Draw(gameTime);
            }
            else
                game.spriteBatch.Draw(textureGameOver,
                     new Rectangle(0, 0, game.graphics.PreferredBackBufferWidth,
                                        game.graphics.PreferredBackBufferHeight),
                     Color.White);

        }
    }

}

