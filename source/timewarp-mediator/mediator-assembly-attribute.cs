#region Purpose
// Opt-in linker membership so multi-project solutions do not cross-link handlers by accident.
#endregion

#region Design
// The generator always includes its host. Referenced assemblies need this attribute.
// Only the analyzer reads the TimeWarpMediatorAssembly MSBuild property.
#endregion

namespace TimeWarp.Mediator;

[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = false, Inherited = false)]
public sealed class MediatorAssemblyAttribute : Attribute
{
}