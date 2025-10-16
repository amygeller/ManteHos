namespace ManteHos.Entities
{
    public partial class Master
    {
        public Master():base()
        {
        }

        public Master(string FullName,
                      string Id,
                      string Password)
            :base(FullName, Id, Password)
        {
        }
    }
}
