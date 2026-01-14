using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using static Asandului_Oana_Maria_Lab4master.PricePredictionModel;

namespace Asandului_Oana_Maria_Lab4master.Models
{
    public class BatchPredictionViewModel
    {
        public IFormFile? File { get; set; }
        public List<ModelOutput>? Predictions { get; set; }
        public string? ErrorMessage { get; set; }
    }
}
