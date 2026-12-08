// Copyright 2026 Küstenlogik
// SPDX-License-Identifier: Apache-2.0

using Google.Protobuf.WellKnownTypes;
using Rheinmetall.TacticalApi.V0;

namespace Kuestenlogik.Bowire.Samples.TacticalApi.Services;

/// <summary>
/// Builds the in-memory situation seed served by <see cref="SituationServiceImpl"/>:
/// three MIL-2525C symbols spread along the German North Sea coast. The shapes
/// (Identity → CreationMetaData → DataProperty wrappers → SymbolLocation/Point/GeoPoint)
/// follow exactly the pattern the upstream test client uses, so the JSON
/// the Bowire workbench renders matches what a real TacticalAPI server response would look
/// like on the wire — just with seeded values instead of a live C4I store.
/// </summary>
internal static class SeededSituation
{
    public static Dictionary<string, SituationObject> Build()
    {
        var now = Timestamp.FromDateTime(DateTime.UtcNow);
        var reporter = new Identity { StringIdentity = "TacticalAPI.Sample" };

        // Three seeded contacts in the Wismarer Bucht — a maritime scene
        // that puts the Küstenlogik tooling literally on the coast it's
        // named after. Coordinates picked so the auto-fitBounds zoom
        // shows BOTH land (Insel Poel + Wismar harbour) and water in
        // the same frame, giving the WGS84 detector + map widget a
        // visually meaningful canvas to demonstrate.
        var result = new Dictionary<string, SituationObject>(StringComparer.Ordinal);
        Add(result, BuildSymbol(
            uuid: "ce4a51f0-3e30-4f6c-b32c-2b48d4a35b1a",
            symbolCode: "SFSP------*****", // Sea / Friend / Present surface vessel
            name: "Patrol Boat Möwe",
            latitude: 53.8950, longitude: 11.4720,          // Wismar harbour entrance
            reporter: reporter, now: now));
        Add(result, BuildSymbol(
            uuid: "f5b3e2a6-9d27-4d4f-93c9-1e7b9f4d0c52",
            symbolCode: "SHSP------*****", // Sea / Hostile / Present surface contact
            name: "Unidentified Surface Contact",
            latitude: 54.0200, longitude: 11.4150,          // Open water north of Insel Poel
            reporter: reporter, now: now));
        Add(result, BuildSymbol(
            uuid: "9d1f2e0b-c2d4-4a31-89e0-1aef8a8e6021",
            symbolCode: "SNSP------*****", // Sea / Neutral / Present surface vessel
            name: "Cargo Vessel Hanse",
            latitude: 53.9500, longitude: 11.5300,          // Wismar Bay, mid-channel
            reporter: reporter, now: now));
        return result;
    }

    private static void Add(Dictionary<string, SituationObject> dict, (string id, SituationObject obj) entry)
        => dict[entry.id] = entry.obj;

    private static (string id, SituationObject obj) BuildSymbol(
        string uuid, string symbolCode, string name,
        double latitude, double longitude,
        Identity reporter, Timestamp now)
    {
        var identity = new Identity { UuidIdentity = uuid };
        var creationMeta = new CreationMetaData
        {
            CreationTime = now,
            CreatorIdentity = reporter,
        };
        var symbol = new Symbol
        {
            Identity = identity,
            CreationMetaData = creationMeta,
            Name = new DataPropertyString
            {
                CreationMetaData = creationMeta,
                Content = name,
            },
            SymbolIdentifier = new DataPropertySymbolIdentifier
            {
                CreationMetaData = creationMeta,
                Content = new SymbolIdentifier
                {
                    SymbolCatalog = SymbolCatalog.Mil2525C,
                    StringIdentifier = symbolCode,
                },
            },
            Location = new DataPropertyLocation
            {
                CreationMetaData = creationMeta,
                Content = new SymbolLocation
                {
                    Point = new Point
                    {
                        LocationTime = now,
                        GeoPoint = new GeoPoint
                        {
                            LatitudeCoordinate = latitude,
                            LongitudeCoordinate = longitude,
                        },
                    },
                },
            },
        };
        return (uuid, new SituationObject { Symbol = symbol });
    }
}
