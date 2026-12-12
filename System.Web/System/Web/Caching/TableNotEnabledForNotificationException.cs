using System;
using System.Runtime.Serialization;

namespace System.Web.Caching
{
	/// <summary>The exception that is thrown when a <see cref="T:System.Web.Caching.SqlCacheDependency" /> class is used against a database table that is not enabled for change notifications.</summary>
	// Token: 0x0200088F RID: 2191
	[Serializable]
	public sealed class TableNotEnabledForNotificationException : SystemException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Caching.TableNotEnabledForNotificationException" /> class.</summary>
		// Token: 0x060066F1 RID: 26353 RVA: 0x0003E2A4 File Offset: 0x0003C4A4
		public TableNotEnabledForNotificationException()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Caching.TableNotEnabledForNotificationException" /> class with the specified error message.</summary>
		/// <param name="message">The message that describes the error. </param>
		// Token: 0x060066F2 RID: 26354 RVA: 0x0003E291 File Offset: 0x0003C491
		public TableNotEnabledForNotificationException(string message)
			: base(message)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Caching.TableNotEnabledForNotificationException" /> class with a specified error message and a reference to the inner exception that is the cause of this exception.</summary>
		/// <param name="message">The error message that explains the reason for the exception.</param>
		/// <param name="innerException">The exception that is the cause of the current exception. If the <paramref name="innerException" /> is not <see langword="null" />, the current exception is raised in a <see langword="catch" /> block that handles the inner exception.</param>
		// Token: 0x060066F3 RID: 26355 RVA: 0x0003E29A File Offset: 0x0003C49A
		public TableNotEnabledForNotificationException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		// Token: 0x060066F4 RID: 26356 RVA: 0x0016AA94 File Offset: 0x00168C94
		internal TableNotEnabledForNotificationException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
