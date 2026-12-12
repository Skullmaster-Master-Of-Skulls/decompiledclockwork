using System;
using System.Net.Http.Headers;
using System.Web.Http;

namespace System.Net.Http.Formatting
{
	/// <summary> An abstract base class used to create an association between <see cref="T:System.Net.Http.HttpRequestMessage" /> or  <see cref="T:System.Net.Http.HttpResponseMessage" /> instances that have certain characteristics  and a specific <see cref="T:System.Net.Http.Headers.MediaTypeHeaderValue" />.  </summary>
	// Token: 0x02000048 RID: 72
	public abstract class MediaTypeMapping
	{
		/// <summary> Initializes a new instance of a <see cref="T:System.Net.Http.Formatting.MediaTypeMapping" /> with the given mediaType value. </summary>
		/// <param name="mediaType"> The <see cref="T:System.Net.Http.Headers.MediaTypeHeaderValue" /> that is associated with <see cref="T:System.Net.Http.HttpRequestMessage" /> or  <see cref="T:System.Net.Http.HttpResponseMessage" /> instances that have the given characteristics of the  <see cref="T:System.Net.Http.Formatting.MediaTypeMapping" />. </param>
		// Token: 0x060002AA RID: 682 RVA: 0x0000A365 File Offset: 0x00008565
		protected MediaTypeMapping(MediaTypeHeaderValue mediaType)
		{
			if (mediaType == null)
			{
				throw Error.ArgumentNull("mediaType");
			}
			this.MediaType = mediaType;
		}

		/// <summary> Initializes a new instance of a <see cref="T:System.Net.Http.Formatting.MediaTypeMapping" /> with the given mediaType value. </summary>
		/// <param name="mediaType"> The <see cref="T:System.String" /> that is associated with <see cref="T:System.Net.Http.HttpRequestMessage" /> or  <see cref="T:System.Net.Http.HttpResponseMessage" /> instances that have the given characteristics of the  <see cref="T:System.Net.Http.Formatting.MediaTypeMapping" />. </param>
		// Token: 0x060002AB RID: 683 RVA: 0x0000A382 File Offset: 0x00008582
		protected MediaTypeMapping(string mediaType)
		{
			if (string.IsNullOrWhiteSpace(mediaType))
			{
				throw Error.ArgumentNull("mediaType");
			}
			this.MediaType = new MediaTypeHeaderValue(mediaType);
		}

		/// <summary> Gets the <see cref="T:System.Net.Http.Headers.MediaTypeHeaderValue" /> that is associated with <see cref="T:System.Net.Http.HttpRequestMessage" /> or  <see cref="T:System.Net.Http.HttpResponseMessage" /> instances that have the given characteristics of the  <see cref="T:System.Net.Http.Formatting.MediaTypeMapping" />. </summary>
		// Token: 0x170000AC RID: 172
		// (get) Token: 0x060002AC RID: 684 RVA: 0x0000A3A9 File Offset: 0x000085A9
		// (set) Token: 0x060002AD RID: 685 RVA: 0x0000A3B1 File Offset: 0x000085B1
		public MediaTypeHeaderValue MediaType { get; private set; }

		/// <summary> Returns the quality of the match of the <see cref="T:System.Net.Http.Headers.MediaTypeHeaderValue" /> associated with request. </summary>
		/// <returns> The quality of the match. It must be between 0.0 and 1.0. A value of 0.0 signifies no match. A value of 1.0 signifies a complete match. </returns>
		/// <param name="request"> The <see cref="T:System.Net.Http.HttpRequestMessage" /> to evaluate for the characteristics  associated with the <see cref="T:System.Net.Http.Headers.MediaTypeHeaderValue" /> of the <see cref="T:System.Net.Http.Formatting.MediaTypeMapping" />. </param>
		// Token: 0x060002AE RID: 686
		public abstract double TryMatchMediaType(HttpRequestMessage request);
	}
}
