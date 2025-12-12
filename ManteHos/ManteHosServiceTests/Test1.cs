using ManteHos.Entities;
using ManteHos.Persistence;
using ManteHos.Services;
using static Microsoft.ApplicationInsights.MetricDimensionNames.TelemetryContext;

namespace ManteHosServiceTests
{
    [TestClass]
    public sealed class Test1
    {
        protected static IManteHosService service;
        public static TestContext TestContext { get; private set; }

        [ClassCleanup]
        public static void ClassCleanup()
        {
        }

        [ClassInitialize]
        public static void ClassInitialize(TestContext testContext)
        {
            TestContext = testContext;
            service = new ManteHosService(new EntityFrameworkDAL(new ManteHosDbContext()));
            service.DBInitialization();
        }

        [TestMethod]
        public void SampleTest()
        {
            Assert.AreEqual(1, 1);
        }

        [TestMethod]
        public void ValidLogIn()
        {
            string user = "e1";
            string password = "e1";
            service.Login(user, password);
            Employee logged = service.GetLoggedEmployee();
            Assert.IsNotNull(logged);
            Assert.AreEqual(user, logged.Id);
        }

        [TestMethod]
        [ExpectedException(typeof(ServiceException))]
        public void TestExceptionRaisedIncorrectUser()
        {
            service.Login("e1", "e1");
            service.GetOperatorOpenWorkOrders();
        }
    }
}
