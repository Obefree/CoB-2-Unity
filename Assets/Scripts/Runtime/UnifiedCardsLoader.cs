using System;
using System.IO;
using CoB.Core;
using UnityEngine;

namespace CoB.Runtime
{
    public static class UnifiedCardsLoader
    {
        public static CardDatabase LoadFromStreamingAssets(string relativePath)
        {
            var full = Path.Combine(Application.streamingAssetsPath, relativePath);
            if (!File.Exists(full))
                throw new FileNotFoundException($"Missing cards JSON at {full}");

            var json = File.ReadAllText(full);
            var parsed = JsonUtility.FromJson<UnifiedCardsJson>(json);
            if (parsed == null) throw new Exception("JsonUtility returned null");

            return new CardDatabase
            {
                disciple = parsed.disciple ?? Array.Empty<CardDefinition>(),
                starters = parsed.starters ?? Array.Empty<CardDefinition>(),
                attire = parsed.attire ?? Array.Empty<CardDefinition>(),
                monsters = parsed.monsters ?? Array.Empty<CardDefinition>(),
                events = parsed.events ?? Array.Empty<CardDefinition>(),
                consumables = parsed.consumables ?? Array.Empty<CardDefinition>(),
            };
        }
    }
}

using System;
using System.IO;
using UnityEngine;

namespace CoB.Runtime
{
    public static class UnifiedCardsLoader
    {
        public static UnifiedCardsDto LoadFromStreamingAssets(string relativePath)
        {
            var fullPath = Path.Combine(Application.streamingAssetsPath, relativePath);
            if (!File.Exists(fullPath))
                throw new FileNotFoundException($"StreamingAssets file not found: {fullPath}");

            var json = File.ReadAllText(fullPath);
            var dto = JsonUtility.FromJson<UnifiedCardsDto>(json);
            if (dto == null) throw new Exception("JsonUtility returned null (invalid JSON?)");
            return dto;
        }
    }
}

