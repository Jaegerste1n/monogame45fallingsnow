using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace monogame45fallingsnow
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        Texture2D flakeTexture, houseTexture;
        Rectangle window, tempSnowFlake, houseRect;
        Random generator;
        List<Rectangle> snowFlakes;
        Vector2 fallSpeed;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here
            window = new Rectangle(0, 0, 800, 600);
            _graphics.PreferredBackBufferWidth = window.Width;
            _graphics.PreferredBackBufferHeight = window.Height;
            _graphics.ApplyChanges();
            generator = new Random();
            snowFlakes = new List<Rectangle>();
            fallSpeed = new Vector2(0, 2);
            houseRect = new Rectangle(400, 300, 100, 120);

            for (int i = 0; i < 100; i++)
            {
                int size = generator.Next(1, 5);
                tempSnowFlake = new Rectangle(generator.Next(window.Width), generator.Next(window.Height), size, size);
                snowFlakes.Add(tempSnowFlake);
            }

            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            flakeTexture = Content.Load<Texture2D>("flake");
            houseTexture = Content.Load<Texture2D>("house");

            // TODO: use this.Content to load your game content here
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();
            _spriteBatch.Begin();
            for (int i = 0; i < snowFlakes.Count; i++)
            {
                snowFlakes[i] = new Rectangle(snowFlakes[i].X, snowFlakes[i].Y + snowFlakes[i].Width, snowFlakes[i].Width, snowFlakes[i].Height);
                
                if (snowFlakes[i].Y > window.Height)
                {
                    int size = generator.Next(1, 5);
                    snowFlakes[i] = new Rectangle(generator.Next(window.Width), generator.Next(-10, 0), size, size);
                }
                
;
            }
            
            _spriteBatch.End();
            // TODO: Add your update logic here

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Black);
            _spriteBatch.Begin();
            _spriteBatch.Draw(houseTexture, houseRect, Color.White);
            
            foreach (Rectangle snowFlake in snowFlakes)
            {
                _spriteBatch.Draw(flakeTexture, snowFlake, Color.White);
            }
            _spriteBatch.End();
            // TODO: Add your drawing code here

            base.Draw(gameTime);
        }
    }
}
