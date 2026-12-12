using System;
using System.Collections.Generic;
using System.Text;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Class used by the <see cref="T:Microsoft.Data.OData.ODataBatchReader" /> to read the various pieces of a batch payload.
	/// </summary>
	/// <remarks>
	/// This stream separates a batch payload into multiple parts by scanning ahead and matching
	/// a boundary string against the current payload.
	/// </remarks>
	// Token: 0x020001DB RID: 475
	internal sealed class ODataBatchReaderStream
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="inputContext">The input context to read the content from.</param>
		/// <param name="batchBoundary">The boundary string for the batch structure itself.</param>
		/// <param name="batchEncoding">The encoding to use to read from the batch stream.</param>
		// Token: 0x06000EB7 RID: 3767 RVA: 0x00033D77 File Offset: 0x00031F77
		internal ODataBatchReaderStream(ODataRawInputContext inputContext, string batchBoundary, Encoding batchEncoding)
		{
			this.inputContext = inputContext;
			this.batchBoundary = batchBoundary;
			this.batchEncoding = batchEncoding;
			this.batchBuffer = new ODataBatchReaderStreamBuffer();
			this.lineBuffer = new byte[2000];
		}

		/// <summary>
		/// The boundary string for the batch structure itself.
		/// </summary>
		// Token: 0x1700031B RID: 795
		// (get) Token: 0x06000EB8 RID: 3768 RVA: 0x00033DAF File Offset: 0x00031FAF
		internal string BatchBoundary
		{
			get
			{
				return this.batchBoundary;
			}
		}

		/// <summary>
		/// The boundary string for the current changeset (only set when reading a changeset
		/// or an operation in a changeset).
		/// </summary>
		/// <remarks>When not reading a changeset (or operation in a changeset) this field is null.</remarks>
		// Token: 0x1700031C RID: 796
		// (get) Token: 0x06000EB9 RID: 3769 RVA: 0x00033DB7 File Offset: 0x00031FB7
		internal string ChangeSetBoundary
		{
			get
			{
				return this.changesetBoundary;
			}
		}

		/// <summary>
		/// The current boundary string to be used for reading with delimiter.
		/// </summary>
		/// <remarks>This is the changeset boundary when reading a changeset or the batch boundary otherwise.</remarks>
		// Token: 0x1700031D RID: 797
		// (get) Token: 0x06000EBA RID: 3770 RVA: 0x00033EC8 File Offset: 0x000320C8
		private IEnumerable<string> CurrentBoundaries
		{
			get
			{
				if (this.changesetBoundary != null)
				{
					yield return this.changesetBoundary;
				}
				yield return this.batchBoundary;
				yield break;
			}
		}

		/// <summary>
		/// The current encoding to use when reading from the stream.
		/// </summary>
		/// <remarks>This is the changeset encoding when reading a changeset or the batch encoding otherwise.</remarks>
		// Token: 0x1700031E RID: 798
		// (get) Token: 0x06000EBB RID: 3771 RVA: 0x00033EE5 File Offset: 0x000320E5
		private Encoding CurrentEncoding
		{
			get
			{
				return this.changesetEncoding ?? this.batchEncoding;
			}
		}

		/// <summary>
		/// Resets the changeset boundary at the end of the changeset.
		/// </summary>
		// Token: 0x06000EBC RID: 3772 RVA: 0x00033EF7 File Offset: 0x000320F7
		internal void ResetChangeSetBoundary()
		{
			this.changesetBoundary = null;
			this.changesetEncoding = null;
		}

		/// <summary>
		/// Skips all the data in the stream until a boundary is found.
		/// </summary>
		/// <param name="isEndBoundary">true if the boundary that was found is an end boundary; otherwise false.</param>
		/// <param name="isParentBoundary">true if the detected boundary is a parent boundary (i.e., the expected boundary is missing).</param>
		/// <returns>true if a boundary was found; otherwise false.</returns>
		// Token: 0x06000EBD RID: 3773 RVA: 0x00033F08 File Offset: 0x00032108
		internal bool SkipToBoundary(out bool isEndBoundary, out bool isParentBoundary)
		{
			this.EnsureBatchEncoding();
			ODataBatchReaderStreamScanResult odataBatchReaderStreamScanResult = ODataBatchReaderStreamScanResult.NoMatch;
			while (odataBatchReaderStreamScanResult != ODataBatchReaderStreamScanResult.Match)
			{
				int num;
				int num2;
				odataBatchReaderStreamScanResult = this.batchBuffer.ScanForBoundary(this.CurrentBoundaries, int.MaxValue, out num, out num2, out isEndBoundary, out isParentBoundary);
				switch (odataBatchReaderStreamScanResult)
				{
				case ODataBatchReaderStreamScanResult.NoMatch:
					if (this.underlyingStreamExhausted)
					{
						this.batchBuffer.SkipTo(this.batchBuffer.CurrentReadPosition + this.batchBuffer.NumberOfBytesInBuffer);
						return false;
					}
					this.underlyingStreamExhausted = this.batchBuffer.RefillFrom(this.inputContext.Stream, 8000);
					break;
				case ODataBatchReaderStreamScanResult.PartialMatch:
					if (this.underlyingStreamExhausted)
					{
						this.batchBuffer.SkipTo(this.batchBuffer.CurrentReadPosition + this.batchBuffer.NumberOfBytesInBuffer);
						return false;
					}
					this.underlyingStreamExhausted = this.batchBuffer.RefillFrom(this.inputContext.Stream, num);
					break;
				case ODataBatchReaderStreamScanResult.Match:
					this.batchBuffer.SkipTo(isParentBoundary ? num : (num2 + 1));
					return true;
				default:
					throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataBatchReaderStream_SkipToBoundary));
				}
			}
			throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataBatchReaderStream_SkipToBoundary));
		}

		/// <summary>
		/// Reads from the batch stream while ensuring that we stop reading at each boundary.
		/// </summary>
		/// <param name="userBuffer">The byte array to read bytes into.</param>
		/// <param name="userBufferOffset">The offset in the buffer where to start reading bytes into.</param>
		/// <param name="count">The number of bytes to read.</param>
		/// <returns>The number of bytes actually read.</returns>
		// Token: 0x06000EBE RID: 3774 RVA: 0x00034034 File Offset: 0x00032234
		internal int ReadWithDelimiter(byte[] userBuffer, int userBufferOffset, int count)
		{
			if (count == 0)
			{
				return 0;
			}
			int num = count;
			ODataBatchReaderStreamScanResult odataBatchReaderStreamScanResult = ODataBatchReaderStreamScanResult.NoMatch;
			while (num > 0 && odataBatchReaderStreamScanResult != ODataBatchReaderStreamScanResult.Match)
			{
				int num2;
				int num3;
				bool flag;
				bool flag2;
				odataBatchReaderStreamScanResult = this.batchBuffer.ScanForBoundary(this.CurrentBoundaries, num, out num2, out num3, out flag, out flag2);
				switch (odataBatchReaderStreamScanResult)
				{
				case ODataBatchReaderStreamScanResult.NoMatch:
				{
					if (this.batchBuffer.NumberOfBytesInBuffer >= num)
					{
						Buffer.BlockCopy(this.batchBuffer.Bytes, this.batchBuffer.CurrentReadPosition, userBuffer, userBufferOffset, num);
						this.batchBuffer.SkipTo(this.batchBuffer.CurrentReadPosition + num);
						return count;
					}
					int numberOfBytesInBuffer = this.batchBuffer.NumberOfBytesInBuffer;
					Buffer.BlockCopy(this.batchBuffer.Bytes, this.batchBuffer.CurrentReadPosition, userBuffer, userBufferOffset, numberOfBytesInBuffer);
					num -= numberOfBytesInBuffer;
					userBufferOffset += numberOfBytesInBuffer;
					if (this.underlyingStreamExhausted)
					{
						this.batchBuffer.SkipTo(this.batchBuffer.CurrentReadPosition + numberOfBytesInBuffer);
						return count - num;
					}
					this.underlyingStreamExhausted = this.batchBuffer.RefillFrom(this.inputContext.Stream, 8000);
					break;
				}
				case ODataBatchReaderStreamScanResult.PartialMatch:
				{
					if (this.underlyingStreamExhausted)
					{
						int num4 = Math.Min(this.batchBuffer.NumberOfBytesInBuffer, num);
						Buffer.BlockCopy(this.batchBuffer.Bytes, this.batchBuffer.CurrentReadPosition, userBuffer, userBufferOffset, num4);
						this.batchBuffer.SkipTo(this.batchBuffer.CurrentReadPosition + num4);
						num -= num4;
						return count - num;
					}
					int num5 = num2 - this.batchBuffer.CurrentReadPosition;
					Buffer.BlockCopy(this.batchBuffer.Bytes, this.batchBuffer.CurrentReadPosition, userBuffer, userBufferOffset, num5);
					num -= num5;
					userBufferOffset += num5;
					this.underlyingStreamExhausted = this.batchBuffer.RefillFrom(this.inputContext.Stream, num2);
					break;
				}
				case ODataBatchReaderStreamScanResult.Match:
				{
					int num5 = num2 - this.batchBuffer.CurrentReadPosition;
					Buffer.BlockCopy(this.batchBuffer.Bytes, this.batchBuffer.CurrentReadPosition, userBuffer, userBufferOffset, num5);
					num -= num5;
					userBufferOffset += num5;
					this.batchBuffer.SkipTo(num2);
					return count - num;
				}
				}
			}
			throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataBatchReaderStream_ReadWithDelimiter));
		}

		/// <summary>
		/// Reads from the batch stream without checking for a boundary delimiter since we 
		/// know the length of the stream.
		/// </summary>
		/// <param name="userBuffer">The byte array to read bytes into.</param>
		/// <param name="userBufferOffset">The offset in the buffer where to start reading bytes into.</param>
		/// <param name="count">The number of bytes to read.</param>
		/// <returns>The number of bytes actually read.</returns>
		// Token: 0x06000EBF RID: 3775 RVA: 0x00034268 File Offset: 0x00032468
		internal int ReadWithLength(byte[] userBuffer, int userBufferOffset, int count)
		{
			int i = count;
			while (i > 0)
			{
				if (this.batchBuffer.NumberOfBytesInBuffer >= i)
				{
					Buffer.BlockCopy(this.batchBuffer.Bytes, this.batchBuffer.CurrentReadPosition, userBuffer, userBufferOffset, i);
					this.batchBuffer.SkipTo(this.batchBuffer.CurrentReadPosition + i);
					i = 0;
				}
				else
				{
					int numberOfBytesInBuffer = this.batchBuffer.NumberOfBytesInBuffer;
					Buffer.BlockCopy(this.batchBuffer.Bytes, this.batchBuffer.CurrentReadPosition, userBuffer, userBufferOffset, numberOfBytesInBuffer);
					i -= numberOfBytesInBuffer;
					userBufferOffset += numberOfBytesInBuffer;
					if (this.underlyingStreamExhausted)
					{
						throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataBatchReaderStreamBuffer_ReadWithLength));
					}
					this.underlyingStreamExhausted = this.batchBuffer.RefillFrom(this.inputContext.Stream, 8000);
				}
			}
			return count - i;
		}

		/// <summary>
		/// Reads the headers of a part.
		/// </summary>
		/// <returns>true if the start of a changeset part was detected; otherwise false.</returns>
		// Token: 0x06000EC0 RID: 3776 RVA: 0x0003433C File Offset: 0x0003253C
		internal bool ProcessPartHeader()
		{
			bool flag;
			ODataBatchOperationHeaders odataBatchOperationHeaders = this.ReadPartHeaders(out flag);
			if (flag)
			{
				this.DetermineChangesetBoundaryAndEncoding(odataBatchOperationHeaders["Content-Type"]);
				if (this.changesetEncoding == null)
				{
					this.changesetEncoding = this.DetectEncoding();
				}
				ReaderValidationUtils.ValidateEncodingSupportedInBatch(this.changesetEncoding);
			}
			return flag;
		}

		/// <summary>
		/// Reads the headers of a batch part or an operation.
		/// </summary>
		/// <returns>A dictionary of header names to header values; never null.</returns>
		// Token: 0x06000EC1 RID: 3777 RVA: 0x00034388 File Offset: 0x00032588
		internal ODataBatchOperationHeaders ReadHeaders()
		{
			ODataBatchOperationHeaders odataBatchOperationHeaders = new ODataBatchOperationHeaders();
			string text = this.ReadLine();
			while (text != null && text.Length > 0)
			{
				string text2;
				string text3;
				ODataBatchReaderStream.ValidateHeaderLine(text, out text2, out text3);
				if (odataBatchOperationHeaders.ContainsKeyOrdinal(text2))
				{
					throw new ODataException(Strings.ODataBatchReaderStream_DuplicateHeaderFound(text2));
				}
				odataBatchOperationHeaders.Add(text2, text3);
				text = this.ReadLine();
			}
			return odataBatchOperationHeaders;
		}

		/// <summary>
		/// Read and return the next line from the batch stream, skipping all empty lines.
		/// </summary>
		/// <remarks>This method will throw if end-of-input was reached while looking for the next line.</remarks>
		/// <returns>The text of the first non-empty line (not including any terminating newline characters).</returns>
		// Token: 0x06000EC2 RID: 3778 RVA: 0x000343E0 File Offset: 0x000325E0
		internal string ReadFirstNonEmptyLine()
		{
			for (;;)
			{
				string text = this.ReadLine();
				if (text == null)
				{
					break;
				}
				if (text.Length != 0)
				{
					return text;
				}
			}
			throw new ODataException(Strings.ODataBatchReaderStream_UnexpectedEndOfInput);
		}

		/// <summary>
		/// Parses a header line and validates that it has the correct format.
		/// </summary>
		/// <param name="headerLine">The header line to validate.</param>
		/// <param name="headerName">The name of the header.</param>
		/// <param name="headerValue">The value of the header.</param>
		// Token: 0x06000EC3 RID: 3779 RVA: 0x0003440C File Offset: 0x0003260C
		private static void ValidateHeaderLine(string headerLine, out string headerName, out string headerValue)
		{
			int num = headerLine.IndexOf(':');
			if (num <= 0)
			{
				throw new ODataException(Strings.ODataBatchReaderStream_InvalidHeaderSpecified(headerLine));
			}
			headerName = headerLine.Substring(0, num).Trim();
			headerValue = headerLine.Substring(num + 1).Trim();
		}

		/// <summary>
		/// Reads a line (all bytes until a line feed) from the underlying stream.
		/// </summary>
		/// <returns>Returns the string that was read from the underyling stream (not including a terminating line feed), or null if the end of input was reached.</returns>
		// Token: 0x06000EC4 RID: 3780 RVA: 0x00034454 File Offset: 0x00032654
		private string ReadLine()
		{
			int num = 0;
			byte[] array = this.lineBuffer;
			ODataBatchReaderStreamScanResult odataBatchReaderStreamScanResult = ODataBatchReaderStreamScanResult.NoMatch;
			while (odataBatchReaderStreamScanResult != ODataBatchReaderStreamScanResult.Match)
			{
				int num2;
				int num3;
				odataBatchReaderStreamScanResult = this.batchBuffer.ScanForLineEnd(out num2, out num3);
				switch (odataBatchReaderStreamScanResult)
				{
				case ODataBatchReaderStreamScanResult.NoMatch:
				{
					int num4 = this.batchBuffer.NumberOfBytesInBuffer;
					if (num4 > 0)
					{
						ODataBatchUtils.EnsureArraySize(ref array, num, num4);
						Buffer.BlockCopy(this.batchBuffer.Bytes, this.batchBuffer.CurrentReadPosition, array, num, num4);
						num += num4;
					}
					if (this.underlyingStreamExhausted)
					{
						if (num == 0)
						{
							return null;
						}
						odataBatchReaderStreamScanResult = ODataBatchReaderStreamScanResult.Match;
						this.batchBuffer.SkipTo(this.batchBuffer.CurrentReadPosition + num4);
					}
					else
					{
						this.underlyingStreamExhausted = this.batchBuffer.RefillFrom(this.inputContext.Stream, 8000);
					}
					break;
				}
				case ODataBatchReaderStreamScanResult.PartialMatch:
				{
					int num4 = num2 - this.batchBuffer.CurrentReadPosition;
					if (num4 > 0)
					{
						ODataBatchUtils.EnsureArraySize(ref array, num, num4);
						Buffer.BlockCopy(this.batchBuffer.Bytes, this.batchBuffer.CurrentReadPosition, array, num, num4);
						num += num4;
					}
					if (this.underlyingStreamExhausted)
					{
						odataBatchReaderStreamScanResult = ODataBatchReaderStreamScanResult.Match;
						this.batchBuffer.SkipTo(num2 + 1);
					}
					else
					{
						this.underlyingStreamExhausted = this.batchBuffer.RefillFrom(this.inputContext.Stream, num2);
					}
					break;
				}
				case ODataBatchReaderStreamScanResult.Match:
				{
					int num4 = num2 - this.batchBuffer.CurrentReadPosition;
					if (num4 > 0)
					{
						ODataBatchUtils.EnsureArraySize(ref array, num, num4);
						Buffer.BlockCopy(this.batchBuffer.Bytes, this.batchBuffer.CurrentReadPosition, array, num, num4);
						num += num4;
					}
					this.batchBuffer.SkipTo(num3 + 1);
					break;
				}
				default:
					throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataBatchReaderStream_ReadLine));
				}
			}
			return this.CurrentEncoding.GetString(array, 0, num);
		}

		/// <summary>
		/// Ensure that a batch encoding exists; if not, detect it from the first couple of bytes of the stream.
		/// </summary>
		// Token: 0x06000EC5 RID: 3781 RVA: 0x0003461B File Offset: 0x0003281B
		private void EnsureBatchEncoding()
		{
			if (this.batchEncoding == null)
			{
				this.batchEncoding = this.DetectEncoding();
			}
			ReaderValidationUtils.ValidateEncodingSupportedInBatch(this.batchEncoding);
		}

		/// <summary>Detect the encoding based data from the stream.</summary>
		/// <returns>The encoding discovered from the bytes in the buffer or the fallback encoding.</returns>
		/// <remarks>
		/// We don't have to skip a potential preamble of the encoding since the batch reader
		/// will skip over everything (incl. the potential preamble) until it finds the first
		/// boundary.
		/// </remarks>
		// Token: 0x06000EC6 RID: 3782 RVA: 0x0003463C File Offset: 0x0003283C
		private Encoding DetectEncoding()
		{
			while (!this.underlyingStreamExhausted && this.batchBuffer.NumberOfBytesInBuffer < 4)
			{
				this.underlyingStreamExhausted = this.batchBuffer.RefillFrom(this.inputContext.Stream, this.batchBuffer.CurrentReadPosition);
			}
			int numberOfBytesInBuffer = this.batchBuffer.NumberOfBytesInBuffer;
			if (numberOfBytesInBuffer < 2)
			{
				return Encoding.ASCII;
			}
			if (this.batchBuffer[this.batchBuffer.CurrentReadPosition] == 254 && this.batchBuffer[this.batchBuffer.CurrentReadPosition + 1] == 255)
			{
				return new UnicodeEncoding(true, true);
			}
			if (this.batchBuffer[this.batchBuffer.CurrentReadPosition] == 255 && this.batchBuffer[this.batchBuffer.CurrentReadPosition + 1] == 254)
			{
				if (numberOfBytesInBuffer >= 4 && this.batchBuffer[this.batchBuffer.CurrentReadPosition + 2] == 0 && this.batchBuffer[this.batchBuffer.CurrentReadPosition + 3] == 0)
				{
					return new UTF32Encoding(false, true);
				}
				return new UnicodeEncoding(false, true);
			}
			else
			{
				if (numberOfBytesInBuffer >= 3 && this.batchBuffer[this.batchBuffer.CurrentReadPosition] == 239 && this.batchBuffer[this.batchBuffer.CurrentReadPosition + 1] == 187 && this.batchBuffer[this.batchBuffer.CurrentReadPosition + 2] == 191)
				{
					return Encoding.UTF8;
				}
				if (numberOfBytesInBuffer >= 4 && this.batchBuffer[this.batchBuffer.CurrentReadPosition] == 0 && this.batchBuffer[this.batchBuffer.CurrentReadPosition + 1] == 0 && this.batchBuffer[this.batchBuffer.CurrentReadPosition + 2] == 254 && this.batchBuffer[this.batchBuffer.CurrentReadPosition + 3] == 255)
				{
					return new UTF32Encoding(true, true);
				}
				return Encoding.ASCII;
			}
		}

		/// <summary>
		/// Reads and validates the headers of a batch part.
		/// </summary>
		/// <param name="isChangeSetPart">true if the headers indicate a changset part; otherwise false.</param>
		/// <returns>A dictionary of header names to header values; never null.</returns>
		// Token: 0x06000EC7 RID: 3783 RVA: 0x0003484C File Offset: 0x00032A4C
		private ODataBatchOperationHeaders ReadPartHeaders(out bool isChangeSetPart)
		{
			ODataBatchOperationHeaders odataBatchOperationHeaders = this.ReadHeaders();
			return this.ValidatePartHeaders(odataBatchOperationHeaders, out isChangeSetPart);
		}

		/// <summary>
		/// Validates the headers that have been read for a part.
		/// </summary>
		/// <param name="headers">The set of headers to validate.</param>
		/// <param name="isChangeSetPart">true if the headers indicate a changset part; otherwise false.</param>
		/// <returns>The set of validated headers.</returns>
		/// <remarks>
		/// An operation part is required to have content type 'application/http' and content transfer
		/// encoding 'binary'. A changeset is required to have content type 'multipart/mixed'.
		/// Note that we allow additional headers for batch parts; clients of the library can choose
		/// to be more strict.
		/// </remarks>
		// Token: 0x06000EC8 RID: 3784 RVA: 0x00034868 File Offset: 0x00032A68
		private ODataBatchOperationHeaders ValidatePartHeaders(ODataBatchOperationHeaders headers, out bool isChangeSetPart)
		{
			string text;
			if (!headers.TryGetValue("Content-Type", out text))
			{
				throw new ODataException(Strings.ODataBatchReaderStream_MissingContentTypeHeader);
			}
			if (MediaTypeUtils.MediaTypeAndSubtypeAreEqual(text, "application/http"))
			{
				isChangeSetPart = false;
				string text2;
				if (!headers.TryGetValue("Content-Transfer-Encoding", out text2) || string.Compare(text2, "binary", StringComparison.OrdinalIgnoreCase) != 0)
				{
					throw new ODataException(Strings.ODataBatchReaderStream_MissingOrInvalidContentEncodingHeader("Content-Transfer-Encoding", "binary"));
				}
			}
			else
			{
				if (!MediaTypeUtils.MediaTypeStartsWithTypeAndSubtype(text, "multipart/mixed"))
				{
					throw new ODataException(Strings.ODataBatchReaderStream_InvalidContentTypeSpecified("Content-Type", text, "multipart/mixed", "application/http"));
				}
				isChangeSetPart = true;
				if (this.changesetBoundary != null)
				{
					throw new ODataException(Strings.ODataBatchReaderStream_NestedChangesetsAreNotSupported);
				}
			}
			return headers;
		}

		/// <summary>
		/// Parse the content type header value to retrieve the boundary and encoding of a changeset.
		/// </summary>
		/// <param name="contentType">The content type to parse.</param>
		// Token: 0x06000EC9 RID: 3785 RVA: 0x00034910 File Offset: 0x00032B10
		private void DetermineChangesetBoundaryAndEncoding(string contentType)
		{
			MediaType mediaType;
			ODataPayloadKind odataPayloadKind;
			MediaTypeUtils.GetFormatFromContentType(contentType, new ODataPayloadKind[] { ODataPayloadKind.Batch }, MediaTypeResolver.DefaultMediaTypeResolver, out mediaType, out this.changesetEncoding, out odataPayloadKind, out this.changesetBoundary);
		}

		/// <summary>
		/// The default length for the line buffer byte array used to read lines; expecting lines to normally be less than 2000 bytes.
		/// </summary>
		// Token: 0x0400050E RID: 1294
		private const int LineBufferLength = 2000;

		/// <summary>
		/// The byte array used for reading lines from the stream. We cache the byte array on the stream instance
		/// rather than allocating a new one for each ReadLine call.
		/// </summary>
		// Token: 0x0400050F RID: 1295
		private readonly byte[] lineBuffer;

		/// <summary>The input context to read the content from.</summary>
		// Token: 0x04000510 RID: 1296
		private readonly ODataRawInputContext inputContext;

		/// <summary>The boundary string for the batch structure itself.</summary>
		// Token: 0x04000511 RID: 1297
		private readonly string batchBoundary;

		/// <summary>The buffer used by the batch reader stream to scan for boundary strings.</summary>
		// Token: 0x04000512 RID: 1298
		private readonly ODataBatchReaderStreamBuffer batchBuffer;

		/// <summary>The encoding to use to read from the batch stream.</summary>
		// Token: 0x04000513 RID: 1299
		private Encoding batchEncoding;

		/// <summary>The boundary string for a changeset (or null if not in a changeset part).</summary>
		// Token: 0x04000514 RID: 1300
		private string changesetBoundary;

		/// <summary>The encoding for a given changeset.</summary>
		// Token: 0x04000515 RID: 1301
		private Encoding changesetEncoding;

		/// <summary>
		/// true if the underlying stream was exhausted during a read operation; we won't try to read from the 
		/// underlying stream again once it was exhausted.
		/// </summary>
		// Token: 0x04000516 RID: 1302
		private bool underlyingStreamExhausted;
	}
}
