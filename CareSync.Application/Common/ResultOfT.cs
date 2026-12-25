using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CareSync.Application.Common
{
    namespace CareSync.Application.Common
    {
        namespace CareSync.Application.Common
        {
            public class Result<T> : Result
            {
                public T? Data { get; }
                private Result(bool isSuccess, T? data, string? error, ErrorType errorType): base(isSuccess, error, errorType)
                {
                    Data = data;
                }
                public static Result<T> Success(T data)=> new Result<T>(true, data, null, ErrorType.None);

                public new static Result<T> Failure(string error, ErrorType errorType)=> new Result<T>(false, default, error, errorType);
            }
        }
    }
}
