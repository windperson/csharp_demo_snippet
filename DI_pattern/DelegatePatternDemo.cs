#!/usr/bin/env dotnet
#:package Microsoft.Extensions.DependencyInjection@10.0.5

// Read more: https://dotnetfiddle.substack.com/p/your-di-container-has-a-secret-pocket
using System;
using Microsoft.Extensions.DependencyInjection;

// Top-level statements must come first
var services = new ServiceCollection();
services.AddSingleton<EmailNotifier>();
services.AddSingleton<SlackNotifier>();
services.AddSingleton<SmsNotifier>();
services.AddSingleton<Func<string, INotifier>>(sp =>
key => key switch
{
    "email" => (INotifier)sp.GetRequiredService<EmailNotifier>(),
    "slack" => sp.GetRequiredService<SlackNotifier>(),
    _ => sp.GetRequiredService<SmsNotifier>()
});

var provider = services.BuildServiceProvider();
var notify = provider.GetRequiredService<Func<string, INotifier>>();

notify("email").Send("Build failed. Again.");
notify("slack").Send("Pizza is here.");
notify("sms").Send("Your ex called.");

// Type declarations go below top-level statements
interface INotifier { void Send(string msg); }
class EmailNotifier : INotifier { public void Send(string msg) => Console.WriteLine($"[EMAIL] {msg}"); }
class SlackNotifier : INotifier { public void Send(string msg) => Console.WriteLine($"[SLACK] {msg}"); }
class SmsNotifier : INotifier { public void Send(string msg) => Console.WriteLine($"[SMS]   {msg}"); }