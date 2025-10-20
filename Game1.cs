using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;

namespace MonoGame_Topic_1___Recap_of_MonoGame
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        Texture2D backgroundTexture;
        Rectangle backgroundRect;

        Texture2D shipTexture;
        Rectangle shipRect;

        List<Texture2D> shipTextures;

        Random generator;

        Rectangle window;

        Vector2 shipLocation;

        SpriteFont titleFont;

        float transparentTitle;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;

        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here

            Window.Title = "Content, Scaling and Text";

            window = new Rectangle(0, 0, 800, 600);

            _graphics.PreferredBackBufferWidth =  window.Width;
            _graphics.PreferredBackBufferHeight = window.Height;

            generator = new Random();

            shipTextures = new List<Texture2D>();


            shipRect = new Rectangle(40, 40, 75, 100);

            transparentTitle = 0;

            shipLocation = new Vector2(generator.Next(0, 550), generator.Next(0, 450));


            backgroundRect = window;


            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            // TODO: use this.Content to load your game content here

            backgroundTexture = Content.Load<Texture2D>("Images/space_background");

            for (int i = 1; i <= 5; i++) 
                shipTextures.Add(Content.Load<Texture2D>("Images/enterprise_" + i));

            shipTexture = shipTextures[generator.Next(shipTextures.Count)];


            titleFont = Content.Load<SpriteFont>("Fonts/titlefont");
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            // TODO: Add your update logic here

            transparentTitle += 0.005f;

            if (transparentTitle > 1)
                transparentTitle = 1;

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            // TODO: Add your drawing code here

            base.Draw(gameTime);

            _spriteBatch.Begin();

            _spriteBatch.Draw(backgroundTexture, backgroundRect, Color.White);

            _spriteBatch.Draw(shipTexture, shipLocation, Color.White * 0.4f);

            //_spriteBatch.Draw(shipTexture, shipRect,null ,Color.White, 1f, new Vector2 (shipTexture.Width / 2, shipTexture.Height / 2),SpriteEffects.None, 1f);

            _spriteBatch.DrawString(titleFont, "Space", new Vector2(300, 10), Color.Yellow * transparentTitle);

            _spriteBatch.End();
        }
    }
}
