namespace ManteHos.Entities
{
    public partial class UsedPart
    {
        public UsedPart()
        {
        }

        public UsedPart(
                        int quantity,
                        Part part)
        {
            //this.Needed = needed;
            this.Quantity = quantity;

            Part = part;
        }
    }
}
