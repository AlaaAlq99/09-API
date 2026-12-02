

namespace E_Commerce.Application.Common
{
    public record Error(string code, string Description, ErrorType errorType)
    {
        public static Error Failure(string code = "Generl.Failure", string Description = "Generl Failure Occured") =>
            new Error(code, Description, ErrorType.Failure);
        public static Error Validation(string code = "Generl.Validation", string Description = "Generl Validation Occured") =>
            new Error(code, Description, ErrorType.Validation);
        public static Error NotFound(string code = "Generl.NotFound", string Description = "Resource NotFound ") =>
            new Error(code, Description, ErrorType.NotFound);
        public static Error Confilct(string code = "Generl.Confilct", string Description = "Generl Confilct Occured") =>
            new Error(code, Description, ErrorType.Confilct);
        public static Error UnAuthorized(string code = "Generl.UnAuthorized", string Description = "Acess Denied") =>
            new Error(code, Description, ErrorType.UnAuthorized);
        public static Error Forbidden(string code = "Generl.Forbidden", string Description = "This Operation is Forbidden ") =>
            new Error(code, Description, ErrorType.Forbidden);
        public static Error InvalidCredentila(string code = "Generl.InvalidCredentila", string Description = "Generl InvalidCredentila Occured") =>
            new Error(code, Description, ErrorType.InvalidCredentila);
    }
    public enum ErrorType
    {
        Failure =0,
        Validation = 1,
        NotFound = 2,
        Confilct = 3,
        UnAuthorized =4,
        Forbidden = 5,
        InvalidCredentila=6

    }
}
