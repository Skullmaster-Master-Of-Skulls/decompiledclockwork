using System;
using System.IO;

namespace System.Data.Services.Client
{
	/// <summary>Stream wrapper for MR POST/PUT which also holds the information if the stream should be closed or not.</summary>
	// Token: 0x0200005D RID: 93
	internal class DataServiceSaveStream
	{
		/// <summary>
		/// Constructor
		/// </summary>
		/// <param name="stream">The stream to use.</param>
		/// <param name="close">Should the stream be closed before SaveChanges returns.</param>
		/// <param name="args">Additional arguments to apply to the request before sending it.</param>
		// Token: 0x06000315 RID: 789 RVA: 0x0000E04A File Offset: 0x0000C24A
		internal DataServiceSaveStream(Stream stream, bool close, DataServiceRequestArgs args)
		{
			this.stream = stream;
			this.close = close;
			this.args = args;
		}

		/// <summary>The stream to use.</summary>
		// Token: 0x170000CC RID: 204
		// (get) Token: 0x06000316 RID: 790 RVA: 0x0000E067 File Offset: 0x0000C267
		internal Stream Stream
		{
			get
			{
				return this.stream;
			}
		}

		/// <summary>
		/// Arguments to be used for creation of the HTTP request when POST/PUT for the MR is issued.
		/// </summary>
		// Token: 0x170000CD RID: 205
		// (get) Token: 0x06000317 RID: 791 RVA: 0x0000E06F File Offset: 0x0000C26F
		// (set) Token: 0x06000318 RID: 792 RVA: 0x0000E077 File Offset: 0x0000C277
		internal DataServiceRequestArgs Args
		{
			get
			{
				return this.args;
			}
			set
			{
				this.args = value;
			}
		}

		/// <summary>
		/// Close the stream if required.
		/// This is so that callers can simply call this method and don't have to care about the settings.
		/// </summary>
		// Token: 0x06000319 RID: 793 RVA: 0x0000E080 File Offset: 0x0000C280
		internal void Close()
		{
			if (this.stream != null && this.close)
			{
				this.stream.Close();
			}
		}

		/// <summary>Arguments for the request when POST/PUT of the stream is issued.</summary>
		// Token: 0x0400027D RID: 637
		private DataServiceRequestArgs args;

		/// <summary>The stream we are wrapping.
		/// Can be null in which case we didn't open it yet.</summary>
		// Token: 0x0400027E RID: 638
		private Stream stream;

		/// <summary>Set to true if the stream should be closed once we're done with it.</summary>
		// Token: 0x0400027F RID: 639
		private bool close;
	}
}
