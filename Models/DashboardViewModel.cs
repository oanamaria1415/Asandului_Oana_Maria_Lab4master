using System;
using System.Collections.Generic;

namespace Asandului_Oana_Maria_Lab4master.Models
{
    public class DashboardViewModel
    {
        public int TotalPredictions { get; set; }
        public List<PaymentTypeStat> PaymentTypeStats { get; set; } = new();
        public List<PriceBucketStat> PriceBuckets { get; set; } = new();

        // ✅ pentru filtrare (sarcina laborator)
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }

    public class PaymentTypeStat
    {
        public string PaymentType { get; set; } = string.Empty;
        public double AveragePrice { get; set; }
        public int Count { get; set; }
    }

    public class PriceBucketStat
    {
        public string Label { get; set; } = string.Empty; // ex. "0 - 10"
        public int Count { get; set; }
    }
}
