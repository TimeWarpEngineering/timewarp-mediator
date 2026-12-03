#region Purpose
// Names HandlerCache slots for request handlers and for notification handlers.
#endregion

#region Design
// Request-handler properties stay MemberNames.For so LiveCache() matches Send.
// Notification handlers are not in MemberNames: a shared sanitized name would suffix Dispatch_*.
// Their cache properties are suffixed when that sanitized name is already a member.
// Slots exist only for a dispatcher that already caches an unchained request handler.
#endregion

namespace TimeWarp.Mediator.Generators;

internal static partial class MediatorEmitter
{
  private static Dictionary<TypeModel, string>? NotificationCacheProperties(
      MemberNames names,
      List<EmissionRequest> requests,
      List<EmissionNotification> notifications)
  {
    if (!HasUnchainedRequest(requests) || !HasNotificationHandlers(notifications))
    {
      return null;
    }

    Dictionary<TypeModel, string> properties = new(TypeModelKeyComparer.Instance);
    foreach ((TypeModel handler, string property, string _) in CacheSlots(names, requests, notifications))
    {
      properties[handler] = property;
    }

    return properties;
  }

  private static bool HasNotificationHandlers(List<EmissionNotification> notifications)
  {
    foreach (EmissionNotification notification in notifications)
    {
      if (notification.HandlerTypes.Length > 0)
      {
        return true;
      }
    }

    return false;
  }

  private static List<(TypeModel Handler, string Property, string Field)> CacheSlots(
      MemberNames names,
      List<EmissionRequest> requests,
      List<EmissionNotification> notifications)
  {
    List<TypeModel> requestHandlers = new();
    List<TypeModel> notificationHandlers = new();
    HashSet<TypeModel> seen = new(TypeModelKeyComparer.Instance);
    foreach (EmissionRequest request in requests)
    {
      if (request.ClosedBehaviors.Length == 0 && seen.Add(request.HandlerType))
      {
        requestHandlers.Add(request.HandlerType);
      }
    }

    foreach (EmissionNotification notification in notifications)
    {
      foreach (TypeModel handler in notification.HandlerTypes)
      {
        if (seen.Add(handler))
        {
          notificationHandlers.Add(handler);
        }
      }
    }

    List<(TypeModel Handler, string Property, string Field)> slots = HandlerSlots(names, requestHandlers);
    HashSet<string> taken = new(StringComparer.Ordinal);
    foreach ((TypeModel Handler, string Property, string Field) slot in slots)
    {
      taken.Add(slot.Property);
      taken.Add(slot.Field);
    }

    foreach (TypeModel handler in notificationHandlers)
    {
      string stem = names.For(handler);
      string property = stem;
      int suffix = 2;
      while (!taken.Add(property))
      {
        property = stem + suffix;
        suffix++;
      }

      string field = property + "Cache";
      int fieldSuffix = 2;
      while (!taken.Add(field))
      {
        field = property + "Cache" + fieldSuffix;
        fieldSuffix++;
      }

      slots.Add((handler, property, field));
    }

    return slots;
  }

  // Property names come from MemberNames. The backing field appends "Cache" and, if that
  // identifier is already a property name, a numeric suffix. Two members of this class cannot share a name.
  private static List<(TypeModel Handler, string Property, string Field)> HandlerSlots(
      MemberNames names,
      List<TypeModel> handlers)
  {
    HashSet<string> taken = new(StringComparer.Ordinal);
    foreach (TypeModel handler in handlers)
    {
      taken.Add(names.For(handler));
    }

    List<(TypeModel Handler, string Property, string Field)> slots = new();
    foreach (TypeModel handler in handlers)
    {
      string property = names.For(handler);
      string field = property + "Cache";
      int suffix = 2;
      while (!taken.Add(field))
      {
        field = property + "Cache" + suffix;
        suffix++;
      }

      slots.Add((handler, property, field));
    }

    return slots;
  }
}
