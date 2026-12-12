using System;

namespace MailBee.Security
{
	/// <summary>
	/// Defines certificate store types.
	/// </summary>
	/// <remarks>
	/// To open a certificate store of a certain type, create <see cref="T:MailBee.Security.CertificateStore" /> object
	/// using <see cref="M:MailBee.Security.CertificateStore.#ctor(System.String,MailBee.Security.CertStoreType,System.String)" /> constructor or its overloads.
	/// </remarks>
	// Token: 0x0200011B RID: 283
	public enum CertStoreType
	{
		/// <summary>
		/// A file in SST or PKCS #7 (.P7B) format which contains certificates with public keys only.
		/// </summary>
		// Token: 0x0400071D RID: 1821
		PublicFile = 8,
		/// <summary>
		/// Standard system store (stored in Windows registry, examples are <see cref="F:MailBee.Security.CertificateStore.Personal" />, <see cref="F:MailBee.Security.CertificateStore.OtherPeople" />, etc).
		/// May contain certificates with public and private keys.
		/// </summary>
		// Token: 0x0400071E RID: 1822
		System = 10,
		/// <summary>
		/// Temporary memory storage. Often used to create a new store which can then be saved into a file.
		/// May contain certificates with public and private keys.
		/// </summary>
		// Token: 0x0400071F RID: 1823
		Memory = 2,
		/// <summary>
		/// A byte array in PKCS #7 (.P7B) format. Used with <see cref="M:MailBee.Security.CertificateStore.#ctor(System.Byte[],MailBee.Security.CertStoreType,MailBee.Security.CryptoServiceProvider)" /> overload.
		/// </summary>
		// Token: 0x04000720 RID: 1824
		Pkcs7Bytes = 5,
		/// <summary>
		/// A byte array in SST format. Used with <see cref="M:MailBee.Security.CertificateStore.#ctor(System.Byte[],MailBee.Security.CertStoreType,MailBee.Security.CryptoServiceProvider)" /> overload.
		/// </summary>
		// Token: 0x04000721 RID: 1825
		SerializedBytes,
		/// <summary>
		/// A storage populated with certificates, CRLs, and CTLs obtained from the results of the query specified by an LDAP URL. 
		/// To perform write operations for the store, the URL must specify a BASE query with no filter and a single attribute.
		/// </summary>
		// Token: 0x04000722 RID: 1826
		Ldap = 16,
		/// <summary>
		/// A file in PFX (Personal Information Exchange, PKCS #12) format which may contain certificates with public and private keys.
		/// PFX files can be protected with a password.
		/// </summary>
		// Token: 0x04000723 RID: 1827
		PfxFile,
		/// <summary>
		/// A byte array in PFX format. All characteristics of <see cref="F:MailBee.Security.CertStoreType.PfxFile" /> apply. To open a certificate store from PFX bytes array,
		/// use <see cref="M:MailBee.Security.CertificateStore.#ctor(System.Byte[],System.String)" /> constructor.
		/// </summary>
		// Token: 0x04000724 RID: 1828
		PfxBytes
	}
}
