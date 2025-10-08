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
                        Priority priority,
                        DateTime reportDate,
                        Employee reporter)
        {
            this.Department = department;
            this.Description = description;
            this.Priority = priority;
            this.ReportDate = reportDate;
            this.Status = Status.Created;
            this.RejectionReason = null;
            this.CostOfUsedParts = 0f;

            Reporter = reporter;
        }
    }
}
