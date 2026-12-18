namespace Tumakov13
{
    internal class BuildingCollection
    {
        private Building[] buildings = new Building[10];
        private int count = 0;

        public int Count
        {
            get { return count; }
        }

        public bool Add(Building building)
        {
            if (count >= buildings.Length)
            {
                return false;
            }
            buildings[count] = building;
            count++;
            return true;
        }

        public Building this[int number]
        {
            get
            {
                for (int i = 0; i < count; i++)
                {
                    if (buildings[i].Number == number)
                    {
                        return buildings[i];
                    }
                }
                return null;
            }
        }
    }
}