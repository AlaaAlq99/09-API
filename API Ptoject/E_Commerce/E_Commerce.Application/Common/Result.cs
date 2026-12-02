

namespace E_Commerce.Application.Common
{
    public class Result
    {
        public bool IsSuccess { set; get; }
        public IReadOnlyList<Error>  Errors { set; get; }
        public Result(bool isSuccess, IReadOnlyList<Error> errors)
        {
            IsSuccess = isSuccess;
            Errors = errors;
        }

        public static Result Ok() => new(true, Array.Empty<Error>());
        public static Result Fail(Error error) => new(false, new[] {error});
        public static Result Fail(IReadOnlyList<Error> errors) => new(false, errors);

    }
    public class Result<TValue>: Result
    {
        private readonly TValue _value;

        public Result(TValue value) : base(true, Array.Empty<Error>())
        {
            _value = value;
        }
        public Result(Error error) : base(false, new[] {error})
        {
            _value = default!;
        }
        public Result(IReadOnlyList<Error> errors) : base(false, errors)
        {
            _value = default!;
        }

        public TValue data => IsSuccess ? _value : throw new InvalidOperationException("can not Access the value of Faild Result");

        public static Result<TValue> ok(TValue value) => new(value);
        public static Result<TValue> Fail(Error error) => new(error);
        public static Result<TValue> Fail(IReadOnlyList<Error> errors ) => new(errors);

        public static implicit operator Result<TValue>(TValue value) => ok(value);

    }
}
