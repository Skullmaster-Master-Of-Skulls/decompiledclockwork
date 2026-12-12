using System;
using System.Runtime.Serialization;

namespace System.Spatial
{
	/// <summary>The exception that is thrown on an unsuccessful parsing of the serialized format.</summary>
	// Token: 0x02000031 RID: 49
	[Serializable]
	public class ParseErrorException : Exception
	{
		/// <summary>Creates a new instance of the <see cref="T:System.Spatial.ParseErrorException" /> class.</summary>
		// Token: 0x0600014D RID: 333 RVA: 0x00004288 File Offset: 0x00002488
		public ParseErrorException()
		{
		}

		/// <summary>Creates a new instance of the <see cref="T:System.Spatial.ParseErrorException" /> class from a message and previous exception.</summary>
		/// <param name="message">The message about the exception.</param>
		/// <param name="innerException">The exception that preceeded this one.</param>
		// Token: 0x0600014E RID: 334 RVA: 0x00004290 File Offset: 0x00002490
		public ParseErrorException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		/// <summary>Creates a new instance of the <see cref="T:System.Spatial.ParseErrorException" /> class from a message.</summary>
		/// <param name="message">The message about the exception.</param>
		// Token: 0x0600014F RID: 335 RVA: 0x0000429A File Offset: 0x0000249A
		public ParseErrorException(string message)
			: base(message)
		{
		}

		/// <summary>Creates a new instance of the <see cref="T:System.Spatial.ParseErrorException" /> class from a serialized data.</summary>
		/// <param name="info">The instance that holds the serialized object data about the exception being thrown.</param>
		/// <param name="context">The instance that contains contextual information about the source or destination.</param>
		// Token: 0x06000150 RID: 336 RVA: 0x000042A3 File Offset: 0x000024A3
		protected ParseErrorException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
