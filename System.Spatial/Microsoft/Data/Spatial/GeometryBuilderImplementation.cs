using System;
using System.Collections.Generic;
using System.Linq;
using System.Spatial;

namespace Microsoft.Data.Spatial
{
	/// <summary>
	/// Builder for Geometry types
	/// </summary>
	// Token: 0x02000050 RID: 80
	internal class GeometryBuilderImplementation : GeometryPipeline, IGeometryProvider
	{
		/// <summary>
		/// Constructor
		/// </summary>
		/// <param name="creator">The implementation that created this instance.</param>
		// Token: 0x06000217 RID: 535 RVA: 0x00006194 File Offset: 0x00004394
		public GeometryBuilderImplementation(SpatialImplementation creator)
		{
			this.builder = new GeometryBuilderImplementation.GeometryTreeBuilder(creator);
		}

		/// <summary>
		/// Fires when the provider constructs a geometry object.
		/// </summary>
		// Token: 0x14000007 RID: 7
		// (add) Token: 0x06000218 RID: 536 RVA: 0x000061A8 File Offset: 0x000043A8
		// (remove) Token: 0x06000219 RID: 537 RVA: 0x000061B6 File Offset: 0x000043B6
		public event Action<Geometry> ProduceGeometry
		{
			add
			{
				this.builder.ProduceInstance += value;
			}
			remove
			{
				this.builder.ProduceInstance -= value;
			}
		}

		/// <summary>
		/// Constructed Geography
		/// </summary>
		// Token: 0x17000046 RID: 70
		// (get) Token: 0x0600021A RID: 538 RVA: 0x000061C4 File Offset: 0x000043C4
		public Geometry ConstructedGeometry
		{
			get
			{
				return this.builder.ConstructedInstance;
			}
		}

		/// <summary>
		/// Draw a point in the specified coordinate
		/// </summary>
		/// <param name="position">Next position</param>
		// Token: 0x0600021B RID: 539 RVA: 0x000061D1 File Offset: 0x000043D1
		public override void LineTo(GeometryPosition position)
		{
			this.builder.LineTo(position.X, position.Y, position.Z, position.M);
		}

		/// <summary>
		/// Begin drawing a figure
		/// </summary>
		/// <param name="position">Next position</param>
		// Token: 0x0600021C RID: 540 RVA: 0x000061F6 File Offset: 0x000043F6
		public override void BeginFigure(GeometryPosition position)
		{
			this.builder.BeginFigure(position.X, position.Y, position.Z, position.M);
		}

		/// <summary>
		/// Begin drawing a spatial object
		/// </summary>
		/// <param name="type">The spatial type of the object</param>
		// Token: 0x0600021D RID: 541 RVA: 0x0000621B File Offset: 0x0000441B
		public override void BeginGeometry(SpatialType type)
		{
			this.builder.BeginGeo(type);
		}

		/// <summary>
		/// Ends the current figure
		/// </summary>
		// Token: 0x0600021E RID: 542 RVA: 0x00006229 File Offset: 0x00004429
		public override void EndFigure()
		{
			this.builder.EndFigure();
		}

		/// <summary>
		/// Ends the current spatial object
		/// </summary>
		// Token: 0x0600021F RID: 543 RVA: 0x00006236 File Offset: 0x00004436
		public override void EndGeometry()
		{
			this.builder.EndGeo();
		}

		/// <summary>
		/// Setup the pipeline for reuse
		/// </summary>
		// Token: 0x06000220 RID: 544 RVA: 0x00006243 File Offset: 0x00004443
		public override void Reset()
		{
			this.builder.Reset();
		}

		/// <summary>
		/// Set the coordinate system
		/// </summary>
		/// <param name="coordinateSystem">The CoordinateSystem</param>
		// Token: 0x06000221 RID: 545 RVA: 0x00006250 File Offset: 0x00004450
		public override void SetCoordinateSystem(CoordinateSystem coordinateSystem)
		{
			Util.CheckArgumentNull(coordinateSystem, "coordinateSystem");
			this.builder.SetCoordinateSystem(coordinateSystem.EpsgId);
		}

