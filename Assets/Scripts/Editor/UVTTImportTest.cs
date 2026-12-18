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

        UVTTPoint originalPoint = data.LineOfSight[0][0];

        GridGeometryPoint convertedPoint =
            UVTTCoordinateConverter.ToGridPoint(
                originalPoint,
                (int)data.Resolution.MapSize.Y
            );

        Debug.Log(
            $"UVTT Point: ({originalPoint.X:F6}, {originalPoint.Y:F6})\n" +
            $"Grid Point: ({convertedPoint.X:F6}, {convertedPoint.Y:F6})"
        );

        int segmentCount = 0;

        foreach (UVTTPoint[] path in data.LineOfSight)
        {
            segmentCount += Mathf.Max(0, path.Length - 1);
        }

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
            $"Contains Image: {!string.IsNullOrEmpty(data.Image)}"
        );
    }
}