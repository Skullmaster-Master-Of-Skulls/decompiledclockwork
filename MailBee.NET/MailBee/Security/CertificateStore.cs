using System;
using System.Collections;
using System.Runtime.InteropServices;
using System.Security;
using a;
using a.j;

namespace MailBee.Security
{
	/// <summary>
	/// Provides the methods and properties for accessing certificate stores.
	/// <seealso cref="T:MailBee.Security.Certificate" />
	/// <seealso cref="T:MailBee.Security.CertificateCollection" />
	/// </summary>
	/// <remarks>
	/// <para>Certificate store is a persistent or memory storage of certificates.
	/// There are a number of types of certificate stores supported by Windows (and therefore by MailBee), listed
	/// in <see cref="T:MailBee.Security.CertStoreType" /> enumeration.</para>
	/// <para>Stores of <see cref="F:MailBee.Security.CertStoreType.System" /> type play key role in many security procedures.
	/// You can view the contents of the system stores in "Internet Options/Content/Certificates" dialog of Internet Explorer.
	/// <see cref="T:MailBee.Security.CertificateStore" /> class defines several constants which refer to the standard system stores
	/// (such as <see cref="F:MailBee.Security.CertificateStore.Personal" />). Also, you can create your own system stores with <see cref="M:MailBee.Security.CertificateStore.RegisterSystemStore(System.String,MailBee.Security.RegistryStoreLocation)" /> method.
	/// </para>
	/// <note>ASP.NET application developers should be aware that the system certificate stores
	/// of ASP.NET user may contain less number of certificates in comparison to those of regular users. See
	/// S/MIME Demo for ASP.NET sample project shipped with the product for more information on how
	/// to deal with this.</note>
	/// </remarks>
	/// <example>This sample opens the standard system store and displays the details for each certificate.
	/// <code lang="C#">
	/// // To use the code below, import MailBee namespace at the top of your code
	/// using MailBee.Security;
	///
	/// // The actual code (put it into a method of your class).
	/// CertificateStore store = new CertificateStore(CertificateStore.Personal, CertStoreType.System, null);
	/// CertificateCollection coll = store.GetAllCertificates();
	///
	/// foreach (Certificate cert in coll)
	/// {
	/// 	Console.WriteLine("Issued to: " + cert.IssuedTo);
	/// 	Console.WriteLine("Issued by: " + cert.IssuedBy);
	/// 	Console.WriteLine("Email: " + cert.EmailAddress);
	/// 	Console.WriteLine("Valid to: " + cert.ValidToDate);
	/// 	Console.WriteLine("Has private key: " + cert.HasPrivateKey);
	/// 	Console.WriteLine("------------------------------");
	/// }
	/// </code>
	/// <code lang="VB">
	/// ' To use the code below, import MailBee namespace at the top of your code
	/// Imports MailBee.Security
	///
	/// ' The actual code (put it into a method of your class).
	/// Dim store As CertificateStore = New CertificateStore(CertificateStore.Personal, CertStoreType.System, Nothing)
	/// Dim coll As CertificateCollection = store.GetAllCertificates()
	///
	/// For Each cert As Certificate In coll
	/// 	Console.WriteLine("Issued to: " &amp; cert.IssuedTo)
	/// 	Console.WriteLine("Issued by: " &amp; cert.IssuedBy)
	/// 	Console.WriteLine("Email: " &amp; cert.EmailAddress)
	/// 	Console.WriteLine("Valid to: " &amp; cert.ValidToDate)
	/// 	Console.WriteLine("Has private key: " &amp; cert.HasPrivateKey)
	/// 	Console.WriteLine("------------------------------")
	/// Next
	/// </code>
	/// </example>
	// Token: 0x020000FF RID: 255
	public class CertificateStore : IDisposable
	{
		/// <overloads>Opens an existing or creates a new store of certificates.</overloads>
		/// <summary>
		/// Creates a new certificate store in memory.
		/// </summary>
		/// <remarks>This overload is typically used for creating a store which can then be filled
		/// with one or more certificates and either saved to a file or passed to a method which accepts
		/// <see cref="T:MailBee.Security.CertificateStore" /> as a parameter. The latter case is useful when you need
		/// to notify a method about a store with some certificates in it but you do not already
		/// have such a store. For instance, you can call <see cref="M:MailBee.Security.Certificate.Validate(MailBee.Security.CertificateStore)" />
		/// method with <i>extraStore</i> parameter pointing to a store containing certificates of all certification authorities
		/// needed for validation. However, it's possible that some of these certificates reside in another store. Since
		/// you cannot pass two stores to <see cref="M:MailBee.Security.Certificate.Validate(MailBee.Security.CertificateStore)" /> method, you should either
		/// create a persistent store containing all the certificates from the both stores, or combine them at runtime by creating a new memory
		/// store and then adding certificates from both stores to the memory one. The latter approach does not require
		/// permissions to create files or new registry entries (which would be needed for modifying persistent certificate stores
		/// which reside in files or Windows registry).</remarks>
		// Token: 0x06000883 RID: 2179 RVA: 0x000278A0 File Offset: 0x000268A0
		public CertificateStore()
		{
			this.a(null, CertStoreType.Memory, null, null, null, RegistryStoreLocation.CurrentUser);
		}

		// Token: 0x06000884 RID: 2180 RVA: 0x000278CB File Offset: 0x000268CB
		internal CertificateStore(IntPtr A_0)
		{
			this.b = A_0;
		}

