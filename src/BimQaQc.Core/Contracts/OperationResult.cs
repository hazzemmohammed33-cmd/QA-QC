namespace BimQaQc.Core.Contracts
{
    public class OperationResult
    {
        protected OperationResult(bool success, string? message)
        {
            Success = success;
            Message = message;
        }

        public bool Success { get; }

        public string? Message { get; }

        public static OperationResult Ok()
        {
            return new OperationResult(true, null);
        }

        public static OperationResult Fail(string message)
        {
            return new OperationResult(false, message);
        }
    }

    public sealed class OperationResult<T> : OperationResult
    {
        private OperationResult(bool success, T? value, string? message)
            : base(success, message)
        {
            Value = value;
        }

        public T? Value { get; }

        public static OperationResult<T> Ok(T value)
        {
            return new OperationResult<T>(true, value, null);
        }

        public new static OperationResult<T> Fail(string message)
        {
            return new OperationResult<T>(false, default, message);
        }
    }
}
