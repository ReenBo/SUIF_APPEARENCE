#if UNITY_EDITOR
using System;
using System.Linq.Expressions;
using System.Reflection;
using UnityEngine.UIElements;

namespace SUIF.Showcase.Benchmark
{
    public sealed class UiToolkitDrawCallSampler
    {
        private const BindingFlags Flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

        private IPanel _cachedPanel;
        private Func<long> _cachedSampler;

        public bool TrySample(IPanel panel, out long drawCalls)
        {
            if (panel == null)
            {
                drawCalls = 0;
                return false;
            }

            if (!ReferenceEquals(_cachedPanel, panel))
            {
                _cachedPanel = panel;
                _cachedSampler = CompileSampler(panel);
            }

            if (_cachedSampler == null)
            {
                drawCalls = 0;
                return false;
            }

            drawCalls = _cachedSampler();
            return true;
        }

        public void Reset()
        {
            _cachedPanel = null;
            _cachedSampler = null;
        }

        private static Func<long> CompileSampler(IPanel panel)
        {
            var updater = panel.GetType().GetProperty("visualTreeUpdater", Flags)?.GetValue(panel);
            var updaterArrObj = updater?.GetType().GetField("m_UpdaterArray", Flags)?.GetValue(updater);
            if (updaterArrObj?.GetType().GetField("m_VisualTreeUpdaters", Flags)?.GetValue(updaterArrObj) is not Array arr)
            {
                return null;
            }

            object rtm = null;
            foreach (var u in arr)
            {
                if (u != null && u.GetType().Name == "UIRRepaintUpdater")
                {
                    rtm = u.GetType().GetField("renderTreeManager", Flags)?.GetValue(u);
                    break;
                }
            }

            var device = rtm?.GetType().GetProperty("device", Flags)?.GetValue(rtm);
            if (device == null)
            {
                return null;
            }

            var gatherMethod = device.GetType().GetMethod("GatherDrawStatistics", Flags);
            var rangeCallField = gatherMethod?.ReturnType.GetField("drawRangeCallCount", Flags);
            if (gatherMethod == null || rangeCallField == null)
            {
                return null;
            }

            var devExpr = Expression.Constant(device);
            var callExpr = Expression.Call(devExpr, gatherMethod);
            var fieldExpr = Expression.Field(callExpr, rangeCallField);
            var convertExpr = Expression.Convert(fieldExpr, typeof(long));
            return Expression.Lambda<Func<long>>(convertExpr).Compile();
        }
    }
}
#endif