		/// <summary>
		/// Opens an existing or creates a new store of certificates.
		/// </summary>
		/// <param name="storeName">The name of the certificate store or the filename if the store is a file.</param>
		/// <param name="storeType">The type of the certificate store.</param>
		/// <param name="pfxPassword">PFX (.P12, PKCS #12) password if <paramref name="storeType" /> is <see cref="F:MailBee.Security.CertStoreFileType.Pfx" />; otherwise,
		/// can be a null reference (<b>Nothing</b> in Visual Basic).</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="storeName" /> is a null reference (<b>Nothing</b> in Visual Basic) or an empty string while <paramref name="storeType" /> is neither <see cref="F:MailBee.Security.CertStoreType.Memory" /> nor <see cref="F:MailBee.Security.CertStoreType.PfxBytes" />.</exception>
		/// <exception cref="T:MailBee.MailBeeIOException">The specified PFX file can not be opened or read.</exception>
		/// <exception cref="T:MailBee.Security.MailBeeCertificateStoreWin32Exception">Win32 returned an error during opening the certificate store.</exception>
		/// <remarks>
		/// <para>Only <see cref="F:MailBee.Security.CertStoreType.Memory" /> stores can be created. Other stores can only be opened.
		/// It's possible, however, to create a memory store and then save it into a file using <see cref="M:MailBee.Security.CertificateStore.SaveToFile(System.String,MailBee.Security.CertStoreFileType,System.String)" /> method.
		/// To create a new system store, use <see cref="M:MailBee.Security.CertificateStore.RegisterSystemStore(System.String,MailBee.Security.RegistryStoreLocation)" /> method.</para>
		/// <para>If you open a file store and then modify its contents, it won't be updated on disk until you save it back to the file.
		/// A system store, however, gets updated immediately in its registry location each time you call any method which modifies this store.</para>
		/// <note>This overload opens system stores which are located in HKEY_CURRENT_USER registry branch only.
		/// To open a system store located in another branch of the registry (such as HKEY_LOCAL_MACHINE which is user-independent), use
		/// <see cref="M:MailBee.Security.CertificateStore.#ctor(System.String,MailBee.Security.CertStoreType,System.String,MailBee.Security.CryptoServiceProvider,MailBee.Security.RegistryStoreLocation)" /> overload.</note>
		/// </remarks>
		/// <example>The example is available in <see cref="T:MailBee.Security.CertificateStore" /> topic.</example>
		// Token: 0x06000885 RID: 2181 RVA: 0x000278EC File Offset: 0x000268EC
		public CertificateStore(string storeName, CertStoreType storeType, string pfxPassword)
		{
			this.a(storeName, storeType, pfxPassword, null, null, RegistryStoreLocation.CurrentUser);
		}

		/// <summary>
		/// Opens an existing or creates a new store of certificates.
		/// </summary>
		/// <param name="storeName">The name of the certificate store or the filename if the store is a file.</param>
		/// <param name="storeType">The type of the certificate store.</param>
		/// <param name="pfxPassword">PFX (.P12, PKCS #12) password if <paramref name="storeType" /> is <see cref="F:MailBee.Security.CertStoreFileType.Pfx" />;
		/// otherwise, not used and can be a null reference (<b>Nothing</b> in Visual Basic).</param>
		/// <param name="csp">A reference to <see cref="T:MailBee.Security.CryptoServiceProvider" /> instance descripting Cryptographic service provider (CSP)
		/// to be used for the given store, or a null reference (<b>Nothing</b> in Visual Basic) if the default CSP should be used. CSP is not used with PFX stores.</param>
		/// <param name="registryLocation">Windows registry location of the system store if <paramref name="storeType" /> is <see cref="F:MailBee.Security.CertStoreType.System" />;
		/// otherwise, not used and can be any <see cref="T:MailBee.Security.RegistryStoreLocation" /> value.</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="storeName" /> is a null reference (<b>Nothing</b> in Visual Basic) or an empty string while <paramref name="storeType" /> is neither <see cref="F:MailBee.Security.CertStoreType.Memory" /> nor <see cref="F:MailBee.Security.CertStoreType.PfxBytes" />.</exception>
		/// <exception cref="T:MailBee.MailBeeIOException">The specified PFX file can not be opened or read.</exception>
		/// <exception cref="T:MailBee.Security.MailBeeCertificateStoreWin32Exception">Win32 returned an error during opening the certificate store.</exception>
		/// <remarks>
		/// <para>Only <see cref="F:MailBee.Security.CertStoreType.Memory" /> stores can be created. Other stores can only be opened.
		/// It's possible, however, to create a memory store and then save it into a file using <see cref="M:MailBee.Security.CertificateStore.SaveToFile(System.String,MailBee.Security.CertStoreFileType,System.String)" /> method.
		/// To create a new system store, use <see cref="M:MailBee.Security.CertificateStore.RegisterSystemStore(System.String,MailBee.Security.RegistryStoreLocation)" /> method.</para>
		/// <para>If you open a file store and then modify its contents, it won't be updated on disk until you save it back to the file.
		/// A system store, however, gets updated immediately in its registry location each time you call any method which modifies this store.</para>
		/// </remarks>
		// Token: 0x06000886 RID: 2182 RVA: 0x00027917 File Offset: 0x00026917
		public CertificateStore(string storeName, CertStoreType storeType, string pfxPassword, CryptoServiceProvider csp, RegistryStoreLocation registryLocation)
		{
			this.a(storeName, storeType, pfxPassword, null, csp, registryLocation);
		}

		/// <summary>
		/// Opens an existing store of certificates from a memory footprint of a PKCS #7 (.P7B) or Serialized Certificate Storage (.SST) file.
		/// </summary>
		/// <param name="storeData">A byte array containing the memory footprint of a PKCS #7 or serialized file.</param>
		/// <param name="storeType"><see cref="F:MailBee.Security.CertStoreType.Pkcs7Bytes" /> or <see cref="F:MailBee.Security.CertStoreType.SerializedBytes" />.</param>
		/// <param name="csp">A reference to <see cref="T:MailBee.Security.CryptoServiceProvider" /> instance descripting Cryptographic service provider (CSP)
		/// to be used for the given store, or a null reference (<b>Nothing</b> in Visual Basic) if the default CSP should be used.</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="storeData" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		/// <exception cref="T:MailBee.Security.MailBeeCertificateStoreWin32Exception">Win32 returned an error during opening the certificate store.</exception>
		/// <remarks>To open a .PFX (.P12, PKCS #12) file, use <see cref="M:MailBee.Security.CertificateStore.#ctor(System.Byte[],System.String)" /> overload.</remarks>
		// Token: 0x06000887 RID: 2183 RVA: 0x00027940 File Offset: 0x00026940
		public CertificateStore(byte[] storeData, CertStoreType storeType, CryptoServiceProvider csp)
		{
			this.a(null, storeType, null, storeData, csp, RegistryStoreLocation.CurrentUser);
		}

