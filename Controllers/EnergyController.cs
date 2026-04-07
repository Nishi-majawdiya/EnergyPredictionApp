using EnergyPredictionApp.Data;
using EnergyPredictionApp.Models;
using Microsoft.AspNetCore.Mvc;
using EnergyPredictionApp.Services;

[ApiController]
[Route("api/[controller]")]
public class EnergyController : ControllerBase
{
    private readonly MLService _mlService;

    private string filePath = Path.Combine(Directory.GetCurrentDirectory(), "UploadedFiles", "energy-data.csv");

    public EnergyController(MLService mlService)
    {
        _mlService = mlService;
    }

    // 📤 Upload CSV
    [HttpPost("upload")]
    public async Task<IActionResult> UploadFile(IFormFile file, [FromServices] AppDbContext db)
    {
        if (file == null || file.Length == 0)
            return BadRequest("File not selected");

        // 🔥 CHECK: Data already exists?
        if (db.EnergyData.Any())
        {
            return BadRequest("⚠️ Data already exists! Duplicate upload not allowed.");
        }

        using (var reader = new StreamReader(file.OpenReadStream()))
        {
            string line;
            bool isHeader = true;

            while ((line = await reader.ReadLineAsync()) != null)
            {
                if (isHeader)
                {
                    isHeader = false;
                    continue;
                }

                var values = line.Split(',');

                var record = new EnergyRecord
                {
                    Temperature = float.Parse(values[0]),
                    Hour = float.Parse(values[1]),
                    DayOfWeek = float.Parse(values[2]),
                    Appliances = float.Parse(values[3]),
                    EnergyConsumption = float.Parse(values[4])
                };

                db.EnergyData.Add(record);
            }

            await db.SaveChangesAsync();
        }

        return Ok("✅ CSV uploaded successfully");
    }

    // 🧠 Train Model
    [HttpPost("train")]
    public IActionResult TrainModel()
    {
        _mlService.Train(filePath);
        return Ok("Model trained successfully ✅");
    }

    // 🔮 Predict
    [HttpPost("predict")]
    public IActionResult Predict([FromBody] EnergyInput input)
    {
        var result = _mlService.Predict(input);

        string suggestion = result > 3
            ? "Reduce appliance usage ⚡"
            : "Usage is optimal ✅";

        return Ok(new
        {
            PredictedUsage = result,
            Suggestion = suggestion
        });
    }
}