namespace UMS.Shared.Common.Filter
{
    public class ModelValidationException : Exception
    {
        public string Field { get; }
        public IDictionary<string, string> Errors { get; }

        public ModelValidationException(string field, string message, IDictionary<string, string> errors)
            : base(message)
        {
            Field = field;
            Errors = errors;
        }
    }
}
