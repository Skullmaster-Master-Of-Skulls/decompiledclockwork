using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Xml;
using Microsoft.Data.Edm;
using Microsoft.Data.Edm.Csdl;
using Microsoft.Data.Edm.Validation;
using Microsoft.Data.OData.Atom;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Implementation of the OData input for metadata documents.
	/// </summary>
	// Token: 0x02000201 RID: 513
	internal sealed class ODataMetadataInputContext : ODataInputContext
	{
		/// <summary>Constructor.</summary>
		/// <param name="format">The format for this input context.</param>
		/// <param name="messageStream">The stream to read data from.</param>
		/// <param name="encoding">The encoding to use to read the input.</param>
		/// <param name="messageReaderSettings">Configuration settings of the OData reader.</param>
		/// <param name="version">The OData protocol version to be used for reading the payload.</param>
		/// <param name="readingResponse">true if reading a response message; otherwise false.</param>
		/// <param name="synchronous">true if the input should be read synchronously; false if it should be read asynchronously.</param>
		/// <param name="model">The model to use.</param>
		/// <param name="urlResolver">The optional URL resolver to perform custom URL resolution for URLs read from the payload.</param>
		// Token: 0x06000F90 RID: 3984 RVA: 0x00037F90 File Offset: 0x00036190
		internal ODataMetadataInputContext(ODataFormat format, Stream messageStream, Encoding encoding, ODataMessageReaderSettings messageReaderSettings, ODataVersion version, bool readingResponse, bool synchronous, IEdmModel model, IODataUrlResolver urlResolver)
			: base(format, messageReaderSettings, version, readingResponse, synchronous, model, urlResolver)
		{
			ExceptionUtils.CheckArgumentNotNull<ODataFormat>(format, "format");
			ExceptionUtils.CheckArgumentNotNull<ODataMessageReaderSettings>(messageReaderSettings, "messageReaderSettings");
			try
			{
				this.baseXmlReader = ODataAtomReaderUtils.CreateXmlReader(messageStream, encoding, messageReaderSettings);
				this.xmlReader = new BufferingXmlReader(this.baseXmlReader, null, messageReaderSettings.BaseUri, false, messageReaderSettings.MessageQuotas.MaxNestingDepth, messageReaderSettings.ReaderBehavior.ODataNamespace);
			}
			catch (Exception ex)
			{
				if (ExceptionUtils.IsCatchableExceptionType(ex) && messageStream != null)
				{
					messageStream.Dispose();
				}
				throw;
			}
		}

		/// <summary>
		/// Read a metadata document. 
		/// This method reads the metadata document from the input and returns 
		/// an <see cref="T:Microsoft.Data.Edm.IEdmModel" /> that represents the read metadata document.
		/// </summary>
		/// <returns>An <see cref="T:Microsoft.Data.Edm.IEdmModel" /> representing the read metadata document.</returns>
		// Token: 0x06000F91 RID: 3985 RVA: 0x00038030 File Offset: 0x00036230
		internal override IEdmModel ReadMetadataDocument()
		{
			return this.ReadMetadataDocumentImplementation();
		}

		/// <summary>
		/// Disposes the input context.
		/// </summary>
		// Token: 0x06000F92 RID: 3986 RVA: 0x00038038 File Offset: 0x00036238
		protected override void DisposeImplementation()
		{
			try
			{
				if (this.baseXmlReader != null)
				{
					((IDisposable)this.baseXmlReader).Dispose();
				}
			}
			finally
			{
				this.baseXmlReader = null;
				this.xmlReader = null;
			}
		}

		/// <summary>
		/// This methods reads the metadata from the input and returns an <see cref="T:Microsoft.Data.Edm.IEdmModel" />
		/// representing the read metadata information.
		/// </summary>
		/// <returns>An <see cref="T:Microsoft.Data.Edm.IEdmModel" /> instance representing the read metadata.</returns>
		// Token: 0x06000F93 RID: 3987 RVA: 0x0003807C File Offset: 0x0003627C
		private IEdmModel ReadMetadataDocumentImplementation()
		{
			IEdmModel edmModel;
			IEnumerable<EdmError> enumerable;
			if (!EdmxReader.TryParse(this.xmlReader, out edmModel, out enumerable))
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (EdmError edmError in enumerable)
				{
					stringBuilder.AppendLine(edmError.ToString());
				}
				throw new ODataException(Strings.ODataMetadataInputContext_ErrorReadingMetadata(stringBuilder.ToString()));
			}
			edmModel.LoadODataAnnotations(base.MessageReaderSettings.MessageQuotas.MaxEntityPropertyMappingsPerType);
			return edmModel;
		}

		/// <summary>The XML reader used to parse the input.</summary>
		/// <remarks>Do not use this to actually read the input, instead use the xmlReader.</remarks>
		// Token: 0x04000587 RID: 1415
		private XmlReader baseXmlReader;

		/// <summary>The XML reader to read from.</summary>
		// Token: 0x04000588 RID: 1416
		private BufferingXmlReader xmlReader;
	}
}
