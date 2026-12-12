using System;
using System.Collections.ObjectModel;
using System.Linq;

namespace System.Spatial
{
	/// <summary>Represents the geometry line string.</summary>
	// Token: 0x02000025 RID: 37
	public abstract class GeometryLineString : GeometryCurve
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Spatial.GeometryLineString" /> class.</summary>
		/// <param name="coordinateSystem">The coordinate system of this instance.</param>
		/// <param name="creator">The implementation that created this instance.</param>
		// Token: 0x0600011F RID: 287 RVA: 0x00003E5A File Offset: 0x0000205A
		protected GeometryLineString(CoordinateSystem coordinateSystem, SpatialImplementation creator)
			: base(coordinateSystem, creator)
		{
		}

		/// <summary>Gets the point list.</summary>
		/// <returns>The point list.</returns>
		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000120 RID: 288
		public abstract ReadOnlyCollection<GeometryPoint> Points { get; }

		/// <summary>Determines whether this instance and another specified geometry instance have the same value.</summary>
		/// <returns>true if the value of the value parameter is the same as this instance; otherwise, false.</returns>
		/// <param name="other">The geometry to compare to this instance.</param>
		// Token: 0x06000121 RID: 289 RVA: 0x00003E64 File Offset: 0x00002064
		public bool Equals(GeometryLineString other)
		{
			bool? flag = base.BaseEquals(other);
			if (flag == null)
			{
				return this.Points.SequenceEqual<GeometryPoint>(other.Points);
			}
			return flag.GetValueOrDefault();
		}

		/// <summary>Determines whether this instance and the specified object have the same value.</summary>
		/// <returns>true if the value of the value parameter is the same as this instance; otherwise, false.</returns>
		/// <param name="obj">The object to compare to this instance.</param>
		// Token: 0x06000122 RID: 290 RVA: 0x00003E9B File Offset: 0x0000209B
		public override bool Equals(object obj)
		{
			return this.Equals(obj as GeometryLineString);
		}

		/// <summary>Gets the hash code.</summary>
		/// <returns>The hash code.</returns>
		// Token: 0x06000123 RID: 291 RVA: 0x00003EA9 File Offset: 0x000020A9
		public override int GetHashCode()
		{
			return Geography.ComputeHashCodeFor<GeometryPoint>(base.CoordinateSystem, this.Points);
		}
	}
}
