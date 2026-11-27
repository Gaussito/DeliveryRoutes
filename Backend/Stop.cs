
namespace Backend
{
    /// <summary>
    /// Defines the available types of package actions.
    /// </summary>
    public enum StopKind
    {
        Pickup,
        Delivery
    }

    /// <summary>
    /// Represents a pickup or delivery action at a location.
    /// </summary>
    public readonly record struct Stop(
        string Location,
        StopKind Kind,
        int PackageId
    );
}
