using AutoMapper;
using ExtraApi.Application.Mediator.Queries.CommentQueries;
using ExtraApi.Application.Mediator.Results.CommentResults.QueryResults;
using ExtraApi.Contract.RepositoryInterfaces;
using ExtraApi.Domain.Entities;
using MediatR;

namespace ExtraApi.Application.Mediator.Handlers.Read.CommentHandlers
{
    public class GetCommentByIdQueryHandler : IRequestHandler<GetCommentByIdQuery, GetCommentByIdQueryResult>
    {
        private readonly ICommentRepository _repository;
        private readonly IMapper _mapper;

        public GetCommentByIdQueryHandler(ICommentRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<GetCommentByIdQueryResult> Handle(GetCommentByIdQuery request, CancellationToken cancellationToken)
        {
            Comment comment = await _repository.GetByIdAsync(request.Id);

            return _mapper.Map<GetCommentByIdQueryResult>(comment);
        }
    }
}
