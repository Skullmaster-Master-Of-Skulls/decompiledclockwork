using System;

namespace System.Web.Configuration
{
	/// <summary>Determines the serialization method used for a <see cref="T:System.Web.Configuration.ProfilePropertySettings" /> object.</summary>
	// Token: 0x0200074F RID: 1871
	public enum SerializationMode
	{
		/// <summary>The <see cref="T:System.Web.Configuration.ProfilePropertySettings" /> object is serialized to a simple string.</summary>
		// Token: 0x04002FC5 RID: 12229
		String,
		/// <summary>The profile <see cref="T:System.Web.Configuration.ProfilePropertySettings" /> is serialized as XML using XML serialization.</summary>
		// Token: 0x04002FC6 RID: 12230
		Xml,
		/// <summary>The <see cref="T:System.Web.Configuration.ProfilePropertySettings" /> object is serialized using binary serialization.</summary>
		// Token: 0x04002FC7 RID: 12231
		Binary,
		/// <summary>The provider has implicit knowledge of the type and is responsible for deciding how to serialize the <see cref="T:System.Web.Configuration.ProfilePropertySettings" /> object into the data store.</summary>
		// Token: 0x04002FC8 RID: 12232
		ProviderSpecific
	}
}
