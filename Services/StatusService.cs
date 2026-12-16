using Order_Manager_API.Enums;
using Order_Manager_API.Models;

namespace Order_Manager_API.Services
{
    public class StatusService
    {
        // All possible status Transitions
        private Dictionary<Status, HashSet<Status>> StatusTransitions { get; } = new Dictionary<Status, HashSet<Status>>()
        {
            { Status.Pending, new HashSet<Status>([Status.Paid, Status.Cancelled]) },
            { Status.Paid, new HashSet<Status>([Status.Shipped, Status.Cancelled]) },
            { Status.Shipped, new HashSet<Status>([Status.Delivered]) },
            { Status.Delivered, new HashSet<Status>() },
            { Status.Cancelled, new HashSet<Status>() }
        };

        // Returns true if the newStatus was possible from the current Status of order
        public bool ChangeStatus(Order order, Status newStatus)
        {
            var allowedTransitions = StatusTransitions.GetValueOrDefault(order.CurrentStatus);
            
            if (allowedTransitions != null && allowedTransitions.Contains(newStatus))
            {
                order.SetStatus(newStatus);
                return true;
            }
            return false;
        }
    }
}
