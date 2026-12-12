using System;
using System.Collections.ObjectModel;
using System.Linq;

namespace System.Spatial
{
	/// <summary>Represents the multi-line string of geography.</summary>
	// Token: 0x0200001C RID: 28
	public abstract class GeographyMultiLineString : GeographyMultiCurve
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Spatial.GeographyMultiLineString" /> class.</summary>
		/// <param name="coordinateSystem">The coordinate system of this instance.</param>
		/// <param name="creator">The implementation that created this instance.</param>
		// Token: 0x060000F0 RID: 240 RVA: 0x0000395E File Offset: 0x00001B5E
		protected GeographyMultiLineString(CoordinateSystem coordinateSystem, SpatialImplementation creator)
			: base(coordinateSystem, creator)
		{
		}

		/// <summary>Gets the line strings.</summary>
		/// <returns>A collection of line strings.</returns>
		// Token: 0x17000013 RID: 19
		// (get) Token: 0x060000F1 RID: 241
		public abstract ReadOnlyCollection<GeographyLineString> LineStrings { get; }

		/// <summary>Determines whether this instance and another specified geography instance have the same value.</summary>
		/// <returns>true if the value of the value parameter is the same as this instance; otherwise, false.</returns>
		/// <param name="other">The geography to compare to this instance.</param>
		// Token: 0x060000F2 RID: 242 RVA: 0x00003968 File Offset: 0x00001B68
		public bool Equals(GeographyMultiLineString other)
		{
			bool? flag = base.BaseEquals(other);
			if (flag == null)
			{
				return this.LineStrings.SequenceEqual<GeographyLineString>(other.LineStrings);
			}
			return flag.GetValueOrDefault();
		}

		/// <summary>Determines whether this instance and the specified object have the same value.</summary>
		/// <returns>true if the value of the value parameter is the same as this instance; otherwise, false.</returns>
		/// <param name="obj">The object to compare to this instance.</param>
		// Token: 0x060000F3 RID: 243 RVA: 0x0000399F File Offset: 0x00001B9F
		public override bool Equals(object obj)
		{
			return this.Equals(obj as GeographyMultiLineString);
		}

		/// <summary>Gets the hash code.</summary>
		/// <returns>The hash code.</returns>
		// Token: 0x060000F4 RID: 244 RVA: 0x000039AD File Offset: 0x00001BAD
		public override int GetHashCode()
		{
			return Geography.ComputeHashCodeFor<GeographyLineString>(base.CoordinateSystem, this.LineStrings);
		}
	}
}