		/// <summary>
		/// Opens an existing store of certificates from a memory footprint of a PFX (.P12, PKCS #12) file.
		/// </summary>
		/// <param name="pfxData">A byte array containing the memory footprint of a PFX file.</param>
		/// <param name="pfxPassword">PFX password.</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="pfxData" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		/// <remarks>You can use this constructor when you have PFX (.P12, PKCS #12) data in memory. For instance, if you upload PFX data to a web server and
		/// do not want to save it into a file.</remarks>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="pfxData" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		/// <exception cref="T:MailBee.Security.MailBeeCertificateStoreWin32Exception">Win32 returned an error during opening the certificate store.</exception>
		// Token: 0x06000888 RID: 2184 RVA: 0x0002796B File Offset: 0x0002696B
		public CertificateStore(byte[] pfxData, string pfxPassword)
		{
			this.a(null, CertStoreType.PfxBytes, pfxPassword, pfxData, null, RegistryStoreLocation.CurrentUser);
		}

		// Token: 0x170002B1 RID: 689
		// (get) Token: 0x06000889 RID: 2185 RVA: 0x00027997 File Offset: 0x00026997
		internal IntPtr Handle
		{
			get
			{
				return this.b;
			}
		}

		/// <summary>
		/// Gets or sets whether the object will throw exceptions on errors. 
		/// </summary>
		/// <value>A bool value indicating whether the object will throw exceptions
		/// on errors. The default value is <b>true</b>.</value>
		/// <remarks>When exceptions are disabled and an error occurs, the object methods return <b>false</b>
		/// (or a null reference (<b>Nothing</b> in Visual Basic) if the method normally returns
		/// an object). You can use <see cref="P:MailBee.Security.CertificateStore.LastResult" /> members to get more information about the error.
		/// <note>
		/// Even if this property is set to <b>false</b>, the exceptions which occur
		/// due to errors in MailBee.NET usage will still be thrown.
		/// <para>
		/// Typical example of such errors is passing invalid arguments to methods. Such exceptions
		/// indicate programming errors in the application being developed, and thus cannot be supressed.
		/// </para>
		/// </note>
		/// </remarks>
		// Token: 0x170002B2 RID: 690
		// (get) Token: 0x0600088A RID: 2186 RVA: 0x0002799F File Offset: 0x0002699F
		// (set) Token: 0x0600088B RID: 2187 RVA: 0x000279A7 File Offset: 0x000269A7
		public bool ThrowExceptions
		{
			get
			{
				return this.c;
			}
			set
			{
				this.c = value;
			}
		}

		/// <summary>
		/// Gets a numeric code of the last error.
		/// <seealso cref="P:MailBee.Security.CertificateStore.ThrowExceptions" />
		/// </summary>
		/// <value>An integer value containing a numeric code of the last error. The default value is 0.</value>
		/// <remarks>The error code is one of the constants defined in <see cref="T:MailBee.ErrorCodes" /> class.</remarks>
		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x0600088C RID: 2188 RVA: 0x000279B0 File Offset: 0x000269B0
		public int LastResult
		{
			get
			{
				return this.d;
			}
		}

		/// <summary>
		/// Creates and returns a collection of all the certificates contained in the certificate store.
		/// <seealso cref="M:MailBee.Security.CertificateStore.FindCertificates(System.String,MailBee.Security.CertificateFields)" />
		/// </summary>
		/// <returns>A <see cref="T:MailBee.Security.CertificateCollection" /> object containing all the certificates in the certificate store.</returns>
		/// <remarks>
		/// <para>The returned collection is not bound to the originating certificate store.
		/// For instance, when a certificate is removed from the returned collection, it will remain in the store.
		/// To remove a certificate from the store, use <see cref="M:MailBee.Security.CertificateStore.DeleteCertificate(MailBee.Security.Certificate)" /> method.</para>
		/// </remarks>
		/// <example>The example is available in <see cref="T:MailBee.Security.CertificateStore" /> class documentation.</example>
		// Token: 0x0600088D RID: 2189 RVA: 0x000279B8 File Offset: 0x000269B8
		[SecuritySafeCritical]
		public CertificateCollection GetAllCertificates()
		{
			CertificateCollection certificateCollection = new CertificateCollection();
			IntPtr intPtr = IntPtr.Zero;
			this.d = 0;
			while (IntPtr.Zero != (intPtr = global::a.j.ab.d.CertEnumCertificatesInStore(this.b, intPtr)))
			{
				Certificate certificate = new Certificate(intPtr);
				certificateCollection.Add(certificate);
			}
			return certificateCollection;
		}

