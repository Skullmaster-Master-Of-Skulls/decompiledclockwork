using System;
using System.Collections.ObjectModel;
using System.Linq;

namespace System.Spatial
{
	/// <summary>Represents the geometry multi-line string.</summary>
	// Token: 0x02000027 RID: 39
	public abstract class GeometryMultiLineString : GeometryMultiCurve
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Spatial.GeometryMultiLineString" /> class.</summary>
		/// <param name="coordinateSystem">The coordinate system of this instance.</param>
		/// <param name="creator">The implementation that created this instance.</param>
		// Token: 0x06000125 RID: 293 RVA: 0x00003EC6 File Offset: 0x000020C6
		protected GeometryMultiLineString(CoordinateSystem coordinateSystem, SpatialImplementation creator)
			: base(coordinateSystem, creator)
		{
		}

		/// <summary>Gets a collection of line strings.</summary>
		/// <returns>A collection of line strings.</returns>
		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000126 RID: 294
		public abstract ReadOnlyCollection<GeometryLineString> LineStrings { get; }

		/// <summary>Determines whether this instance and another specified geometry instance have the same value.</summary>
		/// <returns>true if the value of the value parameter is the same as this instance; otherwise, false.</returns>
		/// <param name="other">The geometry to compare to this instance.</param>
		// Token: 0x06000127 RID: 295 RVA: 0x00003ED0 File Offset: 0x000020D0
		public bool Equals(GeometryMultiLineString other)
		{
			bool? flag = base.BaseEquals(other);
			if (flag == null)
			{
				return this.LineStrings.SequenceEqual<GeometryLineString>(other.LineStrings);
			}
			return flag.GetValueOrDefault();
		}

		/// <summary>Determines whether this instance and the specified object have the same value.</summary>
		/// <returns>true if the value of the value parameter is the same as this instance; otherwise, false.</returns>
		/// <param name="obj">The object to compare to this instance.</param>
		// Token: 0x06000128 RID: 296 RVA: 0x00003F07 File Offset: 0x00002107
		public override bool Equals(object obj)
		{
			return this.Equals(obj as GeometryMultiLineString);
		}

		/// <summary>Gets the hash code.</summary>
		/// <returns>The hash code.</returns>
		// Token: 0x06000129 RID: 297 RVA: 0x00003F15 File Offset: 0x00002115
		public override int GetHashCode()
		{
			return Geography.ComputeHashCodeFor<GeometryLineString>(base.CoordinateSystem, this.LineStrings);
		}
	}
}
