#nullable enable
namespace kursach.Core
{
    public class InversionResult
    {
        public Matrix? ResultMatrix { get; }
        public bool IsSuccessful { get; }
        public long ExecutionTimeMs { get; }
        public int OperationsCount { get; }
        public string Logs { get; }
        public string ErrorMessage { get; }

        public InversionResult(Matrix? result, bool success, long time, int ops, string logs, string error)
        {
            ResultMatrix = result;
            IsSuccessful = success;
            ExecutionTimeMs = time;
            OperationsCount = ops;
            Logs = logs;
            ErrorMessage = error;
        }
    }
}