		/// <summary>
		/// Adds the specified certificate to the store.
		/// <seealso cref="M:MailBee.Security.CertificateStore.AddCertificates(MailBee.Security.CertificateCollection,System.Boolean)" />
		/// </summary>
		/// <param name="cert">The certificate that should be added.</param>
		/// <param name="overwrite">Sets whether the same certificate (if it already exists in the store) should be overwritten or not.</param>
		/// <returns><b>true</b> if certificate was successfully added to the store; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="cert" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		/// <exception cref="T:MailBee.Security.MailBeeCertificateStoreWin32Exception">Win32 returned an error on attempt to add the certificate to the store and <see cref="P:MailBee.Security.CertificateStore.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <example>This sample registers a new certificate store, reads a certificate from a file and adds this certificate to the newly created store.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespace at the top of your code
		/// using MailBee.Security;
		///
		/// CertificateStore.RegisterSystemStore(@"TestStore", RegistryStoreLocation.CurrentUser);
		/// CertificateStore store = new CertificateStore(@"TestStore", CertStoreType.System, null);
		/// Certificate cert = new Certificate(@"C:\Temp\test.cer", CertFileType.Cer, null);
		/// store.AddCertificate(cert, true);
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespace at the top of your code
		/// Imports MailBee.Security
		///
		/// CertificateStore.RegisterSystemStore("TestStore", RegistryStoreLocation.CurrentUser)
		/// Dim store As CertificateStore = New CertificateStore("TestStore", CertStoreType.System, Nothing)
		/// Dim cert As Certificate = New Certificate("C:\Temp\test.cer", CertFileType.Cer, Nothing)
		/// store.AddCertificate(cert, True)
		/// </code>
		/// </example>
		// Token: 0x0600088E RID: 2190 RVA: 0x00027A08 File Offset: 0x00026A08
		[SecuritySafeCritical]
		public bool AddCertificate(Certificate cert, bool overwrite)
		{
			if (cert == null)
			{
				this.d = 21;
				throw new MailBeeInvalidArgumentException(this.d);
			}
			this.d = 0;
			uint num = (overwrite ? 3U : 2U);
			if (global::a.j.ab.d.CertAddCertificateContextToStore(this.b, cert.Handle, num, IntPtr.Zero) != 0)
			{
				return true;
			}
			int lastWin32Error = Marshal.GetLastWin32Error();
			this.d = 1101;
			if (this.c)
			{
				throw new MailBeeCertificateStoreWin32Exception(lastWin32Error);
			}
			return false;
		}

		/// <summary>
		/// Adds all the certificates from the specified collection to the store.
		/// <seealso cref="T:MailBee.Security.CertificateCollection" />
		/// <seealso cref="M:MailBee.Security.CertificateStore.AddCertificate(MailBee.Security.Certificate,System.Boolean)" />
		/// </summary>
		/// <param name="certs">The collection of the certificates to be added to the store.</param>
		/// <param name="overwrite">Sets whether the same certificates should be overwritten if they already exist in the store.</param>
		/// <returns><b>true</b> if the certificates were successfully added to the store; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="certs" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		/// <exception cref="T:MailBee.Security.MailBeeCertificateStoreWin32Exception">Win32 returned an error on attempt to add any of the certificates to the store and <see cref="P:MailBee.Security.CertificateStore.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>If this method successfully added at least one certificate from the collection and then failed while
		/// adding the next certificate, those certificates which have already been added will remain in the store.
		/// In other words, adding multiple certificates is not a single transaction.
		/// </remarks>
		/// <example>This sample creates a special store and fills it with the certificates belonging to <i>user@domain.com</i> entity and saves this store to disk.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespace at the top of your code
		/// using MailBee.Security;
		///
		/// // The actual code (put it into a method of your class).
		/// CertificateStore newStore = new CertificateStore("", CertStoreType.Memory, null);
		/// CertificateStore myStore = new CertificateStore(CertificateStore.Personal, CertStoreType.System, null);
		/// CertificateCollection coll = myStore.FindCertificates("user@domain.com", CertificateFields.EmailAddress);
		///
		/// newStore.AddCertificates(coll, false);
		/// newStore.SaveToFile(@"C:\Temp\store.sst", CertStoreFileType.Sst, null);
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespace at the top of your code
		/// Imports MailBee.Security
		///
		/// ' The actual code (put it into a method of your class).
		/// Dim newStore As CertificateStore = New CertificateStore("", CertStoreType.Memory, Nothing)
		/// Dim myStore As CertificateStore = New CertificateStore(CertificateStore.Personal, CertStoreType.System, Nothing)
		/// Dim coll As CertificateCollection = myStore.FindCertificates("user@domain.com", CertificateFields.EmailAddress)
		///
		/// newStore.AddCertificates(coll, False)
		/// newStore.SaveToFile("C:\Temp\store.sst", CertStoreFileType.Sst, Nothing)
		/// </code>
		/// </example>
		// Token: 0x0600088F RID: 2191 RVA: 0x00027A78 File Offset: 0x00026A78
		public bool AddCertificates(CertificateCollection certs, bool overwrite)
		{
			if (certs == null)
			{
				this.d = 21;
				throw new MailBeeInvalidArgumentException(this.d);
			}
			this.d = 0;
			foreach (object obj in certs)
			{
				Certificate certificate = (Certificate)obj;
				if (!this.AddCertificate(certificate, overwrite))
				{
					return false;
				}
			}
			return true;
		}

		/// <summary>
		/// Removes the specified certificate from the store.
		/// </summary>
		/// <param name="cert">The certificate that should be removed from the store.</param>
		/// <returns><b>true</b> if the specified certificate was successfully removed; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="cert" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		/// <exception cref="T:MailBee.Security.MailBeeCertificateStoreWin32Exception">Win32 returned an error on attempt to remove the certificates from the store and <see cref="P:MailBee.Security.CertificateStore.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <example>This sample removes all certificates having the specified e-mail address from the store.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespace at the top of your code
		/// using MailBee.Security;
		///
		/// // The actual code (put it into a method of your class).
		/// CertificateStore store = new CertificateStore("TestStore", CertStoreType.System, null);
		/// CertificateCollection coll = store.FindCertificates("user@domain.com", CertificateFields.EmailAddress);
		///
		/// foreach (Certificate cert in coll)
		/// {
		/// 	store.DeleteCertificate(cert);
		/// }
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespace at the top of your code
		/// Imports MailBee.Security
		///
		/// ' The actual code (put it into a method of your class).
		/// Dim store As CertificateStore = New CertificateStore("TestStore", CertStoreType.System, Nothing)
		/// Dim coll As CertificateCollection = store.FindCertificates("user@domain.com", CertificateFields.EmailAddress)
		///
		/// For Each cert As Certificate In coll
		/// 	store.DeleteCertificate(cert)
		/// Next
		/// </code>
		/// </example>
		// Token: 0x06000890 RID: 2192 RVA: 0x00027AF4 File Offset: 0x00026AF4
		[SecuritySafeCritical]
		public bool DeleteCertificate(Certificate cert)
		{
			if (cert == null)
			{
				this.d = 21;
				throw new MailBeeInvalidArgumentException(21);
			}
			this.d = 0;
			if (global::a.j.ab.d.CertDeleteCertificateFromStore(cert.Handle) != 0)
			{
				return true;
			}
			int lastWin32Error = Marshal.GetLastWin32Error();
			this.d = 1101;
			if (this.c)
			{
				throw new MailBeeCertificateStoreWin32Exception(lastWin32Error);
			}
			return false;
		}

