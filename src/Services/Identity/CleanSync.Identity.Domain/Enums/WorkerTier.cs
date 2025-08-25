/// <summary>
/// Represents the skill level or experience tier of a worker,
/// such as Junior, MidLevel, or Senior.
/// 
/// Helps with pricing, job assignment, and customer quality preferences
/// when booking or reviewing workers.
/// </summary>


namespace CleanSync.Identity.Domain.Enums
{
    public enum WorkerTier
    {
        Junior = 1,
        Mid = 2,
        Senior = 3,
        Lead = 4
    }
}
