using System;

namespace System.Web.Http
{
	/// <summary> Provides keys to look up error information stored in the <see cref="T:System.Web.Http.HttpError" /> dictionary. </summary>
	// Token: 0x0200006C RID: 108
	public static class HttpErrorKeys
	{
		/// <summary> Provides a key for the Message. </summary>
		// Token: 0x040000DB RID: 219
		public static readonly string MessageKey = "Message";

		/// <summary> Provides a key for the MessageDetail. </summary>
		// Token: 0x040000DC RID: 220
		public static readonly string MessageDetailKey = "MessageDetail";

		/// <summary> Provides a key for the ModelState. </summary>
		// Token: 0x040000DD RID: 221
		public static readonly string ModelStateKey = "ModelState";

		/// <summary> Provides a key for the ExceptionMessage. </summary>
		// Token: 0x040000DE RID: 222
		public static readonly string ExceptionMessageKey = "ExceptionMessage";

		/// <summary> Provides a key for the ExceptionType. </summary>
		// Token: 0x040000DF RID: 223
		public static readonly string ExceptionTypeKey = "ExceptionType";

		/// <summary> Provides a key for the StackTrace. </summary>
		// Token: 0x040000E0 RID: 224
		public static readonly string StackTraceKey = "StackTrace";

		/// <summary> Provides a key for the InnerException. </summary>
		// Token: 0x040000E1 RID: 225
		public static readonly string InnerExceptionKey = "InnerException";

		/// <summary> Provides a key for the MessageLanguage. </summary>
		// Token: 0x040000E2 RID: 226
		public static readonly string MessageLanguageKey = "MessageLanguage";

		/// <summary> Provides a key for the ErrorCode. </summary>
		// Token: 0x040000E3 RID: 227
		public static readonly string ErrorCodeKey = "ErrorCode";
	}
}
