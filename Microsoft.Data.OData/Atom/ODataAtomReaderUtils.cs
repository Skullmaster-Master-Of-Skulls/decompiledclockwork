using System;
using System.IO;
using System.Text;
using System.Xml;

namespace Microsoft.Data.OData.Atom
{
	/// <summary>
	/// Helper methods used by the OData reader for the ATOM format.
	/// </summary>
	// Token: 0x02000229 RID: 553
	internal static class ODataAtomReaderUtils
	{
		/// <summary>
		/// Creates an Xml reader over the specified stream with the provided settings.
		/// </summary>
		/// <param name="stream">The stream to create the XmlReader over.</param>
		/// <param name="encoding">The encoding to use to read the input.</param>
		/// <param name="messageReaderSettings">The OData message reader settings used to control the settings of the Xml reader.</param>
		/// <returns>An <see cref="T:System.Xml.XmlReader" /> instance configured with the provided settings.</returns>
		// Token: 0x06001169 RID: 4457 RVA: 0x00041238 File Offset: 0x0003F438
		internal static XmlReader CreateXmlReader(Stream stream, Encoding encoding, ODataMessageReaderSettings messageReaderSettings)
		{
			XmlReaderSettings xmlReaderSettings = ODataAtomReaderUtils.CreateXmlReaderSettings(messageReaderSettings);
			if (encoding != null)
			{
				return XmlReader.Create(new StreamReader(stream, encoding), xmlReaderSettings);
			}
			return XmlReader.Create(stream, xmlReaderSettings);
		}

		/// <summary>
		/// Parses the value of the m:null attribute and returns a boolean.
		/// </summary>
		/// <param name="attributeValue">The string value of the m:null attribute.</param>
		/// <returns>true if the value denotes that the element should be null; false otherwise.</returns>
		// Token: 0x0600116A RID: 4458 RVA: 0x00041264 File Offset: 0x0003F464
		internal static bool ReadMetadataNullAttributeValue(string attributeValue)
		{
			return XmlConvert.ToBoolean(attributeValue);
		}

		/// <summary>
		/// Creates a new XmlReaderSettings instance using the encoding.
		/// </summary>
		/// <param name="messageReaderSettings">Configuration settings of the OData reader.</param>
		/// <returns>The Xml reader settings to use for this reader.</returns>
		// Token: 0x0600116B RID: 4459 RVA: 0x0004126C File Offset: 0x0003F46C
		private static XmlReaderSettings CreateXmlReaderSettings(ODataMessageReaderSettings messageReaderSettings)
		{
			return new XmlReaderSettings
			{
				CheckCharacters = messageReaderSettings.CheckCharacters,
				ConformanceLevel = ConformanceLevel.Document,
				CloseInput = true,
				DtdProcessing = DtdProcessing.Prohibit
			};
		}
	}
}
