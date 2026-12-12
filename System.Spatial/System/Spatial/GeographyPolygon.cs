using System;
using System.Collections.ObjectModel;
using System.Linq;

namespace System.Spatial
{
	/// <summary>Represents the geography polygon.</summary>
	// Token: 0x02000021 RID: 33
	public abstract class GeographyPolygon : GeographySurface
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Spatial.GeographyPolygon" /> class.</summary>
		/// <param name="coordinateSystem">The coordinate system of this instance.</param>
		/// <param name="creator">The implementation that created this instance.</param>
		// Token: 0x0600010C RID: 268 RVA: 0x00003CB2 File Offset: 0x00001EB2
		protected GeographyPolygon(CoordinateSystem coordinateSystem, SpatialImplementation creator)
			: base(coordinateSystem, creator)
		{
		}

		/// <summary>Gets a collection of rings.</summary>
		/// <returns>A collection of rings.</returns>
		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600010D RID: 269
		public abstract ReadOnlyCollection<GeographyLineString> Rings { get; }

		/// <summary>Determines whether this instance and another specified geography instance have the same value.</summary>
		/// <returns>true if the value of the value parameter is the same as this instance; otherwise, false.</returns>
		/// <param name="other">The geography to compare to this instance.</param>
		// Token: 0x0600010E RID: 270 RVA: 0x00003CBC File Offset: 0x00001EBC
		public bool Equals(GeographyPolygon other)
		{
			bool? flag = base.BaseEquals(other);
			if (flag == null)
			{
				return this.Rings.SequenceEqual<GeographyLineString>(other.Rings);
			}
			return flag.GetValueOrDefault();
		}

		/// <summary>Determines whether this instance and the specified object have the same value.</summary>
		/// <returns>true if the value of the value parameter is the same as this instance; otherwise, false.</returns>
		/// <param name="obj">The object to compare to this instance.</param>
		// Token: 0x0600010F RID: 271 RVA: 0x00003CF3 File Offset: 0x00001EF3
		public override bool Equals(object obj)
		{
			return this.Equals(obj as GeographyPolygon);
		}

		/// <summary>Gets the hash code.</summary>
		/// <returns>The hash code.</returns>
		// Token: 0x06000110 RID: 272 RVA: 0x00003D01 File Offset: 0x00001F01
		public override int GetHashCode()
		{
			return Geography.ComputeHashCodeFor<GeographyLineString>(base.CoordinateSystem, this.Rings);
		}
	}
}
