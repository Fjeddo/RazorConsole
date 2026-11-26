// Copyright (c) RazorConsole. All rights reserved.

using Microsoft.Extensions.Hosting;
using RazorConsole.Core;

var host = Host.CreateDefaultBuilder(args)
    .UseRazorConsole<SignalRComponent.Dashboard>();

await host.Build().RunAsync();