		/// <summary>
		/// Searches the certificates in the store by the specified criteria.
		/// <seealso cref="T:MailBee.Security.CertificateFields" />
		/// <seealso cref="T:MailBee.Security.CertificateCollection" />
		/// </summary>
		/// <param name="substring">The string to be searched in the specified fields of the certificates in the store.</param>
		/// <param name="fields">The set of certificate fields where to perform the search.</param>
		/// <returns>A <see cref="T:MailBee.Security.CertificateCollection" /> of all matching certificates.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="substring" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		/// <remarks>Search is case-insensitive (<i>ABC</i> and <i>abc</i> are treated the same). For instance, if
		/// <paramref name="substring" /> is <i>John</i> and the corresponding certificate field is <i>"johndoe@company.com"</i>,
		/// this certificate will appear in the resulting collection.</remarks>
		/// <example>The example is available in <see cref="M:MailBee.Security.CertificateStore.DeleteCertificate(MailBee.Security.Certificate)" /> topic.</example>
		// Token: 0x06000891 RID: 2193 RVA: 0x00027B4C File Offset: 0x00026B4C
		public CertificateCollection FindCertificates(string substring, CertificateFields fields)
		{
			if (substring == null)
			{
				this.d = 21;
				throw new MailBeeInvalidArgumentException(this.d);
			}
			this.d = 0;
			CertificateCollection certificateCollection = new CertificateCollection();
			CollectionBase allCertificates = this.GetAllCertificates();
			substring = substring.ToLower();
			foreach (object obj in allCertificates)
			{
				Certificate certificate = (Certificate)obj;
				bool flag = false;
				if ((fields & CertificateFields.EmailAddress) > (CertificateFields)0)
				{
					if (certificate.EmailAddress != null && certificate.EmailAddress.ToLower().IndexOf(substring) != -1)
					{
						flag = true;
					}
					if (certificate.SubjectAlternativeName != null && certificate.SubjectAlternativeName.ToLower().IndexOf(substring) != -1)
					{
						flag = true;
					}
				}
				if ((fields & CertificateFields.Issuer) > (CertificateFields)0 && certificate.IssuerDetails != null && certificate.IssuerDetails.ToLower().IndexOf(substring) != -1)
				{
					flag = true;
				}
				if ((fields & CertificateFields.Name) > (CertificateFields)0 && certificate.Name != null && certificate.Name.ToLower().IndexOf(substring) != -1)
				{
					flag = true;
				}
				if ((fields & CertificateFields.PublicKey) > (CertificateFields)0 && certificate.PublicKeyString != null && certificate.PublicKeyString.ToLower().IndexOf(substring) != -1)
				{
					flag = true;
				}
				if ((fields & CertificateFields.SerialNumber) > (CertificateFields)0 && certificate.SerialNumberString != null && certificate.SerialNumberString.ToLower().IndexOf(substring) != -1)
				{
					flag = true;
				}
				if ((fields & CertificateFields.Subject) > (CertificateFields)0 && certificate.Subject != null && certificate.Subject.ToLower().IndexOf(substring) != -1)
				{
					flag = true;
				}
				if ((fields & CertificateFields.Thumbprint) > (CertificateFields)0 && certificate.Thumbprint != null && certificate.Thumbprint.ToLower().IndexOf(substring) != -1)
				{
					flag = true;
				}
				if (flag)
				{
					certificateCollection.Add(certificate);
				}
			}
			return certificateCollection;
		}

