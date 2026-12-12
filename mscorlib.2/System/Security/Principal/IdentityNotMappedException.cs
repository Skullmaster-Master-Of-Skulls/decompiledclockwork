using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.Security.Principal
{
	/// <summary>Represents an exception for a principal whose identity could not be mapped to a known identity.</summary>
	// Token: 0x02000311 RID: 785
	[ComVisible(false)]
	[Serializable]
	public sealed class IdentityNotMappedException : SystemException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Principal.IdentityNotMappedException" /> class.</summary>
		// Token: 0x0600282E RID: 10286 RVA: 0x000943A8 File Offset: 0x000925A8
		public IdentityNotMappedException()
			: base(Environment.GetResourceString("IdentityReference_IdentityNotMapped"))
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Principal.IdentityNotMappedException" /> class by using the specified error message.</summary>
		/// <param name="message">The error message that explains the reason for the exception.</param>
		// Token: 0x0600282F RID: 10287 RVA: 0x000943BA File Offset: 0x000925BA
		public IdentityNotMappedException(string message)
			: base(message)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Principal.IdentityNotMappedException" /> class by using the specified error message and inner exception.</summary>
		/// <param name="message">The error message that explains the reason for the exception.</param>
		/// <param name="inner">The exception that is the cause of the current exception. If <paramref name="inner" /> is not null, the current exception is raised in a <see langword="catch" /> block that handles the inner exception.</param>
		// Token: 0x06002830 RID: 10288 RVA: 0x000943C3 File Offset: 0x000925C3
		public IdentityNotMappedException(string message, Exception inner)
			: base(message, inner)
		{
		}

		// Token: 0x06002831 RID: 10289 RVA: 0x000943CD File Offset: 0x000925CD
		internal IdentityNotMappedException(string message, IdentityReferenceCollection unmappedIdentities)
			: this(message)
		{
			this.unmappedIdentities = unmappedIdentities;
		}

		// Token: 0x06002832 RID: 10290 RVA: 0x000943DD File Offset: 0x000925DD
		internal IdentityNotMappedException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		/// <summary>Gets serialization information with the data needed to create an instance of this <see cref="T:System.Security.Principal.IdentityNotMappedException" /> object.</summary>
		/// <param name="serializationInfo">The object that holds the serialized object data about the exception being thrown.</param>
		/// <param name="streamingContext">The object that contains contextual information about the source or destination.</param>
		// Token: 0x06002833 RID: 10291 RVA: 0x000943E7 File Offset: 0x000925E7
		[SecurityCritical]
		public override void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
			base.GetObjectData(serializationInfo, streamingContext);
		}

		/// <summary>Represents the collection of unmapped identities for an <see cref="T:System.Security.Principal.IdentityNotMappedException" /> exception.</summary>
		/// <returns>The collection of unmapped identities.</returns>
		// Token: 0x1700054F RID: 1359
		// (get) Token: 0x06002834 RID: 10292 RVA: 0x000943F1 File Offset: 0x000925F1
		public IdentityReferenceCollection UnmappedIdentities
		{
			get
			{
				if (this.unmappedIdentities == null)
				{
					this.unmappedIdentities = new IdentityReferenceCollection();
				}
				return this.unmappedIdentities;
			}
		}

		// Token: 0x0400104B RID: 4171
		private IdentityReferenceCollection unmappedIdentities;
	}
}
