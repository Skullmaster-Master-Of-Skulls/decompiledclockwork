using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.Edm;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// RAW format output context. Used by RAW values and batch.
	/// </summary>
	// Token: 0x020001CC RID: 460
	internal sealed class ODataRawOutputContext : ODataOutputContext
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
		// Token: 0x06000E4C RID: 3660 RVA: 0x00032780 File Offset: 0x00030980
		internal ODataRawOutputContext(ODataFormat format, Stream messageStream, Encoding encoding, ODataMessageWriterSettings messageWriterSettings, bool writingResponse, bool synchronous, IEdmModel model, IODataUrlResolver urlResolver)
			: base(format, messageWriterSettings, writingResponse, synchronous, model, urlResolver)
		{
			try
			{
				this.messageOutputStream = messageStream;
				this.encoding = encoding;
				if (synchronous)
				{
					this.outputStream = messageStream;
				}
				else
				{
					this.asynchronousOutputStream = new AsyncBufferedStream(messageStream);
					this.outputStream = this.asynchronousOutputStream;
				}
			}
			catch
			{
				messageStream.Dispose();
				throw;
			}
		}

		/// <summary>
		/// The output stream to write the payload to.
		/// </summary>
		// Token: 0x1700030B RID: 779
		// (get) Token: 0x06000E4D RID: 3661 RVA: 0x000327EC File Offset: 0x000309EC
		internal Stream OutputStream
		{
			get
			{
				return this.outputStream;
			}
		}

		/// <summary>
		/// The text writer to use to write text into the payload.
		/// </summary>
		/// <remarks>
		/// InitializeRawValueWriter must be called before this is used.
		///
		/// Also, within this class we should be using RawValueWriter for everything. Ideally we wouldn't leak the TextWriter out, but
		/// the Batch writer needs it at the moment.
		/// </remarks>
		// Token: 0x1700030C RID: 780
		// (get) Token: 0x06000E4E RID: 3662 RVA: 0x000327F4 File Offset: 0x000309F4
		internal TextWriter TextWriter
		{
			get
			{
				return this.rawValueWriter.TextWriter;
			}
		}

		/// <summary>
		/// Synchronously flush the writer.
		/// </summary>
		// Token: 0x06000E4F RID: 3663 RVA: 0x00032801 File Offset: 0x00030A01
		internal void Flush()
		{
			if (this.rawValueWriter != null)
			{
				this.rawValueWriter.Flush();
			}
		}

		/// <summary>
		/// Asynchronously flush the writer.
		/// </summary>
		/// <returns>Task which represents the pending flush operation.</returns>
		/// <remarks>The method should not throw directly if the flush operation itself fails, it should instead return a faulted task.</remarks>
		// Token: 0x06000E50 RID: 3664 RVA: 0x00032843 File Offset: 0x00030A43
		internal Task FlushAsync()
		{
			return TaskUtils.GetTaskForSynchronousOperationReturningTask(delegate
			{
				if (this.rawValueWriter != null)
				{
					this.rawValueWriter.Flush();
				}
				return this.asynchronousOutputStream.FlushAsync();
			}).FollowOnSuccessWithTask((Task asyncBufferedStreamFlushTask) => this.messageOutputStream.FlushAsync());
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
		// Token: 0x06000E51 RID: 3665 RVA: 0x00032867 File Offset: 0x00030A67
		internal override void WriteInStreamError(ODataError error, bool includeDebugInformation)
		{
			if (this.outputInStreamErrorListener != null)
			{
				this.outputInStreamErrorListener.OnInStreamError();
			}
			throw new ODataException(Strings.ODataMessageWriter_CannotWriteInStreamErrorForRawValues);
		}

		/// <summary>
		/// Writes an <see cref="T:Microsoft.Data.OData.ODataError" /> into the message payload.
		/// </summary>
		/// <param name="error">The error to write.</param>
		/// <param name="includeDebugInformation">
		/// A flag indicating whether debug information (e.g., the inner error from the <paramref name="error" />) should 
		/// be included in the payload. This should only be used in debug scenarios.
		/// </param>
		/// <returns>Task which represents the pending write operation.</returns>
		/// <remarks>
		/// This method is called if the ODataMessageWriter.WriteError is called once some other
		/// write operation has already started.
		/// The method should write the in-stream error representation for the specific format into the current payload.
		/// Before the method is called no flush is performed on the output context or any active writer.
		/// It is the responsibility of this method to make sure that all the data up to this point are written before
		/// the in-stream error is written.
		/// It is the responsibility of this method to flush the output before the task finishes.
		/// </remarks>
		// Token: 0x06000E52 RID: 3666 RVA: 0x00032886 File Offset: 0x00030A86
		internal override Task WriteInStreamErrorAsync(ODataError error, bool includeDebugInformation)
		{
			if (this.outputInStreamErrorListener != null)
			{
				this.outputInStreamErrorListener.OnInStreamError();
			}
			throw new ODataException(Strings.ODataMessageWriter_CannotWriteInStreamErrorForRawValues);
		}

		/// <summary>
		/// Creates an <see cref="T:Microsoft.Data.OData.ODataBatchWriter" /> to write a batch of requests or responses.
		/// </summary>
		/// <param name="batchBoundary">The boundary string for the batch structure itself.</param>
		/// <returns>The created batch writer.</returns>
		/// <remarks>We don't plan to make this public!</remarks>
		/// <remarks>The write must flush the output when it's finished (inside the last Write call).</remarks>
		// Token: 0x06000E53 RID: 3667 RVA: 0x000328A5 File Offset: 0x00030AA5
		internal override ODataBatchWriter CreateODataBatchWriter(string batchBoundary)
		{
			return this.CreateODataBatchWriterImplementation(batchBoundary);
		}

		/// <summary>
		/// Asynchronously creates an <see cref="T:Microsoft.Data.OData.ODataBatchWriter" /> to write a batch of requests or responses.
		/// </summary>
		/// <param name="batchBoundary">The boundary string for the batch structure itself.</param>
		/// <returns>A running task for the created batch writer.</returns>
		/// <remarks>We don't plan to make this public!</remarks>
		/// <remarks>The write must flush the output when it's finished (inside the last Write call).</remarks>
		// Token: 0x06000E54 RID: 3668 RVA: 0x000328CC File Offset: 0x00030ACC
		internal override Task<ODataBatchWriter> CreateODataBatchWriterAsync(string batchBoundary)
		{
			return TaskUtils.GetTaskForSynchronousOperation<ODataBatchWriter>(() => this.CreateODataBatchWriterImplementation(batchBoundary));
		}

		/// <summary>
		/// Writes a single value as the message body.
		/// </summary>
		/// <param name="value">The value to write.</param>
		/// <remarks>It is the responsibility of this method to flush the output before the method returns.</remarks>
		// Token: 0x06000E55 RID: 3669 RVA: 0x000328FE File Offset: 0x00030AFE
		internal override void WriteValue(object value)
		{
			this.WriteValueImplementation(value);
			this.Flush();
		}

		/// <summary>
		/// Asynchronously writes a single value as the message body.
		/// </summary>
		/// <param name="value">The value to write.</param>
		/// <returns>A running task representing the writing of the value.</returns>
		/// <remarks>It is the responsibility of this method to flush the output before the task finishes.</remarks>
		// Token: 0x06000E56 RID: 3670 RVA: 0x00032934 File Offset: 0x00030B34
		internal override Task WriteValueAsync(object value)
		{
			return TaskUtils.GetTaskForSynchronousOperationReturningTask(delegate
			{
				this.WriteValueImplementation(value);
				return this.FlushAsync();
			});
		}

		/// <summary>
		/// Initialized a new text writer over the message payload stream.
		/// </summary>
		/// <remarks>This can only be called if the text writer was not yet initialized or it has been closed.
		/// It can be called several times with CloseWriter calls in between though.</remarks>
		// Token: 0x06000E57 RID: 3671 RVA: 0x00032966 File Offset: 0x00030B66
		internal void InitializeRawValueWriter()
		{
			this.rawValueWriter = new RawValueWriter(base.MessageWriterSettings, this.outputStream, this.encoding);
		}

		/// <summary>
		/// Closes the text writer.
		/// </summary>
		// Token: 0x06000E58 RID: 3672 RVA: 0x00032985 File Offset: 0x00030B85
		internal void CloseWriter()
		{
			this.rawValueWriter.Dispose();
			this.rawValueWriter = null;
		}

		/// <summary>
		/// Verifies the output context was not yet disposed, fails otherwise.
		/// </summary>
		// Token: 0x06000E59 RID: 3673 RVA: 0x00032999 File Offset: 0x00030B99
		internal void VerifyNotDisposed()
		{
			if (this.messageOutputStream == null)
			{
				throw new ObjectDisposedException(base.GetType().FullName);
			}
		}

		/// <summary>
		/// Flushes all buffered data to the underlying stream synchronously.
		/// </summary>
		// Token: 0x06000E5A RID: 3674 RVA: 0x000329B4 File Offset: 0x00030BB4
		internal void FlushBuffers()
		{
			if (this.asynchronousOutputStream != null)
			{
				this.asynchronousOutputStream.FlushSync();
			}
		}

		/// <summary>
		/// Flushes all buffered data to the underlying stream asynchronously.
		/// </summary>
		/// <returns>Task which represents the pending operation.</returns>
		// Token: 0x06000E5B RID: 3675 RVA: 0x000329C9 File Offset: 0x00030BC9
		internal Task FlushBuffersAsync()
		{
			if (this.asynchronousOutputStream != null)
			{
				return this.asynchronousOutputStream.FlushAsync();
			}
			return TaskUtils.CompletedTask;
		}

		/// <summary>
		/// Perform the actual cleanup work.
		/// </summary>
		/// <param name="disposing">If 'true' this method is called from user code; if 'false' it is called by the runtime.</param>
		// Token: 0x06000E5C RID: 3676 RVA: 0x000329E4 File Offset: 0x00030BE4
		protected override void Dispose(bool disposing)
		{
			base.Dispose(disposing);
			try
			{
				if (this.messageOutputStream != null)
				{
					if (this.rawValueWriter != null)
					{
						this.rawValueWriter.Flush();
					}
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
				this.outputStream = null;
				this.rawValueWriter = null;
			}
		}

		/// <summary>
		/// Writes a single value as the message body.
		/// </summary>
		/// <param name="value">The value to write.</param>
		/// <remarks>Once the method returns all the data should be written, the only other call after this will be Dispose on the output context.</remarks>
		// Token: 0x06000E5D RID: 3677 RVA: 0x00032A6C File Offset: 0x00030C6C
		private void WriteValueImplementation(object value)
		{
			byte[] array = value as byte[];
			if (array != null)
			{
				this.OutputStream.Write(array, 0, array.Length);
				return;
			}
			this.InitializeRawValueWriter();
			this.rawValueWriter.Start();
			this.rawValueWriter.WriteRawValue(value);
			this.rawValueWriter.End();
		}

		/// <summary>
		/// Creates a batch writer.
		/// </summary>
		/// <param name="batchBoundary">The boundary string for the batch structure itself.</param>
		/// <returns>The newly created batch writer.</returns>
		// Token: 0x06000E5E RID: 3678 RVA: 0x00032ABC File Offset: 0x00030CBC
		private ODataBatchWriter CreateODataBatchWriterImplementation(string batchBoundary)
		{
			this.encoding = this.encoding ?? MediaTypeUtils.EncodingUtf8NoPreamble;
			ODataBatchWriter odataBatchWriter = new ODataBatchWriter(this, batchBoundary);
			this.outputInStreamErrorListener = odataBatchWriter;
			return odataBatchWriter;
		}

		/// <summary>The encoding to use for the output.</summary>
		// Token: 0x040004B4 RID: 1204
		private Encoding encoding;

		/// <summary>The message output stream.</summary>
		// Token: 0x040004B5 RID: 1205
		private Stream messageOutputStream;

		/// <summary>The asynchronous output stream if we're writing asynchronously.</summary>
		// Token: 0x040004B6 RID: 1206
		private AsyncBufferedStream asynchronousOutputStream;

		/// <summary>The output stream to write to (both sync and async cases).</summary>
		// Token: 0x040004B7 RID: 1207
		private Stream outputStream;

		/// <summary>Listener to notify when writing in-stream errors.</summary>
		// Token: 0x040004B8 RID: 1208
		private IODataOutputInStreamErrorListener outputInStreamErrorListener;

		/// <summary>RawValueWriter used to write actual values to the stream.</summary>
		// Token: 0x040004B9 RID: 1209
		private RawValueWriter rawValueWriter;
	}
}
