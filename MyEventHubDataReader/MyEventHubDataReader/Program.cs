// See https://aka.ms/new-console-template for more information
using Azure.Messaging.EventHubs;
using Azure.Messaging.EventHubs.Processor;

Console.WriteLine("Hello, World!");

var connectionStringForEventHub = "Endpoint=sb://vijaystandardnamespace.servicebus.windows.net/;SharedAccessKeyName=mypolicy;SharedAccessKey=p6/569rDr99qgXEhemCJazhWSlOzEqgvJ+AEhFXo888=;EntityPath=firsteventhub";

// event hub name
var eventHubName = "firsteventhub";

//consumer group name
string consumerGroup = "firstconsumergroup";

// lets use azure storage for checkpointing
var blobContainerName = "blobcontainer";

var connectionstringForBlobContainer = "DefaultEndpointsProtocol=https;AccountName=vijayblobcontainer;AccountKey=bK1XSv9XUf3ro42pYFAp0D7NONX759VS9BsI+oF39KRjlO6U2jIJtv9EORt2XQ294KB3MrY+hbqs+ASt3Lyh2w==;EndpointSuffix=core.windows.net";

var blobContainerClient = new Azure.Storage.Blobs.BlobContainerClient(connectionstringForBlobContainer, blobContainerName);

//lets create the event processor client

var eventProcessorClient = new EventProcessorClient(
    blobContainerClient,
    consumerGroup,
    connectionStringForEventHub,
    eventHubName);

eventProcessorClient.ProcessEventAsync += EventsHandler;

async Task EventsHandler(ProcessEventArgs eventArgs)
{
    Console.WriteLine($"Received event: {eventArgs.Data.EventBody}");
    // Update checkpoint in the blob storage so that the app receives only new events the next time it's run
    await eventArgs.UpdateCheckpointAsync(eventArgs.CancellationToken);
}

eventProcessorClient.ProcessErrorAsync += EventsErrorHandler;

async Task EventsErrorHandler(ProcessErrorEventArgs args)
{
    throw new NotImplementedException();
}

eventProcessorClient.StartProcessingAsync();
Console.ReadLine();