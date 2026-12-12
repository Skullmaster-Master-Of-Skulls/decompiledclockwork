using System;

namespace log4net.Core
{
	/// <summary>
	/// Defined error codes that can be passed to the <see cref="M:IErrorHandler.Error(string, Exception, ErrorCode)" /> method.
	/// </summary>
	/// <remarks>
	/// <para>
	/// Values passed to the <see cref="M:IErrorHandler.Error(string, Exception, ErrorCode)" /> method.
	/// </para>
	/// </remarks>
	/// <author>Nicko Cadell</author>
	// Token: 0x0200005A RID: 90
	public enum ErrorCode
	{
		/// <summary>
		/// A general error
		/// </summary>
		// Token: 0x04000165 RID: 357
		GenericFailure,
		/// <summary>
		/// Error while writing output
		/// </summary>
		// Token: 0x04000166 RID: 358
		WriteFailure,
		/// <summary>
		/// Failed to flush file
		/// </summary>
		// Token: 0x04000167 RID: 359
		FlushFailure,
		/// <summary>
		/// Failed to close file
		/// </summary>
		// Token: 0x04000168 RID: 360
		CloseFailure,
		/// <summary>
		/// Unable to open output file
		/// </summary>
		// Token: 0x04000169 RID: 361
		FileOpenFailure,
		/// <summary>
		/// No layout specified
		/// </summary>
		// Token: 0x0400016A RID: 362
		MissingLayout,
		/// <summary>
		/// Failed to parse address
		/// </summary>
		// Token: 0x0400016B RID: 363
		AddressParseFailure
	}
}
