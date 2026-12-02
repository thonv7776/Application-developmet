namespace MVCConsoleApp.BusinessLogic.Common
{
    // The answer that the controller gives to the Form.
    // It says if the action worked, and it gives a message.
    public class OperationResult
    {
        // true = it worked. 'private set' means that other classes can not change it.
        public bool Success { get; private set; }

        // The text to show to the user.
        public string Message { get; private set; } = string.Empty;

        // The new PersonID (only after an Add).
        public int NewId { get; private set; }

        // Make a result for a success.
        public static OperationResult Ok(string message, int newId = 0)
        {
            return new OperationResult { Success = true, Message = message, NewId = newId };
        }

        // Make a result for a failure with one message.
        public static OperationResult Fail(string message)
        {
            return new OperationResult { Success = false, Message = message };
        }

        // Make a result for a failure with many messages. Each message is on its own line.
        public static OperationResult Fail(List<string> errors)
        {
            return new OperationResult { Success = false, Message = string.Join(Environment.NewLine, errors) };
        }
    }
}
