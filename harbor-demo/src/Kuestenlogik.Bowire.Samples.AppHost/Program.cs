// Copyright 2026 Küstenlogik
// SPDX-License-Identifier: Apache-2.0

// One-command boot for the whole harbor microservices landscape:
//
//   dotnet run --project harbor-demo/src/Kuestenlogik.Bowire.Samples.AppHost
//
// Aspire starts every service (each binds its fixed catalogue port from its
// own appsettings — 5150..5158 + MQTT 1883 + the gateway on 5159) and gives
// you the dashboard for logs/traces. WaitFor models the dependency edges:
// the BFF fans out to Fleet/Inventory/Gate, Operations consumes Tracking,
// the Assistant fronts PortCalls/Gate, and the Gateway is the workbench over
// everything. Open https://localhost:5159/bowire once it's up.

var builder = DistributedApplication.CreateBuilder(args);

var fleet = builder.AddDotnetProject("fleet", "../Kuestenlogik.Bowire.Samples.Fleet");
var inventory = builder.AddDotnetProject("inventory", "../Kuestenlogik.Bowire.Samples.Inventory");
var gate = builder.AddDotnetProject("gate", "../Kuestenlogik.Bowire.Samples.Gate");

var portCalls = builder.AddDotnetProject("portcalls", "../Kuestenlogik.Bowire.Samples.PortCalls")
    .WaitFor(fleet).WaitFor(inventory).WaitFor(gate);

var tracking = builder.AddDotnetProject("tracking", "../Kuestenlogik.Bowire.Samples.Tracking");
builder.AddDotnetProject("operations", "../Kuestenlogik.Bowire.Samples.Operations")
    .WaitFor(tracking);
builder.AddDotnetProject("arrivals", "../Kuestenlogik.Bowire.Samples.Arrivals");

builder.AddDotnetProject("telemetry", "../Kuestenlogik.Bowire.Samples.Telemetry");
builder.AddDotnetProject("assistant", "../Kuestenlogik.Bowire.Samples.Assistant")
    .WaitFor(portCalls).WaitFor(gate);

builder.AddDotnetProject("gateway", "../Kuestenlogik.Bowire.Samples.Gateway")
    .WaitFor(portCalls);

builder.Build().Run();
