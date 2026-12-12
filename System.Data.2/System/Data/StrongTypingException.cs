using System;
using System.Runtime.Serialization;

namespace System.Data
{
	/// <summary>The exception that is thrown by a strongly typed <see cref="T:System.Data.DataSet" /> when the user accesses a <see langword="DBNull" /> value.</summary>
	// Token: 0x02000092 RID: 146
	[Serializable]
	public class StrongTypingException : DataException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Data.StrongTypingException" /> class using the specified serialization information and streaming context.</summary>
		/// <param name="info">A <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object.</param>
		/// <param name="context">A <see cref="T:System.Runtime.Serialization.StreamingContext" /> structure.</param>
		// Token: 0x060007C4 RID: 1988 RVA: 0x00056120 File Offset: 0x00055520
		protected StrongTypingException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.StrongTypingException" /> class.</summary>
		// Token: 0x060007C5 RID: 1989 RVA: 0x00056138 File Offset: 0x00055538
		public StrongTypingException()
		{
			base.HResult = -2146232021;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.StrongTypingException" /> class with the specified string.</summary>
		/// <param name="message">The string to display when the exception is thrown.</param>
		// Token: 0x060007C6 RID: 1990 RVA: 0x00056158 File Offset: 0x00055558
		public StrongTypingException(string message)
			: base(message)
		{
			base.HResult = -2146232021;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.StrongTypingException" /> class with the specified string and inner exception.</summary>
		/// <param name="s">The string to display when the exception is thrown.</param>
		/// <param name="innerException">A reference to an inner exception.</param>
		// Token: 0x060007C7 RID: 1991 RVA: 0x00056178 File Offset: 0x00055578
		public StrongTypingException(string s, Exception innerException)
			: base(s, innerException)
		{
			base.HResult = -2146232021;
		}
	}
}
