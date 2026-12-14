
using System.Collections.Concurrent;
using WorkSync.Models;

namespace WorkSync.Services
{
    public class LeaveRequestStore
    {
        private readonly ConcurrentDictionary<string,
            ConcurrentBag<LeaveRequest>> _requests = new();

        private int _nextId = 0;

        public void Add(LeaveRequest request)
        {
            var employeeRequests = _requests.GetOrAdd(
                request.EmployeeId,
                _ => new ConcurrentBag<LeaveRequest>()
            );

            request.Id = Interlocked.Increment(ref _nextId);

            employeeRequests.Add(request);
        }

        public List<LeaveRequest> GetByEmployee(string employeeId)
        {
            if (!_requests.TryGetValue(employeeId, out var requests))
            {
                return new List<LeaveRequest>();
            }

            return requests
                .OrderByDescending(r => r.FiledDate)
                .ToList();
        }
    }
}
