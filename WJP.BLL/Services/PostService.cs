using EnumsNET;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using WJP.BLL.IServices;
using WJP.Common.Enums;
using WJP.Common.Helpers;
using WJP.Common.ViewModels;
using WJP.DAL.ADO;
using WJP.DAL.IRepository;
using WJP.DAL.Repository;

namespace WJP.BLL.Services
{
    public class PostService : IPostService
    {
        private IPostRepository _postRepository;
        private IUserRepository _userRepository;

        public PostService(IPostRepository postRepository, IUserRepository userRepository)
        {
            _postRepository = postRepository;
            _userRepository = userRepository;
        }

        public PostViewModel GetPost(string shortUrl)
        {
            try
            {
                var postDto = _postRepository.GetPost(shortUrl);
                if (postDto.IsDeleted)
                    return null;

                var authorDto = _userRepository.GetAuthor(postDto.WJPUserId);
                var fileContent = new FileService().GetFileContent(postDto.ContentPath);
                return new PostViewModel()
                {
                    Id = postDto.Id,
                    Title = postDto.Title.ToUpper(),
                    Content = fileContent,
                    CategoryName = postDto.PostType.AsString(EnumFormat.Description).ToUpper(),
                    Author = new PostAuthorViewModel()
                    {
                        Id = authorDto.Id,
                        Name = authorDto.DisplayName.ToUpper()
                    },
                    CreateDate = postDto.CreateDate.ToString("dd-MM-yyyy"),
                    ImageUrl = postDto.ImageURL
                };
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        public PostListViewModel GetPostList(PostType postType)
        {
            var postList = _postRepository.GetPostList(postType);
            PostListViewModel result = new PostListViewModel();
            var postViewModels = postList.Select(p => new PostViewModel()
            {
                Author = new PostAuthorViewModel()
                {
                    Id = p.AuthorId,
                    Name = p.AuthorName
                },
                CategoryName = p.PostType.AsString(EnumFormat.Description).ToUpper(),
                //LW: Should be fixed in GetMainPagePosts
                Content = $"{Regex.Replace(new FileService().GetFileContent(p.ContentPath), "<.*?>", string.Empty).Substring(0, 200)}...",
                //LW: Should be one way to get date format
                CreateDate = postType == PostType.Europe || postType == PostType.NorthAmerica ? p.CreateDate.ToString("d MMMM, HH:MM") : p.CreateDate.ToString("dd-MM-yyyy"),
                Title = p.Title,
                ShortURL = p.ShortURL,
                PostType = (int)postType,
                ImageUrl = p.ImageURL
            }).ToList();
            result.Posts = postViewModels;
            return result;
        }

        public PostManageListViewModel GetPostsToManage()
        {
            var postList = _postRepository.GetAll();
            PostManageListViewModel result = new PostManageListViewModel();
            var postManageViewModel = postList.Select(p => new PostManageViewModel()
            {
                Id = p.Id,
                Title = p.Title,
                CreateDate = p.CreateDate.ToString("yyyy-MM-dd HH:mm"),
                ShortURL = p.ShortURL,
                IsDeleted = p.IsDeleted,
                IsPreview = p.IsPreview
            }).ToList();
            result.Posts = postManageViewModel;
            return result;
        }

        public HomePageViewModel GetMainPagePosts()
        {
            try
            {
                string tripPostTypes = GetPostTypeForQuery(PostType.Europe, PostType.NorthAmerica);
                string otherPostTypes = GetPostTypeForQuery(PostType.Motivation, PostType.Scouting, PostType.Plans);

                var tripPosts = _postRepository.GetPostsByPostTypeArray(tripPostTypes, 3);
                var otherPosts = _postRepository.GetPostsByPostTypeArray(otherPostTypes, 9);
                HomePageViewModel vm = new HomePageViewModel();

                vm.TripPosts = tripPosts.Select(t => new TripPostViewModel()
                {
                    CategoryName = t.PostType.AsString(EnumFormat.Description).ToUpper(),
                    Content = Regex.Replace($"{new FileService().GetFileContent(t.ContentPath).Substring(0, 200)}...", "<.*?>", string.Empty),
                    //LW: Should be one way to get date format
                    CreateDate = t.CreateDate.ToString("d MMMM, HH:MM"),
                    Title = t.Title.ToUpper(),
                    ShortURL = t.ShortURL,
                    ImageUrl = t.ImageURL ?? string.Empty
                }).ToList();

                vm.OtherPosts = otherPosts.Select(o => new PostViewModel()
                {
                    Author = new PostAuthorViewModel(),
                    CategoryName = o.PostType.AsString(EnumFormat.Description).ToUpper(),
                    Content = Regex.Replace($"{new FileService().GetFileContent(o.ContentPath).Substring(0, 200)}...", "<.*?>", string.Empty),
                    CreateDate = o.CreateDate.ToString("dd-MM-yyyy"),
                    Title = o.Title,
                    ShortURL = o.ShortURL
                }).ToList();

                return vm;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public LayoutViewModel GetLayoutContent()
        {
            try
            {
                var posts = _postRepository.GetAllEnabled();
                var vm = new LayoutViewModel()
                {
                    IsTripsEnable = IsCategoryEnable(posts, PostType.Europe) || IsCategoryEnable(posts, PostType.NorthAmerica),
                    IsMotivationEnable = IsCategoryEnable(posts, PostType.Motivation),
                    IsScoutingEnable = IsCategoryEnable(posts, PostType.Scouting),
                    IsPlansEnable = IsCategoryEnable(posts, PostType.Plans)
                };
                return vm;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public string ResolveClassForCategory(bool isEnabled)
        {
            return !isEnabled ? "disabled" : string.Empty;
        }

        public void Publish(long id)
        {
            try
            {
                 _postRepository.Publish(id);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void Delete(long id)
        {
            try
            {
                _postRepository.SetIsDeleted(id, 1);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void Undelete(long id)
        {
            try
            {
                _postRepository.SetIsDeleted(id, 0);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #region PrivateMethods
        private bool IsCategoryEnable(List<WJPPostDto> posts, PostType postType)
        {
            try
            {
                return posts.Where(p => p.PostType == postType).Count() > 0;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private string GetPostTypeForQuery(params PostType[] postTypeList)
        {
            if (postTypeList.Length == 1)
                return GetIntEnumValueInStringFormat(postTypeList[0]);

            string result = string.Empty;
            for (int i = 0; i < postTypeList.Length; i++)
            {
                if (i == postTypeList.Length - 1)
                {
                    result += GetIntEnumValueInStringFormat(postTypeList[i]);
                }
                else
                    result += $"{GetIntEnumValueInStringFormat(postTypeList[i])},";
            }

            return result;
        }

        private string GetIntEnumValueInStringFormat(PostType postType)
        {
            return ((int)postType).ToString();
        }
        #endregion
    }
}
