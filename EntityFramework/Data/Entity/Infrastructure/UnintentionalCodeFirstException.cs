using System;
using System.Data.Entity.Resources;
using System.Runtime.Serialization;

namespace System.Data.Entity.Infrastructure
{
	/// <summary>
	/// Thrown when a context is generated from the <see cref="T:System.Data.Entity.DbContext" /> templates in Database First or Model
	/// First mode and is then used in Code First mode.
	/// </summary>
	/// <remarks>
	/// Code generated using the T4 templates provided for Database First and Model First use may not work
	/// correctly if used in Code First mode. To use these classes with Code First please add any additional
	/// configuration using attributes or the DbModelBuilder API and then remove the code that throws this
	/// exception.
	/// </remarks>
	// Token: 0x02000761 RID: 1889
	[Serializable]
	public class UnintentionalCodeFirstException : InvalidOperationException
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:System.Data.Entity.Infrastructure.UnintentionalCodeFirstException" /> class.
		/// </summary>
		// Token: 0x06005542 RID: 21826 RVA: 0x00172DB8 File Offset: 0x00170FB8
		public UnintentionalCodeFirstException()
			: base(Strings.UnintentionalCodeFirstException_Message)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:System.Data.Entity.Infrastructure.UnintentionalCodeFirstException" /> class.
		/// </summary>
		/// <param name="info"> The object that holds the serialized object data. </param>
		/// <param name="context"> The contextual information about the source or destination. </param>
		// Token: 0x06005543 RID: 21827 RVA: 0x00172DC5 File Offset: 0x00170FC5
		protected UnintentionalCodeFirstException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:System.Data.Entity.Infrastructure.UnintentionalCodeFirstException" /> class.
		/// </summary>
		/// <param name="message"> The message. </param>
		// Token: 0x06005544 RID: 21828 RVA: 0x00172DCF File Offset: 0x00170FCF
		public UnintentionalCodeFirstException(string message)
			: base(message)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:System.Data.Entity.Infrastructure.UnintentionalCodeFirstException" /> class.
		/// </summary>
		/// <param name="message"> The message. </param>
		/// <param name="innerException"> The inner exception. </param>
		// Token: 0x06005545 RID: 21829 RVA: 0x00172DD8 File Offset: 0x00170FD8
		public UnintentionalCodeFirstException(string message, Exception innerException)
			: base(message, innerException)
		{
		}
	}
}
