using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace GymManagementSystem.BLL.Common
{
    public class Result<T>
    {
        public bool Success { get; init; }
        public string? Error { get; init; }
        public ResultType ResultType { get; init; }
        public T? Data { get; init; }

        private Result(bool success, string? error, ResultType resultType, T data)
        {
            Success = success;
            Error = error;
            ResultType = resultType;
            Data = data;
        }

        public static Result<T> OK(T Data)
        {
            return new Result<T>(true, null, ResultType.Ok, Data);
        }

        public static Result<T> ValidationFailed(string ErrorMessage) 
        {
            return new Result<T> (false, ErrorMessage, ResultType.ValidationFailed, default);
        }

        public static Result<T> NotFound(string ErrorMessage)
        {
            return new Result<T>(false, ErrorMessage, ResultType.NotFound, default);
        }

        public static Result<T> Conflict(string ErrorMessage)
        {
            return new Result<T>(false, ErrorMessage, ResultType.Conflict, default);
        }

        public static Result<T> Forbidden(string ErrorMessage)
        {
            return new Result<T>(false, ErrorMessage, ResultType.Forbidden, default);
        }

        public static Result<T> Failed(string Message)
        {
            return new Result<T> (false, Message, ResultType.Failed, default);
        }
    }

    public class Result
    {
        public bool Success { get; init; }

        public string? Error { get; init; }

        public ResultType ResultType { get; init; }

        private Result (bool success, string? error, ResultType resultTypeR)
        {
            Success = success;
            Error = error;
            ResultType = resultTypeR;
        }

        public static Result OK()
        {
            return new Result(true, null, ResultType.Ok);
        }

        public static Result ValidationFailed(string Message)
        {
            return new Result(false, Message, ResultType.ValidationFailed);
        }

        public static Result Failed(string Message)
        {
            return new Result(false, Message, ResultType.Failed);
        }

        public static Result Conflict(string Message)
        {
            return new Result(false, Message, ResultType.Conflict);
        }

        public static Result Forbidden(string ErrorMessage)
        {
            return new Result(false, ErrorMessage, ResultType.Forbidden);
        }

        public static Result NotFound(string ErrorMessage)
        {
            return new Result(false, ErrorMessage, ResultType.NotFound);
        }
    }
}
