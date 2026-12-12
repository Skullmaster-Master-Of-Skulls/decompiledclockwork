using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;

namespace System.Spatial
{
	/// <summary>Represents the extensions to formatters.</summary>
	// Token: 0x02000013 RID: 19
	public static class FormatterExtensions
	{
		/// <summary>Writes the specified formatter.</summary>
		/// <returns>A string value of the formatted object.</returns>
		/// <param name="formatter">The formatter.</param>
		/// <param name="spatial">The spatial object.</param>
		// Token: 0x060000D1 RID: 209 RVA: 0x00003644 File Offset: 0x00001844
		public static string Write(this SpatialFormatter<TextReader, TextWriter> formatter, ISpatial spatial)
		{
			Util.CheckArgumentNull(formatter, "formatter");
			StringBuilder stringBuilder = new StringBuilder();
			using (TextWriter textWriter = new StringWriter(stringBuilder, CultureInfo.InvariantCulture))
			{
				formatter.Write(spatial, textWriter);
			}
			return stringBuilder.ToString();
		}

		/// <summary>Writes the specified formatter.</summary>
		/// <returns>A string value of the formatted object.</returns>
		/// <param name="formatter">The formatter.</param>
		/// <param name="spatial">The spatial object.</param>
		// Token: 0x060000D2 RID: 210 RVA: 0x00003698 File Offset: 0x00001898
		public static string Write(this SpatialFormatter<XmlReader, XmlWriter> formatter, ISpatial spatial)
		{
			Util.CheckArgumentNull(formatter, "formatter");
			StringBuilder stringBuilder = new StringBuilder();
			XmlWriterSettings xmlWriterSettings = new XmlWriterSettings
			{
				OmitXmlDeclaration = true
			};
			using (XmlWriter xmlWriter = XmlWriter.Create(stringBuilder, xmlWriterSettings))
			{
				formatter.Write(spatial, xmlWriter);
			}
			return stringBuilder.ToString();
		}
	}
}
