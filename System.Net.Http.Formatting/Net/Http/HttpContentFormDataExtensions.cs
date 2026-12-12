using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Net.Http.Formatting;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http;

namespace System.Net.Http
{
	/// <summary>Extension methods to read HTML form URL-encoded datafrom <see cref="T:System.Net.Http.HttpContent" /> instances.</summary>
	// Token: 0x02000012 RID: 18
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static class HttpContentFormDataExtensions
	{
		/// <summary>Determines whether the specified content is HTML form URL-encoded data.</summary>
		/// <returns>true if the specified content is HTML form URL-encoded data; otherwise, false.</returns>
		/// <param name="content">The content.</param>
		// Token: 0x06000091 RID: 145 RVA: 0x00003FE8 File Offset: 0x000021E8
		public static bool IsFormData(this HttpContent content)
		{
			if (content == null)
			{
				throw Error.ArgumentNull("content");
			}
			MediaTypeHeaderValue contentType = content.Headers.ContentType;
			return contentType != null && string.Equals("application/x-www-form-urlencoded", contentType.MediaType, StringComparison.OrdinalIgnoreCase);
		}

		/// <summary>Asynchronously reads HTML form URL-encoded from an <see cref="T:System.Net.Http.HttpContent" /> instance and stores the results in a <see cref="T:System.Collections.Specialized.NameValueCollection" /> object.</summary>
		/// <returns>A task object representing the asynchronous operation.</returns>
		/// <param name="content">The content.</param>
		// Token: 0x06000092 RID: 146 RVA: 0x00004025 File Offset: 0x00002225
		public static Task<NameValueCollection> ReadAsFormDataAsync(this HttpContent content)
		{
			return content.ReadAsFormDataAsync(CancellationToken.None);
		}

		/// <summary>Asynchronously reads HTML form URL-encoded from an <see cref="T:System.Net.Http.HttpContent" /> instance and stores the results in a <see cref="T:System.Collections.Specialized.NameValueCollection" /> object.</summary>
		/// <returns>A task object representing the asynchronous operation.</returns>
		/// <param name="content">The content.</param>
		/// <param name="cancellationToken">The token to cancel the operation.</param>
		// Token: 0x06000093 RID: 147 RVA: 0x00004034 File Offset: 0x00002234
		public static Task<NameValueCollection> ReadAsFormDataAsync(this HttpContent content, CancellationToken cancellationToken)
		{
			if (content == null)
			{
				throw Error.ArgumentNull("content");
			}
			MediaTypeFormatter[] array = new MediaTypeFormatter[]
			{
				new FormUrlEncodedMediaTypeFormatter()
			};
			return HttpContentFormDataExtensions.ReadAsAsyncCore(content, array, cancellationToken);
		}

		// Token: 0x06000094 RID: 148 RVA: 0x00004168 File Offset: 0x00002368
		private static async Task<NameValueCollection> ReadAsAsyncCore(HttpContent content, MediaTypeFormatter[] formatters, CancellationToken cancellationToken)
		{
			FormDataCollection formData = await content.ReadAsAsync<FormDataCollection>(formatters, cancellationToken);
			return (formData == null) ? null : formData.ReadAsNameValueCollection();
		}

		// Token: 0x0400002C RID: 44
		private const string ApplicationFormUrlEncoded = "application/x-www-form-urlencoded";
	}
}
