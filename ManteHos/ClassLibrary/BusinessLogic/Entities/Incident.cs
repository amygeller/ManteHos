using System;

namespace ManteHos.Entities
{
    public partial class Incident
    {
        public Incident()
        {
        }

        public Incident(string department,
                        string description,
                        DateTime reportDate,
                        Employee reporter)
        {
            this.Department = department;
            this.Description = description;
            this.ReportDate = reportDate;
            this.Status = Status.Created;
            this.RejectionReason = null;
            this.CostOfUsedParts = 0f;

            Reporter = reporter;
        }
    }
}
