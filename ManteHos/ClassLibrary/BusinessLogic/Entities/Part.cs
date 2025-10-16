using System.Collections.Generic;

namespace ManteHos.Entities
{
    public partial class Part
    {
        public Part()
        {
            UsedParts = new List<UsedPart>();
        }

        public Part(string code,
                    int currentQuantity,
                    string description,
                    int minimunQuantity,
                    string unitOfMeasure,
                    float unitPrice) : this()
        {
            this.Code = code;
            this.CurrentQuantity = currentQuantity;
            this.Description = description;
            this.MinimunQuantity = minimunQuantity;
            this.UnitOfMeasure = unitOfMeasure;
            this.UnitPrice = unitPrice;
        }
    }
}
