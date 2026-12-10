namespace gxs_orders.Api.Domain.Entities.SeriesNumericas
{
    public class Fibonacci : SecuenciaNumerica
    {
        public Fibonacci()
        {
        }

        public override List<int> Run(int cycles)
        {
            CreateInitialList();
            
            while (cycles > 0)
            {
                int newNumber = GetNewNumber();
                Add(newNumber);

                cycles--;
            }

            return GetList();
        }

        private void CreateInitialList()
        {
            const int FirstNumber = 0;
            const int SecondNumber = 1;
            SetList(new List<int> { FirstNumber, SecondNumber });
        }

        private int GetNewNumber()
        {
            int beforeLastNumber = GetByPosition(numericalList.Count - 2);
            int lastNumber = GetByPosition(numericalList.Count - 1);

            return beforeLastNumber + lastNumber;
        }
    }
}
