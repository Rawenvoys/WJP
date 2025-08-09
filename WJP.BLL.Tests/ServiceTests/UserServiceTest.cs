using Moq;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WJP.BLL.Services;
using WJP.Common.Consts;
using WJP.Common.ViewModels;
using WJP.DAL.ADO;
using WJP.DAL.IRepository;

namespace WJP.BLL.Tests.ServiceTests
{
    [TestFixture]
    public class UserServiceTest
    {
        private Mock<IUserRepository> _userRepository = null;
        private UserService userService = null;


        [SetUp]
        public void Setup()
        {
            _userRepository = new Mock<IUserRepository>();
            userService = new UserService(_userRepository.Object);
        }


        [Test]
        [TestCase("cos@wp.pl", "asd123")]
        public void Login_UserNotExist(string email, string password)
        {
            //Arrange
            _userRepository.Setup(u => u.GetUser(email)).Returns((WJPUserDto)null);
            LoginViewModel vm = new LoginViewModel()
            {
                Email = email,
                Password = password
            };

            //Act
            var loginResult = userService.Login(vm);


            //Assert
            Assert.AreEqual(ValidationMessage.LOGIN_FAILED, loginResult.ErrorMessage);
        }

    }
}
