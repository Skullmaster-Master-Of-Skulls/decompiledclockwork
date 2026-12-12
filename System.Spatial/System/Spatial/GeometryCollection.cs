using System;
using System.Collections.ObjectModel;
using System.Linq;

namespace System.Spatial
{
	/// <summary>Represents the geometry collection.</summary>
	// Token: 0x02000023 RID: 35
	public abstract class GeometryCollection : Geometry
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Spatial.GeometryCollection" /> class.</summary>
		/// <param name="coordinateSystem">The coordinate system of this instance.</param>
		/// <param name="creator">The implementation that created this instance.</param>
		// Token: 0x06000119 RID: 281 RVA: 0x00003DED File Offset: 0x00001FED
		protected GeometryCollection(CoordinateSystem coordinateSystem, SpatialImplementation creator)
			: base(coordinateSystem, creator)
		{
		}

		/// <summary>Gets the geometry instances in this collection.</summary>
		/// <returns>A collection of geometries.</returns>
		// Token: 0x1700001E RID: 30
		// (get) Token: 0x0600011A RID: 282
		public abstract ReadOnlyCollection<Geometry> Geometries { get; }

		/// <summary>Determines whether this instance and another specified geometry instance have the same value.</summary>
		/// <returns>true if the value of the value parameter is the same as this instance; otherwise, false.</returns>
		/// <param name="other">The geometry to compare to this instance.</param>
		// Token: 0x0600011B RID: 283 RVA: 0x00003DF8 File Offset: 0x00001FF8
		public bool Equals(GeometryCollection other)
		{
			bool? flag = base.BaseEquals(other);
			if (flag == null)
			{
				return this.Geometries.SequenceEqual<Geometry>(other.Geometries);
			}
			return flag.GetValueOrDefault();
		}

		/// <summary>Determines whether this instance and the specified object have the same value.</summary>
		/// <returns>true if the value of the value parameter is the same as this instance; otherwise, false.</returns>
		/// <param name="obj">The object to compare to this instance.</param>
		// Token: 0x0600011C RID: 284 RVA: 0x00003E2F File Offset: 0x0000202F
		public override bool Equals(object obj)
		{
			return this.Equals(obj as GeometryCollection);
		}

		/// <summary>Gets the hash code.</summary>
		/// <returns>The hash code.</returns>
		// Token: 0x0600011D RID: 285 RVA: 0x00003E3D File Offset: 0x0000203D
		public override int GetHashCode()
		{
			return Geography.ComputeHashCodeFor<Geometry>(base.CoordinateSystem, this.Geometries);
		}
	}
}
