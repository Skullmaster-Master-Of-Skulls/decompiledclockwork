using System;
using System.IO;

namespace System.Data.Services.Client
{
	/// <summary>
	/// Helper class to wrap the stream with the content of the request.
	/// We need to remember if the stream came from us (IsKnownMemoryStream is true)
	/// or if it came from outside. For backward compatibility we set the Content-Length for our streams
	/// since they are always MemoryStream and thus know their length.
	/// For outside streams (content of the MR requests) we don't set Content-Length since the stream
	/// might not be able to answer to the Length call.
	/// </summary>
	// Token: 0x02000033 RID: 51
	internal sealed class ContentStream
	{
		/// <summary>
		/// Constructor
		/// </summary>
		/// <param name="stream">The stream with the request content</param>
		/// <param name="isKnownMemoryStream">The stream was create by us and it's a MemoryStream</param>
		// Token: 0x06000187 RID: 391 RVA: 0x00008F1A File Offset: 0x0000711A
		public ContentStream(Stream stream, bool isKnownMemoryStream)
		{
			this.stream = stream;
			this.isKnownMemoryStream = isKnownMemoryStream;
		}

		/// <summary>
		/// The stream with the content of the request
		/// </summary>
		// Token: 0x17000060 RID: 96
		// (get) Token: 0x06000188 RID: 392 RVA: 0x00008F30 File Offset: 0x00007130
		public Stream Stream
		{
			get
			{
				return this.stream;
			}
		}

		/// <summary>
		/// Set to true if the stream is a MemoryStream and we produced it (so it does have the buffer accesible)
		/// </summary>
		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000189 RID: 393 RVA: 0x00008F38 File Offset: 0x00007138
		public bool IsKnownMemoryStream
		{
			get
			{
				return this.isKnownMemoryStream;
			}
		}

		/// <summary>
		/// The stream with the content of the request
		/// </summary>
		// Token: 0x040001F5 RID: 501
		private readonly Stream stream;

		/// <summary>
		/// Set to true if the stream is a MemoryStream and we produced it (so it does have the buffer accesible)
		/// </summary>
		// Token: 0x040001F6 RID: 502
		private readonly bool isKnownMemoryStream;
	}
}
