using System;
using System.Collections.Generic;
using System.Text;

namespace NotificationService.Events
{
    //{"eventId":"4050c06c-2278-4d64-a423-745e1e31e919","workspaceId":"1","workspaceName":"msg 3","createdBy":"101","createdByEmail":"laki950090@gmail.com","occurredOn":"2026-07-26T00:38:46.6856268"}

public class WorkspaceCreatedEvent
    {
        public Guid EventId { get; set; }

        public string EventName { get; set; }

        public string WorkspaceId { get; set; }

        public string WorkspaceName { get; set; }

        public string CreatedBy { get; set; }

        public string CreatedByEmail { get; set; }

        public DateTime OccurredOn { get; set; }
    }
}
