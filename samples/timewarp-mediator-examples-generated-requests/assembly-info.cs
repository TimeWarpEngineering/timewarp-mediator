#region Purpose
// Marks the sample as a mediator host and weaves the trace behavior.
#endregion

[assembly: MediatorAssembly]
[assembly: MediatorBehavior(typeof(TraceBehavior<,>))]
