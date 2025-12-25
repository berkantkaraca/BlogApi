using AutoMapper;
using ExtraApi.Application.Mediator.Commands.PostTagCommands;
using ExtraApi.Application.Mediator.Results.PostTagResults.CommandResults;
using ExtraApi.Contract.RepositoryInterfaces;
using ExtraApi.Domain.Entities;
using MediatR;

namespace ExtraApi.Application.Mediator.Handlers.Modify.PostTagHandlers
{
    public class UpdatePostTagCommandHandler : IRequestHandler<UpdatePostTagCommand, GetPostTagCommandResult>
    {
        private readonly IPostTagRepository _repository;
        private readonly IMapper _mapper;

        public UpdatePostTagCommandHandler(IPostTagRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<GetPostTagCommandResult> Handle(UpdatePostTagCommand request, CancellationToken cancellationToken)
        {
            PostTag postTag = await _repository.GetByIdAsync(request.Id);

            if (postTag == null)
                return null;

            _mapper.Map(request, postTag);

            postTag.UpdatedDate = DateTime.Now;
            postTag.Status = Domain.Enums.DataStatus.Updated;
            await _repository.SaveChangesAsync();

            return _mapper.Map<GetPostTagCommandResult>(postTag);
        }
    }
}
