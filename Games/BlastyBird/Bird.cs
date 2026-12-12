using FSCSharp;
using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Numerics;
using System.Text;

namespace BlastyBird
{
    public class Bird : VisibleGameObject
    {
        #region Constructors
        public Bird(Vector2 location)
        {
            Location = location;
            
            var tilesTexture = Raylib.LoadTexture("Resources/background-removed.png");

            var frames = new List<Vector2>();
            for (var y = 73; y <= 200; y += 115)
            {
                for (var x = 73; x <= 300; x += 115)
                {
                    frames.Add(new Vector2(x, y));
                }
            }
            var size = new Vector2(100, 105);

            Body = new AnimatedTilesSprite(tilesTexture, frames.ToArray(), size, 0.1f, 0.5f);
            Body.StartAnimation(true);
        }
        #endregion

        #region Overrides
        public override void Draw(float delta)
        {
            //Body.DrawAnimation(Location, delta);
            Body.DrawAllTiles();
        }

        public override void Update(float delta)
        {
            YVelocity += 12;
            if (Game.KeyboardManager.IsKeyDown(KeyboardKey.Space))
            {
                YVelocity = -250;
            }
            
            Location = Location.Move(Go.Down, YVelocity * delta);
        }
        #endregion

        #region Properties
        public AnimatedTilesSprite Body { get; set; }
        public Vector2 Location { get; set; }

        public float YVelocity { get; set; }
        #endregion

    }
}
