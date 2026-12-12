using System;

namespace System.Spatial
{
	/// <summary>
	/// One link of a geospatial pipeline
	/// </summary>
	// Token: 0x02000032 RID: 50
	public class SpatialPipeline
	{
		/// <summary> Initializes a new instance of the <see cref="T:System.Spatial.SpatialPipeline" /> class. </summary>
		// Token: 0x06000151 RID: 337 RVA: 0x000042AD File Offset: 0x000024AD
		public SpatialPipeline()
		{
			this.startingLink = this;
		}

		/// <summary> Initializes a new instance of the <see cref="T:System.Spatial.SpatialPipeline" /> class. </summary>
		/// <param name="geographyPipeline">The geography chain.</param>
		/// <param name="geometryPipeline">The geometry chain.</param>
		// Token: 0x06000152 RID: 338 RVA: 0x000042BC File Offset: 0x000024BC
		public SpatialPipeline(GeographyPipeline geographyPipeline, GeometryPipeline geometryPipeline)
		{
			this.geographyPipeline = geographyPipeline;
			this.geometryPipeline = geometryPipeline;
			this.startingLink = this;
		}

		/// <summary> Gets the geography side of the pipeline. </summary>
		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000153 RID: 339 RVA: 0x000042D9 File Offset: 0x000024D9
		public virtual GeographyPipeline GeographyPipeline
		{
			get
			{
				return this.geographyPipeline;
			}
		}

		/// <summary> Gets the geometry side of the pipeline. </summary>
		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000154 RID: 340 RVA: 0x000042E1 File Offset: 0x000024E1
		public virtual GeometryPipeline GeometryPipeline
		{
			get
			{
				return this.geometryPipeline;
			}
		}

		/// <summary> Gets or sets the starting link. </summary>
		/// <returns> The starting link. </returns>
		// Token: 0x1700002C RID: 44
		// (get) Token: 0x06000155 RID: 341 RVA: 0x000042E9 File Offset: 0x000024E9
		// (set) Token: 0x06000156 RID: 342 RVA: 0x000042F1 File Offset: 0x000024F1
		public SpatialPipeline StartingLink
		{
			get
			{
				return this.startingLink;
			}
			set
			{
				this.startingLink = value;
			}
		}

		/// <summary>
		/// Performs an implicit conversion from <see cref="T:System.Spatial.SpatialPipeline" /> to <see cref="T:System.Spatial.GeographyPipeline" />.
		/// </summary>
		/// <param name="spatialPipeline">The spatial chain.</param>
		/// <returns>
		/// The result of the conversion.
		/// </returns>
		// Token: 0x06000157 RID: 343 RVA: 0x000042FA File Offset: 0x000024FA
		public static implicit operator GeographyPipeline(SpatialPipeline spatialPipeline)
		{
			if (spatialPipeline != null)
			{
				return spatialPipeline.GeographyPipeline;
			}
			return null;
		}

		/// <summary>
		/// Performs an implicit conversion from <see cref="T:System.Spatial.SpatialPipeline" /> to <see cref="T:System.Spatial.GeometryPipeline" />.
		/// </summary>
		/// <param name="spatialPipeline">The spatial chain.</param>
		/// <returns>
		/// The result of the conversion.
		/// </returns>
		// Token: 0x06000158 RID: 344 RVA: 0x00004307 File Offset: 0x00002507
		public static implicit operator GeometryPipeline(SpatialPipeline spatialPipeline)
		{
			if (spatialPipeline != null)
			{
				return spatialPipeline.GeometryPipeline;
			}
			return null;
		}

		/// <summary> Adds the next pipeline.</summary>
		/// <returns>The last pipesegment in the chain, usually the one just created.</returns>
		/// <param name="destination">The next pipeline.</param>
		// Token: 0x06000159 RID: 345 RVA: 0x00004314 File Offset: 0x00002514
		public virtual SpatialPipeline ChainTo(SpatialPipeline destination)
		{
			throw new NotImplementedException();
		}

		/// <summary>
		/// the geography side of the pipeline
		/// </summary>
		// Token: 0x04000019 RID: 25
		private GeographyPipeline geographyPipeline;

		/// <summary>
		/// the geometry side of the pipeline
		/// </summary>
		// Token: 0x0400001A RID: 26
		private GeometryPipeline geometryPipeline;

		/// <summary>
		/// A reference to the begining link of the chain
		/// useful for getting the startingLink when creating the chain fluently
		/// e.g.  new ForwardingSegment(new Node()).ChainTo(new Node()).ChainTo(new Node).StartingLink
		/// </summary>
		// Token: 0x0400001B RID: 27
		private SpatialPipeline startingLink;
	}
}
