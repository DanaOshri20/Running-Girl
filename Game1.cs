using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace NewGame
{
    /// <summary>
    /// This is the main type for your game.
    /// </summary>
    public class Game1 : Game
    {
        public GraphicsDeviceManager graphics;
        public SpriteBatch spriteBatch;
        bool up = false;

        public Game1()
        {
            graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            this.IsMouseVisible = true;
            //graphics.IsFullScreen = true;
            graphics.PreferredBackBufferWidth = 1300;
            graphics.PreferredBackBufferHeight = 800;
            this.Window.Position = new Point(0, 0);
            Window.AllowUserResizing = false;
            graphics.ApplyChanges();
        }


        /// <summary>
        /// Allows the game to perform any initialization it needs to before starting to run.
        /// This is where it can query for any required services and load any non-graphic
        /// related content.  Calling base.Initialize will enumerate through any components
        /// and initialize them as well.
        /// </summary>
        protected override void Initialize()
        {
            // TODO: Add your initialization logic here
            GameService.Instance.Initialize(this);
            base.Initialize();
        }

        /// <summary>
        /// LoadContent will be called once per game and is the place to load
        /// all of your content.
        /// </summary>
        protected override void LoadContent()// loading my stuff
        {
            // Create a new SpriteBatch, which can be used to draw textures.
            // manager of drawing during game
            spriteBatch = new SpriteBatch(GraphicsDevice);
            GameService.Instance.LoadContent();
        }

        /// <summary>
        /// UnloadContent will be called once per game and is the place to unload
        /// game-specific content.
        /// </summary>
        protected override void UnloadContent()// like clearing the game
        {
            // TODO: Unload any non ContentManager content here
        }

        /// <summary>
        /// Allows the game to run logic such as updating the world,
        /// checking for collisions, gathering input, and playing audio.
        /// </summary>
        /// <param name="gameTime">Provides a snapshot of timing values.</param>
        protected override void Update(GameTime gameTime)
        {
            if (Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            up = Keyboard.GetState().IsKeyDown(Keys.Up);
            GameService.Instance.Update(gameTime,up);

          // if (GameService.Instance.myCharacter.pos == GameService.Instance.obstacle.pos)
                       // gameover= GameService.Instance.game.Content.Load<Texture2D>("GameOver");

            base.Update(gameTime);
        }
        
        /// <summary>
        /// This is called when the game should draw itself.
        /// </summary>
        /// <param name="gameTime">Provides a snapshot of timing values.</param>
        protected override void Draw(GameTime gameTime)//how much time since last update//in charge of printing stuff
        {
            spriteBatch.Begin();
            GraphicsDevice.Clear(Color.Cornsilk);
            GameService.Instance.Draw(gameTime);
            base.Draw(gameTime);
            spriteBatch.End();
        }
    }
}
