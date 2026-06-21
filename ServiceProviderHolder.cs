using System;
using Microsoft.Extensions.DependencyInjection;

namespace MauiApp;

public static class ServiceProviderHolder
{
    public static IServiceProvider? ServiceProvider { get; set; }
}
