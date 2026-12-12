using System;

namespace System.Web
{
	/// <summary>
	///     Specifies constants that indicate how the entity body of an HTTP request has been read.</summary>
	// Token: 0x020000EC RID: 236
	public enum ReadEntityBodyMode
	{
		/// <summary>The entity body has not been read.</summary>
		// Token: 0x04000577 RID: 1399
		None,
		/// <summary>The entity body has already been read and its contents have been put into HTTP request collections like <see cref="P:System.Web.HttpRequest.Form" />, <see cref="P:System.Web.HttpRequest.Files" />, <see cref="P:System.Web.HttpRequest.InputStream" />, and <see cref="M:System.Web.HttpRequest.BinaryRead(System.Int32)" />.</summary>
		// Token: 0x04000578 RID: 1400
		Classic,
		/// <summary>The entity body has been read into a <see cref="T:System.IO.Stream" /> object by using the <see cref="M:System.Web.HttpRequest.GetBufferlessInputStream" /> method.</summary>
		// Token: 0x04000579 RID: 1401
		Bufferless,
		/// <summary>The entity body has been read into a <see cref="T:System.IO.Stream" /> object by using the <see cref="M:System.Web.HttpRequest.GetBufferedInputStream" /> method.</summary>
		// Token: 0x0400057A RID: 1402
		Buffered
	}
}
