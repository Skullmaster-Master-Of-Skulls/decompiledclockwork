using System;
using System.IO;

namespace System.Spatial
{
	/// <summary>
	/// The object to move spatial types to and from the WellKnownTextSql format
	/// </summary>
	// Token: 0x0200003B RID: 59
	public abstract class WellKnownTextSqlFormatter : SpatialFormatter<TextReader, TextWriter>
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Spatial.WellKnownTextSqlFormatter" /> class.</summary>
		/// <param name="creator">The implementation that created this instance.</param>
		// Token: 0x06000181 RID: 385 RVA: 0x000047ED File Offset: 0x000029ED
		protected WellKnownTextSqlFormatter(SpatialImplementation creator)
			: base(creator)
		{
		}

		/// <summary>Creates the implementation of the formatter.</summary>
		/// <returns>Returns the created WellKnownTextSqlFormatter implementation.</returns>
		// Token: 0x06000182 RID: 386 RVA: 0x000047F6 File Offset: 0x000029F6
		public static WellKnownTextSqlFormatter Create()
		{
			return SpatialImplementation.CurrentImplementation.CreateWellKnownTextSqlFormatter();
		}

		/// <summary>Creates the implementation of the formatter and checks whether the specified formatter has Z.</summary>
		/// <returns>The created WellKnownTextSqlFormatter.</returns>
		/// <param name="allowOnlyTwoDimensions">Restricts the formatter to allow only two dimensions.</param>
		// Token: 0x06000183 RID: 387 RVA: 0x00004802 File Offset: 0x00002A02
		public static WellKnownTextSqlFormatter Create(bool allowOnlyTwoDimensions)
		{
			return SpatialImplementation.CurrentImplementation.CreateWellKnownTextSqlFormatter(allowOnlyTwoDimensions);
		}
	}
}
