#region Purpose
// Project-wide usings. File-level usings stay only for aliases and static imports.
#endregion

#region Design
// TimeWarp.Mediator is the only mediator namespace imported here. The martinothamar
// (Mediator) and MediatR rows name their types fully qualified, because their IRequest,
// IRequestHandler and IMediator collide with the TimeWarp ones.
#endregion

global using System;
global using System.Diagnostics;
global using System.Globalization;
global using System.Runtime.CompilerServices;
global using System.Text;
global using System.Threading;
global using System.Threading.Tasks;
#if !BENCHMARK_AOT
global using BenchmarkDotNet.Attributes;
global using BenchmarkDotNet.Jobs;
global using BenchmarkDotNet.Running;
#endif
global using MartinothamarBenchmarks;
global using MediatorBenchmarks;
global using Microsoft.Extensions.DependencyInjection;
global using TimeWarp.Mediator;
global using TimeWarp.Mediator.Generated;
