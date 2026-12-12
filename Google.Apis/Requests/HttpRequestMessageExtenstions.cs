using System;
using System.IO;
using System.IO.Compression;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using Google.Apis.Services;

namespace Google.Apis.Requests
{
	/// <summary>Extension methods to <see cref="T:System.Net.Http.HttpRequestMessage" />.</summary>
	// Token: 0x02000014 RID: 20
	internal static class HttpRequestMessageExtenstions
	{
		/// <summary>
		/// Sets the content of the request by the given body and the the required GZip configuration.
		/// </summary>
		/// <param name="request">The request.</param>
		/// <param name="service">The service.</param>
		/// <param name="body">The body of the future request. If <c>null</c> do nothing.</param>
		/// <param name="gzipEnabled">
		/// Indicates if the content will be wrapped in a GZip stream, or a regular string stream will be used.
		/// </param>
		// Token: 0x060000CA RID: 202 RVA: 0x00003C50 File Offset: 0x00001E50
		internal static void SetRequestSerailizedContent(this HttpRequestMessage request, IClientService service, object body, bool gzipEnabled)
		{
			if (body == null)
			{
				return;
			}
			string text = "application/" + service.Serializer.Format;
			string text2 = service.SerializeObject(body);
			HttpContent httpContent;
			if (gzipEnabled)
			{
				httpContent = HttpRequestMessageExtenstions.CreateZipContent(text2);
				httpContent.Headers.ContentType = new MediaTypeHeaderValue(text)
				{
					CharSet = Encoding.UTF8.WebName
				};
			}
			else
			{
				httpContent = new StringContent(text2, Encoding.UTF8, text);
			}
			request.Content = httpContent;
		}

		/// <summary>Creates a GZip content based on the given content.</summary>
		/// <param name="content">Content to GZip.</param>
		/// <returns>GZiped HTTP content.</returns>
		// Token: 0x060000CB RID: 203 RVA: 0x00003CC2 File Offset: 0x00001EC2
		internal static HttpContent CreateZipContent(string content)
		{
			return new StreamContent(HttpRequestMessageExtenstions.CreateGZipStream(content))
			{
				Headers = 
				{
					ContentEncoding = { "gzip" }
				}
			};
		}

		/// <summary>Creates a GZip stream by the given serialized object.</summary>
		// Token: 0x060000CC RID: 204 RVA: 0x00003CE4 File Offset: 0x00001EE4
		private static Stream CreateGZipStream(string serializedObject)
		{
			byte[] bytes = Encoding.UTF8.GetBytes(serializedObject);
			Stream stream;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				using (GZipStream gzipStream = new GZipStream(memoryStream, CompressionMode.Compress, true))
				{
					gzipStream.Write(bytes, 0, bytes.Length);
				}
				memoryStream.Position = 0L;
				byte[] array = new byte[memoryStream.Length];
				memoryStream.Read(array, 0, array.Length);
				stream = new MemoryStream(array);
			}
			return stream;
		}
	}
}
