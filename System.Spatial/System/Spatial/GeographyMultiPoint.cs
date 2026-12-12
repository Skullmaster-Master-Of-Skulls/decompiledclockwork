using System;
using System.Collections.ObjectModel;
using System.Linq;

namespace System.Spatial
{
	/// <summary>Represents the multi-point of geography.</summary>
	// Token: 0x0200001D RID: 29
	public abstract class GeographyMultiPoint : GeographyCollection
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Spatial.GeographyMultiPoint" /> class.</summary>
		/// <param name="coordinateSystem">The coordinate system of this instance.</param>
		/// <param name="creator">The implementation that created this instance.</param>
		// Token: 0x060000F5 RID: 245 RVA: 0x000039C0 File Offset: 0x00001BC0
		protected GeographyMultiPoint(CoordinateSystem coordinateSystem, SpatialImplementation creator)
			: base(coordinateSystem, creator)
		{
		}

		/// <summary>Gets a collection of points.</summary>
		/// <returns>A collection of points.</returns>
		// Token: 0x17000014 RID: 20
		// (get) Token: 0x060000F6 RID: 246
		public abstract ReadOnlyCollection<GeographyPoint> Points { get; }

		/// <summary>Determines whether this instance and another specified geography instance have the same value.</summary>
		/// <returns>true if the value of the value parameter is the same as this instance; otherwise, false.</returns>
		/// <param name="other">The geography to compare to this instance.</param>
		// Token: 0x060000F7 RID: 247 RVA: 0x000039CC File Offset: 0x00001BCC
		public bool Equals(GeographyMultiPoint other)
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
		// Token: 0x060000F8 RID: 248 RVA: 0x00003A03 File Offset: 0x00001C03
		public override bool Equals(object obj)
		{
			return this.Equals(obj as GeographyMultiPoint);
		}

		/// <summary>Gets the hash code.</summary>
		/// <returns>The hash code.</returns>
		// Token: 0x060000F9 RID: 249 RVA: 0x00003A11 File Offset: 0x00001C11
		public override int GetHashCode()
		{
			return Geography.ComputeHashCodeFor<GeographyPoint>(base.CoordinateSystem, this.Points);
		}
	}
}
