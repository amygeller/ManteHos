using ManteHos.Persistence;
using ManteHos.Services;

namespace ManteHosServiceTests
{
    [TestClass]
    public sealed class Test1
    {
        IManteHosService service;
        [ClassInitialize()]
        public void ClassInitialize()
        {
            service = new ManteHosService(new EntityFrameworkDAL(new ManteHosDbContext()));
            service.DBInitialization();
            //creates open work order to operator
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
