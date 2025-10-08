namespace ManteHos.Entities
{
    public partial class Master
    {
        public Master():base()
        {
        }

        public Master(string FullName,
                      string Id,
                      string Password,
                      Area area)
            :base(FullName, Id, Password)
        {
            Area = area;
        }
    }
}
