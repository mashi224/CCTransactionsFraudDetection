using CreditCardFraud_DetectionModel;
using Microsoft.ML;
using Microsoft.ML.Data;

namespace DetectionModel_Consumer
{
    internal class Program
    {
        static void Main()
        {
            // Setup hardcoded data for the model input
            FraudDetectionModel.ModelInput sampleData = new FraudDetectionModel.ModelInput()
            {
                TransactionId = 50033,
                TransactionAmount = 133.57F,
                HourOfDay = 18,
                MerchantCategory = "Dining",
                EntryMode = "Chip",
                Country = "US",
                IsInternational = 0,
                CardPresent = 1,
                DaysSinceLastTransaction = 1.7F,
                TransactionCount24h = 7,
                AvgAmount7d = 252.67F
            };

            Console.WriteLine("--- Prediction Input Data ---");
            Console.WriteLine($"TransactionId: {sampleData.TransactionId}");
            Console.WriteLine($"TransactionAmount: {sampleData.TransactionAmount}");
            Console.WriteLine($"HourOfDay: {sampleData.HourOfDay}");
            Console.WriteLine($"MerchantCategory: {sampleData.MerchantCategory}");
            Console.WriteLine($"EntryMode: {sampleData.EntryMode}");
            Console.WriteLine($"Country: {sampleData.Country}");
            Console.WriteLine($"IsInternational: {sampleData.IsInternational}");
            Console.WriteLine($"CardPresent: {sampleData.CardPresent}");
            Console.WriteLine($"DaysSinceLastTransaction: {sampleData.DaysSinceLastTransaction}");
            Console.WriteLine($"TransactionCount24h: {sampleData.TransactionCount24h}");
            Console.WriteLine($"AvgAmount7d: {sampleData.AvgAmount7d}");

            // Make the prediction
            var prediction = FraudDetectionModel.Predict(sampleData);

            // Print Output Results
            var finalResult = prediction.PredictedLabel == 1 ? "Fraud" : "Not Fraud";

            Console.WriteLine("\n--- Prediction Result ---");
            Console.WriteLine($"Predicted Label: {finalResult}");
            Console.WriteLine($"Probability Score: {prediction.Score[0]}");
        }
    }
}