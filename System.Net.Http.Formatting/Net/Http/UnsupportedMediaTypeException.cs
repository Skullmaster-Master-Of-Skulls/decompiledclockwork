using System;
using System.Net.Http.Headers;
using System.Web.Http;

namespace System.Net.Http
{
	/// <summary> Defines an exception type for signalling that a request's media type was not supported. </summary>
	// Token: 0x02000018 RID: 24
	public class UnsupportedMediaTypeException : Exception
	{
		/// <summary> Initializes a new instance of the <see cref="T:System.Net.Http.UnsupportedMediaTypeException" /> class. </summary>
		/// <param name="message">The message that describes the error.</param>
		/// <param name="mediaType">The unsupported media type.</param>
		// Token: 0x060000B3 RID: 179 RVA: 0x00004661 File Offset: 0x00002861
		public UnsupportedMediaTypeException(string message, MediaTypeHeaderValue mediaType)
			: base(message)
		{
			if (mediaType == null)
			{
				throw Error.ArgumentNull("mediaType");
			}
			this.MediaType = mediaType;
		}

		/// <summary>Gets or sets the media type.</summary>
		/// <returns>The media type.</returns>
		// Token: 0x17000018 RID: 24
		// (get) Token: 0x060000B4 RID: 180 RVA: 0x0000467F File Offset: 0x0000287F
		// (set) Token: 0x060000B5 RID: 181 RVA: 0x00004687 File Offset: 0x00002887
		public MediaTypeHeaderValue MediaType { get; private set; }
	}
}
