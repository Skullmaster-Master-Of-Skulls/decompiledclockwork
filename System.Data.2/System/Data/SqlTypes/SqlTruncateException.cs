using System;
using System.Runtime.Serialization;

namespace System.Data.SqlTypes
{
	/// <summary>The exception that is thrown when you set a value into a <see cref="N:System.Data.SqlTypes" /> structure would truncate that value.</summary>
	// Token: 0x02000185 RID: 389
	[Serializable]
	public sealed class SqlTruncateException : SqlTypeException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Data.SqlTypes.SqlTruncateException" /> class.</summary>
		// Token: 0x06001787 RID: 6023 RVA: 0x000A8710 File Offset: 0x000A7B10
		public SqlTruncateException()
			: this(SQLResource.TruncationMessage, null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.SqlTypes.SqlTruncateException" /> class with a specified error message.</summary>
		/// <param name="message">The error message that explains the reason for the exception.</param>
		// Token: 0x06001788 RID: 6024 RVA: 0x000A872C File Offset: 0x000A7B2C
		public SqlTruncateException(string message)
			: this(message, null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.SqlTypes.SqlTruncateException" /> class with a specified error message and a reference to the <see cref="T:System.Exception" />.</summary>
		/// <param name="message">The error message that explains the reason for the exception.</param>
		/// <param name="e">A reference to an inner <see cref="T:System.Exception" />.</param>
		// Token: 0x06001789 RID: 6025 RVA: 0x000A8744 File Offset: 0x000A7B44
		public SqlTruncateException(string message, Exception e)
			: base(message, e)
		{
			base.HResult = -2146232014;
		}

		// Token: 0x0600178A RID: 6026 RVA: 0x000A8764 File Offset: 0x000A7B64
		private SqlTruncateException(SerializationInfo si, StreamingContext sc)
			: base(SqlTruncateException.SqlTruncateExceptionSerialization(si, sc), sc)
		{
		}

		// Token: 0x0600178B RID: 6027 RVA: 0x000A8780 File Offset: 0x000A7B80
		private static SerializationInfo SqlTruncateExceptionSerialization(SerializationInfo si, StreamingContext sc)
		{
			if (si != null && 1 == si.MemberCount)
			{
				string @string = si.GetString("SqlTruncateExceptionMessage");
				SqlTruncateException ex = new SqlTruncateException(@string);
				ex.GetObjectData(si, sc);
			}
			return si;
		}
	}
}
