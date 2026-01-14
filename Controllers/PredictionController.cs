using Microsoft.AspNetCore.Mvc;
using Microsoft.ML;
using System;
using System.IO;
using static Asandului_Oana_Maria_Lab4master.PricePredictionModel;

namespace Asandului_Oana_Maria_Lab4master.Controllers
{
    public class PredictionController : Controller
    {
        // GET: /Prediction/Price
        [HttpGet]
        public IActionResult Price()
        {
            // Trimitem un model gol ca să se poată completa formularul
            return View(new ModelInput());
        }

        // POST: /Prediction/Price
        [HttpPost]
        public IActionResult Price(ModelInput input)
        {
            MLContext mlContext = new MLContext();

            var modelPath = Path.Combine(
                AppContext.BaseDirectory,
                "PricePredictionModel.mlnet"
            );

            ITransformer mlModel = mlContext.Model.Load(modelPath, out _);

            var predEngine = mlContext.Model.CreatePredictionEngine<ModelInput, ModelOutput>(mlModel);

            ModelOutput result = predEngine.Predict(input);

            ViewBag.Price = result.Score;

            return View(input);
        }
    }
}
