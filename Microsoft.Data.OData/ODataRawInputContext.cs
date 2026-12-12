using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.Edm;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Implementation of the OData input for RAW OData format (raw value and batch).
	/// </summary>
	// Token: 0x02000240 RID: 576
	internal sealed class ODataRawInputContext : ODataInputContext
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
		/// <param name="readerPayloadKind">The <see cref="T:Microsoft.Data.OData.ODataPayloadKind" /> to read.</param>
		// Token: 0x06001264 RID: 4708 RVA: 0x00045258 File Offset: 0x00043458
		internal ODataRawInputContext(ODataFormat format, Stream messageStream, Encoding encoding, ODataMessageReaderSettings messageReaderSettings, ODataVersion version, bool readingResponse, bool synchronous, IEdmModel model, IODataUrlResolver urlResolver, ODataPayloadKind readerPayloadKind)
			: base(format, messageReaderSettings, version, readingResponse, synchronous, model, urlResolver)
		{
			ExceptionUtils.CheckArgumentNotNull<ODataFormat>(format, "format");
			ExceptionUtils.CheckArgumentNotNull<ODataMessageReaderSettings>(messageReaderSettings, "messageReaderSettings");
			try
			{
				this.stream = messageStream;
				this.encoding = encoding;
				this.readerPayloadKind = readerPayloadKind;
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
		/// The stream of the raw input context.
		/// </summary>
		// Token: 0x170003E9 RID: 1001
		// (get) Token: 0x06001265 RID: 4709 RVA: 0x000452CC File Offset: 0x000434CC
		internal Stream Stream
		{
			get
			{
				return this.stream;
			}
		}

		/// <summary>
		/// Create a <see cref="T:Microsoft.Data.OData.ODataBatchReader" />.
		/// </summary>
		/// <param name="batchBoundary">The batch boundary to use.</param>
		/// <returns>The newly created <see cref="T:Microsoft.Data.OData.ODataCollectionReader" />.</returns>
		// Token: 0x06001266 RID: 4710 RVA: 0x000452D4 File Offset: 0x000434D4
		internal override ODataBatchReader CreateBatchReader(string batchBoundary)
		{
			return this.CreateBatchReaderImplementation(batchBoundary, true);
		}

		/// <summary>
		/// Asynchronously create a <see cref="T:Microsoft.Data.OData.ODataBatchReader" />.
		/// </summary>
		/// <param name="batchBoundary">The batch boundary to use.</param>
		/// <returns>Task which when completed returns the newly created <see cref="T:Microsoft.Data.OData.ODataCollectionReader" />.</returns>
		// Token: 0x06001267 RID: 4711 RVA: 0x000452FC File Offset: 0x000434FC
		internal override Task<ODataBatchReader> CreateBatchReaderAsync(string batchBoundary)
		{
			return TaskUtils.GetTaskForSynchronousOperation<ODataBatchReader>(() => this.CreateBatchReaderImplementation(batchBoundary, false));
		}

		/// <summary>
		/// Read a top-level value.
		/// </summary>
		/// <param name="expectedPrimitiveTypeReference">The expected primitive type for the value to be read; null if no expected type is available.</param>
		/// <returns>An <see cref="T:System.Object" /> representing the read value.</returns>
		// Token: 0x06001268 RID: 4712 RVA: 0x0004532E File Offset: 0x0004352E
		internal override object ReadValue(IEdmPrimitiveTypeReference expectedPrimitiveTypeReference)
		{
			return this.ReadValueImplementation(expectedPrimitiveTypeReference);
		}

		/// <summary>
		/// Asynchronously read a top-level value.
		/// </summary>
		/// <param name="expectedPrimitiveTypeReference">The expected type reference for the value to be read; null if no expected type is available.</param>
		/// <returns>Task which when completed returns an <see cref="T:System.Object" /> representing the read value.</returns>
		// Token: 0x06001269 RID: 4713 RVA: 0x00045354 File Offset: 0x00043554
		internal override Task<object> ReadValueAsync(IEdmPrimitiveTypeReference expectedPrimitiveTypeReference)
		{
			return TaskUtils.GetTaskForSynchronousOperation<object>(() => this.ReadValueImplementation(expectedPrimitiveTypeReference));
		}

		/// <summary>
		/// Disposes the input context.
		/// </summary>
		// Token: 0x0600126A RID: 4714 RVA: 0x00045388 File Offset: 0x00043588
		protected override void DisposeImplementation()
		{
			try
			{
				if (this.textReader != null)
				{
					this.textReader.Dispose();
				}
				else if (this.stream != null)
				{
					this.stream.Dispose();
				}
			}
			finally
			{
				this.textReader = null;
				this.stream = null;
			}
		}

		/// <summary>
		/// Create a <see cref="T:Microsoft.Data.OData.ODataBatchReader" />.
		/// </summary>
		/// <param name="batchBoundary">The batch boundary to use.</param>
		/// <param name="synchronous">If the reader should be created for synchronous or asynchronous API.</param>
		/// <returns>The newly created <see cref="T:Microsoft.Data.OData.ODataCollectionReader" />.</returns>
		// Token: 0x0600126B RID: 4715 RVA: 0x000453E0 File Offset: 0x000435E0
		private ODataBatchReader CreateBatchReaderImplementation(string batchBoundary, bool synchronous)
		{
			return new ODataBatchReader(this, batchBoundary, this.encoding, synchronous);
		}

		/// <summary>
		/// Read a top-level value.
		/// </summary>
		/// <param name="expectedPrimitiveTypeReference">The expected primitive type for the value to be read; null if no expected type is available.</param>
		/// <returns>An <see cref="T:System.Object" /> representing the read value.</returns>
		// Token: 0x0600126C RID: 4716 RVA: 0x000453F0 File Offset: 0x000435F0
		private object ReadValueImplementation(IEdmPrimitiveTypeReference expectedPrimitiveTypeReference)
		{
			bool flag;
			if (expectedPrimitiveTypeReference == null)
			{
				flag = this.readerPayloadKind == ODataPayloadKind.BinaryValue;
			}
			else
			{
				flag = expectedPrimitiveTypeReference.PrimitiveKind() == EdmPrimitiveTypeKind.Binary;
			}
			if (flag)
			{
				return this.ReadBinaryValue();
			}
			this.textReader = ((this.encoding == null) ? new StreamReader(this.stream) : new StreamReader(this.stream, this.encoding));
			return this.ReadRawValue(expectedPrimitiveTypeReference);
		}

		/// <summary>
		/// Read the binary value from the stream.
		/// </summary>
		/// <returns>A byte array containing all the data read.</returns>
		// Token: 0x0600126D RID: 4717 RVA: 0x00045458 File Offset: 0x00043658
		private byte[] ReadBinaryValue()
		{
			long num = 0L;
			List<byte[]> list = new List<byte[]>();
			byte[] array;
			int num2;
			do
			{
				array = new byte[4096];
				num2 = this.stream.Read(array, 0, array.Length);
				num += (long)num2;
				list.Add(array);
			}
			while (num2 == array.Length);
			array = new byte[num];
			for (int i = 0; i < list.Count - 1; i++)
			{
				Buffer.BlockCopy(list[i], 0, array, i * 4096, 4096);
			}
			Buffer.BlockCopy(list[list.Count - 1], 0, array, (list.Count - 1) * 4096, num2);
			return array;
		}

		/// <summary>
		/// Reads the content of a text reader as string and, if <paramref name="expectedPrimitiveTypeReference" /> is specified and primitive type conversion
		/// is enabled, converts the string to the expected type.
		/// </summary>
		/// <param name="expectedPrimitiveTypeReference">The expected type of the value being read or null if no type conversion should be performed.</param>
		/// <returns>The raw value that was read from the text reader either as string or converted to the provided <paramref name="expectedPrimitiveTypeReference" />.</returns>
		// Token: 0x0600126E RID: 4718 RVA: 0x000454FC File Offset: 0x000436FC
		private object ReadRawValue(IEdmPrimitiveTypeReference expectedPrimitiveTypeReference)
		{
			string text = this.textReader.ReadToEnd();
			object obj;
			if (expectedPrimitiveTypeReference != null && !base.MessageReaderSettings.DisablePrimitiveTypeConversion)
			{
				obj = AtomValueUtils.ConvertStringToPrimitive(text, expectedPrimitiveTypeReference);
			}
			else
			{
				obj = text;
			}
			return obj;
		}

		/// <summary>Use a buffer size of 4k that is read from the stream at a time.</summary>
		// Token: 0x040006A5 RID: 1701
		private const int BufferSize = 4096;

		/// <summary>The <see cref="T:Microsoft.Data.OData.ODataPayloadKind" /> to read.</summary>
		// Token: 0x040006A6 RID: 1702
		private readonly ODataPayloadKind readerPayloadKind;

		/// <summary>The encoding to use to read from the batch stream.</summary>
		// Token: 0x040006A7 RID: 1703
		private readonly Encoding encoding;

		/// <summary>The input stream to read the data from.</summary>
		// Token: 0x040006A8 RID: 1704
		private Stream stream;

		/// <summary>The text reader to read non-binary values from.</summary>
		// Token: 0x040006A9 RID: 1705
		private TextReader textReader;
	}
}
