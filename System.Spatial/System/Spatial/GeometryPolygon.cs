using System;
using System.Collections.ObjectModel;
using System.Linq;

namespace System.Spatial
{
	/// <summary>Represents the Geometry polygon.</summary>
	// Token: 0x0200002D RID: 45
	public abstract class GeometryPolygon : GeometrySurface
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Spatial.GeometryPolygon" /> class.</summary>
		/// <param name="coordinateSystem">The CoordinateSystem.</param>
		/// <param name="creator">The implementation that created this instance.</param>
		// Token: 0x06000142 RID: 322 RVA: 0x00004224 File Offset: 0x00002424
		protected GeometryPolygon(CoordinateSystem coordinateSystem, SpatialImplementation creator)
			: base(coordinateSystem, creator)
		{
		}

		/// <summary>Gets the set of rings.</summary>
		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000143 RID: 323
		public abstract ReadOnlyCollection<GeometryLineString> Rings { get; }

		/// <summary> Determines whether this instance and another specified geography instance have the same value.  </summary>
		/// <returns>true if the value of the value parameter is the same as this instance; otherwise, false.</returns>
		/// <param name="other">The geography to compare to this instance.</param>
		// Token: 0x06000144 RID: 324 RVA: 0x00004230 File Offset: 0x00002430
		public bool Equals(GeometryPolygon other)
		{
			bool? flag = base.BaseEquals(other);
			if (flag == null)
			{
				return this.Rings.SequenceEqual<GeometryLineString>(other.Rings);
			}
			return flag.GetValueOrDefault();
		}

		/// <summary> Determines whether this instance and another specified geography instance have the same value.  </summary>
		/// <returns>true if the value of the value parameter is the same as this instance; otherwise, false.</returns>
		/// <param name="obj">The geography to compare to this instance.</param>
		// Token: 0x06000145 RID: 325 RVA: 0x00004267 File Offset: 0x00002467
		public override bool Equals(object obj)
		{
			return this.Equals(obj as GeometryPolygon);
		}

		/// <summary>Indicates the Get Hashcode.</summary>
		/// <returns>The hashcode.</returns>
		// Token: 0x06000146 RID: 326 RVA: 0x00004275 File Offset: 0x00002475
		public override int GetHashCode()
		{
			return Geography.ComputeHashCodeFor<GeometryLineString>(base.CoordinateSystem, this.Rings);
		}
	}
}
