using Microsoft.AspNetCore.Mvc;
using Microsoft.ML;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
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
    }
}
