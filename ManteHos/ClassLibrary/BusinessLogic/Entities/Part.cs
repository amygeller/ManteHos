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
                    int currentQuanity,
                    string description,
                    int minimumQuantity,
                    string unitOfMeasure,
                    float unitPrice) : this()
        {
            this.Code = code;
            this.CurrentQuanity = currentQuanity;
            this.Description = description;
            this.MinimumQuantity = minimumQuantity;
            this.UnitOfMeasure = unitOfMeasure;
            this.UnitPrice = unitPrice;
        }
    }
}
