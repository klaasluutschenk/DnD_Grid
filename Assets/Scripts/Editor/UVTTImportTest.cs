using System.IO;
using Newtonsoft.Json;
using UnityEditor;
using UnityEngine;

public static class UVTTImportTest
{
    [MenuItem("Tools/Tales of Courage/Test UVTT Import")]
    private static void TestImport()
    {
        string filePath = EditorUtility.OpenFilePanel(
            "Select UVTT File", "", "uvtt");

        if (string.IsNullOrEmpty(filePath))
        {
            return;
        }

        string json = File.ReadAllText(filePath);
        UVTTData data = JsonConvert.DeserializeObject<UVTTData>(json);

        UVTTValidator.Validate(data);

        // Wall Segments
        var wallSegments = UVTTWallExtractor.Extract(data);

        BattlefieldGrid grid = UVTTGridGenerator.Generate(
            (int)data.Resolution.MapSize.X,
            (int)data.Resolution.MapSize.Y,
            wallSegments);

        int segmentCount = wallSegments.Count;
        int wallCount = CountWalls(grid);

        // Background Image
        byte[] imageBytes = UVTTImageExtractor.Extract(data);

        string outputPath = EditorUtility.SaveFilePanel(
            "Save Extracted Background",
            "",
            Path.GetFileNameWithoutExtension(filePath),
            "png"
        );

        if (!string.IsNullOrEmpty(outputPath))
        {
            File.WriteAllBytes(outputPath, imageBytes);

            AssetDatabase.Refresh();
        }

        // Logging
        Debug.Log(
            $"UVTT Import: {Path.GetFileName(filePath)}\n" +
            $"Format: {data.Format}\n" +
            $"Grid Type: {data.Resolution.GridType}\n" +
            $"Map Size: {data.Resolution.MapSize.X} × " +
            $"{data.Resolution.MapSize.Y}\n" +
            $"Map Origin: ({data.Resolution.MapOrigin.X}, " +
            $"{data.Resolution.MapOrigin.Y})\n" +
            $"Pixels per Grid: {data.Resolution.PixelsPerGrid}\n" +
            $"Wall Paths: {data.LineOfSight.Length}\n" +
            $"Wall Segments: {segmentCount}\n" +
            $"Portals: {data.Portals.Length}\n" +
            $"Blocked Connections: {wallCount}\n" +
            $"Contains Image: {!string.IsNullOrEmpty(data.Image)}"
        );
    }

    private static int CountWalls(BattlefieldGrid grid)
    {
        int count = 0;

        for (int x = 0; x < grid.Width; x++)
        {
            for (int y = 0; y < grid.Height; y++)
            {
                Vector2Int tile = new Vector2Int(x, y);

                if (x + 1 < grid.Width &&
                    grid.HasWall(tile, tile + Vector2Int.right))
                {
                    count++;
                }

                if (y + 1 < grid.Height &&
                    grid.HasWall(tile, tile + Vector2Int.up))
                {
                    count++;
                }
            }
        }

        return count;
    }
}