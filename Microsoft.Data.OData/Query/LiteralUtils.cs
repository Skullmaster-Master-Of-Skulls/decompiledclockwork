using System;
using System.IO;
using System.Spatial;

namespace Microsoft.Data.OData.Query
{
	/// <summary>
	/// Helper methods for with literals.
	/// </summary>
	// Token: 0x020000B0 RID: 176
	internal static class LiteralUtils
	{
		/// <summary>
		/// The formatter to create/format text to and from spatial.
		/// </summary>
		// Token: 0x17000104 RID: 260
		// (get) Token: 0x06000410 RID: 1040 RVA: 0x0000D468 File Offset: 0x0000B668
		private static WellKnownTextSqlFormatter Formatter
		{
			get
			{
				return SpatialImplementation.CurrentImplementation.CreateWellKnownTextSqlFormatter(false);
			}
		}

		/// <summary>
		/// Parse the given text as a Geography literal.
		/// </summary>
		/// <param name="text">The text to parse.</param>
		/// <returns>The Geography object if succeeded, else a ParseErrorException is thrown.</returns>
		// Token: 0x06000411 RID: 1041 RVA: 0x0000D478 File Offset: 0x0000B678
		internal static Geography ParseGeography(string text)
		{
			Geography geography;
			using (StringReader stringReader = new StringReader(text))
			{
				geography = LiteralUtils.Formatter.Read<Geography>(stringReader);
			}
			return geography;
		}

		/// <summary>
		/// Parse the given text as a Geometry literal.
		/// </summary>
		/// <param name="text">The text to parse.</param>
		/// <returns>The Geometry object if succeeded, else a ParseErrorException is thrown.</returns>
		// Token: 0x06000412 RID: 1042 RVA: 0x0000D4B8 File Offset: 0x0000B6B8
		internal static Geometry ParseGeometry(string text)
		{
			Geometry geometry;
			using (StringReader stringReader = new StringReader(text))
			{
				geometry = LiteralUtils.Formatter.Read<Geometry>(stringReader);
			}
			return geometry;
		}

		/// <summary>
		/// Convert to string the given Geography instance.
		/// </summary>
		/// <param name="instance">Instance to convert.</param>
		/// <returns>Well-known text representation.</returns>
		// Token: 0x06000413 RID: 1043 RVA: 0x0000D4F8 File Offset: 0x0000B6F8
		internal static string ToWellKnownText(Geography instance)
		{
			return LiteralUtils.Formatter.Write(instance);
		}

		/// <summary>
		/// Convert to string the given Geometry instance.
		/// </summary>
		/// <param name="instance">Instance to convert.</param>
		/// <returns>Well-known text representation.</returns>
		// Token: 0x06000414 RID: 1044 RVA: 0x0000D505 File Offset: 0x0000B705
		internal static string ToWellKnownText(Geometry instance)
		{
			return LiteralUtils.Formatter.Write(instance);
		}
	}
}
