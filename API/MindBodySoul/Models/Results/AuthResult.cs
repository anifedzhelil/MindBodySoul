namespace MindBodySoul.Models.Results
{
    public record AuthError(string Field, string Message);

    public class AuthResult
    {
        public bool Succeeded { get; init; }
        public List<AuthError> Errors { get; init; } = new();

        public static AuthResult Success() => new() { Succeeded = true };

        public static AuthResult Failure(string field, string message) =>
            new() { Errors = { new AuthError(field, message) } };

        public static AuthResult Failure(IEnumerable<AuthError> errors) =>
            new() { Errors = errors.ToList() };
    }
}
