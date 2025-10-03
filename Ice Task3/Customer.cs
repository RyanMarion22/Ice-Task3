using Microsoft.Azure.Cosmos.Table;

namespace Ice_Task3
{
    public class Customer : TableEntity
    {
        public Customer() { }

        public Customer(string partitionKey, string rowKey)
        {
            PartitionKey = partitionKey;
            RowKey = rowKey;
        }

        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
    }
}
