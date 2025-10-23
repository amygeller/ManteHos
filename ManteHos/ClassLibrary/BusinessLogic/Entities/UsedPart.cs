namespace ManteHos.Entities
{
    public partial class UsedPart
    {
        public UsedPart()
        {
        }

        public UsedPart(int quantity,
                        Part part)
        {
            if (part.CurrentQuantity - quantity > part.MinimunQuantity)
            {
                this.Needed = false;
                part.CurrentQuantity = part.CurrentQuantity - quantity;
            }
            else
            {
                this.Needed = true;
            }



            this.Quantity = quantity;

            Part = part;
        }
    }
}
