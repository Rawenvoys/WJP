using Moq;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WJP.BLL.IServices;
using WJP.BLL.Services;
using WJP.Common.Enums;
using WJP.Common.ViewModels;
using WJP.DAL.ADO;
using WJP.DAL.IRepository;

namespace WJP.BLL.Tests.ServiceTests
{
    [TestFixture]
    public class PostServiceTest
    {
        private Mock<IPostRepository> _postRepository = null;
        private Mock<IUserRepository> _userRepository = null;
        private PostService postService = null;

        [SetUp]
        public void Setup()
        {
            _postRepository = new Mock<IPostRepository>();
            _userRepository = new Mock<IUserRepository>();
            postService = new PostService(_postRepository.Object, _userRepository.Object);
        }


        #region ResolveClassForCategory
        [Test]
        [TestCase(true, "")]
        [TestCase(false, "disabled")]
        public void ResolveClassForCategory_CorrectResolved(bool isEnabled, string expected)
        {
            //Arrange

            //Act
            var actual = postService.ResolveClassForCategory(isEnabled);

            //Assert
            Assert.AreEqual(expected, actual);
        } 
        #endregion

        [Test]
        public void GetLayoutContent_EuropeEnable()
        {
            //Arrange
            List<WJPPostDto> returned = new List<WJPPostDto>();
            returned.Add(new WJPPostDto() { PostType = PostType.Europe });

            LayoutViewModel expected = new LayoutViewModel()
            {
                IsMotivationEnable = false,
                IsPlansEnable = false,
                IsScoutingEnable = false,
                IsTripsEnable = true
            };

            _postRepository.Setup(p => p.GetAllEnabled()).Returns(returned);

            //Act
            var actual = postService.GetLayoutContent();

            //Assert
            Assert.AreEqual(expected.IsTripsEnable, actual.IsTripsEnable);
            Assert.AreEqual(expected.IsMotivationEnable, actual.IsMotivationEnable);
            Assert.AreEqual(expected.IsPlansEnable, actual.IsPlansEnable);
            Assert.AreEqual(expected.IsScoutingEnable, actual.IsScoutingEnable);
        }




    }
}
