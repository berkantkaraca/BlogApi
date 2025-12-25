using AutoMapper;
using ExtraApi.Application.Mediator.Commands.CategoryCommands;
using ExtraApi.Application.Mediator.Commands.CommentCommands;
using ExtraApi.Application.Mediator.Commands.PostCategoryCommands;
using ExtraApi.Application.Mediator.Commands.PostCommands;
using ExtraApi.Application.Mediator.Commands.PostTagCommands;
using ExtraApi.Application.Mediator.Commands.TagCommands;
using ExtraApi.Application.Mediator.Results.CategoryResults.CommandResults;
using ExtraApi.Application.Mediator.Results.CategoryResults.QueryResults;
using ExtraApi.Application.Mediator.Results.CommentResults.CommandResults;
using ExtraApi.Application.Mediator.Results.CommentResults.QueryResults;
using ExtraApi.Application.Mediator.Results.PostCategoryResults.CommandResults;
using ExtraApi.Application.Mediator.Results.PostCategoryResults.QueryResults;
using ExtraApi.Application.Mediator.Results.PostResults.CommandResults;
using ExtraApi.Application.Mediator.Results.PostResults.QueryResults;
using ExtraApi.Application.Mediator.Results.PostTagResults.CommandResults;
using ExtraApi.Application.Mediator.Results.PostTagResults.QueryResults;
using ExtraApi.Application.Mediator.Results.TagResults.CommandResults;
using ExtraApi.Application.Mediator.Results.TagResults.QueryResults;
using ExtraApi.Domain.Entities;
using ExtraApi.Validators.RequestModels.Categories;
using ExtraApi.Validators.RequestModels.Comments;
using ExtraApi.Validators.RequestModels.PostCategories;
using ExtraApi.Validators.RequestModels.Posts;
using ExtraApi.Validators.RequestModels.PostTags;
using ExtraApi.Validators.RequestModels.Tags;

namespace ExtraApi.Application.MappingProfiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            //Category - RequestModel -> Command
            CreateMap<CreateCategoryRequestModel, CreateCategoryCommand>();
            CreateMap<UpdateCategoryRequestModel, UpdateCategoryCommand>();
            //Category - Command -> Entity
            CreateMap<CreateCategoryCommand, Category>();
            CreateMap<UpdateCategoryCommand, Category>();
            //Category - Entity -> Result
            CreateMap<Category, GetCategoryCommandResult>();
            CreateMap<Category, GetCategoryQueryResult>();
            CreateMap<Category, GetCategoryByIdQueryResult>();

            //Post - RequestModel -> Command
            CreateMap<CreatePostRequestModel, CreatePostCommands>();
            CreateMap<UpdatePostRequestModel, UpdatePostCommands>();
            //Post - Command -> Entity
            CreateMap<CreatePostCommands, Post>();
            CreateMap<UpdatePostCommands, Post>();
            //Post - Entity -> Result
            CreateMap<Post, GetPostCommandResult>();
            CreateMap<Post, GetPostQueryResult>();
            CreateMap<Post, GetPostByIdQueryResult>();

            //Comment - RequestModel -> Command
            CreateMap<CreateCommentRequestModel, CreateCommentCommand>();
            CreateMap<UpdateCommentRequestModel, UpdateCommentCommand>();
            //Comment - Command -> Entity
            CreateMap<CreateCommentCommand, Comment>();
            CreateMap<UpdateCommentCommand, Comment>();
            //Comment - Entity -> Result
            CreateMap<Comment, GetCommentCommandResult>();
            CreateMap<Comment, GetCommentQueryResult>();
            CreateMap<Comment, GetCommentByIdQueryResult>();

            //Tag - RequestModel -> Command
            CreateMap<CreateTagRequestModel, CreateTagCommand>();
            CreateMap<UpdateTagRequestModel, UpdateTagCommand>();
            //Tag - Command -> Entity
            CreateMap<CreateTagCommand, Tag>();
            CreateMap<UpdateTagCommand, Tag>();
            //Tag - Entity -> Result
            CreateMap<Tag, GetTagCommandResult>();
            CreateMap<Tag, GetTagQueryResult>();
            CreateMap<Tag, GetTagByIdQueryResult>();

            //PostCategory - RequestModel -> Command
            CreateMap<CreatePostCategoryRequestModel, CreatePostCategoryCommand>();
            CreateMap<UpdatePostCategoryRequestModel, UpdatePostCategoryCommand>();
            //PostCategory - Command -> Entity
            CreateMap<CreatePostCategoryCommand, PostCategory>();
            CreateMap<UpdatePostCategoryCommand, PostCategory>();
            //PostCategory - Entity -> Result
            CreateMap<PostCategory, GetPostCategoryCommandResult>();
            CreateMap<PostCategory, GetPostCategoryQueryResult>();
            CreateMap<PostCategory, GetPostCategoryByIdQueryResult>();

            //PostTag - RequestModel -> Command
            CreateMap<CreatePostTagRequestModel, CreatePostTagCommand>();
            CreateMap<UpdatePostTagRequestModel, UpdatePostTagCommand>();
            //PostTag - Command -> Entity
            CreateMap<CreatePostTagCommand, PostTag>();
            CreateMap<UpdatePostTagCommand, PostTag>();
            //PostTag - Entity -> Result
            CreateMap<PostTag, GetPostTagCommandResult>();
            CreateMap<PostTag, GetPostTagQueryResult>();
            CreateMap<PostTag, GetPostTagByIdQueryResult>();
        }
    }
}
