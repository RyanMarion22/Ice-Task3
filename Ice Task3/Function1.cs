using System;
using Microsoft.Azure.Cosmos.Table;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace Ice_Task3
{
    public class QueueToTableFunction
    {
        private readonly ILogger<QueueToTableFunction> _logger;

        public QueueToTableFunction(ILogger<QueueToTableFunction> logger)
        {
            _logger = logger;
        }

        [Function("QueueToTableFunction")]
        public void Run(
            [QueueTrigger("customerqueue", Connection = "AzureWebJobsStorage")] string queueMessage)
        {
            _logger.LogInformation($"Queue message received: {queueMessage}");

            try
            {
                var parts = queueMessage.Split(',');

                if (parts.Length < 3)
                {
                    _logger.LogError("Invalid queue message format.");
                    return;
                }

                var customer = new Customer("CustomerPartition", Guid.NewGuid().ToString())
                {
                    FirstName = parts[0],
                    LastName = parts[1],
                    Email = parts[2]
                };

                var storageConnection = Environment.GetEnvironmentVariable("AzureWebJobsStorage");
                var storageAccount = CloudStorageAccount.Parse(storageConnection);
                var tableClient = storageAccount.CreateCloudTableClient();
                var table = tableClient.GetTableReference("Customers");

                table.CreateIfNotExists();
                table.Execute(TableOperation.Insert(customer));

                _logger.LogInformation("✅ Customer added to Table Storage successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error writing to Table Storage: {ex.Message}");
            }
        }
    }
}