		/// <summary>
		/// The tree builder
		/// </summary>
		// Token: 0x04000062 RID: 98
		private readonly SpatialTreeBuilder<Geometry> builder;

		/// <summary>
		/// Geography Tree Builder
		/// </summary>
		// Token: 0x02000051 RID: 81
		private class GeometryTreeBuilder : SpatialTreeBuilder<Geometry>
		{
			/// <summary>
			/// Initializes a new instance of the <see cref="T:Microsoft.Data.Spatial.GeometryBuilderImplementation.GeometryTreeBuilder" /> class.
			/// </summary>
			/// <param name="creator">The implementation that created this instance.</param>
			// Token: 0x06000222 RID: 546 RVA: 0x0000626E File Offset: 0x0000446E
			public GeometryTreeBuilder(SpatialImplementation creator)
			{
				Util.CheckArgumentNull(creator, "creator");
				this.creator = creator;
			}

			/// <summary>
			/// Set the coordinate system based on the given ID
			/// </summary>
			/// <param name="epsgId">The coordinate system ID to set. Null indicates the default should be used</param>
			// Token: 0x06000223 RID: 547 RVA: 0x00006288 File Offset: 0x00004488
			internal override void SetCoordinateSystem(int? epsgId)
			{
				this.buildCoordinateSystem = CoordinateSystem.Geometry(epsgId);
			}

			/// <summary>
			/// Create a new instance of Point
			/// </summary>
			/// <param name="isEmpty">Whether the point is empty</param>
			/// <param name="x">X</param>
			/// <param name="y">Y</param>
			/// <param name="z">Z</param>
			/// <param name="m">M</param>
			/// <returns>A new instance of point</returns>
			// Token: 0x06000224 RID: 548 RVA: 0x00006296 File Offset: 0x00004496
			protected override Geometry CreatePoint(bool isEmpty, double x, double y, double? z, double? m)
			{
				if (!isEmpty)
				{
					return new GeometryPointImplementation(this.buildCoordinateSystem, this.creator, x, y, z, m);
				}
				return new GeometryPointImplementation(this.buildCoordinateSystem, this.creator);
			}

			/// <summary>
			/// Create a new instance of T
			/// </summary>
			/// <param name="type">The spatial type to create</param>
			/// <param name="spatialData">The arguments</param>
			/// <returns>A new instance of T</returns>
			// Token: 0x06000225 RID: 549 RVA: 0x000062C4 File Offset: 0x000044C4
			protected override Geometry CreateShapeInstance(SpatialType type, IEnumerable<Geometry> spatialData)
			{
				switch (type)
				{
				case SpatialType.LineString:
					return new GeometryLineStringImplementation(this.buildCoordinateSystem, this.creator, spatialData.Cast<GeometryPoint>().ToArray<GeometryPoint>());
				case SpatialType.Polygon:
					return new GeometryPolygonImplementation(this.buildCoordinateSystem, this.creator, spatialData.Cast<GeometryLineString>().ToArray<GeometryLineString>());
				case SpatialType.MultiPoint:
					return new GeometryMultiPointImplementation(this.buildCoordinateSystem, this.creator, spatialData.Cast<GeometryPoint>().ToArray<GeometryPoint>());
				case SpatialType.MultiLineString:
					return new GeometryMultiLineStringImplementation(this.buildCoordinateSystem, this.creator, spatialData.Cast<GeometryLineString>().ToArray<GeometryLineString>());
				case SpatialType.MultiPolygon:
					return new GeometryMultiPolygonImplementation(this.buildCoordinateSystem, this.creator, spatialData.Cast<GeometryPolygon>().ToArray<GeometryPolygon>());
				case SpatialType.Collection:
					return new GeometryCollectionImplementation(this.buildCoordinateSystem, this.creator, spatialData.ToArray<Geometry>());
				default:
					return null;
				}
			}

			/// <summary>
			/// The implementation that created this instance.
			/// </summary>
			// Token: 0x04000063 RID: 99
			private readonly SpatialImplementation creator;

			/// <summary>
			/// CoordinateSystem for the building geography
			/// </summary>
			// Token: 0x04000064 RID: 100
			private CoordinateSystem buildCoordinateSystem;
		}
	}
}
