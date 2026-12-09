using System.ComponentModel.DataAnnotations;

namespace SalonBooking.ViewModels;

public class ReportViewModel
{
    [DataType(DataType.Date)]
    [Display(Name = "От дата")]
    public DateTime From { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "До дата")]
    public DateTime To { get; set; }

    public decimal Turnover { get; set; }
    public int ConfirmedCount { get; set; }
    public int PendingCount {  get; set; }

    public List<ServiceStatRow> TopServices { get; set; } = new();

    public class ServiceStatRow
    {
        public string ServiceName { get; set; } = string.Empty;
        public int ConfirmedCount { get; set; }
        public int PendingCount { get; set; }
        public int TotalCount => ConfirmedCount + PendingCount;
        public decimal Revenue { get; set; }
    }
}