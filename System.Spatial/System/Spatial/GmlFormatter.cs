using System;
using System.Xml;

namespace System.Spatial
{
	/// <summary>
	///   The object to move spatial types to and from the GML format
	/// </summary>
	// Token: 0x0200003A RID: 58
	public abstract class GmlFormatter : SpatialFormatter<XmlReader, XmlWriter>
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Spatial.GmlFormatter" /> class.</summary>
		/// <param name="creator">The implementation that created this instance.</param>
		// Token: 0x0600017F RID: 383 RVA: 0x000047D8 File Offset: 0x000029D8
		protected GmlFormatter(SpatialImplementation creator)
			: base(creator)
		{
		}

		/// <summary>Creates the implementation of the formatter.</summary>
		/// <returns>The created GmlFormatter implementation.</returns>
		// Token: 0x06000180 RID: 384 RVA: 0x000047E1 File Offset: 0x000029E1
		public static GmlFormatter Create()
		{
			return SpatialImplementation.CurrentImplementation.CreateGmlFormatter();
		}
	}
}
