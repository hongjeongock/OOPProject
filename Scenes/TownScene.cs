using System;
using System.Collections.Generic;
using System.Text;

namespace _20260107.Scenes
{
    internal class TownScene : Scene
    {
        private Tile[,] _field = new Tile[10, 20];

        public TownScene() => Init();

        public void Init()
        {
            for (int i = 0; i < _field.GetLength(0); i++)
            {
                for(int j = 0; j < _field.GetLength(1); j++)
                {
                    Tile tile = new Tile();
                    tile.Position = new
                    _field[i, j] = tile;
                }
            }
        }

        public void
    }
}
