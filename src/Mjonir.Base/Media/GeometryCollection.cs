using System;
using System.Collections.Generic;
using Mjonir.Collections;

#nullable enable

namespace Mjonir.Media
{
    public sealed class GeometryCollection : MjonirList<Geometry>
    {
        public GeometryCollection()
        {
            ResetBehavior = ResetBehavior.Remove;

            this.ForEachItem(
               x =>
               {
                   x.Changed += ChildChanged;
                   Parent?.Invalidate();
               },
               x =>
               {
                   x.Changed -= ChildChanged;
                   Parent?.Invalidate();
               },
               () => throw new NotSupportedException());
        }

        public GeometryCollection(IEnumerable<Geometry> items) : base(items)
        {
            ResetBehavior = ResetBehavior.Remove;

            this.ForEachItem(
               x =>
               {
                   x.Changed += ChildChanged;
                   Parent?.Invalidate();
               },
               x =>
               {
                   x.Changed -= ChildChanged;
                   Parent?.Invalidate();
               },
               () => throw new NotSupportedException());
        }

        public GeometryGroup? Parent { get; set; }

        private void ChildChanged(object? sender, EventArgs e)
            => Parent?.Invalidate();
    }
}
