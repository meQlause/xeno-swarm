using System.Collections.Generic;

namespace ALS.Core
{
    public static class MapSea
    {
        public static bool[] Flood(bool[] isGround, int side)
        {
            var isSea = new bool[isGround.Length];
            var open = new Stack<int>();
            for (var step = 0; step < side; step++)
            {
                Visit(step, isGround, isSea, open);
                Visit(isGround.Length - 1 - step, isGround, isSea, open);
                Visit(step * side, isGround, isSea, open);
                Visit((step * side) + side - 1, isGround, isSea, open);
            }

            while (open.Count > 0)
            {
                var index = open.Pop();
                var column = index % side;
                if (column > 0)
                {
                    Visit(index - 1, isGround, isSea, open);
                }

                if (column < side - 1)
                {
                    Visit(index + 1, isGround, isSea, open);
                }

                Visit(index - side, isGround, isSea, open);
                Visit(index + side, isGround, isSea, open);
            }

            return isSea;
        }

        private static void Visit(int index, bool[] isGround, bool[] isSea, Stack<int> open)
        {
            if (index < 0 || index >= isGround.Length || isGround[index] || isSea[index])
            {
                return;
            }

            isSea[index] = true;
            open.Push(index);
        }
    }
}
