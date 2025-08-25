using System;

namespace CleanSync.Booking.Domain.ValueObjects
{
    /// <summary>
    /// Represents the result of a machine learning forecast, such as demand level or pricing adjustment.
    /// </summary>
    public  struct ForecastResult : IEquatable<ForecastResult>
    {
        public decimal PredictedValue { get; }
        public double Confidence { get; }
        public DateTime ForecastedFor { get; }
        public string? ModelVersion { get; }
        public string DemandLevel { get; set; } = "Normal";

        public ForecastResult(decimal predictedValue, double confidence, DateTime forecastedFor, string? modelVersion = null)
        {
            if (confidence < 0.0 || confidence > 1.0)
                throw new ArgumentOutOfRangeException(nameof(confidence), "Confidence must be between 0.0 and 1.0");

            PredictedValue = predictedValue;
            Confidence = confidence;
            ForecastedFor = forecastedFor;
            ModelVersion = modelVersion;
        }

        public override string ToString()
        {
            return $"Forecast: {PredictedValue} (Confidence: {Confidence * 100}%) on {ForecastedFor:u}";
        }

        public bool Equals(ForecastResult other)
        {
            return PredictedValue == other.PredictedValue &&
                   Confidence == other.Confidence &&
                   ForecastedFor == other.ForecastedFor &&
                   ModelVersion == other.ModelVersion;
        }

        public override bool Equals(object? obj) => obj is ForecastResult other && Equals(other);
        public override int GetHashCode() => HashCode.Combine(PredictedValue, Confidence, ForecastedFor, ModelVersion);

        public static bool operator ==(ForecastResult left, ForecastResult right) => left.Equals(right);
        public static bool operator !=(ForecastResult left, ForecastResult right) => !left.Equals(right);
    }
}
