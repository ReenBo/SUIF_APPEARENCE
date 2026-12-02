using UnityEngine;

namespace SUIF.Showcase.Common
{
    public static class VirtualScrollMath
    {
        public static int ComputeMaxFirstRow(int totalRows, int visibleRows)
        {
            return Mathf.Max(0, totalRows - Mathf.Max(1, visibleRows));
        }

        public static int ClampFirstRow(int firstRow, int totalRows, int visibleRows)
        {
            return Mathf.Clamp(firstRow, 0, ComputeMaxFirstRow(totalRows, visibleRows));
        }

        public static int StepRow(int currentFirstRow, int rowDelta, int totalRows, int visibleRows)
        {
            return ClampFirstRow(currentFirstRow + rowDelta, totalRows, visibleRows);
        }

        public static int FromNormalized(float normalized, int totalRows, int visibleRows)
        {
            int maxFirst = ComputeMaxFirstRow(totalRows, visibleRows);
            if (maxFirst == 0)
            {
                return 0;
            }

            return Mathf.Clamp(Mathf.RoundToInt(Mathf.Clamp01(normalized) * maxFirst), 0, maxFirst);
        }

        public static void ComputeThumbMetrics(
            int firstRow,
            int totalRows,
            int visibleRows,
            float trackHeight,
            float minThumbHeight,
            out float thumbHeight,
            out float thumbOffsetY)
        {
            if (trackHeight <= 1f || totalRows <= 0)
            {
                thumbHeight = Mathf.Max(0f, trackHeight);
                thumbOffsetY = 0f;
                return;
            }

            int maxFirst = ComputeMaxFirstRow(totalRows, visibleRows);
            if (maxFirst == 0)
            {
                thumbHeight = trackHeight;
                thumbOffsetY = 0f;
                return;
            }

            float ratio = Mathf.Clamp01((float)visibleRows / totalRows);
            thumbHeight = Mathf.Clamp(trackHeight * ratio, minThumbHeight, trackHeight);
            float travel = Mathf.Max(0f, trackHeight - thumbHeight);
            float t = (float)Mathf.Clamp(firstRow, 0, maxFirst) / maxFirst;
            thumbOffsetY = travel * t;
        }

        public static float ComputeNormalizedFromPointer(float localY, float trackHeight, float thumbHeight)
        {
            float travel = trackHeight - thumbHeight;
            if (travel <= 1f)
            {
                return 0f;
            }

            return Mathf.Clamp01((localY - thumbHeight * 0.5f) / travel);
        }
    }
}
