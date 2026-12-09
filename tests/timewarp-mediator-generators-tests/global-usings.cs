#region Purpose
// Project-wide usings. File-level usings stay only for aliases and static imports.
#endregion

global using System;
global using System.Collections.Generic;
global using System.Linq;
global using System.Reflection;
global using System.Text.Json;
global using System.Threading;
global using System.Threading.Tasks;
global using Microsoft.Extensions.DependencyInjection;
global using Shouldly;
global using TimeWarp.Mediator;
global using TimeWarp.Mediator.Generated;
global using TimeWarp.Mediator.Generators.Compilation.Tests;
global using TimeWarp.Mediator.Generators.Tests.Bindings;
global using TimeWarp.Mediator.Generators.Tests.Dispatch;
global using TimeWarp.Mediator.Generators.Tests.Idempotency;
global using TimeWarp.Mediator.Generators.Tests.Pipelines;
global using TimeWarp.Mediator.Generators.Tests.Responses;
global using TimeWarp.Mediator.Generators.Tests.State;
global using Xunit;