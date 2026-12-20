using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Dtos
{
    public class DataSignalDto
    {
        public int EntityId { get; set; }
        public string EntityType { get; set; } = string.Empty;
        public string PropertyName { get; set; } = string.Empty;
        public string? OldValue { get; set; }
        public string? NewValue { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
