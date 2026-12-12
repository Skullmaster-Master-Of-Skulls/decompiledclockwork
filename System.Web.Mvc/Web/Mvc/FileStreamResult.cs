using System;
using System.IO;

namespace System.Web.Mvc
{
	/// <summary>Sends binary content to the response by using a <see cref="T:System.IO.Stream" /> instance.</summary>
	// Token: 0x020001A2 RID: 418
	public class FileStreamResult : FileResult
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Mvc.FileStreamResult" /> class.</summary>
		/// <param name="fileStream">The stream to send to the response.</param>
		/// <param name="contentType">The content type to use for the response.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="fileStream" /> parameter is null.</exception>
		// Token: 0x06000BB3 RID: 2995 RVA: 0x0001EA81 File Offset: 0x0001CC81
		public FileStreamResult(Stream fileStream, string contentType)
			: base(contentType)
		{
			if (fileStream == null)
			{
				throw new ArgumentNullException("fileStream");
			}
			this.FileStream = fileStream;
		}

		/// <summary>Gets the stream that will be sent to the response.</summary>
		/// <returns>The file stream.</returns>
		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x06000BB4 RID: 2996 RVA: 0x0001EA9F File Offset: 0x0001CC9F
		// (set) Token: 0x06000BB5 RID: 2997 RVA: 0x0001EAA7 File Offset: 0x0001CCA7
		public Stream FileStream { get; private set; }

		/// <summary>Writes the file to the response.</summary>
		/// <param name="response">The response.</param>
		// Token: 0x06000BB6 RID: 2998 RVA: 0x0001EAB0 File Offset: 0x0001CCB0
		protected override void WriteFile(HttpResponseBase response)
		{
			Stream outputStream = response.OutputStream;
			using (this.FileStream)
			{
				byte[] array = new byte[4096];
				for (;;)
				{
					int num = this.FileStream.Read(array, 0, 4096);
					if (num == 0)
					{
						break;
					}
					outputStream.Write(array, 0, num);
				}
			}
		}

		// Token: 0x04000318 RID: 792
		private const int BufferSize = 4096;
	}
}
