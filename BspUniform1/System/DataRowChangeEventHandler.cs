namespace System
{
    internal class DataRowChangeEventHandler
    {
        private Action<object, EventArgs> dataTable_RowDeleting;

        public DataRowChangeEventHandler(Action<object, EventArgs> dataTable_RowDeleting)
        {
            this.dataTable_RowDeleting = dataTable_RowDeleting;
        }
    }
}