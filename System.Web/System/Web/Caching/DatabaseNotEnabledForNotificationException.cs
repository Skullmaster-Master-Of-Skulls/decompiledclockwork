using System;
using System.Runtime.Serialization;

namespace System.Web.Caching
{
	/// <summary>The exception that is thrown when a SQL Server database is not enabled to support dependencies associated with the <see cref="T:System.Web.Caching.SqlCacheDependency" /> class. This class cannot be inherited. </summary>
	// Token: 0x0200088E RID: 2190
	[Serializable]
	public sealed class DatabaseNotEnabledForNotificationException : SystemException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Caching.DatabaseNotEnabledForNotificationException" /> class.</summary>
		// Token: 0x060066ED RID: 26349 RVA: 0x0003E2A4 File Offset: 0x0003C4A4
		public DatabaseNotEnabledForNotificationException()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Caching.DatabaseNotEnabledForNotificationException" /> class.</summary>
		/// <param name="message">A string that describes the error. </param>
		// Token: 0x060066EE RID: 26350 RVA: 0x0003E291 File Offset: 0x0003C491
		public DatabaseNotEnabledForNotificationException(string message)
			: base(message)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Caching.DatabaseNotEnabledForNotificationException" /> class with a specified error message and a reference to the inner exception that is the cause of this exception.</summary>
		/// <param name="message">The error message that explains the reason for the exception.</param>
		/// <param name="innerException">The exception that is the cause of the current exception. If the <paramref name="innerException" /> parameter is not <see langword="null" />, the current exception is raised in a catch block that handles the inner exception.</param>
		// Token: 0x060066EF RID: 26351 RVA: 0x0003E29A File Offset: 0x0003C49A
		public DatabaseNotEnabledForNotificationException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		// Token: 0x060066F0 RID: 26352 RVA: 0x0016AA94 File Offset: 0x00168C94
		internal DatabaseNotEnabledForNotificationException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
