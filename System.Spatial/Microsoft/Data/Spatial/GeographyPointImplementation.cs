using System;
using System.Spatial;

namespace Microsoft.Data.Spatial
{
	/// <summary>
	/// This class is an implementation of Geography point.
	/// </summary>
	// Token: 0x02000056 RID: 86
	internal class GeographyPointImplementation : GeographyPoint
	{
		/// <summary>
		/// Point constructor
		/// </summary>
		/// <param name="coordinateSystem">CoordinateSystem</param>
		/// <param name="creator">The implementation that created this instance.</param>
		/// <param name="latitude">latitude</param>
		/// <param name="longitude">longitude</param>
		/// <param name="zvalue">Z</param>
		/// <param name="mvalue">M</param>
		// Token: 0x0600023C RID: 572 RVA: 0x000065AC File Offset: 0x000047AC
		internal GeographyPointImplementation(CoordinateSystem coordinateSystem, SpatialImplementation creator, double latitude, double longitude, double? zvalue, double? mvalue)
			: base(coordinateSystem, creator)
		{
			if (double.IsNaN(latitude) || double.IsInfinity(latitude))
			{
				throw new ArgumentException(Strings.InvalidPointCoordinate(latitude, "latitude"));
			}
			if (double.IsNaN(longitude) || double.IsInfinity(longitude))
			{
				throw new ArgumentException(Strings.InvalidPointCoordinate(longitude, "longitude"));
			}
			this.latitude = latitude;
			this.longitude = longitude;
			this.z = zvalue;
			this.m = mvalue;
		}

		/// <summary>
		/// Create a empty point
		/// </summary>
		/// <param name="coordinateSystem">CoordinateSystem</param>
		/// <param name="creator">The implementation that created this instance.</param>
		// Token: 0x0600023D RID: 573 RVA: 0x0000662F File Offset: 0x0000482F
		internal GeographyPointImplementation(CoordinateSystem coordinateSystem, SpatialImplementation creator)
			: base(coordinateSystem, creator)
		{
			this.latitude = double.NaN;
			this.longitude = double.NaN;
		}

		/// <summary>
		/// Latitude
		/// </summary>
		// Token: 0x17000052 RID: 82
		// (get) Token: 0x0600023E RID: 574 RVA: 0x00006657 File Offset: 0x00004857
		public override double Latitude
		{
			get
			{
				if (this.IsEmpty)
				{
					throw new NotSupportedException(Strings.Point_AccessCoordinateWhenEmpty);
				}
				return this.latitude;
			}
		}

		/// <summary>
		/// Longitude
		/// </summary>
		// Token: 0x17000053 RID: 83
		// (get) Token: 0x0600023F RID: 575 RVA: 0x00006672 File Offset: 0x00004872
		public override double Longitude
		{
			get
			{
				if (this.IsEmpty)
				{
					throw new NotSupportedException(Strings.Point_AccessCoordinateWhenEmpty);
				}
				return this.longitude;
			}
		}

		/// <summary>
		/// Is Point Empty
		/// </summary>
		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000240 RID: 576 RVA: 0x0000668D File Offset: 0x0000488D
		public override bool IsEmpty
		{
			get
			{
				return double.IsNaN(this.latitude);
			}
		}

		/// <summary>
		/// Nullable Z
		/// </summary>
		// Token: 0x17000055 RID: 85
		// (get) Token: 0x06000241 RID: 577 RVA: 0x0000669A File Offset: 0x0000489A
		public override double? Z
		{
			get
			{
				return this.z;
			}
		}

		/// <summary>
		/// Nullable M
		/// </summary>
		// Token: 0x17000056 RID: 86
		// (get) Token: 0x06000242 RID: 578 RVA: 0x000066A2 File Offset: 0x000048A2
		public override double? M
		{
			get
			{
				return this.m;
			}
		}

		/// <summary>
		/// Sends the current spatial object to the given sink
		/// </summary>
		/// <param name="pipeline">The spatial pipeline</param>
		// Token: 0x06000243 RID: 579 RVA: 0x000066AC File Offset: 0x000048AC
		public override void SendTo(GeographyPipeline pipeline)
		{
			base.SendTo(pipeline);
			pipeline.BeginGeography(SpatialType.Point);
			if (!this.IsEmpty)
			{
				pipeline.BeginFigure(new GeographyPosition(this.latitude, this.longitude, this.z, this.m));
				pipeline.EndFigure();
			}
			pipeline.EndGeography();
		}

		/// <summary>
		/// Latitude
		/// </summary>
		// Token: 0x04000069 RID: 105
		private double latitude;

		/// <summary>
		/// Longitude
		/// </summary>
		// Token: 0x0400006A RID: 106
		private double longitude;

		/// <summary>
		/// Z
		/// </summary>
		// Token: 0x0400006B RID: 107
		private double? z;

		/// <summary>
		/// M
		/// </summary>
		// Token: 0x0400006C RID: 108
		private double? m;
	}
}
