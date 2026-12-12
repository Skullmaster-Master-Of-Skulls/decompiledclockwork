using System;
using System.Spatial;
using System.Xml;

namespace Microsoft.Data.Spatial
{
	/// <summary>
	/// The object to move spatial types to and from the GML format
	/// </summary>
	// Token: 0x02000047 RID: 71
	internal class GmlFormatterImplementation : GmlFormatter
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Data.Spatial.GmlFormatterImplementation" /> class.
		/// </summary>
		/// <param name="creator">The implementation that created this instance.</param>
		// Token: 0x060001DA RID: 474 RVA: 0x000057C5 File Offset: 0x000039C5
		internal GmlFormatterImplementation(SpatialImplementation creator)
			: base(creator)
		{
		}

		/// <summary>
		/// Create the writer
		/// </summary>
		/// <param name="target">The object that should be the target of the ISpatialPipeline writer.</param>
		/// <returns>A writer that implements ISpatialPipeline.</returns>
		// Token: 0x060001DB RID: 475 RVA: 0x000057CE File Offset: 0x000039CE
		public override SpatialPipeline CreateWriter(XmlWriter target)
		{
			return new ForwardingSegment(new GmlWriter(target));
		}

		/// <summary>
		/// Reads the geography.
		/// </summary>
		/// <param name="readerStream">The reader stream.</param>
		/// <param name="pipeline">The pipeline.</param>
		// Token: 0x060001DC RID: 476 RVA: 0x000057E0 File Offset: 0x000039E0
		protected override void ReadGeography(XmlReader readerStream, SpatialPipeline pipeline)
		{
			new GmlReader(pipeline).ReadGeography(readerStream);
		}

		/// <summary>
		/// Reads the geometry.
		/// </summary>
		/// <param name="readerStream">The reader stream.</param>
		/// <param name="pipeline">The pipeline.</param>
		// Token: 0x060001DD RID: 477 RVA: 0x000057EE File Offset: 0x000039EE
		protected override void ReadGeometry(XmlReader readerStream, SpatialPipeline pipeline)
		{
			new GmlReader(pipeline).ReadGeometry(readerStream);
		}
	}
}
