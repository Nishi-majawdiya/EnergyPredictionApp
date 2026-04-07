using EnergyPredictionApp.Models;
using Microsoft.ML;

namespace EnergyPredictionApp.Services
{
    public class MLService
    {
        private readonly MLContext _mlContext;
        private ITransformer _model;
        private string modelPath = Path.Combine(Directory.GetCurrentDirectory(), "MLModels", "model.zip");

        public MLService()
        {
            _mlContext = new MLContext();

            // ✅ Load model if exists
            if (File.Exists(modelPath))
            {
                _model = _mlContext.Model.Load(modelPath, out var schema);
            }
        }

        // 🔹 Train Model
        public void Train(string dataPath)
        {
            var data = _mlContext.Data.LoadFromTextFile<EnergyData>(
                dataPath, hasHeader: true, separatorChar: ',');

            var pipeline = _mlContext.Transforms.Concatenate(
                                "Features",
                                nameof(EnergyData.Temperature),
                                nameof(EnergyData.Hour),
                                nameof(EnergyData.DayOfWeek),
                                nameof(EnergyData.Appliances))
                            .Append(_mlContext.Regression.Trainers.Sdca(
                                labelColumnName: "EnergyConsumption"));

            _model = pipeline.Fit(data);

            _mlContext.Model.Save(_model, data.Schema, modelPath);
        }

        // 🔹 Predict
        public float Predict(EnergyInput input)
        {
            if (_model == null)
                throw new Exception("❌ Model not trained yet!");

            var engine = _mlContext.Model
                .CreatePredictionEngine<EnergyInput, EnergyPrediction>(_model);

            var result = engine.Predict(input);

            return result.Score;
        }
    }
}