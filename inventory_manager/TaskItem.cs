using System;

namespace inventory_manager
{
    public class TaskItem
    {
        public string Title { get; set; }
        public string Status { get; set; }
        public string AssignedToName { get; set; }
        public int AssignedToId { get; set; }
        public DateTime? DueDate { get; set; }
    }
}