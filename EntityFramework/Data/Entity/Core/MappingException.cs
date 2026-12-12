using System;
using System.Data.Entity.Resources;
using System.Runtime.Serialization;

namespace System.Data.Entity.Core
{
	/// <summary>
	/// Mapping exception class. Note that this class has state - so if you change even
	/// its internals, it can be a breaking change
	/// </summary>
	// Token: 0x020003A5 RID: 933
	[Serializable]
	public sealed class MappingException : EntityException
	{
		/// <summary>
		/// Initializes a new instance of <see cref="T:System.Data.Entity.Core.MappingException" />.
		/// </summary>
		// Token: 0x060021B4 RID: 8628 RVA: 0x0009DE29 File Offset: 0x0009C029
		public MappingException()
			: base(Strings.Mapping_General_Error)
		{
		}

		/// <summary>
		/// Initializes a new instance of <see cref="T:System.Data.Entity.Core.MappingException" /> with a specialized error message.
		/// </summary>
		/// <param name="message">The message that describes the error.</param>
		// Token: 0x060021B5 RID: 8629 RVA: 0x0009DE36 File Offset: 0x0009C036
		public MappingException(string message)
			: base(message)
		{
		}

		/// <summary>
		/// Initializes a new instance of <see cref="T:System.Data.Entity.Core.MappingException" /> that uses a specified error message and a reference to the inner exception.
		/// </summary>
		/// <param name="message">The message that describes the error.</param>
		/// <param name="innerException">The exception that is the cause of the current exception, or a null reference (Nothing in Visual Basic) if no inner exception is specified.</param>
		// Token: 0x060021B6 RID: 8630 RVA: 0x0009DE3F File Offset: 0x0009C03F
		public MappingException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		// Token: 0x060021B7 RID: 8631 RVA: 0x0009DE49 File Offset: 0x0009C049
		private MappingException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
