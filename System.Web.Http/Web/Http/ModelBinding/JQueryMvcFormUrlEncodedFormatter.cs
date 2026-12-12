using System;
using System.IO;
using System.Net.Http;
using System.Net.Http.Formatting;
using System.Threading.Tasks;

namespace System.Web.Http.ModelBinding
{
	/// <summary>Represents the <see cref="T:System.Net.Http.Formatting.MediaTypeFormatter" /> class for handling HTML form URL-ended data, also known as application/x-www-form-urlencoded.  </summary>
	// Token: 0x020000D6 RID: 214
	public class JQueryMvcFormUrlEncodedFormatter : FormUrlEncodedMediaTypeFormatter
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.ModelBinding.JQueryMvcFormUrlEncodedFormatter" /> class.</summary>
		// Token: 0x06000535 RID: 1333 RVA: 0x00010E3F File Offset: 0x0000F03F
		public JQueryMvcFormUrlEncodedFormatter()
		{
		}

		// Token: 0x06000536 RID: 1334 RVA: 0x00010E47 File Offset: 0x0000F047
		public JQueryMvcFormUrlEncodedFormatter(HttpConfiguration config)
		{
			this._configuration = config;
		}

		/// <summary> Determines whether this <see cref="T:System.Web.Http.ModelBinding.JQueryMvcFormUrlEncodedFormatter" /> can read objects of the specified <paramref name="type" />. </summary>
		/// <returns>true if objects of this type can be read; otherwise false.</returns>
		/// <param name="type">The type of object that will be read.</param>
		// Token: 0x06000537 RID: 1335 RVA: 0x00010E56 File Offset: 0x0000F056
		public override bool CanReadType(Type type)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			return true;
		}

		/// <summary>Reads an object of the specified <paramref name="type" /> from the specified stream. This method is called during deserialization.</summary>
		/// <returns>A <see cref="T:System.Threading.Tasks.Task" /> whose result will be the object instance that has been read.</returns>
		/// <param name="type">The type of object to read.</param>
		/// <param name="readStream">The <see cref="T:System.IO.Stream" /> from which to read.</param>
		/// <param name="content">The content being read.</param>
		/// <param name="formatterLogger">The <see cref="T:System.Net.Http.Formatting.IFormatterLogger" /> to log events to.</param>
		// Token: 0x06000538 RID: 1336 RVA: 0x00010E70 File Offset: 0x0000F070
		public override Task<object> ReadFromStreamAsync(Type type, Stream readStream, HttpContent content, IFormatterLogger formatterLogger)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			if (readStream == null)
			{
				throw new ArgumentNullException("readStream");
			}
			if (base.CanReadType(type))
			{
				return base.ReadFromStreamAsync(type, readStream, content, formatterLogger);
			}
			return this.ReadFromStreamAsyncCore(type, readStream, content, formatterLogger);
		}

		// Token: 0x06000539 RID: 1337 RVA: 0x00011050 File Offset: 0x0000F250
		private async Task<object> ReadFromStreamAsyncCore(Type type, Stream readStream, HttpContent content, IFormatterLogger formatterLogger)
		{
			object obj = await base.ReadFromStreamAsync(typeof(FormDataCollection), readStream, content, formatterLogger);
			FormDataCollection fd = (FormDataCollection)obj;
			object obj2;
			try
			{
				obj2 = fd.ReadAs(type, string.Empty, this.RequiredMemberSelector, formatterLogger, this._configuration);
			}
			catch (Exception ex)
			{
				if (formatterLogger == null)
				{
					throw;
				}
				formatterLogger.LogError(string.Empty, ex);
				obj2 = MediaTypeFormatter.GetDefaultValueForType(type);
			}
			return obj2;
		}

		// Token: 0x04000183 RID: 387
		private readonly HttpConfiguration _configuration;
	}
}
