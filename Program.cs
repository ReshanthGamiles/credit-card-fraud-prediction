using FraudDetectionMLNet.ML;
using Microsoft.Extensions.ML;

var builder = WebApplication.CreateBuilder(args);

// ✅ Set custom port (avoid 5000 conflict)
builder.WebHost.UseUrls("http://localhost:5050");

// Add services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Model path
var modelPath = Path.Combine(Environment.CurrentDirectory, "ML", "FraudModel.zip");

// Train model if not exists
if (!File.Exists(modelPath))
{
    Console.WriteLine("Training ML model...");
    ModelTrainer.TrainAndSaveModel();
    Console.WriteLine("Model training completed.");
}

// Register ML.NET Prediction Engine Pool
builder.Services.AddPredictionEnginePool<ModelInput, ModelOutput>()
    .FromFile(
        modelName: "FraudModel",
        filePath: modelPath,
        watchForChanges: true);

var app = builder.Build();

// ✅ Enable Swagger ALWAYS
app.UseSwagger();
app.UseSwaggerUI();

// Middleware
app.UseAuthorization();
app.MapControllers();

app.Run();