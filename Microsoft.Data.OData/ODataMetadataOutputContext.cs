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
	/// RAW format output context.
	/// </summary>
	// Token: 0x020001CB RID: 459
	internal sealed class ODataMetadataOutputContext : ODataOutputContext
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="format">The format for this output context.</param>
		/// <param name="messageStream">The message stream to write the payload to.</param>
		/// <param name="encoding">The encoding to use for the payload.</param>
		/// <param name="messageWriterSettings">Configuration settings of the OData writer.</param>
		/// <param name="writingResponse">true if writing a response message; otherwise false.</param>
		/// <param name="synchronous">true if the output should be written synchronously; false if it should be written asynchronously.</param>
		/// <param name="model">The model to use.</param>
		/// <param name="urlResolver">The optional URL resolver to perform custom URL resolution for URLs written to the payload.</param>
		// Token: 0x06000E47 RID: 3655 RVA: 0x00032610 File Offset: 0x00030810
		internal ODataMetadataOutputContext(ODataFormat format, Stream messageStream, Encoding encoding, ODataMessageWriterSettings messageWriterSettings, bool writingResponse, bool synchronous, IEdmModel model, IODataUrlResolver urlResolver)
			: base(format, messageWriterSettings, writingResponse, synchronous, model, urlResolver)
		{
			try
			{
				this.messageOutputStream = messageStream;
				this.xmlWriter = ODataAtomWriterUtils.CreateXmlWriter(messageStream, messageWriterSettings, encoding);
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
		/// Synchronously flush the writer.
		/// </summary>
		// Token: 0x06000E48 RID: 3656 RVA: 0x0003266C File Offset: 0x0003086C
		internal void Flush()
		{
			this.xmlWriter.Flush();
		}

		/// <summary>
		/// Writes an <see cref="T:Microsoft.Data.OData.ODataError" /> into the message payload.
		/// </summary>
		/// <param name="error">The error to write.</param>
		/// <param name="includeDebugInformation">
		/// A flag indicating whether debug information (e.g., the inner error from the <paramref name="error" />) should 
		/// be included in the payload. This should only be used in debug scenarios.
		/// </param>
		/// <remarks>
		/// This method is called if the ODataMessageWriter.WriteError is called once some other
		/// write operation has already started.
		/// The method should write the in-stream error representation for the specific format into the current payload.
		/// Before the method is called no flush is performed on the output context or any active writer.
		/// It is the responsibility of this method to flush the output before the method returns.
		/// </remarks>
		// Token: 0x06000E49 RID: 3657 RVA: 0x00032679 File Offset: 0x00030879
		internal override void WriteInStreamError(ODataError error, bool includeDebugInformation)
		{
			ODataAtomWriterUtils.WriteError(this.xmlWriter, error, includeDebugInformation, base.MessageWriterSettings.MessageQuotas.MaxNestingDepth);
			this.Flush();
		}

		/// <summary>
		/// Writes the metadata document as the message body.
		/// </summary>
		/// <remarks>It is the responsibility of this method to flush the output before the method returns.</remarks>
		// Token: 0x06000E4A RID: 3658 RVA: 0x000326A0 File Offset: 0x000308A0
		internal override void WriteMetadataDocument()
		{
			base.Model.SaveODataAnnotations();
			IEnumerable<EdmError> enumerable;
			if (!EdmxWriter.TryWriteEdmx(base.Model, this.xmlWriter, EdmxTarget.OData, out enumerable))
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (EdmError edmError in enumerable)
				{
					stringBuilder.AppendLine(edmError.ToString());
				}
				throw new ODataException(Strings.ODataMetadataOutputContext_ErrorWritingMetadata(stringBuilder.ToString()));
			}
			this.Flush();
		}

		/// <summary>
		/// Perform the actual cleanup work.
		/// </summary>
		/// <param name="disposing">If 'true' this method is called from user code; if 'false' it is called by the runtime.</param>
		// Token: 0x06000E4B RID: 3659 RVA: 0x0003272C File Offset: 0x0003092C
		protected override void Dispose(bool disposing)
		{
			base.Dispose(disposing);
			try
			{
				if (this.xmlWriter != null)
				{
					this.xmlWriter.Flush();
					this.messageOutputStream.Dispose();
				}
			}
			finally
			{
				this.messageOutputStream = null;
				this.xmlWriter = null;
			}
		}

		/// <summary>The message output stream.</summary>
		// Token: 0x040004B2 RID: 1202
		private Stream messageOutputStream;

		/// <summary>The XmlWriter to write to.</summary>
		// Token: 0x040004B3 RID: 1203
		private XmlWriter xmlWriter;
	}
}
