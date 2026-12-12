using System;
using System.Collections.ObjectModel;
using System.Linq;

namespace System.Spatial
{
	/// <summary>Represents the geometry multi-point.</summary>
	// Token: 0x02000028 RID: 40
	public abstract class GeometryMultiPoint : GeometryCollection
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Spatial.GeometryMultiPoint" /> class.</summary>
		/// <param name="coordinateSystem">The coordinate system of this instance.</param>
		/// <param name="creator">The implementation that created this instance.</param>
		// Token: 0x0600012A RID: 298 RVA: 0x00003F28 File Offset: 0x00002128
		protected GeometryMultiPoint(CoordinateSystem coordinateSystem, SpatialImplementation creator)
			: base(coordinateSystem, creator)
		{
		}

		/// <summary>Gets a collection of points.</summary>
		/// <returns>A collection of points.</returns>
		// Token: 0x17000021 RID: 33
		// (get) Token: 0x0600012B RID: 299
		public abstract ReadOnlyCollection<GeometryPoint> Points { get; }

		/// <summary>Determines whether this instance and another specified geometry instance have the same value.</summary>
		/// <returns>true if the value of the value parameter is the same as this instance; otherwise, false.</returns>
		/// <param name="other">The geometry to compare to this instance.</param>
		// Token: 0x0600012C RID: 300 RVA: 0x00003F34 File Offset: 0x00002134
		public bool Equals(GeometryMultiPoint other)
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
		// Token: 0x0600012D RID: 301 RVA: 0x00003F6B File Offset: 0x0000216B
		public override bool Equals(object obj)
		{
			return this.Equals(obj as GeometryMultiPoint);
		}

		/// <summary>Gets the hash code.</summary>
		/// <returns>The hash code.</returns>
		// Token: 0x0600012E RID: 302 RVA: 0x00003F79 File Offset: 0x00002179
		public override int GetHashCode()
		{
			return Geography.ComputeHashCodeFor<GeometryPoint>(base.CoordinateSystem, this.Points);
		}
	}
}
