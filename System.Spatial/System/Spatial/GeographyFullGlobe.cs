using System;

namespace System.Spatial
{
	/// <summary>Represents the full globe of geography.</summary>
	// Token: 0x02000017 RID: 23
	public abstract class GeographyFullGlobe : GeographySurface
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Spatial.GeographyFullGlobe" /> class.</summary>
		/// <param name="coordinateSystem">The coordinate system of this instance.</param>
		/// <param name="creator">The implementation that created this instance.</param>
		// Token: 0x060000E0 RID: 224 RVA: 0x0000381F File Offset: 0x00001A1F
		protected GeographyFullGlobe(CoordinateSystem coordinateSystem, SpatialImplementation creator)
			: base(coordinateSystem, creator)
		{
		}

		/// <summary>Determines whether this instance and another specified geography instance have the same value.</summary>
		/// <returns>true if the value of the value parameter is the same as this instance; otherwise, false.</returns>
		/// <param name="other">The geography to compare to this instance.</param>
		// Token: 0x060000E1 RID: 225 RVA: 0x0000382C File Offset: 0x00001A2C
		public bool Equals(GeographyFullGlobe other)
		{
			return base.BaseEquals(other) ?? true;
		}

		/// <summary>Determines whether this instance and the specified object have the same value.</summary>
		/// <returns>true if the value of the value parameter is the same as this instance; otherwise, false.</returns>
		/// <param name="obj">The object to compare to this instance.</param>
		// Token: 0x060000E2 RID: 226 RVA: 0x00003853 File Offset: 0x00001A53
		public override bool Equals(object obj)
		{
			return this.Equals(obj as GeographyFullGlobe);
		}

		/// <summary>Gets the hash code.</summary>
		/// <returns>The hash code.</returns>
		// Token: 0x060000E3 RID: 227 RVA: 0x00003864 File Offset: 0x00001A64
		public override int GetHashCode()
		{
			CoordinateSystem coordinateSystem = base.CoordinateSystem;
			int[] array = new int[1];
			return Geography.ComputeHashCodeFor<int>(coordinateSystem, array);
		}
	}
}
