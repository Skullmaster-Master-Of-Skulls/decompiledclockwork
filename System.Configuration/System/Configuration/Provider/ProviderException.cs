using System;
using System.Runtime.Serialization;

namespace System.Configuration.Provider
{
	/// <summary>The exception that is thrown when a configuration provider error has occurred. This exception class is also used by providers to throw exceptions when internal errors occur within the provider that do not map to other pre-existing exception classes.</summary>
	// Token: 0x020000C3 RID: 195
	[Serializable]
	public class ProviderException : Exception
	{
		/// <summary>Creates a new instance of the <see cref="T:System.Configuration.Provider.ProviderException" /> class.</summary>
		// Token: 0x060007C0 RID: 1984 RVA: 0x00020886 File Offset: 0x0001EA86
		public ProviderException()
		{
		}

		/// <summary>Creates a new instance of the <see cref="T:System.Configuration.Provider.ProviderException" /> class.</summary>
		/// <param name="message">A message describing why this <see cref="T:System.Configuration.Provider.ProviderException" /> was thrown.</param>
		// Token: 0x060007C1 RID: 1985 RVA: 0x0002088E File Offset: 0x0001EA8E
		public ProviderException(string message)
			: base(message)
		{
		}

		/// <summary>Creates a new instance of the <see cref="T:System.Configuration.Provider.ProviderException" /> class.</summary>
		/// <param name="message">A message describing why this <see cref="T:System.Configuration.Provider.ProviderException" /> was thrown.</param>
		/// <param name="innerException">The exception that caused this <see cref="T:System.Configuration.Provider.ProviderException" /> to be thrown.</param>
		// Token: 0x060007C2 RID: 1986 RVA: 0x00020897 File Offset: 0x0001EA97
		public ProviderException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		/// <summary>Creates a new instance of the <see cref="T:System.Configuration.Provider.ProviderException" /> class.</summary>
		/// <param name="info">The object that holds the information to deserialize.</param>
		/// <param name="context">Contextual information about the source or destination.</param>
		// Token: 0x060007C3 RID: 1987 RVA: 0x000208A1 File Offset: 0x0001EAA1
		protected ProviderException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
