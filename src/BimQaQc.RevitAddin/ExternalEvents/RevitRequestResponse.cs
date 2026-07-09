namespace BimQaQc.RevitAddin.ExternalEvents
{
    public sealed class RevitRequestResponse
    {
        private RevitRequestResponse(string requestName, string type, bool success, string message, object? payload)
        {
            RequestName = requestName;
            Type = type;
            Success = success;
            Message = message;
            Payload = payload;
        }

        public string RequestName { get; }

        public string Type { get; }

        public bool Success { get; }

        public string Message { get; }

        public object? Payload { get; }

        public static RevitRequestResponse Completed(string requestName, string message, object? payload = null)
        {
            return new RevitRequestResponse(requestName, "OperationCompleted", true, message, payload);
        }

        public static RevitRequestResponse Failed(string requestName, string message, object? payload = null)
        {
            return new RevitRequestResponse(requestName, "ActionFailed", false, message, payload);
        }

        public static RevitRequestResponse Progress(string requestName, string message, object? payload = null)
        {
            return new RevitRequestResponse(requestName, "OperationProgress", true, message, payload);
        }
    }
}
