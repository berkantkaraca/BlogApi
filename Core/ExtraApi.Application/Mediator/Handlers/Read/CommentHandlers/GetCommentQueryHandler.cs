using AutoMapper;
using ExtraApi.Application.Mediator.Queries.CommentQueries;
using ExtraApi.Application.Mediator.Results.CommentResults.QueryResults;
using ExtraApi.Contract.RepositoryInterfaces;
using ExtraApi.Domain.Entities;
using MediatR;

namespace ExtraApi.Application.Mediator.Handlers.Read.CommentHandlers
{
    public class GetCommentQueryHandler : IRequestHandler<GetCommentQuery, List<GetCommentQueryResult>>
    {
        private readonly ICommentRepository _repository;
        private readonly IMapper _mapper;

        public GetCommentQueryHandler(ICommentRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<List<GetCommentQueryResult>> Handle(GetCommentQuery request, CancellationToken cancellationToken)
        {
            List<Comment> comments = await _repository.GetAllAsync();

            return _mapper.Map<List<GetCommentQueryResult>>(comments);
        }
    }
}
