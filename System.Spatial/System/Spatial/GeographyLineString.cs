using System;
using System.Collections.ObjectModel;
using System.Linq;

namespace System.Spatial
{
	/// <summary>Represents a geography line string consist of an array of geo points.</summary>
	// Token: 0x02000019 RID: 25
	public abstract class GeographyLineString : GeographyCurve
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Spatial.GeographyLineString" /> class.</summary>
		/// <param name="coordinateSystem">The coordinate system of this instance.</param>
		/// <param name="creator">The implementation that created this instance.</param>
		// Token: 0x060000E5 RID: 229 RVA: 0x0000388E File Offset: 0x00001A8E
		protected GeographyLineString(CoordinateSystem coordinateSystem, SpatialImplementation creator)
			: base(coordinateSystem, creator)
		{
		}

		/// <summary>Gets the point list.</summary>
		/// <returns>The point list.</returns>
		// Token: 0x17000011 RID: 17
		// (get) Token: 0x060000E6 RID: 230
		public abstract ReadOnlyCollection<GeographyPoint> Points { get; }

		/// <summary>Determines whether this instance and another specified geography instance have the same value.</summary>
		/// <returns>true if the value of the value parameter is the same as this instance; otherwise, false.</returns>
		/// <param name="other">The geography to compare to this instance.</param>
		// Token: 0x060000E7 RID: 231 RVA: 0x00003898 File Offset: 0x00001A98
		public bool Equals(GeographyLineString other)
		{
			bool? flag = base.BaseEquals(other);
			if (flag == null)
			{
				return this.Points.SequenceEqual<GeographyPoint>(other.Points);
			}
			return flag.GetValueOrDefault();
		}

		/// <summary>Determines whether this instance and the specified object have the same value.</summary>
		/// <returns>true if the value of the value parameter is the same as this instance; otherwise, false.</returns>
		/// <param name="obj">The object to compare to this instance.</param>
		// Token: 0x060000E8 RID: 232 RVA: 0x000038CF File Offset: 0x00001ACF
		public override bool Equals(object obj)
		{
			return this.Equals(obj as GeographyLineString);
		}

		/// <summary>Gets the hash code.</summary>
		/// <returns>The hash code.</returns>
		// Token: 0x060000E9 RID: 233 RVA: 0x000038DD File Offset: 0x00001ADD
		public override int GetHashCode()
		{
			return Geography.ComputeHashCodeFor<GeographyPoint>(base.CoordinateSystem, this.Points);
		}
	}
}
