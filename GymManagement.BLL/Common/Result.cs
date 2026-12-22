namespace GymManagement.BLL.Common
{
    public sealed record Result(bool IsSuccess, string? ErrorMessage = null, ResultKind Kind = ResultKind.Ok)
    {
        public static Result Ok() => new(true);

        public static Result Fail(string errorMessage, ResultKind kind = ResultKind.Conflict)
            => new(false, errorMessage, kind);

        public static Result NotFound(string errorMessage)
            => new(false, errorMessage, ResultKind.NotFound);

        public static Result Validation(string errorMessage)
            => new(false, errorMessage, ResultKind.ValidationError);
    }

    public sealed record Result<T>(bool IsSuccess, T? Value, string? ErrorMessage = null, ResultKind Kind = ResultKind.Ok)
    {
        public static Result<T> Ok(T value) => new(true, value);

        public static Result<T> Fail(string errorMessage, ResultKind kind = ResultKind.Conflict)
            => new(false, default, errorMessage, kind);

        public static Result<T> NotFound(string errorMessage)
            => new(false, default, errorMessage, ResultKind.NotFound);
    }
}
