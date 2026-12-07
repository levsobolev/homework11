using fortumakov.SystemBuild.building;

namespace fortumakov.SystemBuild.arrayBuild
{
    public class ArrayBuild
    {
        private Building[] _buildings = new Building[10];
        public Building? this[int index]
        {
            get
            {
                foreach (var b in _buildings)
                {
                    if (b != null && b.NumberBuilding == index) 
                    {
                        return b;
                    }
                }
                return null;
            }
            set
            {
                if(index < 0 || index >= _buildings.Length)
                {
                    throw new IndexOutOfRangeException("Индекс вне границ массива!");
                }
                _buildings[index] = value!;
            }
        }
    }
}
