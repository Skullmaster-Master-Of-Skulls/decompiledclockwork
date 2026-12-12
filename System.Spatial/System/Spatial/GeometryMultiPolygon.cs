using System;
using System.Collections.ObjectModel;
using System.Linq;

namespace System.Spatial
{
	/// <summary>Represents the geometry multi-polygon.</summary>
	// Token: 0x0200002A RID: 42
	public abstract class GeometryMultiPolygon : GeometryMultiSurface
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Spatial.GeometryMultiPolygon" /> class.</summary>
		/// <param name="coordinateSystem">The coordinate system of this instance.</param>
		/// <param name="creator">The implementation that created this instance.</param>
		// Token: 0x06000130 RID: 304 RVA: 0x00003F96 File Offset: 0x00002196
		protected GeometryMultiPolygon(CoordinateSystem coordinateSystem, SpatialImplementation creator)
			: base(coordinateSystem, creator)
		{
		}

		/// <summary>Gets a collection of polygons.</summary>
		/// <returns>A collection of polygons.</returns>
		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000131 RID: 305
		public abstract ReadOnlyCollection<GeometryPolygon> Polygons { get; }

		/// <summary>Determines whether this instance and another specified geometry instance have the same value.</summary>
		/// <returns>true if the value of the value parameter is the same as this instance; otherwise, false.</returns>
		/// <param name="other">The geometry to compare to this instance.</param>
		// Token: 0x06000132 RID: 306 RVA: 0x00003FA0 File Offset: 0x000021A0
		public bool Equals(GeometryMultiPolygon other)
		{
			bool? flag = base.BaseEquals(other);
			if (flag == null)
			{
				return this.Polygons.SequenceEqual<GeometryPolygon>(other.Polygons);
			}
			return flag.GetValueOrDefault();
		}

		/// <summary>Determines whether this instance and the specified object have the same value.</summary>
		/// <returns>true if the value of the value parameter is the same as this instance; otherwise, false.</returns>
		/// <param name="obj">The object to compare to this instance.</param>
		// Token: 0x06000133 RID: 307 RVA: 0x00003FD7 File Offset: 0x000021D7
		public override bool Equals(object obj)
		{
			return this.Equals(obj as GeometryMultiPolygon);
		}

		/// <summary>Gets the hash code.</summary>
		/// <returns>The hash code.</returns>
		// Token: 0x06000134 RID: 308 RVA: 0x00003FE5 File Offset: 0x000021E5
		public override int GetHashCode()
		{
			return Geography.ComputeHashCodeFor<GeometryPolygon>(base.CoordinateSystem, this.Polygons);
		}
	}
}
