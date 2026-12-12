using System;

namespace NLog.Config
{
	/// <summary>
	/// Format of the excpetion output to the specific target.
	/// </summary>
	// Token: 0x02000046 RID: 70
	public enum ExceptionRenderingFormat
	{
		/// <summary>
		/// Appends the Message of an Exception to the specified target.
		/// </summary>
		// Token: 0x0400007E RID: 126
		Message,
		/// <summary>
		/// Appends the type of an Exception to the specified target.
		/// </summary>
		// Token: 0x0400007F RID: 127
		Type,
		/// <summary>
		/// Appends the short type of an Exception to the specified target.
		/// </summary>
		// Token: 0x04000080 RID: 128
		ShortType,
		/// <summary>
		/// Appends the result of calling ToString() on an Exception to the specified target.
		/// </summary>
		// Token: 0x04000081 RID: 129
		ToString,
		/// <summary>
		/// Appends the method name from Exception's stack trace to the specified target.
		/// </summary>
		// Token: 0x04000082 RID: 130
		Method,
		/// <summary>
		/// Appends the stack trace from an Exception to the specified target.
		/// </summary>
		// Token: 0x04000083 RID: 131
		StackTrace,
		/// <summary>
		/// Appends the contents of an Exception's Data property to the specified target.
		/// </summary>
		// Token: 0x04000084 RID: 132
		Data
	}
}
