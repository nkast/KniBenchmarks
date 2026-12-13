using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Input.Touch;


namespace Benchmarks
{
    public class ContentLoadFromStreamComponent : DrawableGameComponent
    {
        static readonly int[] Sizes = { 32, 64, 128 };

        SpriteBatch _spriteBatch;
        SpriteFont _font;
        KeyboardState _prevKeyboard;

        List<Texture2D> _textures32 = new List<Texture2D>();
        TimeSpan _loadTime32;
        String _strLoadTime32;

        List<Texture2D> _textures64 = new List<Texture2D>();
        TimeSpan _loadTime64;
        String _strLoadTime64;

        List<Texture2D> _textures128 = new List<Texture2D>();
        TimeSpan _loadTime128;
        String _strLoadTime128;

        public ContentLoadFromStreamComponent(Game game) : base(game)
        {
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            _font = Game.Content.Load<SpriteFont>("Font");

            RunBenchmarks();
        }

        private void RunBenchmarks()
        {
            Stopwatch sw = new Stopwatch();
            sw.Start();
            BenchmarkLoadContent(32, _textures32);
            sw.Stop();
            _loadTime32 = sw.Elapsed;
            _strLoadTime32 = String.Format("Load time: {0}s.", ((int)_loadTime32.TotalMilliseconds) / 1000f);

            sw.Restart();
            BenchmarkLoadContent(64, _textures64);
            sw.Stop();
            _loadTime64 = sw.Elapsed;
            _strLoadTime64 = String.Format("Load time: {0}s.", ((int)_loadTime64.TotalMilliseconds) / 1000f);

            sw.Restart();
            BenchmarkLoadContent(128, _textures128);
            sw.Stop();
            _loadTime128 = sw.Elapsed;
            _strLoadTime128 = String.Format("Load time: {0}s.", ((int)_loadTime128.TotalMilliseconds) / 1000f);
        }

        private void BenchmarkLoadContent(int size, List<Texture2D> textures)
        {
            string path = Path.Combine(Game.Content.RootDirectory, "BenchmarksTextures", "mandrill" + size + ".png");
            MemoryStream stream = new MemoryStream();
            using (Stream fileStream = TitleContainer.OpenStream(path))
            {
                fileStream.CopyTo(stream);
            }

            for (int i = 0; i < 64; i++)
            {
                stream.Position = 0;
                Texture2D tx = Texture2D.FromStream(GraphicsDevice, stream);
                textures.Add(tx);
            }

            stream.Dispose();
        }

        public override void Update(GameTime gameTime)
        {
            if (_strLoadTime32 == null)
                RunBenchmarks();

            bool rerun = false;
            KeyboardState keyboard = Keyboard.GetState();
            if (keyboard.IsKeyDown(Keys.R) && !_prevKeyboard.IsKeyDown(Keys.R))
                rerun = true;
            foreach (TouchLocation touch in TouchPanel.GetState())
            {
                if (touch.State == TouchLocationState.Pressed && touch.Position.X > GraphicsDevice.Viewport.Width / 2)
                    rerun = true;
            }
            if (rerun)
                ClearTextures();

            _prevKeyboard = keyboard;
            base.Update(gameTime);
        }

        protected override void UnloadContent()
        {
            ClearTextures();
        }

        private void ClearTextures()
        {
            foreach (Texture2D tx in _textures32)
                tx.Dispose();
            _textures32.Clear();
            _strLoadTime32 = null;

            foreach (Texture2D tx in _textures64)
                tx.Dispose();
            _textures64.Clear();
            _strLoadTime64 = null;

            foreach (Texture2D tx in _textures128)
                tx.Dispose();

            _textures128.Clear();
            _strLoadTime128 = null;
        }

        public override void Draw(GameTime gameTime)
        {

            _spriteBatch.Begin(SpriteSortMode.Deferred, null);

            if (_strLoadTime32 != null)
            {
                _spriteBatch.DrawString(_font, _strLoadTime32, new Vector2(16, 16), Color.White);
                _spriteBatch.Draw(_textures32[0], new Vector2(16, 64), Color.White);
            }

            if (_strLoadTime64 != null)
            {
                _spriteBatch.DrawString(_font, _strLoadTime64, new Vector2(216, 16), Color.White);
                _spriteBatch.Draw(_textures64[0], new Vector2(216, 64), Color.White);
            }

            if (_strLoadTime128 != null)
            {
                _spriteBatch.DrawString(_font, _strLoadTime128, new Vector2(416, 16), Color.White);
                _spriteBatch.Draw(_textures128[0], new Vector2(416, 64), Color.White);
            }

            _spriteBatch.End();
        }

    }
}
