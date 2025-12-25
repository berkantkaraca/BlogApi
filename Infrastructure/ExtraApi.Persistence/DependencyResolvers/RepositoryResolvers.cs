using ExtraApi.Contract.RepositoryInterfaces;
using ExtraApi.Persistence.RepositoryConcretes;
using Microsoft.Extensions.DependencyInjection;

namespace ExtraApi.Persistence.DependencyResolvers
{
    public static class RepositoryResolvers
    {
        public static void AddRepositoryServices(this IServiceCollection services)
        {
            services.AddScoped<ICategoryRepository, CategoryRepository>();
            services.AddScoped<ICommentRepository, CommentRepository>();
            services.AddScoped<IPostCategoryRepository, PostCategoryRepository>();
            services.AddScoped<IPostRepository, PostRepository>();
            services.AddScoped<IPostTagRepository, PostTagRepository>();
            services.AddScoped<ITagRepository, TagRepository>();
        }
    }
}
