using System;
using System.IO;
using System.Xml;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents an xml reader used by the ExchangeService to parse multi-response streams, 
	/// such as GetStreamingEvents. 
	/// </summary>
	/// <remarks>
	/// Necessary because the basic EwsServiceXmlReader does not 
	/// use normalization (see E14:60369), and in order to turn normalization off, it is 
	/// necessary to use an XmlTextReader, which does not allow the ConformanceLevel.Auto that
	/// a multi-response stream requires.
	/// If ever there comes a time we need to deal with multi-response streams with user-generated
	/// content, we will need to tackle that parsing problem separately.
	/// </remarks>
	// Token: 0x020000CF RID: 207
	internal class EwsServiceMultiResponseXmlReader : EwsServiceXmlReader
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.EwsServiceMultiResponseXmlReader" /> class.
		/// </summary>
		/// <param name="stream">The stream.</param>
		/// <param name="service">The service.</param>
		// Token: 0x06000966 RID: 2406 RVA: 0x0001E6F0 File Offset: 0x0001D6F0
		private EwsServiceMultiResponseXmlReader(Stream stream, ExchangeService service)
			: base(stream, service)
		{
		}

		/// <summary>
		/// Creates a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.EwsServiceMultiResponseXmlReader" /> class.
		/// </summary>
		/// <param name="stream">The stream.</param>
		/// <param name="service">The service.</param>
		/// <returns>an instance of EwsServiceMultiResponseXmlReader wrapped around the input stream.</returns>
		// Token: 0x06000967 RID: 2407 RVA: 0x0001E6FC File Offset: 0x0001D6FC
		internal static EwsServiceMultiResponseXmlReader Create(Stream stream, ExchangeService service)
		{
			return new EwsServiceMultiResponseXmlReader(stream, service);
		}

		/// <summary>
		/// Creates the XML reader.
		/// </summary>
		/// <param name="stream">The stream.</param>
		/// <returns>An XML reader to use.</returns>
		// Token: 0x06000968 RID: 2408 RVA: 0x0001E714 File Offset: 0x0001D714
		private static XmlReader CreateXmlReader(Stream stream)
		{
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings
			{
				ConformanceLevel = ConformanceLevel.Auto,
				ProhibitDtd = true,
				IgnoreComments = true,
				IgnoreProcessingInstructions = true,
				IgnoreWhitespace = true,
				XmlResolver = null
			};
			return XmlReader.Create(stream, xmlReaderSettings);
		}

		/// <summary>
		/// Initializes the XML reader.
		/// </summary>
		/// <param name="stream">The stream.</param>
		/// <returns>An XML reader to use.</returns>
		// Token: 0x06000969 RID: 2409 RVA: 0x0001E75A File Offset: 0x0001D75A
		protected override XmlReader InitializeXmlReader(Stream stream)
		{
			return EwsServiceMultiResponseXmlReader.CreateXmlReader(stream);
		}
	}
}
