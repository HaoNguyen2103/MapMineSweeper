class MineSweeper
{
    public static void Main(string[] args)
    {
       string[,] map = {
     {"*", ".", ".", "."},
      {".", ".", ".", "."},
      {".", "*", ".", "."},
      {".", ".", ".", "."}
 };
        int height = map.GetLength(0);
        int width = map.GetLength(1);
        string[,] Report = new string[height, width];
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < map.GetLength(1); x++)
            {
                string curentCell = map[y, x];
                if (curentCell.Equals("*"))
                {
                    Report[y, x] = "*";
                }
                else
                {
                    int[,] neigh = {
                     {y - 1, x - 1}, {y - 1, x}, {y - 1, x + 1},
                     {y, x - 1}, {y, x + 1},
                    {y + 1, x - 1}, {y + 1, x}, {y + 1, x + 1},};
                    int mines = 0;
                    for (int i = 0; i < neigh.GetLength(0); i++)
                    {
                        int xOfNei = neigh[i, 1];
                        int yOfNei = neigh[i, 0];
                        bool Outneigh = xOfNei < 0
                                                    || xOfNei == width
                                                    || yOfNei < 0
                                                    || yOfNei == height;
                         if (Outneigh) continue;
                        bool OwnerNei = map[yOfNei, xOfNei].Equals("*");
                        if (OwnerNei) mines++;
                    }
                    Report[y, x] = mines.ToString();
                }
            }
        }
        for (int y = 0; y < height; y++)
        {
     Console.WriteLine("");
     for (int x = 0; x < width; x++)
        {
          Console.Write(Report[y, x]);
        }
         }
    }
}