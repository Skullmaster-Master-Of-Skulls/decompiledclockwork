using System;
using System.Globalization;

namespace System.Spatial
{
	/// <summary>
	/// Represents one position in the Geographyal coordinate system
	/// </summary>
	// Token: 0x0200003C RID: 60
	public class GeographyPosition : IEquatable<GeographyPosition>
	{
		/// <summary>Creates a new instance of the <see cref="T:System.Spatial.GeographyPosition" /> class from components.</summary>
		/// <param name="latitude">The latitude portion of a position.</param>
		/// <param name="longitude">The longitude portion of a position.</param>
		/// <param name="z">The altitude portion of a position.</param>
		/// <param name="m">The arbitrary measure associated with a position.</param>
		// Token: 0x06000184 RID: 388 RVA: 0x0000480F File Offset: 0x00002A0F
		public GeographyPosition(double latitude, double longitude, double? z, double? m)
		{
			this.latitude = latitude;
			this.longitude = longitude;
			this.z = z;
			this.m = m;
		}

		/// <summary>Creates a new instance of the <see cref="T:System.Spatial.GeographyPosition" /> class from components.</summary>
		/// <param name="latitude">The latitude portion of a position.</param>
		/// <param name="longitude">The longitude portion of a position.</param>
		// Token: 0x06000185 RID: 389 RVA: 0x00004834 File Offset: 0x00002A34
		public GeographyPosition(double latitude, double longitude)
			: this(latitude, longitude, null, null)
		{
		}

		/// <summary>Gets the latitude portion of a position.</summary>
		/// <returns>The latitude portion of a position.</returns>
		// Token: 0x17000032 RID: 50
		// (get) Token: 0x06000186 RID: 390 RVA: 0x0000485B File Offset: 0x00002A5B
		public double Latitude
		{
			get
			{
				return this.latitude;
			}
		}

		/// <summary>Gets the longitude portion of a position.</summary>
		/// <returns>The longitude portion of a position.</returns>
		// Token: 0x17000033 RID: 51
		// (get) Token: 0x06000187 RID: 391 RVA: 0x00004863 File Offset: 0x00002A63
		public double Longitude
		{
			get
			{
				return this.longitude;
			}
		}

		/// <summary>Gets the arbitrary measure associated with a position.</summary>
		/// <returns>The arbitrary measure associated with a position.</returns>
		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000188 RID: 392 RVA: 0x0000486B File Offset: 0x00002A6B
		public double? M
		{
			get
			{
				return this.m;
			}
		}

		/// <summary>Gets the altitude portion of a position.</summary>
		/// <returns>The altitude portion of a position.</returns>
		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000189 RID: 393 RVA: 0x00004873 File Offset: 0x00002A73
		public double? Z
		{
			get
			{
				return this.z;
			}
		}

		/// <summary>Performs equality comparison.</summary>
		/// <returns>true if each pair of coordinates is equal; otherwise, false.</returns>
		/// <param name="left">The first position.</param>
		/// <param name="right">The second position.</param>
		// Token: 0x0600018A RID: 394 RVA: 0x0000487B File Offset: 0x00002A7B
		public static bool operator ==(GeographyPosition left, GeographyPosition right)
		{
			if (object.ReferenceEquals(left, null))
			{
				return object.ReferenceEquals(right, null);
			}
			return !object.ReferenceEquals(right, null) && left.Equals(right);
		}

		/// <summary>Performs inequality comparison.</summary>
		/// <returns>true if left is not equal to right; otherwise, false.</returns>
		/// <param name="left">The first position.</param>
		/// <param name="right">The other position.</param>
		// Token: 0x0600018B RID: 395 RVA: 0x000048A0 File Offset: 0x00002AA0
		public static bool operator !=(GeographyPosition left, GeographyPosition right)
		{
			return !(left == right);
		}

		/// <summary>Performs equality comparison on an object.</summary>
		/// <returns>true if each pair of coordinates is equal; otherwise, false.</returns>
		/// <param name="obj">The object for comparison.</param>
		// Token: 0x0600018C RID: 396 RVA: 0x000048AC File Offset: 0x00002AAC
		public override bool Equals(object obj)
		{
			return !object.ReferenceEquals(null, obj) && !(obj.GetType() != typeof(GeographyPosition)) && this.Equals((GeographyPosition)obj);
		}

		/// <summary>Performs equality comparison on a spatial geographic position.</summary>
		/// <returns>true if each pair of coordinates is equal; otherwise, false.</returns>
		/// <param name="other">The other position.</param>
		// Token: 0x0600018D RID: 397 RVA: 0x000048E0 File Offset: 0x00002AE0
		public bool Equals(GeographyPosition other)
		{
			return other != null && other.latitude.Equals(this.latitude) && other.longitude.Equals(this.longitude) && other.z.Equals(this.z) && other.m.Equals(this.m);
		}

		/// <summary>Computes a hash code.</summary>
		/// <returns>A hash code.</returns>
		// Token: 0x0600018E RID: 398 RVA: 0x00004964 File Offset: 0x00002B64
		public override int GetHashCode()
		{
			int num = this.latitude.GetHashCode();
			num = (num * 397) ^ this.longitude.GetHashCode();
			num = (num * 397) ^ ((this.z != null) ? this.z.Value.GetHashCode() : 0);
			return (num * 397) ^ ((this.m != null) ? this.m.Value.GetHashCode() : 0);
		}

		/// <summary>Formats this instance to a readable string.</summary>
		/// <returns>The string representation of this instance.</returns>
		// Token: 0x0600018F RID: 399 RVA: 0x00004A04 File Offset: 0x00002C04
		public override string ToString()
		{
			return string.Format(CultureInfo.InvariantCulture, "GeographyPosition(latitude:{0}, longitude:{1}, z:{2}, m:{3})", new object[]
			{
				this.latitude,
				this.longitude,
				(this.z != null) ? this.z.ToString() : "null",
				(this.m != null) ? this.m.ToString() : "null"
			});
		}

		/// <summary>lattitude portion of position</summary>
		// Token: 0x04000034 RID: 52
		private readonly double latitude;

		/// <summary>longitude portion of position</summary>
		// Token: 0x04000035 RID: 53
		private readonly double longitude;

		/// <summary>arbitrary measure associated with a position</summary>
		// Token: 0x04000036 RID: 54
		private readonly double? m;

		/// <summary>altitude portion of position</summary>
		// Token: 0x04000037 RID: 55
		private readonly double? z;
	}
}
