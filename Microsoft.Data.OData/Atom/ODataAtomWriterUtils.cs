using System;
using System.IO;
using System.Text;
using System.Xml;

namespace Microsoft.Data.OData.Atom
{
	/// <summary>
	/// Helper methods used by the OData writer for the ATOM format.
	/// </summary>
	// Token: 0x0200029A RID: 666
	internal static class ODataAtomWriterUtils
	{
		/// <summary>
		/// Creates an Xml writer over the specified stream, with the provided settings and encoding.
		/// </summary>
		/// <param name="stream">The stream to create the XmlWriter over.</param>
		/// <param name="messageWriterSettings">The OData message writer settings used to control the settings of the Xml writer.</param>
		/// <param name="encoding">The encoding used for writing.</param>
		/// <returns>An <see cref="T:System.Xml.XmlWriter" /> instance configured with the provided settings and encoding.</returns>
		// Token: 0x06001683 RID: 5763 RVA: 0x00051ED4 File Offset: 0x000500D4
		internal static XmlWriter CreateXmlWriter(Stream stream, ODataMessageWriterSettings messageWriterSettings, Encoding encoding)
		{
			XmlWriterSettings xmlWriterSettings = ODataAtomWriterUtils.CreateXmlWriterSettings(messageWriterSettings, encoding);
			XmlWriter xmlWriter = XmlWriter.Create(stream, xmlWriterSettings);
			if (messageWriterSettings.AlwaysUseDefaultXmlNamespaceForRootElement)
			{
				xmlWriter = new DefaultNamespaceCompensatingXmlWriter(xmlWriter);
			}
			return xmlWriter;
		}

		/// <summary>
		/// Write an error message.
		/// </summary>
		/// <param name="writer">The Xml writer to write to.</param>
		/// <param name="error">The error instance to write.</param>
		/// <param name="includeDebugInformation">A flag indicating whether error details should be written (in debug mode only) or not.</param>
		/// <param name="maxInnerErrorDepth">The maximumum number of nested inner errors to allow.</param>
		// Token: 0x06001684 RID: 5764 RVA: 0x00051F01 File Offset: 0x00050101
		internal static void WriteError(XmlWriter writer, ODataError error, bool includeDebugInformation, int maxInnerErrorDepth)
		{
			ErrorUtils.WriteXmlError(writer, error, includeDebugInformation, maxInnerErrorDepth);
		}

		/// <summary>
		/// Write the m:etag attribute with the given string value.
		/// </summary>
		/// <param name="writer">The Xml writer to write to.</param>
		/// <param name="etag">The string value of the ETag.</param>
		// Token: 0x06001685 RID: 5765 RVA: 0x00051F0C File Offset: 0x0005010C
		internal static void WriteETag(XmlWriter writer, string etag)
		{
			writer.WriteAttributeString("m", "etag", "http://schemas.microsoft.com/ado/2007/08/dataservices/metadata", etag);
		}

		/// <summary>
		/// Write the m:null attribute with a value of 'true'
		/// </summary>
		/// <param name="writer">The Xml writer to write to.</param>
		// Token: 0x06001686 RID: 5766 RVA: 0x00051F24 File Offset: 0x00050124
		internal static void WriteNullAttribute(XmlWriter writer)
		{
			writer.WriteAttributeString("m", "null", "http://schemas.microsoft.com/ado/2007/08/dataservices/metadata", "true");
		}

		/// <summary>
		/// Writes raw markup with the given writer, adding the xml:space="preserve" attribute to the element if the markup has leading or trailing whitespace.
		/// </summary>
		/// <param name="writer">The <see cref="T:System.Xml.XmlWriter" /> to write to.</param>
		/// <param name="value">A string containing the text to write.</param>
		// Token: 0x06001687 RID: 5767 RVA: 0x00051F40 File Offset: 0x00050140
		internal static void WriteRaw(XmlWriter writer, string value)
		{
			ODataAtomWriterUtils.WritePreserveSpaceAttributeIfNeeded(writer, value);
			writer.WriteRaw(value);
		}

		/// <summary>
		/// Writes a string with the given writer, adding the xml:space="preserve" attribute to the element if the string has leading or trailing whitespace.
		/// </summary>
		/// <param name="writer">The <see cref="T:System.Xml.XmlWriter" /> to write to.</param>
		/// <param name="value">The string to write as element text content.</param>
		// Token: 0x06001688 RID: 5768 RVA: 0x00051F50 File Offset: 0x00050150
		internal static void WriteString(XmlWriter writer, string value)
		{
			ODataAtomWriterUtils.WritePreserveSpaceAttributeIfNeeded(writer, value);
			writer.WriteString(value);
		}

		/// <summary>
		/// Creates a new XmlWriterSettings instance using the encoding.
		/// </summary>
		/// <param name="messageWriterSettings">Configuration settings of the OData writer.</param>
		/// <param name="encoding">Encoding to  use in the writer settings.</param>
		/// <returns>The Xml writer settings to use for this writer.</returns>
		// Token: 0x06001689 RID: 5769 RVA: 0x00051F60 File Offset: 0x00050160
		private static XmlWriterSettings CreateXmlWriterSettings(ODataMessageWriterSettings messageWriterSettings, Encoding encoding)
		{
			return new XmlWriterSettings
			{
				CheckCharacters = messageWriterSettings.CheckCharacters,
				ConformanceLevel = ConformanceLevel.Document,
				OmitXmlDeclaration = false,
				Encoding = (encoding ?? MediaTypeUtils.EncodingUtf8NoPreamble),
				NewLineHandling = NewLineHandling.Entitize,
				Indent = messageWriterSettings.Indent,
				CloseOutput = false
			};
		}

		/// <summary>
		/// Writes an xml:space="preserve" attribute if the given value starts or ends with whitespace.
		/// </summary>
		/// <param name="writer">The writer to use for writing out the attribute string.</param>
		/// <param name="value">The value to check for insignificant whitespace.</param>
		// Token: 0x0600168A RID: 5770 RVA: 0x00051FB8 File Offset: 0x000501B8
		private static void WritePreserveSpaceAttributeIfNeeded(XmlWriter writer, string value)
		{
			if (value == null)
			{
				return;
			}
			int length = value.Length;
			if (length > 0 && (char.IsWhiteSpace(value[0]) || char.IsWhiteSpace(value[length - 1])))
			{
				writer.WriteAttributeString("xml", "space", "http://www.w3.org/XML/1998/namespace", "preserve");
			}
		}
	}
}
