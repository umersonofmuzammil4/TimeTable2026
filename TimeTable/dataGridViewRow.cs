
namespace TimeTable
{
    internal class dataGridViewRow
    {
        internal readonly object cells;

        public static implicit operator dataGridViewRow(DataGridViewRow v)
        {
            throw new NotImplementedException();
        }
    }
}