		/// <summary>
		/// Saves the certificate store into a file.
		/// <seealso cref="T:MailBee.Security.CertStoreFileType" />
		/// </summary>
		/// <param name="filename">The filename of the file to be saved.</param>
		/// <param name="fileType">The format of the file store to be saved.</param>
		/// <param name="pfxPassword">PFX password to protect the store from unauthorized access, or a null reference (<b>Nothing</b> in Visual Basic) if <paramref name="fileType" /> is not <see cref="F:MailBee.Security.CertStoreFileType.Pfx" />.</param>
		/// <returns><b>true</b> if the store was successfully saved to disk; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="filename" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		/// <exception cref="T:MailBee.Security.MailBeeCertificateStoreWin32Exception">Win32 returned an error on attempt to save the store to disk and <see cref="P:MailBee.Security.CertificateStore.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <example>The example is available in <see cref="M:MailBee.Security.CertificateStore.AddCertificates(MailBee.Security.CertificateCollection,System.Boolean)" /> topic.</example>
		// Token: 0x06000892 RID: 2194 RVA: 0x00027D0C File Offset: 0x00026D0C
		[SecuritySafeCritical]
		public bool SaveToFile(string filename, CertStoreFileType fileType, string pfxPassword)
		{
			if (filename == null)
			{
				this.d = 21;
				throw new MailBeeInvalidArgumentException(this.d);
			}
			this.d = 0;
			IntPtr intPtr = IntPtr.Zero;
			if (fileType == CertStoreFileType.Pfx)
			{
				IntPtr intPtr2 = IntPtr.Zero;
				global::a.j.g g = default(global::a.j.g);
				g.b = IntPtr.Zero;
				g.a = 0U;
				try
				{
					intPtr2 = Marshal.AllocHGlobal(Marshal.SizeOf(g));
					Marshal.StructureToPtr(g, intPtr2, true);
					if (global::a.j.ab.c.PFXExportCertStoreEx(this.b, intPtr2, pfxPassword, IntPtr.Zero, 0U) == 0)
					{
						int lastWin32Error = Marshal.GetLastWin32Error();
						this.d = 1101;
						if (this.c)
						{
							throw new MailBeeCertificateStoreWin32Exception(lastWin32Error);
						}
						return false;
					}
					else
					{
						g = global::a.j.g.c(intPtr2);
						g.b = Marshal.AllocHGlobal((int)g.a);
						Marshal.StructureToPtr(g, intPtr2, true);
						if (global::a.j.ab.c.PFXExportCertStoreEx(this.b, intPtr2, pfxPassword, IntPtr.Zero, 0U) != 0)
						{
							g = global::a.j.g.c(intPtr2);
							byte[] array = new byte[g.a];
							Marshal.Copy(g.b, array, 0, (int)g.a);
							return global::a.ap.b(filename, array, null);
						}
						int lastWin32Error2 = Marshal.GetLastWin32Error();
						this.d = 1101;
						if (this.c)
						{
							throw new MailBeeCertificateStoreWin32Exception(lastWin32Error2);
						}
						return false;
					}
				}
				finally
				{
					if (intPtr2 != IntPtr.Zero)
					{
						Marshal.FreeHGlobal(intPtr2);
					}
					if (g.b != IntPtr.Zero)
					{
						Marshal.FreeHGlobal(g.b);
					}
				}
			}
			bool flag;
			try
			{
				intPtr = Marshal.StringToHGlobalUni(filename);
				if (global::a.j.ab.d.CertSaveStore(this.b, 65537U, (uint)fileType, 4U, intPtr, 0U) == 0)
				{
					int lastWin32Error3 = Marshal.GetLastWin32Error();
					this.d = 1101;
					if (this.c)
					{
						throw new MailBeeCertificateStoreWin32Exception(lastWin32Error3);
					}
					flag = false;
				}
				else
				{
					flag = true;
				}
			}
			finally
			{
				if (intPtr != IntPtr.Zero)
				{
					Marshal.FreeHGlobal(intPtr);
				}
			}
			return flag;
		}

		/// <summary>
		/// Registers a new system certificate store.
		/// </summary>
		/// <param name="name">The system store name.</param>
		/// <param name="registryLocation">The store location in the registry.</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="name" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		/// <exception cref="T:MailBee.Security.MailBeeCertificateStoreWin32Exception">Win32 returned an error on attempt to register a store.</exception>
		/// <remarks>Use this method to create your own system stores.</remarks>
		/// <example>The example is available in <see cref="M:MailBee.Security.CertificateStore.AddCertificate(MailBee.Security.Certificate,System.Boolean)" /> topic.</example>
		// Token: 0x06000893 RID: 2195 RVA: 0x00027F0C File Offset: 0x00026F0C
		[SecuritySafeCritical]
		public static void RegisterSystemStore(string name, RegistryStoreLocation registryLocation)
		{
			if (name == null)
			{
				throw new MailBeeInvalidArgumentException(21);
			}
			IntPtr intPtr = IntPtr.Zero;
			try
			{
				intPtr = Marshal.StringToHGlobalUni(name);
				if (global::a.j.ab.d.CertRegisterSystemStore(intPtr, (uint)registryLocation, IntPtr.Zero, IntPtr.Zero) == 0)
				{
					throw new MailBeeCertificateStoreWin32Exception(Marshal.GetLastWin32Error());
				}
			}
			finally
			{
				if (intPtr != IntPtr.Zero)
				{
					Marshal.FreeHGlobal(intPtr);
				}
			}
		}

		/// <summary>
		/// Unregisters an existing system certificate store.
		/// </summary>
		/// <param name="name">The name of the existing system store.</param>
		/// <param name="registryLocation">The store location in the registry.</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="name" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		/// <exception cref="T:MailBee.Security.MailBeeCertificateStoreWin32Exception">Win32 returned an error on attempt to register a store.</exception>
		/// <remarks>Unregistering the store physically removes the store along with all the certificates.
		/// <note>It's not recommended to unregister system stores unless they had been created by your applications.
		/// Unregistering a store which is used by the operating system may cause unpredictable results.</note>
		/// </remarks>
		/// <example>This sample registers a store, fills it with some certificates (copied from another store), and unregisters it.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespace at the top of your code
		/// using MailBee.Security;
		///
		/// // The actual code (put it into a method of your class).
		/// CertificateStore.RegisterSystemStore("TestStore", RegistryStoreLocation.CurrentUser);
		/// CertificateStore newStore = new CertificateStore("TestStore", CertStoreType.System, null);
		/// CertificateStore myStore = new CertificateStore(CertificateStore.Personal, CertStoreType.System, null);
		/// CertificateCollection coll = myStore.FindCertificates("thawte", CertificateFields.EmailAddress);
		///
		/// newStore.AddCertificates(coll, false);
		/// coll = newStore.GetAllCertificates();
		///
		/// foreach (Certificate cert in coll)
		/// {
		/// 	Console.WriteLine(cert.IssuedTo);
		/// 	Console.WriteLine(cert.IssuedBy);
		/// 	Console.WriteLine(cert.EmailAddress);
		/// 	Console.WriteLine(cert.ValidToDate);
		/// 	Console.WriteLine("Has private key: " + cert.HasPrivateKey);
		/// 	Console.WriteLine("------------------------------");
		/// }
		/// CertificateStore.UnregisterSystemStore("TestStore", RegistryStoreLocation.CurrentUser);
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespace at the top of your code
		/// Imports MailBee.Security
		///
		/// ' The actual code (put it into a method of your class).
		/// CertificateStore.RegisterSystemStore("TestStore", RegistryStoreLocation.CurrentUser)
		/// Dim newStore As CertificateStore = New CertificateStore("TestStore", CertStoreType.System, Nothing)
		/// Dim myStore As CertificateStore = New CertificateStore(CertificateStore.Personal, CertStoreType.System, Nothing)
		/// Dim coll As CertificateCollection = myStore.FindCertificates("thawte", CertificateFields.EmailAddress)
		///
		/// newStore.AddCertificates(coll, False)
		/// coll = newStore.GetAllCertificates()
		///
		/// For Each cert As Certificate In coll
		/// 	Console.WriteLine(cert.IssuedTo)
		/// 	Console.WriteLine(cert.IssuedBy)
		/// 	Console.WriteLine(cert.EmailAddress)
		/// 	Console.WriteLine(cert.ValidToDate)
		/// 	Console.WriteLine("Has private key: " &amp; cert.HasPrivateKey)
		/// 	Console.WriteLine("------------------------------")
		/// Next
		/// CertificateStore.UnregisterSystemStore("TestStore", RegistryStoreLocation.CurrentUser)
		/// </code>
		/// </example>
		// Token: 0x06000894 RID: 2196 RVA: 0x00027F78 File Offset: 0x00026F78
		[SecuritySafeCritical]
		public static void UnregisterSystemStore(string name, RegistryStoreLocation registryLocation)
		{
			if (name == null)
			{
				throw new MailBeeInvalidArgumentException(21);
			}
			IntPtr intPtr = IntPtr.Zero;
			try
			{
				intPtr = Marshal.StringToHGlobalUni(name);
				if (global::a.j.ab.d.CertUnregisterSystemStore(intPtr, (uint)(registryLocation | (RegistryStoreLocation)16)) == 0)
				{
					throw new MailBeeCertificateStoreWin32Exception(Marshal.GetLastWin32Error());
				}
			}
			finally
			{
				if (intPtr != IntPtr.Zero)
				{
					Marshal.FreeHGlobal(intPtr);
				}
			}
		}

