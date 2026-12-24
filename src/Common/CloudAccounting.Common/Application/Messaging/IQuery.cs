using CloudAccounting.Common.Domain;
using MediatR;

namespace CloudAccounting.Common.Application.Messaging;

public interface IQuery<TResponse> : IRequest<Result<TResponse>>;
