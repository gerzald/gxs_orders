namespace gxs_orders.Api.Domain.Entities.SeriesNumericas
{
    public abstract class SecuenciaNumerica
    {
        protected List<int> numericalList;

        protected SecuenciaNumerica()
        {
            numericalList = new List<int>();
        }

        protected int GetByPosition(int position)
        {
            if (position < 0 || position >= numericalList.Count)
                throw new ArgumentOutOfRangeException($"La posición debe estar entre 0 y {numericalList.Count - 1}.");

            return numericalList[position];
        }

        protected void SetList(List<int> newList)
        {
            if (newList == null)
                throw new ArgumentNullException(nameof(newList));

            numericalList = new List<int>(newList);
        }

        protected List<int> GetList()
        {
            return numericalList;
        }

        protected void Add(int newValue)
        {
            numericalList.Add(newValue);
        }

        public virtual List<int> Run(int cycles)
        {
            throw new NotImplementedException();
        }
    }
}
