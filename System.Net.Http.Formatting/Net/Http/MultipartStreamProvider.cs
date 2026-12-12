using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;

namespace System.Net.Http
{
	/// <summary>Represents a stream provider that examines the headers provided by the MIME multipart parser as part of the MIME multipart extension methods (see <see cref="T:System.Net.Http.HttpContentMultipartExtensions" />) and decides what kind of stream to return for the body part to be written to.</summary>
	// Token: 0x02000013 RID: 19
	public abstract class MultipartStreamProvider
	{
		/// <summary>Gets or sets the contents for this <see cref="T:System.Net.Http.MultipartStreamProvider" />.</summary>
		/// <returns>The contents for this <see cref="T:System.Net.Http.MultipartStreamProvider" />.</returns>
		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000096 RID: 150 RVA: 0x000041D1 File Offset: 0x000023D1
		public Collection<HttpContent> Contents
		{
			get
			{
				return this._contents;
			}
		}

		/// <summary>Gets the stream where to write the body part to. This method is called when a MIME multipart body part has been parsed.</summary>
		/// <returns>The <see cref="T:System.IO.Stream" /> instance where the message body part is written to.</returns>
		/// <param name="parent">The content of the HTTP.</param>
		/// <param name="headers">The header fields describing the body part.</param>
		// Token: 0x06000097 RID: 151
		public abstract Stream GetStream(HttpContent parent, HttpContentHeaders headers);

		/// <summary>Executes the post processing operation for this <see cref="T:System.Net.Http.MultipartStreamProvider" />.</summary>
		/// <returns>The asynchronous task for this operation.</returns>
		// Token: 0x06000098 RID: 152 RVA: 0x000041D9 File Offset: 0x000023D9
		public virtual Task ExecutePostProcessingAsync()
		{
			return TaskHelpers.Completed();
		}

		/// <summary>Executes the post processing operation for this <see cref="T:System.Net.Http.MultipartStreamProvider" />.</summary>
		/// <returns>The asynchronous task for this operation.</returns>
		/// <param name="cancellationToken">The token to cancel the operation.</param>
		// Token: 0x06000099 RID: 153 RVA: 0x000041E0 File Offset: 0x000023E0
		public virtual Task ExecutePostProcessingAsync(CancellationToken cancellationToken)
		{
			return this.ExecutePostProcessingAsync();
		}

		// Token: 0x0400002D RID: 45
		private Collection<HttpContent> _contents = new Collection<HttpContent>();
	}
}
