#region Purpose
// Compiles the migration-page Nuru shape: using static Unit, and Unit.ValueTask in the expression.
#endregion

#region Design
// ValueTask in the Handle signature binds to System.Threading.Tasks.ValueTask. A bare ValueTask on
// the right-hand side is CS0229, so the completed value is qualified as Unit.ValueTask.
#endregion

using static TimeWarp.Mediator.Unit;

public sealed class NuruStyleUnitHandler : IRequestHandler<NuruStylePing, Unit>
{
  public ValueTask<Unit> Handle(NuruStylePing request, CancellationToken cancellationToken) =>
    Unit.ValueTask;
}
