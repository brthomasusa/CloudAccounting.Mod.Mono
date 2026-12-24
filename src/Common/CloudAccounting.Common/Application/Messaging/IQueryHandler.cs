using CloudAccounting.Common.Domain;
using MediatR;

namespace CloudAccounting.Common.Application.Messaging;

public interface IQueryHandler<in TQuery, TResponse> : IRequestHandler<TQuery, Result<TResponse>>
    where TQuery : IQuery<TResponse>;
