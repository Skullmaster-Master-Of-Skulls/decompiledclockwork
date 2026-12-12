using System;

namespace MailBee.Security
{
	/// <summary>
	/// Defines branches of the Windows registry where the system certificate stores can reside.
	/// <seealso cref="M:MailBee.Security.CertificateStore.RegisterSystemStore(System.String,MailBee.Security.RegistryStoreLocation)" />
	/// <seealso cref="M:MailBee.Security.CertificateStore.UnregisterSystemStore(System.String,MailBee.Security.RegistryStoreLocation)" />
	/// </summary>
	/// <remarks>
	/// <para>By default, MailBee uses system stores which reside in <see cref="F:MailBee.Security.RegistryStoreLocation.CurrentUser" /> branch.</para>
	/// <para>To open an existing system certificate store which resides in another branch of the registry, create <see cref="T:MailBee.Security.CertificateStore" /> object
	/// using <see cref="M:MailBee.Security.CertificateStore.#ctor(System.String,MailBee.Security.CertStoreType,System.String,MailBee.Security.CryptoServiceProvider,MailBee.Security.RegistryStoreLocation)" /> constructor.
	/// To create a store in the registry, use <see cref="M:MailBee.Security.CertificateStore.RegisterSystemStore(System.String,MailBee.Security.RegistryStoreLocation)" /> method.</para>
	/// </remarks>
	// Token: 0x0200011D RID: 285
	public enum RegistryStoreLocation
	{
		/// <summary>
		/// The store resides in "HKEY_CURRENT_USER\Software\Microsoft\SystemCertificates" branch.
		/// </summary>
		// Token: 0x0400072A RID: 1834
		CurrentUser = 65536,
		/// <summary>
		/// The store resides in "HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\SystemCertificates" branch.
		/// </summary>
		// Token: 0x0400072B RID: 1835
		LocalMachine = 131072,
		/// <summary>
		/// The store resides in "HKEY_USERS\.DEFAULT\Software\Microsoft\SystemCertificates" branch.
		/// </summary>
		// Token: 0x0400072C RID: 1836
		Users = 393216
	}
}
