namespace UGCS.Save
{
    public struct UGCSSaveResult
    {
        public bool Success { get; }
        public string Message { get; }

        public UGCSSaveResult(bool success, string message)
        {
            Success = success;
            Message = message;
        }
    }
}
