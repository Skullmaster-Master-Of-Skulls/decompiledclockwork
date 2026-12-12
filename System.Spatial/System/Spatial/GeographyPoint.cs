using System;

namespace System.Spatial
{
	/// <summary>Represents a geography point.</summary>
	// Token: 0x02000020 RID: 32
	public abstract class GeographyPoint : Geography
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Spatial.GeographyPoint" /> class.</summary>
		/// <param name="coordinateSystem">The coordinate system of this instance.</param>
		/// <param name="creator">The implementation that created this instance.</param>
		// Token: 0x06000100 RID: 256 RVA: 0x00003A90 File Offset: 0x00001C90
		protected GeographyPoint(CoordinateSystem coordinateSystem, SpatialImplementation creator)
			: base(coordinateSystem, creator)
		{
		}

		/// <summary>Gets the latitude.</summary>
		/// <returns>The latitude.</returns>
		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000101 RID: 257
		public abstract double Latitude { get; }

		/// <summary>Gets the longitude.</summary>
		/// <returns>The longitude.</returns>
		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000102 RID: 258
		public abstract double Longitude { get; }

		/// <summary>Gets the nullable Z.</summary>
		/// <returns>The nullable Z.</returns>
		/// <remarks>Z is the altitude portion of position.</remarks>
		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000103 RID: 259
		public abstract double? Z { get; }

		/// <summary>Gets the nullable M.</summary>
		/// <returns>The nullable M.</returns>
		/// <remarks>M is the arbitrary measure associated with a position.</remarks>
		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000104 RID: 260
		public abstract double? M { get; }

		/// <summary>Creates a geography point using the specified latitude and longitude.</summary>
		/// <returns>The geography point that was created.</returns>
		/// <param name="latitude">The latitude.</param>
		/// <param name="longitude">The longitude.</param>
		// Token: 0x06000105 RID: 261 RVA: 0x00003A9C File Offset: 0x00001C9C
		public static GeographyPoint Create(double latitude, double longitude)
		{
			return GeographyPoint.Create(CoordinateSystem.DefaultGeography, latitude, longitude, null, null);
		}

		/// <summary>Creates a geography point using the specified latitude, longitude and dimension.</summary>
		/// <returns>The geography point that was created.</returns>
		/// <param name="latitude">The latitude.</param>
		/// <param name="longitude">The longitude.</param>
		/// <param name="z">The z dimension.</param>
		// Token: 0x06000106 RID: 262 RVA: 0x00003AC8 File Offset: 0x00001CC8
		public static GeographyPoint Create(double latitude, double longitude, double? z)
		{
			return GeographyPoint.Create(CoordinateSystem.DefaultGeography, latitude, longitude, z, null);
		}

		/// <summary>Creates a geography point using the specified latitude, longitude and dimensions.</summary>
		/// <returns>The geography point that was created.</returns>
		/// <param name="latitude">The latitude.</param>
		/// <param name="longitude">The longitude.</param>
		/// <param name="z">The z dimension.</param>
		/// <param name="m">The m dimension.</param>
		// Token: 0x06000107 RID: 263 RVA: 0x00003AEB File Offset: 0x00001CEB
		public static GeographyPoint Create(double latitude, double longitude, double? z, double? m)
		{
			return GeographyPoint.Create(CoordinateSystem.DefaultGeography, latitude, longitude, z, m);
		}

		/// <summary>Creates a geography point using the specified coordinate system, latitude, longitude and dimensions.</summary>
		/// <returns>The geography point that was created.</returns>
		/// <param name="coordinateSystem">The coordinate system to use.</param>
		/// <param name="latitude">The latitude.</param>
		/// <param name="longitude">The longitude.</param>
		/// <param name="z">The z dimension.</param>
		/// <param name="m">The m dimension.</param>
		// Token: 0x06000108 RID: 264 RVA: 0x00003AFC File Offset: 0x00001CFC
		public static GeographyPoint Create(CoordinateSystem coordinateSystem, double latitude, double longitude, double? z, double? m)
		{
			SpatialBuilder spatialBuilder = SpatialBuilder.Create();
			GeographyPipeline geographyPipeline = spatialBuilder.GeographyPipeline;
			geographyPipeline.SetCoordinateSystem(coordinateSystem);
			geographyPipeline.BeginGeography(SpatialType.Point);
			geographyPipeline.BeginFigure(new GeographyPosition(latitude, longitude, z, m));
			geographyPipeline.EndFigure();
			geographyPipeline.EndGeography();
			return (GeographyPoint)spatialBuilder.ConstructedGeography;
		}

		/// <summary>Determines whether this instance and another specified geography instance have the same value.</summary>
		/// <returns>true if the value of the value parameter is the same as this instance; otherwise, false.</returns>
		/// <param name="other">The geography to compare to this instance.</param>
		// Token: 0x06000109 RID: 265 RVA: 0x00003B4C File Offset: 0x00001D4C
		public bool Equals(GeographyPoint other)
		{
			bool? flag = base.BaseEquals(other);
			if (flag == null)
			{
				if (this.Latitude == other.Latitude && this.Longitude == other.Longitude)
				{
					double? z = this.Z;
					double? z2 = other.Z;
					if (z.GetValueOrDefault() == z2.GetValueOrDefault() && z != null == (z2 != null))
					{
						double? m = this.M;
						double? m2 = other.M;
						return m.GetValueOrDefault() == m2.GetValueOrDefault() && m != null == (m2 != null);
					}
				}
				return false;
			}
			return flag.GetValueOrDefault();
		}

		/// <summary>Determines whether this instance and the specified object have the same value.</summary>
		/// <returns>true if the value of the value parameter is the same as this instance; otherwise, false.</returns>
		/// <param name="obj">The object to compare to this instance.</param>
		// Token: 0x0600010A RID: 266 RVA: 0x00003BFB File Offset: 0x00001DFB
		public override bool Equals(object obj)
		{
			return this.Equals(obj as GeographyPoint);
		}

		/// <summary>Gets the hash code.</summary>
		/// <returns>The hash code.</returns>
		// Token: 0x0600010B RID: 267 RVA: 0x00003C0C File Offset: 0x00001E0C
		public override int GetHashCode()
		{
			CoordinateSystem coordinateSystem = base.CoordinateSystem;
			double[] array = new double[4];
			array[0] = (this.IsEmpty ? 0.0 : this.Latitude);
			array[1] = (this.IsEmpty ? 0.0 : this.Longitude);
			double[] array2 = array;
			int num = 2;
			double? z = this.Z;
			array2[num] = ((z != null) ? z.GetValueOrDefault() : 0.0);
			double[] array3 = array;
			int num2 = 3;
			double? m = this.M;
			array3[num2] = ((m != null) ? m.GetValueOrDefault() : 0.0);
			return Geography.ComputeHashCodeFor<double>(coordinateSystem, array);
		}
	}
}
