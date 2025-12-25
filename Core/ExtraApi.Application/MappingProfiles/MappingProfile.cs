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

namespace ExtraApi.Application.MappingProfiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            //Category
            CreateMap<CreateCategoryCommand, Category>();
            CreateMap<UpdateCategoryCommand, Category>();
            CreateMap<Category, GetCategoryCommandResult>();
            CreateMap<Category, GetCategoryQueryResult>();
            CreateMap<Category, GetCategoryByIdQueryResult>();

            //Post
            CreateMap<CreatePostCommands, Post>();
            CreateMap<UpdatePostCommands, Post>();
            CreateMap<Post, GetPostCommandResult>();
            CreateMap<Post, GetPostQueryResult>();
            CreateMap<Post, GetPostByIdQueryResult>();

            //Comment
            CreateMap<CreateCommentCommand, Comment>();
            CreateMap<UpdateCommentCommand, Comment>();
            CreateMap<Comment, GetCommentCommandResult>();
            CreateMap<Comment, GetCommentQueryResult>();
            CreateMap<Comment, GetCommentByIdQueryResult>();

            //Tag
            CreateMap<CreateTagCommand, Tag>();
            CreateMap<UpdateTagCommand, Tag>();
            CreateMap<Tag, GetTagCommandResult>();
            CreateMap<Tag, GetTagQueryResult>();
            CreateMap<Tag, GetTagByIdQueryResult>();

            //PostCategory
            CreateMap<CreatePostCategoryCommand, PostCategory>();
            CreateMap<UpdatePostCategoryCommand, PostCategory>();
            CreateMap<PostCategory, GetPostCategoryCommandResult>();
            CreateMap<PostCategory, GetPostCategoryQueryResult>();
            CreateMap<PostCategory, GetPostCategoryByIdQueryResult>();

            //PostTag
            CreateMap<CreatePostTagCommand, PostTag>();
            CreateMap<UpdatePostTagCommand, PostTag>();
            CreateMap<PostTag, GetPostTagCommandResult>();
            CreateMap<PostTag, GetPostTagQueryResult>();
            CreateMap<PostTag, GetPostTagByIdQueryResult>();
        }
    }
}
