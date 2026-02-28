using System;
using System.Collections.Generic;
using System.Text;

namespace EventDriven.Shared
{
    public class EventModel<T>
    { 
        public Guid EventId { get; private set; } = Guid.NewGuid();
        public DateTime Timestamp { get; private set; } = DateTime.UtcNow;
        public TipoEvento TipoEvento { get; set; }
        public string? CorrelationId { get; set; }

        public T? Data { get; set; }
    }

    public enum TipoEvento
    {
        Insert,
        Update,
        Delete
    }


}
