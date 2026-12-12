using System;
using System.IO;
using System.Spatial;

namespace Microsoft.Data.Spatial
{
	/// <summary>
	/// The object to move spatial types to and from the WellKnownTextSql format
	/// </summary>
	// Token: 0x02000045 RID: 69
	internal class WellKnownTextSqlFormatterImplementation : WellKnownTextSqlFormatter
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Data.Spatial.WellKnownTextSqlFormatterImplementation" /> class.
		/// </summary>
		/// <param name="creator">The implementation that created this instance.</param>
		// Token: 0x060001C3 RID: 451 RVA: 0x00005259 File Offset: 0x00003459
		internal WellKnownTextSqlFormatterImplementation(SpatialImplementation creator)
			: base(creator)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Data.Spatial.WellKnownTextSqlFormatterImplementation" /> class.
		/// </summary>
		/// <param name="creator">The implementation that created this instance.</param>
		/// <param name="allowOnlyTwoDimensions">restricts the reader to allow only two dimensions.</param>
		// Token: 0x060001C4 RID: 452 RVA: 0x00005262 File Offset: 0x00003462
		internal WellKnownTextSqlFormatterImplementation(SpatialImplementation creator, bool allowOnlyTwoDimensions)
			: base(creator)
		{
			this.allowOnlyTwoDimensions = allowOnlyTwoDimensions;
		}

		/// <summary>
		/// Create the writer
		/// </summary>
		/// <param name="target">The object that should be the target of the ISpatialPipeline writer.</param>
		/// <returns>A writer that implements ISpatialPipeline.</returns>
		// Token: 0x060001C5 RID: 453 RVA: 0x00005272 File Offset: 0x00003472
		public override SpatialPipeline CreateWriter(TextWriter target)
		{
			return new ForwardingSegment(new WellKnownTextSqlWriter(target, this.allowOnlyTwoDimensions));
		}

		/// <summary>
		/// Reads the geography.
		/// </summary>
		/// <param name="readerStream">The reader stream.</param>
		/// <param name="pipeline">The pipeline.</param>
		// Token: 0x060001C6 RID: 454 RVA: 0x0000528A File Offset: 0x0000348A
		protected override void ReadGeography(TextReader readerStream, SpatialPipeline pipeline)
		{
			new WellKnownTextSqlReader(pipeline, this.allowOnlyTwoDimensions).ReadGeography(readerStream);
		}

		/// <summary>
		/// Reads the geometry.
		/// </summary>
		/// <param name="readerStream">The reader stream.</param>
		/// <param name="pipeline">The pipeline.</param>
		// Token: 0x060001C7 RID: 455 RVA: 0x0000529E File Offset: 0x0000349E
		protected override void ReadGeometry(TextReader readerStream, SpatialPipeline pipeline)
		{
			new WellKnownTextSqlReader(pipeline, this.allowOnlyTwoDimensions).ReadGeometry(readerStream);
		}

		/// <summary>
		/// restricts the writer and reader to allow only two dimensions.
		/// </summary>
		// Token: 0x04000041 RID: 65
		private readonly bool allowOnlyTwoDimensions;
	}
}
