using System;
using System.Runtime.Serialization;

namespace System.Data.SqlTypes
{
	/// <summary>The exception that is thrown when the <see langword="Value" /> property of a <see cref="N:System.Data.SqlTypes" /> structure is set to null.</summary>
	// Token: 0x02000184 RID: 388
	[Serializable]
	public sealed class SqlNullValueException : SqlTypeException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Data.SqlTypes.SqlNullValueException" /> class with a system-supplied message that describes the error.</summary>
		// Token: 0x06001782 RID: 6018 RVA: 0x000A8668 File Offset: 0x000A7A68
		public SqlNullValueException()
			: this(SQLResource.NullValueMessage, null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.SqlTypes.SqlNullValueException" /> class with a specified message that describes the error.</summary>
		/// <param name="message">The message that describes the exception. The caller of this constructor is required to ensure that this string has been localized for the current system culture.</param>
		// Token: 0x06001783 RID: 6019 RVA: 0x000A8684 File Offset: 0x000A7A84
		public SqlNullValueException(string message)
			: this(message, null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.SqlTypes.SqlNullValueException" /> class with a specified error message and a reference to the inner exception that is the cause of this exception.</summary>
		/// <param name="message">The message that describes the exception. The caller of this constructor is required to ensure that this string has been localized for the current system culture.</param>
		/// <param name="e">The exception that is the cause of the current exception. If the innerException parameter is not <see langword="null" />, the current exception is raised in a <see langword="catch" /> block that handles the inner exception.</param>
		// Token: 0x06001784 RID: 6020 RVA: 0x000A869C File Offset: 0x000A7A9C
		public SqlNullValueException(string message, Exception e)
			: base(message, e)
		{
			base.HResult = -2146232015;
		}

		// Token: 0x06001785 RID: 6021 RVA: 0x000A86BC File Offset: 0x000A7ABC
		private SqlNullValueException(SerializationInfo si, StreamingContext sc)
			: base(SqlNullValueException.SqlNullValueExceptionSerialization(si, sc), sc)
		{
		}

		// Token: 0x06001786 RID: 6022 RVA: 0x000A86D8 File Offset: 0x000A7AD8
		private static SerializationInfo SqlNullValueExceptionSerialization(SerializationInfo si, StreamingContext sc)
		{
			if (si != null && 1 == si.MemberCount)
			{
				string @string = si.GetString("SqlNullValueExceptionMessage");
				SqlNullValueException ex = new SqlNullValueException(@string);
				ex.GetObjectData(si, sc);
			}
			return si;
		}
	}
}
