using System;
using System.Collections.ObjectModel;
using System.Linq;

namespace System.Spatial
{
	/// <summary>Represents the collection of geographies.</summary>
	// Token: 0x0200001A RID: 26
	public abstract class GeographyCollection : Geography
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Spatial.GeographyCollection" /> class.</summary>
		/// <param name="coordinateSystem">The coordinate system of this geography collection.</param>
		/// <param name="creator">The implementation that created this instance.</param>
		// Token: 0x060000EA RID: 234 RVA: 0x000038F0 File Offset: 0x00001AF0
		protected GeographyCollection(CoordinateSystem coordinateSystem, SpatialImplementation creator)
			: base(coordinateSystem, creator)
		{
		}

		/// <summary>Gets the collection of geographies.</summary>
		/// <returns>The collection of geographies.</returns>
		// Token: 0x17000012 RID: 18
		// (get) Token: 0x060000EB RID: 235
		public abstract ReadOnlyCollection<Geography> Geographies { get; }

		/// <summary>Determines whether this instance and another specified geography instance have the same value.</summary>
		/// <returns>true if the value of the value parameter is the same as this instance; otherwise, false.</returns>
		/// <param name="other">The geography to compare to this instance.</param>
		// Token: 0x060000EC RID: 236 RVA: 0x000038FC File Offset: 0x00001AFC
		public bool Equals(GeographyCollection other)
		{
			bool? flag = base.BaseEquals(other);
			if (flag == null)
			{
				return this.Geographies.SequenceEqual<Geography>(other.Geographies);
			}
			return flag.GetValueOrDefault();
		}

		/// <summary>Determines whether this instance and the specified object have the same value.</summary>
		/// <returns>true if the value of the value parameter is the same as this instance; otherwise, false.</returns>
		/// <param name="obj">The object to compare to this instance.</param>
		// Token: 0x060000ED RID: 237 RVA: 0x00003933 File Offset: 0x00001B33
		public override bool Equals(object obj)
		{
			return this.Equals(obj as GeographyCollection);
		}

		/// <summary>Gets the hash code.</summary>
		/// <returns>The hash code.</returns>
		// Token: 0x060000EE RID: 238 RVA: 0x00003941 File Offset: 0x00001B41
		public override int GetHashCode()
		{
			return Geography.ComputeHashCodeFor<Geography>(base.CoordinateSystem, this.Geographies);
		}
	}
}
