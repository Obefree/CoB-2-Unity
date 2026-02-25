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

