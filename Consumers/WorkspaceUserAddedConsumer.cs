using NotificationService.Events;

namespace NotificationService.Consumers
{
 

    public class WorkspaceUserAddedConsumer
    {
        public Task HandleAsync(
            WorkspaceUserAddedEvent message)
        {
            Console.WriteLine(
                "===== WORKSPACE USER ADDED =====");

            Console.WriteLine(
                $"Workspace : {message.WorkspaceName}");

            Console.WriteLine(
                $"User      : {message.AddedUserName}");

            Console.WriteLine(
                $"Email     : {message.AddedUserEmail}");

            Console.WriteLine(
                $"Role      : {message.Role}");

            Console.WriteLine(
                $"Added By  : {message.AddedBy}");

            Console.WriteLine(
                "================================");

            return Task.CompletedTask;
        }
    }
}
