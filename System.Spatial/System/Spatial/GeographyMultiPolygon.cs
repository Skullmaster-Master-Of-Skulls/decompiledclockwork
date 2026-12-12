using System;
using System.Collections.ObjectModel;
using System.Linq;

namespace System.Spatial
{
	/// <summary>Represents the multi-polygon of geography.</summary>
	// Token: 0x0200001F RID: 31
	public abstract class GeographyMultiPolygon : GeographyMultiSurface
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Spatial.GeographyMultiPolygon" /> class.</summary>
		/// <param name="coordinateSystem">The coordinate system of this instance.</param>
		/// <param name="creator">The implementation that created this instance.</param>
		// Token: 0x060000FB RID: 251 RVA: 0x00003A2E File Offset: 0x00001C2E
		protected GeographyMultiPolygon(CoordinateSystem coordinateSystem, SpatialImplementation creator)
			: base(coordinateSystem, creator)
		{
		}

		/// <summary>Gets a collection of polygons.</summary>
		/// <returns>A collection of polygons.</returns>
		// Token: 0x17000015 RID: 21
		// (get) Token: 0x060000FC RID: 252
		public abstract ReadOnlyCollection<GeographyPolygon> Polygons { get; }

		/// <summary>Determines whether this instance and another specified geography instance have the same value.</summary>
		/// <returns>true if the value of the value parameter is the same as this instance; otherwise, false.</returns>
		/// <param name="other">The geography to compare to this instance.</param>
		// Token: 0x060000FD RID: 253 RVA: 0x00003A38 File Offset: 0x00001C38
		public bool Equals(GeographyMultiPolygon other)
		{
			bool? flag = base.BaseEquals(other);
			if (flag == null)
			{
				return this.Polygons.SequenceEqual<GeographyPolygon>(other.Polygons);
			}
			return flag.GetValueOrDefault();
		}

		/// <summary>Determines whether this instance and the specified object have the same value.</summary>
		/// <returns>true if the value of the value parameter is the same as this instance; otherwise, false.</returns>
		/// <param name="obj">The object to compare to this instance.</param>
		// Token: 0x060000FE RID: 254 RVA: 0x00003A6F File Offset: 0x00001C6F
		public override bool Equals(object obj)
		{
			return this.Equals(obj as GeographyMultiPolygon);
		}

		/// <summary>Gets the hash code.</summary>
		/// <returns>The hash code.</returns>
		// Token: 0x060000FF RID: 255 RVA: 0x00003A7D File Offset: 0x00001C7D
		public override int GetHashCode()
		{
			return Geography.ComputeHashCodeFor<GeographyPolygon>(base.CoordinateSystem, this.Polygons);
		}
	}
}
