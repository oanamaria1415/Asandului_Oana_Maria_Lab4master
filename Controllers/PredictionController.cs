using Microsoft.AspNetCore.Mvc;
using Microsoft.ML;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Asandului_Oana_Maria_Lab4master.Models;
using Microsoft.EntityFrameworkCore;

using static Asandului_Oana_Maria_Lab4master.PricePredictionModel;
using Asandului_Oana_Maria_Lab4master.Data;
using Asandului_Oana_Maria_Lab4master.Models;

namespace Asandului_Oana_Maria_Lab4master.Controllers
{
    public class PredictionController : Controller
    {
        private readonly AppDbContext _context;

        // ✅ DI: injectăm contextul bazei de date
        public PredictionController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /Prediction/Price
        [HttpGet]
        public IActionResult Price()
        {
            return View(new ModelInput());
        }

        // POST: /Prediction/Price
        [HttpPost]
        public async Task<IActionResult> Price(ModelInput input)
        {
            // IMPORTANT: dacă sunt erori de validare, nu facem predicție
            if (!ModelState.IsValid)
                return View(input);

            // Load model + predict
            MLContext mlContext = new MLContext();
            var modelPath = Path.Combine(AppContext.BaseDirectory, "PricePredictionModel.mlnet");
            ITransformer mlModel = mlContext.Model.Load(modelPath, out _);

            var predEngine = mlContext.Model.CreatePredictionEngine<ModelInput, ModelOutput>(mlModel);
            var result = predEngine.Predict(input);

            ViewBag.Price = result.Score;

            // ✅ Salvăm în baza de date istoricul predicției
            var history = new PredictionHistory
            {
                PassengerCount = input.Passenger_count,
                TripTimeInSecs = input.Trip_time_in_secs,
                TripDistance = input.Trip_distance,
                PaymentType = input.Payment_type ?? string.Empty,
                PredictedPrice = result.Score,
                CreatedAt = DateTime.Now
            };

            _context.PredictionHistories.Add(history);
            await _context.SaveChangesAsync();

            return View(input);
        }

        // GET: /Prediction/History
        [HttpGet]
        public async Task<IActionResult> History()
        {
            var history = await _context.PredictionHistories
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            return View(history);
        }

        [HttpGet]
        public async Task<IActionResult> Dashboard(DateTime? fromDate, DateTime? toDate)
        {
            // ✅ Query de bază (pentru filtru)
            var query = _context.PredictionHistories.AsQueryable();

            if (fromDate.HasValue)
                query = query.Where(p => p.CreatedAt.Date >= fromDate.Value.Date);

            if (toDate.HasValue)
                query = query.Where(p => p.CreatedAt.Date <= toDate.Value.Date);

            // 1. Numărul total de predicții
            var totalPredictions = await query.CountAsync();

            // 2. Preț mediu per tip de plată + număr per tip
            var paymentTypeStats = await query
                .GroupBy(p => p.PaymentType)
                .Select(g => new PaymentTypeStat
                {
                    PaymentType = g.Key,
                    AveragePrice = g.Average(x => x.PredictedPrice),
                    Count = g.Count()
                })
                .ToListAsync();

            // 3. Distribuția prețurilor pe intervale (buckets)
            var allPredictions = await query
                .Select(p => p.PredictedPrice)
                .ToListAsync();

            var buckets = new List<PriceBucketStat>
    {
        new PriceBucketStat { Label = "0 - 10" },
        new PriceBucketStat { Label = "10 - 20" },
        new PriceBucketStat { Label = "20 - 30" },
        new PriceBucketStat { Label = "30 - 50" },
        new PriceBucketStat { Label = "> 50" }
    };

            foreach (var price in allPredictions)
            {
                if (price < 10) buckets[0].Count++;
                else if (price < 20) buckets[1].Count++;
                else if (price < 30) buckets[2].Count++;
                else if (price < 50) buckets[3].Count++;
                else buckets[4].Count++;
            }

            // 4. ViewModel
            var vm = new DashboardViewModel
            {
                TotalPredictions = totalPredictions,
                PaymentTypeStats = paymentTypeStats,
                PriceBuckets = buckets,
                FromDate = fromDate,
                ToDate = toDate
            };

            return View(vm);
        }

    }
}
