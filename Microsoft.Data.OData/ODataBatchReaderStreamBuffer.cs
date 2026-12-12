using System;
using System.Collections.Generic;
using System.IO;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// This class represents the internal buffer of the <see cref="T:Microsoft.Data.OData.ODataBatchReaderStream" />.
	/// </summary>
	// Token: 0x020001DA RID: 474
	internal sealed class ODataBatchReaderStreamBuffer
	{
		/// <summary>
		/// The byte array that acts as the actual storage of the buffered data.
		/// </summary>
		// Token: 0x17000317 RID: 791
		// (get) Token: 0x06000EA9 RID: 3753 RVA: 0x0003383C File Offset: 0x00031A3C
		internal byte[] Bytes
		{
			get
			{
				return this.bytes;
			}
		}

		/// <summary>
		/// The current position inside the buffer.
		/// </summary>
		/// <remarks>This is the position of the byte that is the next to be read.</remarks>
		// Token: 0x17000318 RID: 792
		// (get) Token: 0x06000EAA RID: 3754 RVA: 0x00033844 File Offset: 0x00031A44
		internal int CurrentReadPosition
		{
			get
			{
				return this.currentReadPosition;
			}
		}

		/// <summary>
		/// The number of (not yet consumed) bytes currently in the buffer.
		/// </summary>
		// Token: 0x17000319 RID: 793
		// (get) Token: 0x06000EAB RID: 3755 RVA: 0x0003384C File Offset: 0x00031A4C
		internal int NumberOfBytesInBuffer
		{
			get
			{
				return this.numberOfBytesInBuffer;
			}
		}

		/// <summary>
		/// Indexer into the byte buffer.
		/// </summary>
		/// <param name="index">The position in the buffer to get.</param>
		/// <returns>The byte at position <paramref name="index" /> in the buffer.</returns>
		// Token: 0x1700031A RID: 794
		internal byte this[int index]
		{
			get
			{
				return this.bytes[index];
			}
		}

		/// <summary>
		/// Skip to the specified position in the buffer. 
		/// Adjust the current position and the number of bytes in the buffer.
		/// </summary>
		/// <param name="newPosition">The position to skip to.</param>
		// Token: 0x06000EAD RID: 3757 RVA: 0x00033860 File Offset: 0x00031A60
		internal void SkipTo(int newPosition)
		{
			int num = newPosition - this.currentReadPosition;
			this.currentReadPosition = newPosition;
			this.numberOfBytesInBuffer -= num;
		}

		/// <summary>
		/// Refills the buffer from the specified stream.
		/// </summary>
		/// <param name="stream">The stream to refill the buffer from.</param>
		/// <param name="preserveFrom">The index in the current buffer starting from which the 
		/// currently buffered data should be preserved.</param>
		/// <returns>true if the underlying stream got exhausted while refilling.</returns>
		/// <remarks>This method will first shift any data that is to be preserved to the beginning
		/// of the buffer and then refill the rest of the buffer from the <paramref name="stream" />.</remarks>
		// Token: 0x06000EAE RID: 3758 RVA: 0x0003388C File Offset: 0x00031A8C
		internal bool RefillFrom(Stream stream, int preserveFrom)
		{
			this.ShiftToBeginning(preserveFrom);
			int num = 8000 - this.numberOfBytesInBuffer;
			int num2 = stream.Read(this.bytes, this.numberOfBytesInBuffer, num);
			this.numberOfBytesInBuffer += num2;
			return num2 == 0;
		}

		/// <summary>
		/// Scans the current buffer for a line end.
		/// </summary>
		/// <param name="lineEndStartPosition">The start position of the line terminator or -1 if not found.</param>
		/// <param name="lineEndEndPosition">The end position of the line terminator or -1 if not found.</param>
		/// <returns>An enumeration value indicating whether the line termintor was found completely, partially or not at all.</returns>
		// Token: 0x06000EAF RID: 3759 RVA: 0x000338D4 File Offset: 0x00031AD4
		internal ODataBatchReaderStreamScanResult ScanForLineEnd(out int lineEndStartPosition, out int lineEndEndPosition)
		{
			bool flag;
			return this.ScanForLineEnd(this.currentReadPosition, 8000, false, out lineEndStartPosition, out lineEndEndPosition, out flag);
		}

		/// <summary>
		/// Scans the current buffer for the specified boundary.
		/// </summary>
		/// <param name="boundaries">The boundary strings to search for; this enumerable is sorted from the inner-most boundary
		/// to the top-most boundary. The boundary strings don't include the leading line terminator or the leading dashes.</param>
		/// <param name="maxDataBytesToScan">Stop if no boundary (or boundary start) is found after this number of bytes.</param>
		/// <param name="boundaryStartPosition">The start position of the boundary or -1 if not found.
		/// Note that the start position is the first byte of the leading line terminator.</param>
		/// <param name="boundaryEndPosition">The end position of the boundary or -1 if not found.
		/// Note that the end position is the last byte of the trailing line terminator.</param>
		/// <param name="isEndBoundary">true if the boundary is an end boundary (followed by two dashes); otherwise false.</param>
		/// <param name="isParentBoundary">true if the detected boundary is the parent boundary; otherwise false.</param>
		/// <returns>An enumeration value indicating whether the boundary was completely, partially or not found in the buffer.</returns>
		// Token: 0x06000EB0 RID: 3760 RVA: 0x000338F8 File Offset: 0x00031AF8
		internal ODataBatchReaderStreamScanResult ScanForBoundary(IEnumerable<string> boundaries, int maxDataBytesToScan, out int boundaryStartPosition, out int boundaryEndPosition, out bool isEndBoundary, out bool isParentBoundary)
		{
			boundaryStartPosition = -1;
			boundaryEndPosition = -1;
			isEndBoundary = false;
			isParentBoundary = false;
			int num = this.currentReadPosition;
			int num2;
			int num3;
			for (;;)
			{
				switch (this.ScanForBoundaryStart(num, maxDataBytesToScan, out num2, out num3))
				{
				case ODataBatchReaderStreamScanResult.NoMatch:
					return ODataBatchReaderStreamScanResult.NoMatch;
				case ODataBatchReaderStreamScanResult.PartialMatch:
					goto IL_0040;
				case ODataBatchReaderStreamScanResult.Match:
					isParentBoundary = false;
					foreach (string text in boundaries)
					{
						switch (this.MatchBoundary(num2, num3, text, out boundaryStartPosition, out boundaryEndPosition, out isEndBoundary))
						{
						case ODataBatchReaderStreamScanResult.NoMatch:
							boundaryStartPosition = -1;
							boundaryEndPosition = -1;
							isEndBoundary = false;
							isParentBoundary = true;
							break;
						case ODataBatchReaderStreamScanResult.PartialMatch:
							boundaryEndPosition = -1;
							isEndBoundary = false;
							return ODataBatchReaderStreamScanResult.PartialMatch;
						case ODataBatchReaderStreamScanResult.Match:
							return ODataBatchReaderStreamScanResult.Match;
						default:
							throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataBatchReaderStreamBuffer_ScanForBoundary));
						}
					}
					num = ((num == num3) ? (num3 + 1) : num3);
					continue;
				}
				break;
			}
			throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataBatchReaderStreamBuffer_ScanForBoundary));
			IL_0040:
			boundaryStartPosition = ((num2 < 0) ? num3 : num2);
			return ODataBatchReaderStreamScanResult.PartialMatch;
		}

		/// <summary>
		/// Scans the current buffer for a boundary start, which is either a line feed or two dashes (since we don't require the leading line feed).
		/// </summary>
		/// <param name="scanStartIx">The index at which to start scanning for the boundary start.</param>
		/// <param name="maxDataBytesToScan">Stop if no boundary start was found after this number of non end-of-line bytes.</param>
		/// <param name="lineEndStartPosition">The start position of the line end or -1 if not found.</param>
		/// <param name="boundaryDelimiterStartPosition">The start position of the boundary delimiter or -1 if not found.</param>
		/// <returns>An enumeration value indicating whether the boundary start was completely, partially or not found in the buffer.</returns>
		// Token: 0x06000EB1 RID: 3761 RVA: 0x00033A14 File Offset: 0x00031C14
		private ODataBatchReaderStreamScanResult ScanForBoundaryStart(int scanStartIx, int maxDataBytesToScan, out int lineEndStartPosition, out int boundaryDelimiterStartPosition)
		{
			int num = this.currentReadPosition + Math.Min(maxDataBytesToScan, this.numberOfBytesInBuffer) - 1;
			int i = scanStartIx;
			while (i <= num)
			{
				char c = (char)this.bytes[i];
				if (c == '\r' || c == '\n')
				{
					lineEndStartPosition = i;
					if (c == '\r' && i == num && maxDataBytesToScan >= this.numberOfBytesInBuffer)
					{
						boundaryDelimiterStartPosition = i;
						return ODataBatchReaderStreamScanResult.PartialMatch;
					}
					boundaryDelimiterStartPosition = ((c == '\r' && this.bytes[i + 1] == 10) ? (i + 2) : (i + 1));
					return ODataBatchReaderStreamScanResult.Match;
				}
				else
				{
					if (c == '-')
					{
						lineEndStartPosition = -1;
						if (i == num && maxDataBytesToScan >= this.numberOfBytesInBuffer)
						{
							boundaryDelimiterStartPosition = i;
							return ODataBatchReaderStreamScanResult.PartialMatch;
						}
						if (this.bytes[i + 1] == 45)
						{
							boundaryDelimiterStartPosition = i;
							return ODataBatchReaderStreamScanResult.Match;
						}
					}
					i++;
				}
			}
			lineEndStartPosition = -1;
			boundaryDelimiterStartPosition = -1;
			return ODataBatchReaderStreamScanResult.NoMatch;
		}

		/// <summary>
		/// Scans the current buffer for a line end.
		/// </summary>
		/// <param name="scanStartIx">The index at which to start scanning for the line terminator.</param>
		/// <param name="maxDataBytesToScan">Stop if no line end (or beginning of line end) was found after this number of non end-of-line bytes.</param>
		/// <param name="allowLeadingWhitespaceOnly">true if only whitespace data bytes are expected before the end-of-line characters; otherwise false.</param>
		/// <param name="lineEndStartPosition">The start position of the line terminator or -1 if not found.</param>
		/// <param name="lineEndEndPosition">The end position of the line terminator or -1 if not found.</param>
		/// <param name="endOfBufferReached">true if the end of the buffer was reached while scanning for the line end; otherwise false.</param>
		/// <returns>An enumeration value indicating whether the line termintor was found completely, partially or not at all.</returns>
		/// <remarks>This method only returns <see cref="F:Microsoft.Data.OData.ODataBatchReaderStreamScanResult.PartialMatch" /> if we found the start
		/// of a line terminator at the last character in the buffer.</remarks>
		// Token: 0x06000EB2 RID: 3762 RVA: 0x00033AD0 File Offset: 0x00031CD0
		private ODataBatchReaderStreamScanResult ScanForLineEnd(int scanStartIx, int maxDataBytesToScan, bool allowLeadingWhitespaceOnly, out int lineEndStartPosition, out int lineEndEndPosition, out bool endOfBufferReached)
		{
			endOfBufferReached = false;
			int num = this.currentReadPosition + Math.Min(maxDataBytesToScan, this.numberOfBytesInBuffer) - 1;
			int i = scanStartIx;
			while (i <= num)
			{
				char c = (char)this.bytes[i];
				if (c == '\r' || c == '\n')
				{
					lineEndStartPosition = i;
					if (c == '\r' && i == num && maxDataBytesToScan >= this.numberOfBytesInBuffer)
					{
						lineEndEndPosition = -1;
						return ODataBatchReaderStreamScanResult.PartialMatch;
					}
					lineEndEndPosition = lineEndStartPosition;
					if (c == '\r' && this.bytes[i + 1] == 10)
					{
						lineEndEndPosition++;
					}
					return ODataBatchReaderStreamScanResult.Match;
				}
				else
				{
					if (allowLeadingWhitespaceOnly && !char.IsWhiteSpace(c))
					{
						lineEndStartPosition = -1;
						lineEndEndPosition = -1;
						return ODataBatchReaderStreamScanResult.NoMatch;
					}
					i++;
				}
			}
			endOfBufferReached = true;
			lineEndStartPosition = -1;
			lineEndEndPosition = -1;
			return ODataBatchReaderStreamScanResult.NoMatch;
		}

		/// <summary>
		/// Check whether the bytes in the buffer at the specified start index match the expected boundary string.
		/// </summary>
		/// <param name="lineEndStartPosition">The start of the line feed preceding the boundary (if present).</param>
		/// <param name="boundaryDelimiterStartPosition">The start position of the boundary delimiter.</param>
		/// <param name="boundary">The boundary string to check for.</param>
		/// <param name="boundaryStartPosition">If a match is detected, the start of the boundary delimiter, 
		/// i.e., either the start of the leading line feed or of the leading dashes.</param>
		/// <param name="boundaryEndPosition">If a match is detected, the position of the boundary end; otherwise -1.</param>
		/// <param name="isEndBoundary">true if the detected boundary is an end boundary; otherwise false.</param>
		/// <returns>An <see cref="T:Microsoft.Data.OData.ODataBatchReaderStreamScanResult" /> indicating whether a match, a partial match or no match was found.</returns>
		// Token: 0x06000EB3 RID: 3763 RVA: 0x00033B78 File Offset: 0x00031D78
		private ODataBatchReaderStreamScanResult MatchBoundary(int lineEndStartPosition, int boundaryDelimiterStartPosition, string boundary, out int boundaryStartPosition, out int boundaryEndPosition, out bool isEndBoundary)
		{
			boundaryStartPosition = -1;
			boundaryEndPosition = -1;
			int num = this.currentReadPosition + this.numberOfBytesInBuffer - 1;
			int num2 = boundaryDelimiterStartPosition + 2 + boundary.Length + 2 - 1;
			bool flag;
			int num3;
			if (num < num2 + 2)
			{
				flag = true;
				num3 = Math.Min(num, num2) - boundaryDelimiterStartPosition + 1;
			}
			else
			{
				flag = false;
				num3 = num2 - boundaryDelimiterStartPosition + 1;
			}
			if (this.MatchBoundary(boundary, boundaryDelimiterStartPosition, num3, out isEndBoundary))
			{
				boundaryStartPosition = ((lineEndStartPosition < 0) ? boundaryDelimiterStartPosition : lineEndStartPosition);
				if (flag)
				{
					isEndBoundary = false;
					return ODataBatchReaderStreamScanResult.PartialMatch;
				}
				boundaryEndPosition = boundaryDelimiterStartPosition + 2 + boundary.Length - 1;
				if (isEndBoundary)
				{
					boundaryEndPosition += 2;
				}
				int num4;
				int num5;
				bool flag2;
				switch (this.ScanForLineEnd(boundaryEndPosition + 1, 2147483647, true, out num4, out num5, out flag2))
				{
				case ODataBatchReaderStreamScanResult.NoMatch:
					if (flag2)
					{
						if (boundaryStartPosition == 0)
						{
							throw new ODataException(Strings.ODataBatchReaderStreamBuffer_BoundaryLineSecurityLimitReached(8000));
						}
						isEndBoundary = false;
						return ODataBatchReaderStreamScanResult.PartialMatch;
					}
					break;
				case ODataBatchReaderStreamScanResult.PartialMatch:
					if (boundaryStartPosition == 0)
					{
						throw new ODataException(Strings.ODataBatchReaderStreamBuffer_BoundaryLineSecurityLimitReached(8000));
					}
					isEndBoundary = false;
					return ODataBatchReaderStreamScanResult.PartialMatch;
				case ODataBatchReaderStreamScanResult.Match:
					boundaryEndPosition = num5;
					return ODataBatchReaderStreamScanResult.Match;
				default:
					throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataBatchReaderStreamBuffer_ScanForBoundary));
				}
			}
			return ODataBatchReaderStreamScanResult.NoMatch;
		}

		/// <summary>
		/// Try to match the specified boundary string starting at the specified position.
		/// </summary>
		/// <param name="boundary">The boundary string to search for; this does not include 
		/// the leading line terminator or the leading dashes.</param>
		/// <param name="startIx">The index at which to start matching the boundary.</param>
		/// <param name="matchLength">The number of characters to match.</param>
		/// <param name="isEndBoundary">true if the boundary string is used in an end boundary; otherwise false.</param>
		/// <returns>true if it was established that the buffer starting at <paramref name="startIx" />
		/// matches the <paramref name="boundary" />; otherwise false.</returns>
		/// <remarks>This method also returns false if the boundary string was completly matched against the
		/// buffer but it could not be determined whether it is used in an end boundary or not.</remarks>
		// Token: 0x06000EB4 RID: 3764 RVA: 0x00033C9C File Offset: 0x00031E9C
		private bool MatchBoundary(string boundary, int startIx, int matchLength, out bool isEndBoundary)
		{
			isEndBoundary = false;
			if (matchLength == 0)
			{
				return true;
			}
			int num = 0;
			int num2 = startIx;
			for (int i = -2; i < matchLength - 2; i++)
			{
				if (i < 0)
				{
					if (this.bytes[num2] != 45)
					{
						return false;
					}
				}
				else if (i < boundary.Length)
				{
					if ((char)this.bytes[num2] != boundary[i])
					{
						return false;
					}
				}
				else
				{
					if (this.bytes[num2] != 45)
					{
						return true;
					}
					num++;
				}
				num2++;
			}
			isEndBoundary = num == 2;
			return true;
		}

		/// <summary>
		/// Shifts all bytes in the buffer after a specified start index to the beginning of the buffer.
		/// </summary>
		/// <param name="startIndex">The start index where to start shifting.</param>
		// Token: 0x06000EB5 RID: 3765 RVA: 0x00033D14 File Offset: 0x00031F14
		private void ShiftToBeginning(int startIndex)
		{
			int num = this.currentReadPosition + this.numberOfBytesInBuffer - startIndex;
			this.currentReadPosition = 0;
			if (num <= 0)
			{
				this.numberOfBytesInBuffer = 0;
				return;
			}
			this.numberOfBytesInBuffer = num;
			Buffer.BlockCopy(this.bytes, startIndex, this.bytes, 0, num);
		}

		/// <summary>The size of the look-ahead buffer.</summary>
		// Token: 0x04000508 RID: 1288
		internal const int BufferLength = 8000;

		/// <summary>Length of the longest supported line terminator character sequence; makes the code easier to read.</summary>
		// Token: 0x04000509 RID: 1289
		private const int MaxLineFeedLength = 2;

		/// <summary>The length of two '-' characters to make the code easier to read.</summary>
		// Token: 0x0400050A RID: 1290
		private const int TwoDashesLength = 2;

		/// <summary>The byte array storing the actual bytes of the buffer.</summary>
		// Token: 0x0400050B RID: 1291
		private readonly byte[] bytes = new byte[8000];

		/// <summary>The current position inside the buffer.</summary>
		/// <remarks>This is the position of the byte that is the next to be read.</remarks>
		// Token: 0x0400050C RID: 1292
		private int currentReadPosition;

		/// <summary>The number of (not yet consumed) bytes currently in the buffer.</summary>
		// Token: 0x0400050D RID: 1293
		private int numberOfBytesInBuffer;
	}
}
