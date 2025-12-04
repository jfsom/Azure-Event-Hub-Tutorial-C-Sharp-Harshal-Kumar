// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");


var connectionString = "Endpoint=sb://vijaystandardnamespace.servicebus.windows.net/;SharedAccessKeyName=mypolicy;SharedAccessKey=p6/569rDr99qgXEhemCJazhWSlOzEqgvJ+AEhFXo888=;EntityPath=firsteventhub";

var eventHubName = "firsteventhub";

//event producer client
var eventHubProducerClient = new Azure.Messaging.EventHubs.Producer.EventHubProducerClient(connectionString, eventHubName);

// let's create events

var event1 = new Azure.Messaging.EventHubs.EventData("Msg-1");
var event2 = new Azure.Messaging.EventHubs.EventData("Msg-2");
var event3 = new Azure.Messaging.EventHubs.EventData("Msg-3");
var event4 = new Azure.Messaging.EventHubs.EventData("Msg-4");

//lets create event batch

var eventsBatch = await eventHubProducerClient.CreateBatchAsync();

eventsBatch.TryAdd(event1);
eventsBatch.TryAdd(event2);
eventsBatch.TryAdd(event3);
eventsBatch.TryAdd(event4);

await eventHubProducerClient.SendAsync(eventsBatch);

Console.WriteLine("Event Batch has been successfully sent to event Hub");