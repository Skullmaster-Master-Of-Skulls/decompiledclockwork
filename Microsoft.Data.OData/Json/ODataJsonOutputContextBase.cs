using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.Edm;

namespace Microsoft.Data.OData.Json
{
	/// <summary>
	/// Base class for all JSON output contexts.
	/// </summary>
	// Token: 0x02000177 RID: 375
	internal abstract class ODataJsonOutputContextBase : ODataOutputContext
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="format">The format for this output context.</param>
		/// <param name="textWriter">The text writer to write to.</param>
		/// <param name="messageWriterSettings">Configuration settings of the OData writer.</param>
		/// <param name="model">The model to use.</param>
		// Token: 0x06000AA5 RID: 2725 RVA: 0x00023705 File Offset: 0x00021905
		protected internal ODataJsonOutputContextBase(ODataFormat format, TextWriter textWriter, ODataMessageWriterSettings messageWriterSettings, IEdmModel model)
			: base(format, messageWriterSettings, false, true, model, null)
		{
			this.textWriter = textWriter;
			this.jsonWriter = new JsonWriter(this.textWriter, messageWriterSettings.Indent, format);
		}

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
		// Token: 0x06000AA6 RID: 2726 RVA: 0x00023734 File Offset: 0x00021934
		protected internal ODataJsonOutputContextBase(ODataFormat format, Stream messageStream, Encoding encoding, ODataMessageWriterSettings messageWriterSettings, bool writingResponse, bool synchronous, IEdmModel model, IODataUrlResolver urlResolver)
			: base(format, messageWriterSettings, writingResponse, synchronous, model, urlResolver)
		{
			try
			{
				this.messageOutputStream = messageStream;
				Stream stream;
				if (synchronous)
				{
					stream = messageStream;
				}
				else
				{
					this.asynchronousOutputStream = new AsyncBufferedStream(messageStream);
					stream = this.asynchronousOutputStream;
				}
				this.textWriter = new StreamWriter(stream, encoding);
				this.jsonWriter = new JsonWriter(this.textWriter, messageWriterSettings.Indent, format);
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
		/// Returns the <see cref="P:Microsoft.Data.OData.Json.ODataJsonOutputContextBase.JsonWriter" /> which is to be used to write the content of the message.
		/// </summary>
		// Token: 0x17000282 RID: 642
		// (get) Token: 0x06000AA7 RID: 2727 RVA: 0x000237C0 File Offset: 0x000219C0
		internal IJsonWriter JsonWriter
		{
			get
			{
				return this.jsonWriter;
			}
		}

		/// <summary>
		/// Check if the object has been disposed; called from all public API methods. Throws an ObjectDisposedException if the object
		/// has already been disposed.
		/// </summary>
		// Token: 0x06000AA8 RID: 2728 RVA: 0x000237C8 File Offset: 0x000219C8
		internal void VerifyNotDisposed()
		{
			if (this.messageOutputStream == null)
			{
				throw new ObjectDisposedException(base.GetType().FullName);
			}
		}

		/// <summary>
		/// Synchronously flush the writer.
		/// </summary>
		// Token: 0x06000AA9 RID: 2729 RVA: 0x000237E3 File Offset: 0x000219E3
		internal void Flush()
		{
			this.jsonWriter.Flush();
		}

		/// <summary>
		/// Asynchronously flush the writer.
		/// </summary>
		/// <returns>Task which represents the pending flush operation.</returns>
		/// <remarks>The method should not throw directly if the flush operation itself fails, it should instead return a faulted task.</remarks>
		// Token: 0x06000AAA RID: 2730 RVA: 0x00023815 File Offset: 0x00021A15
		internal Task FlushAsync()
		{
			return TaskUtils.GetTaskForSynchronousOperationReturningTask(delegate
			{
				this.jsonWriter.Flush();
				return this.asynchronousOutputStream.FlushAsync();
			}).FollowOnSuccessWithTask((Task asyncBufferedStreamFlushTask) => this.messageOutputStream.FlushAsync());
		}

		/// <summary>
		/// Perform the actual cleanup work.
		/// </summary>
		/// <param name="disposing">If 'true' this method is called from user code; if 'false' it is called by the runtime.</param>
		// Token: 0x06000AAB RID: 2731 RVA: 0x0002383C File Offset: 0x00021A3C
		protected override void Dispose(bool disposing)
		{
			base.Dispose(disposing);
			try
			{
				if (this.messageOutputStream != null)
				{
					this.jsonWriter.Flush();
					if (this.asynchronousOutputStream != null)
					{
						this.asynchronousOutputStream.FlushSync();
						this.asynchronousOutputStream.Dispose();
					}
					this.messageOutputStream.Dispose();
				}
			}
			finally
			{
				this.messageOutputStream = null;
				this.asynchronousOutputStream = null;
				this.textWriter = null;
				this.jsonWriter = null;
			}
		}

		/// <summary>An in-stream error listener to notify when in-stream error is to be written. Or null if we don't need to notify anybody.</summary>
		// Token: 0x040003F3 RID: 1011
		protected IODataOutputInStreamErrorListener outputInStreamErrorListener;

		/// <summary>The message output stream.</summary>
		// Token: 0x040003F4 RID: 1012
		private Stream messageOutputStream;

		/// <summary>The asynchronous output stream if we're writing asynchronously.</summary>
		// Token: 0x040003F5 RID: 1013
		private AsyncBufferedStream asynchronousOutputStream;

		/// <summary>The text writer created for the output stream.</summary>
		// Token: 0x040003F6 RID: 1014
		private TextWriter textWriter;

		/// <summary>The JSON writer to write to.</summary>
		/// <remarks>This field is also used to determine if the output context has been disposed already.</remarks>
		// Token: 0x040003F7 RID: 1015
		private IJsonWriter jsonWriter;
	}
}
