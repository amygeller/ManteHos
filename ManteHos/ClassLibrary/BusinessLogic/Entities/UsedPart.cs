namespace ManteHos.Entities
{
    public partial class UsedPart
    {
        public UsedPart()
        {
        }

        public UsedPart(bool needed,
                        int quantity,
                        Part part)
        {
            this.Needed = needed;
            this.Quantity = quantity;

            Part = part;
        }
    }
}
