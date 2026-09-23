using EventHub.DbContext;

using var context = new EventHubDbContext();

context.Database.EnsureCreated();

Console.WriteLine("EventHub database is ready.");