		/// <summary>
		/// Releases the resources associated with the current <see cref="T:MailBee.Security.CertificateStore" /> object.
		/// </summary>
		/// <remarks>The certificate store is an unmanaged resource, it's recommended to manually dispose it
		/// when you no longer need it.</remarks>
		// Token: 0x06000895 RID: 2197 RVA: 0x00027FDC File Offset: 0x00026FDC
		public void Dispose()
		{
			this.a(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06000896 RID: 2198 RVA: 0x00027FEC File Offset: 0x00026FEC
		[SecuritySafeCritical]
		private void a(bool A_0)
		{
			this.d = 0;
			if (!this.a && this.b != IntPtr.Zero && global::a.j.ab.d.CertCloseStore(this.b, 0U) == 0)
			{
				int lastWin32Error = Marshal.GetLastWin32Error();
				this.d = 1102;
				if (this.c)
				{
					throw new MailBeeCertificateStoreWin32Exception(lastWin32Error);
				}
			}
			this.a = true;
		}

		// Token: 0x06000897 RID: 2199 RVA: 0x00028054 File Offset: 0x00027054
		[SecuritySafeCritical]
		private bool a(string A_0, CertStoreType A_1, string A_2, byte[] A_3, CryptoServiceProvider A_4, RegistryStoreLocation A_5)
		{
			if ((A_0 == null || A_0 == string.Empty) && A_1 != CertStoreType.Memory && A_1 != CertStoreType.Pkcs7Bytes && A_1 != CertStoreType.SerializedBytes && A_1 != CertStoreType.PfxBytes)
			{
				this.d = 22;
				throw new MailBeeInvalidArgumentException(this.d);
			}
			if (A_3 == null && (A_1 == CertStoreType.Pkcs7Bytes || A_1 == CertStoreType.SerializedBytes || A_1 == CertStoreType.PfxBytes))
			{
				this.d = 21;
				throw new MailBeeInvalidArgumentException(this.d);
			}
			this.d = 0;
			IntPtr intPtr = IntPtr.Zero;
			IntPtr intPtr2 = IntPtr.Zero;
			global::a.j.g g = default(global::a.j.g);
			if (A_1 != CertStoreType.Pkcs7Bytes && A_1 != CertStoreType.SerializedBytes)
			{
				intPtr = Marshal.StringToHGlobalUni(A_0);
			}
			else
			{
				intPtr2 = Marshal.AllocHGlobal(A_3.Length);
				Marshal.Copy(A_3, 0, intPtr2, A_3.Length);
				g.b = intPtr2;
				g.a = (uint)A_3.Length;
				intPtr = Marshal.AllocHGlobal(Marshal.SizeOf(g));
				Marshal.StructureToPtr(g, intPtr, false);
			}
			bool flag;
			try
			{
				uint num = 0U;
				uint num2 = 0U;
				if (A_1 <= CertStoreType.PublicFile)
				{
					if (A_1 != CertStoreType.Pkcs7Bytes)
					{
						if (A_1 == CertStoreType.PublicFile)
						{
							num2 = 65537U;
						}
					}
					else
					{
						num2 = 65537U;
					}
				}
				else if (A_1 != CertStoreType.System)
				{
					if (A_1 == CertStoreType.PfxFile || A_1 == CertStoreType.PfxBytes)
					{
						try
						{
							if (A_1 == CertStoreType.PfxFile)
							{
								A_3 = global::a.ap.e(A_0);
							}
							this.b = CertificateStore.a(A_3, A_2);
						}
						catch (MailBeeException ex)
						{
							this.d = ex.ErrorCode;
							if (this.c)
							{
								throw;
							}
							return false;
						}
						return true;
					}
				}
				else
				{
					num |= (uint)A_5;
				}
				this.b = global::a.j.ab.d.CertOpenStore((IntPtr)((int)A_1), num2, (A_4 != null) ? A_4.Handle : IntPtr.Zero, num, intPtr);
				if (this.b == IntPtr.Zero)
				{
					int lastWin32Error = Marshal.GetLastWin32Error();
					num |= 131072U;
					this.b = global::a.j.ab.d.CertOpenStore((IntPtr)((int)A_1), num2, (A_4 != null) ? A_4.Handle : IntPtr.Zero, num, intPtr);
					if (this.b == IntPtr.Zero)
					{
						this.d = 1101;
						if (this.c)
						{
							throw new MailBeeCertificateStoreWin32Exception(lastWin32Error);
						}
						return false;
					}
				}
				flag = true;
			}
			finally
			{
				if (intPtr2 != IntPtr.Zero)
				{
					Marshal.FreeHGlobal(intPtr2);
				}
				if (intPtr != IntPtr.Zero)
				{
					Marshal.FreeHGlobal(intPtr);
				}
			}
			return flag;
		}

		// Token: 0x06000898 RID: 2200 RVA: 0x000282B8 File Offset: 0x000272B8
		[SecuritySafeCritical]
		internal static IntPtr a(byte[] A_0, string A_1)
		{
			IntPtr intPtr = IntPtr.Zero;
			uint num = (uint)A_0.Length;
			global::a.j.g g = default(global::a.j.g);
			IntPtr intPtr2 = IntPtr.Zero;
			IntPtr intPtr3 = IntPtr.Zero;
			IntPtr intPtr4;
			try
			{
				intPtr = Marshal.AllocHGlobal((int)num);
				Marshal.Copy(A_0, 0, intPtr, (int)num);
				g.b = intPtr;
				g.a = num;
				intPtr2 = Marshal.AllocHGlobal(Marshal.SizeOf(g));
				Marshal.StructureToPtr(g, intPtr2, false);
				intPtr3 = global::a.j.ab.c.PFXImportCertStore(intPtr2, (A_1 != null && A_1.Length > 0) ? A_1 : null, 0U);
				if (intPtr3 == IntPtr.Zero)
				{
					int lastWin32Error = Marshal.GetLastWin32Error();
					intPtr3 = global::a.j.ab.c.PFXImportCertStore(intPtr2, (A_1 != null && A_1.Length > 0) ? A_1 : null, 32U);
					if (intPtr3 == IntPtr.Zero)
					{
						throw new MailBeeCertificateStoreWin32Exception(lastWin32Error);
					}
				}
				intPtr4 = intPtr3;
			}
			finally
			{
				if (intPtr != IntPtr.Zero)
				{
					Marshal.FreeHGlobal(intPtr);
				}
				if (intPtr2 != IntPtr.Zero)
				{
					Marshal.FreeHGlobal(intPtr2);
				}
			}
			return intPtr4;
		}

		/// <summary>
		/// Gets the name of the system certificate store containing personal certificates.
		/// </summary>
		/// <value>Gets "MY" string.</value>
		/// <remarks>
		/// <para>"MY" store corresponds to "Personal" tab of Certificates dialog in Internet Explorer options.</para>
		/// <para>The common use of this store with S/MIME is signing e-mails you send or decrypting e-mails you receive.</para>
		/// <para>To open a system certificate store by its name, use
		/// <see cref="M:MailBee.Security.CertificateStore.#ctor(System.String,MailBee.Security.CertStoreType,System.String)" /> constructor.</para>
		/// </remarks>
		// Token: 0x040006C9 RID: 1737
		public const string Personal = "MY";

		/// <summary>
		/// Gets the name of the system certificate store containing certificates of other entities such as your address book members.
		/// </summary>
		/// <value>Gets "AddressBook" string.</value>
		/// <remarks>
		/// <para>"AddressBook" store corresponds to "Other People" tab of Certificates dialog in Internet Explorer options.</para>
		/// <para>The common use of this store with S/MIME is checking signatures fo e-mails you receive or encrypting e-mails you send.</para>
		/// <para>To open a system certificate store by its name, use
		/// <see cref="M:MailBee.Security.CertificateStore.#ctor(System.String,MailBee.Security.CertStoreType,System.String)" /> constructor.</para>
		/// </remarks>
		// Token: 0x040006CA RID: 1738
		public const string OtherPeople = "AddressBook";

		/// <summary>
		/// Gets the name of the system certificate store containing certificates of intermediate certification authorities.
		/// </summary>
		/// <value>Gets "CA" string.</value>
		/// <remarks>
		/// <para>"CA" store corresponds to "Intermediate Certification Authorities" tab of Certificates dialog in Internet Explorer options.</para>
		/// <para>The common use of this store is holding certificates of organizations which issue end-user certificates.</para>
		/// <para>To open a system certificate store by its name, use
		/// <see cref="M:MailBee.Security.CertificateStore.#ctor(System.String,MailBee.Security.CertStoreType,System.String)" /> constructor.</para>
		/// </remarks>
		// Token: 0x040006CB RID: 1739
		public const string IntermediateCA = "CA";

		/// <summary>
		/// Gets the name of the system certificate store containing certificates of trusted root certification authorities.
		/// </summary>
		/// <value>Gets "Root" string.</value>
		/// <remarks>
		/// <para>"Root" store corresponds to "Trusted Root Certification Authorities" tab of Certificates dialog in Internet Explorer options.</para>
		/// <para>The common use of this store is holding certificates of organizations which issue end-user certificates.</para>
		/// <para>To open a system certificate store by its name, use
		/// <see cref="M:MailBee.Security.CertificateStore.#ctor(System.String,MailBee.Security.CertStoreType,System.String)" /> constructor.</para>
		/// </remarks>
		// Token: 0x040006CC RID: 1740
		public const string RootCA = "Root";

		// Token: 0x040006CD RID: 1741
		private bool a;

		// Token: 0x040006CE RID: 1742
		private IntPtr b = IntPtr.Zero;

		// Token: 0x040006CF RID: 1743
		private bool c = true;

		// Token: 0x040006D0 RID: 1744
		private int d;
	}
}
