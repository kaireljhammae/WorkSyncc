
using System.Collections.Concurrent;
using WorkSync.Models;

namespace WorkSync.Services
{
    public class EmployeeRequestStore
    {
        private readonly ConcurrentDictionary<string,
            ConcurrentBag<EmployeeRequest>> _requests = new();

        private int _nextId = 0;

        public void Add(EmployeeRequest request)
        {
            var employeeRequests = _requests.GetOrAdd(
                request.EmployeeId,
                _ => new ConcurrentBag<EmployeeRequest>()
            );

            request.Id = Interlocked.Increment(ref _nextId);

            employeeRequests.Add(request);
        }

        public List<EmployeeRequest> GetByEmployee(string employeeId)
        {
            if (!_requests.TryGetValue(employeeId, out var requests))
            {
                return new List<EmployeeRequest>();
            }

            return requests
                .OrderByDescending(r => r.FiledDate)
                .ToList();
        }
    }
}
