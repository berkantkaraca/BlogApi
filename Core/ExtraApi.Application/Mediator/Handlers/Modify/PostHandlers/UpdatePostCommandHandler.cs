using AutoMapper;
using ExtraApi.Application.Mediator.Commands.PostCommands;
using ExtraApi.Application.Mediator.Results.PostResults.CommandResults;
using ExtraApi.Contract.RepositoryInterfaces;
using ExtraApi.Domain.Entities;
using MediatR;

namespace ExtraApi.Application.Mediator.Handlers.Modify.PostHandlers
{
    public class UpdatePostCommandHandler : IRequestHandler<UpdatePostCommands, GetPostCommandResult>
    {
        private readonly IPostRepository _repository;
        private readonly IMapper _mapper;

        public UpdatePostCommandHandler(IPostRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<GetPostCommandResult> Handle(UpdatePostCommands request, CancellationToken cancellationToken)
        {
            Post post = await _repository.GetByIdAsync(request.Id);

            if (post == null)
                return null;

            _mapper.Map(request, post);

            post.UpdatedDate = DateTime.Now;
            post.Status = Domain.Enums.DataStatus.Updated;
            await _repository.SaveChangesAsync();

            return _mapper.Map<GetPostCommandResult>(post);
        }
    }
}
