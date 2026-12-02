using System;
using System.Collections.Generic;
using SUIF.Binding;
using UnityEngine.UIElements;

namespace SUIF.Showcase.Common
{
    public sealed class FixedTextSlotGroup
    {
        private const string StyleToggleSuffix = "<size=0.01></size>";

        private readonly ViewBinder _binder;
        private readonly List<FixedTextSlot> _slots = new(32);
        private char[] _scratch = new char[256];

        public FixedTextSlotGroup(ViewBinder binder)
        {
            _binder = binder ?? throw new ArgumentNullException(nameof(binder));
        }

        public FixedTextSlot Add(TextElement element, int capacity)
        {
            var slot = _binder.FixedSlot(element, capacity);
            if (slot != null)
            {
                _slots.Add(slot);
            }

            return slot;
        }

        public void RefreshRenderedTints()
        {
            for (int i = 0; i < _slots.Count; i++)
            {
                var target = _slots[i].Target;
                if (target == null)
                {
                    continue;
                }

                string current = target.text ?? string.Empty;
                if (current.EndsWith(StyleToggleSuffix, StringComparison.Ordinal))
                {
                    int trimmedLen = current.Length - StyleToggleSuffix.Length;
                    EnsureScratch(trimmedLen);
                    current.CopyTo(0, _scratch, 0, trimmedLen);
                    target.SetText(_scratch, 0, trimmedLen);
                }
                else
                {
                    int nextLen = current.Length + StyleToggleSuffix.Length;
                    EnsureScratch(nextLen);
                    current.CopyTo(0, _scratch, 0, current.Length);
                    StyleToggleSuffix.CopyTo(0, _scratch, current.Length, StyleToggleSuffix.Length);
                    target.SetText(_scratch, 0, nextLen);
                }
            }
        }

        private void EnsureScratch(int required)
        {
            if (_scratch.Length >= required)
            {
                return;
            }

            int next = Math.Max(required, _scratch.Length * 2);
            _scratch = new char[next];
        }
    }
}
