using System;
using System.IO;
using System.Text;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Class that hanldes writing top level raw values to a stream.
	/// </summary>
	// Token: 0x0200015E RID: 350
	internal sealed class RawValueWriter : IDisposable
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Data.OData.RawValueWriter" /> class.
		/// Initializes the TextWriter.
		/// </summary>
		/// <param name="settings">The writer settings.</param>
		/// <param name="stream">The stream.  It should be the same underlying stream the TextWriter uses.</param>
		/// <param name="encoding">The encoding to use in the text writer.</param>
		// Token: 0x06000993 RID: 2451 RVA: 0x0001DBA4 File Offset: 0x0001BDA4
		internal RawValueWriter(ODataMessageWriterSettings settings, Stream stream, Encoding encoding)
		{
			this.settings = settings;
			this.stream = stream;
			this.encoding = encoding;
			this.InitializeTextWriter();
		}

		/// <summary>
		/// Gets the text writer.
		/// </summary>
		// Token: 0x1700024F RID: 591
		// (get) Token: 0x06000994 RID: 2452 RVA: 0x0001DBC7 File Offset: 0x0001BDC7
		internal TextWriter TextWriter
		{
			get
			{
				return this.textWriter;
			}
		}

		/// <summary>
		/// Disposes the RawValueWriter. It flushes itself and then disposes its inner TextWriter.
		/// </summary>
		// Token: 0x06000995 RID: 2453 RVA: 0x0001DBCF File Offset: 0x0001BDCF
		public void Dispose()
		{
			this.textWriter.Dispose();
			this.textWriter = null;
		}

		/// <summary>
		/// Start writing a raw output. This should only be called once.
		/// </summary>
		// Token: 0x06000996 RID: 2454 RVA: 0x0001DBE3 File Offset: 0x0001BDE3
		internal void Start()
		{
			if (this.settings.HasJsonPaddingFunction())
			{
				this.textWriter.Write(this.settings.JsonPCallback);
				this.textWriter.Write("(");
			}
		}

		/// <summary>
		/// End the writing of a raw output. This should be the last thing called.
		/// </summary>
		// Token: 0x06000997 RID: 2455 RVA: 0x0001DC18 File Offset: 0x0001BE18
		internal void End()
		{
			if (this.settings.HasJsonPaddingFunction())
			{
				this.textWriter.Write(")");
			}
		}

		/// <summary>
		/// Converts the specified <paramref name="value" /> into its raw format and writes it to the output.
		/// The value has to be of primitive type. Only one WriteRawValue call should be made before this object gets disposed.
		/// </summary>
		/// <param name="value">The (non-binary) value to write.</param>
		/// <remarks>We do not accept binary values here; WriteBinaryValue should be used for binary data.</remarks>
		// Token: 0x06000998 RID: 2456 RVA: 0x0001DC38 File Offset: 0x0001BE38
		internal void WriteRawValue(object value)
		{
			string text;
			if (!AtomValueUtils.TryConvertPrimitiveToString(value, out text))
			{
				throw new ODataException(Strings.ODataUtils_CannotConvertValueToRawPrimitive(value.GetType().FullName));
			}
			this.textWriter.Write(text);
		}

		/// <summary>
		/// Flushes the RawValueWriter. 
		/// The call gets pushed to the TextWriter (if there is one). In production code, this is StreamWriter.Flush, which turns into Stream.Flush.
		/// In the synchronous case the underlying stream is the message stream itself, which will then Flush as well.
		/// In the async case the underlying stream is the async buffered stream, which ignores Flush call.
		/// </summary>
		// Token: 0x06000999 RID: 2457 RVA: 0x0001DC71 File Offset: 0x0001BE71
		internal void Flush()
		{
			if (this.TextWriter != null)
			{
				this.TextWriter.Flush();
			}
		}

		/// <summary>
		/// Initialized a new text writer over the message payload stream.
		/// </summary>
		/// <remarks>This can only be called if the text writer was not yet initialized or it has been closed.
		/// It can be called several times with CloseWriter calls in between though.</remarks>
		// Token: 0x0600099A RID: 2458 RVA: 0x0001DC88 File Offset: 0x0001BE88
		private void InitializeTextWriter()
		{
			Stream stream;
			if (MessageStreamWrapper.IsNonDisposingStream(this.stream) || this.stream is AsyncBufferedStream)
			{
				stream = this.stream;
			}
			else
			{
				stream = MessageStreamWrapper.CreateNonDisposingStream(this.stream);
			}
			this.textWriter = new StreamWriter(stream, this.encoding);
		}

		/// <summary>
		/// Writer settings.
		/// </summary>
		// Token: 0x04000381 RID: 897
		private readonly ODataMessageWriterSettings settings;

		/// <summary>
		/// Underlying stream. 
		/// </summary>
		// Token: 0x04000382 RID: 898
		private readonly Stream stream;

		/// <summary>
		/// Encoding that the TextWriter should use.
		/// </summary>
		// Token: 0x04000383 RID: 899
		private readonly Encoding encoding;

		/// <summary>
		/// TextWriter instance for writing values.
		/// </summary>
		// Token: 0x04000384 RID: 900
		private TextWriter textWriter;
	}
}
