#region Purpose
// Give each request in the many-requests row a closed handler with identical cost.
#endregion

namespace MediatorBenchmarks;

public abstract class ConstantHandler<TRequest> : IRequestHandler<TRequest, int>
  where TRequest : IRequest<int>
{
  public ValueTask<int> Handle(TRequest request, CancellationToken cancellationToken)
  {
    return ValueTask.FromResult(1);
  }
}

[MediatorScope(typeof(ManyRequests))]
public sealed class Request001Handler : ConstantHandler<Request001>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request002Handler : ConstantHandler<Request002>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request003Handler : ConstantHandler<Request003>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request004Handler : ConstantHandler<Request004>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request005Handler : ConstantHandler<Request005>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request006Handler : ConstantHandler<Request006>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request007Handler : ConstantHandler<Request007>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request008Handler : ConstantHandler<Request008>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request009Handler : ConstantHandler<Request009>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request010Handler : ConstantHandler<Request010>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request011Handler : ConstantHandler<Request011>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request012Handler : ConstantHandler<Request012>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request013Handler : ConstantHandler<Request013>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request014Handler : ConstantHandler<Request014>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request015Handler : ConstantHandler<Request015>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request016Handler : ConstantHandler<Request016>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request017Handler : ConstantHandler<Request017>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request018Handler : ConstantHandler<Request018>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request019Handler : ConstantHandler<Request019>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request020Handler : ConstantHandler<Request020>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request021Handler : ConstantHandler<Request021>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request022Handler : ConstantHandler<Request022>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request023Handler : ConstantHandler<Request023>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request024Handler : ConstantHandler<Request024>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request025Handler : ConstantHandler<Request025>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request026Handler : ConstantHandler<Request026>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request027Handler : ConstantHandler<Request027>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request028Handler : ConstantHandler<Request028>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request029Handler : ConstantHandler<Request029>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request030Handler : ConstantHandler<Request030>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request031Handler : ConstantHandler<Request031>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request032Handler : ConstantHandler<Request032>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request033Handler : ConstantHandler<Request033>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request034Handler : ConstantHandler<Request034>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request035Handler : ConstantHandler<Request035>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request036Handler : ConstantHandler<Request036>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request037Handler : ConstantHandler<Request037>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request038Handler : ConstantHandler<Request038>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request039Handler : ConstantHandler<Request039>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request040Handler : ConstantHandler<Request040>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request041Handler : ConstantHandler<Request041>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request042Handler : ConstantHandler<Request042>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request043Handler : ConstantHandler<Request043>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request044Handler : ConstantHandler<Request044>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request045Handler : ConstantHandler<Request045>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request046Handler : ConstantHandler<Request046>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request047Handler : ConstantHandler<Request047>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request048Handler : ConstantHandler<Request048>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request049Handler : ConstantHandler<Request049>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request050Handler : ConstantHandler<Request050>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request051Handler : ConstantHandler<Request051>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request052Handler : ConstantHandler<Request052>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request053Handler : ConstantHandler<Request053>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request054Handler : ConstantHandler<Request054>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request055Handler : ConstantHandler<Request055>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request056Handler : ConstantHandler<Request056>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request057Handler : ConstantHandler<Request057>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request058Handler : ConstantHandler<Request058>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request059Handler : ConstantHandler<Request059>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request060Handler : ConstantHandler<Request060>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request061Handler : ConstantHandler<Request061>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request062Handler : ConstantHandler<Request062>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request063Handler : ConstantHandler<Request063>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request064Handler : ConstantHandler<Request064>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request065Handler : ConstantHandler<Request065>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request066Handler : ConstantHandler<Request066>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request067Handler : ConstantHandler<Request067>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request068Handler : ConstantHandler<Request068>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request069Handler : ConstantHandler<Request069>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request070Handler : ConstantHandler<Request070>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request071Handler : ConstantHandler<Request071>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request072Handler : ConstantHandler<Request072>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request073Handler : ConstantHandler<Request073>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request074Handler : ConstantHandler<Request074>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request075Handler : ConstantHandler<Request075>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request076Handler : ConstantHandler<Request076>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request077Handler : ConstantHandler<Request077>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request078Handler : ConstantHandler<Request078>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request079Handler : ConstantHandler<Request079>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request080Handler : ConstantHandler<Request080>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request081Handler : ConstantHandler<Request081>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request082Handler : ConstantHandler<Request082>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request083Handler : ConstantHandler<Request083>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request084Handler : ConstantHandler<Request084>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request085Handler : ConstantHandler<Request085>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request086Handler : ConstantHandler<Request086>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request087Handler : ConstantHandler<Request087>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request088Handler : ConstantHandler<Request088>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request089Handler : ConstantHandler<Request089>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request090Handler : ConstantHandler<Request090>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request091Handler : ConstantHandler<Request091>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request092Handler : ConstantHandler<Request092>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request093Handler : ConstantHandler<Request093>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request094Handler : ConstantHandler<Request094>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request095Handler : ConstantHandler<Request095>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request096Handler : ConstantHandler<Request096>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request097Handler : ConstantHandler<Request097>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request098Handler : ConstantHandler<Request098>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request099Handler : ConstantHandler<Request099>;

[MediatorScope(typeof(ManyRequests))]
public sealed class Request100Handler : ConstantHandler<Request100>;
