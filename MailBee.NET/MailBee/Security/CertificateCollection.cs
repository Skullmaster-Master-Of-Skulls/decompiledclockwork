using System;
using System.Collections;

namespace MailBee.Security
{
	/// <summary>
	/// Provides methods and properties for accessing collections of <see cref="T:MailBee.Security.Certificate" /> objects.
	/// <seealso cref="T:MailBee.Security.CertificateStore" />
	/// <seealso cref="T:MailBee.Security.Certificate" />
	/// </summary>
	/// <remarks>
	/// <para><see cref="T:MailBee.Security.CertificateCollection" /> class represents a group of <see cref="T:MailBee.Security.Certificate" /> objects in MailBee.</para>
	/// <para>On other hand, <see cref="T:MailBee.Security.CertificateStore" /> class represents a group of certificates which exists on operating
	/// system level (for instance, certain certificate stores can be used by S/MIME functions to validate certificates)
	/// and has certain physical location: file store, system (Windows registry) store, memory store, etc. A certificate store,
	/// being an operating system level object, can be persistent and available to other applications while <see cref="T:MailBee.Security.CertificateCollection" />
	/// is only used by those functions of MailBee which can accept or return values containing multiple <see cref="T:MailBee.Security.Certificate" /> objects.</para>
	/// <para>The contents of a certificate store can be represented as <see cref="T:MailBee.Security.CertificateCollection" /> though. You can use
	/// <see cref="M:MailBee.Security.CertificateStore.FindCertificates(System.String,MailBee.Security.CertificateFields)">CertificateStore.FindCertificates</see> or
	/// <see cref="M:MailBee.Security.CertificateStore.GetAllCertificates">CertificateStore.GetAllCertificates</see> methods for this.</para>
	/// </remarks>
	/// <example>
	/// This sample opens "CA" system certificate store, finds all the certificates issued by Microsoft, creates a new certificate store,
	/// adds all the found certificates to this store and saves the store to disk as a file. The sample demonstrates using
	/// both <see cref="T:MailBee.Security.CertificateCollection" /> and <see cref="T:MailBee.Security.CertificateStore" /> classes.
	/// <code lang="C#">
	/// // To use the code below, import MailBee namespace at the top of your code
	/// using MailBee.Security;
	///
	/// CertificateStore store = new CertificateStore(CertificateStore.IntermediateCA, CertStoreType.System, null);
	/// CertificateCollection coll = store.FindCertificates("Microsoft", CertificateFields.Issuer);
	/// store = new CertificateStore(null, CertStoreType.Memory, null);
	/// store.AddCertificates(coll, true);
	/// store.SaveToFile(@"C:\Temp\microsoft_certificates.sst", CertStoreFileType.Sst, null);
	/// </code>
	/// <code lang="VB">
	/// ' To use the code below, import MailBee namespace at the top of your code
	/// Imports MailBee.Security
	///
	/// Dim store As CertificateStore = New CertificateStore("CA", CertStoreType.System, Nothing)
	/// Dim coll As CertificateCollection = store.FindCertificates("microsoft", CertificateFields.Issuer)
	/// store = New CertificateStore(Nothing, CertStoreType.Memory, Nothing)
	/// store.AddCertificates(coll, True)
	/// store.SaveToFile("C:\Temp\microsoft_certificates.sst", CertStoreFileType.Sst, Nothing)
	/// </code>
	/// </example>
	// Token: 0x020000FE RID: 254
	public class CertificateCollection : CollectionBase
	{
		/// <summary>
		/// Gets the certificate at the specified zero-based index.
		/// <seealso cref="T:MailBee.Security.Certificate" />
		/// </summary>
		/// <param name="index">The zero-based index of the certificate in the collection.</param>
		/// <value>A <see cref="T:MailBee.Security.Certificate" /> object having the specified zero-based index in the collection.</value>
		/// <example>The example is available in <see cref="M:MailBee.Security.CertificateCollection.Remove(MailBee.Security.Certificate)" /> method documentation.</example>
		// Token: 0x170002AF RID: 687
		public Certificate this[int index]
		{
			get
			{
				return (Certificate)base.List[index];
			}
		}

		/// <summary>
		/// Gets the certificate by the name of the principal to which this certificate was issued.
		/// <seealso cref="T:MailBee.Security.Certificate" />
		/// </summary>
		/// <param name="issuedTo">The name of the entity the certificate was issued to.</param>
		/// <value>A <see cref="T:MailBee.Security.Certificate" /> object corresponding to the given principal name,
		/// or a null reference (<b>Nothing</b> in Visual Basic) if no matching certificate was found.</value>
		/// <remarks>
		/// <para>
		/// This method compares <paramfer name="issuedTo" /> value with <see cref="P:MailBee.Security.Certificate.IssuedTo" /> values
		/// of the certificates in the collection. The string comparison is case-insensitive (no difference between
		/// <i>abc</i> and <i>ABC</i>).</para>
		/// <para>If there are more than one certificate having the specified principal name,
		/// only the first certificate found will be returned.</para>
		/// </remarks>
		// Token: 0x170002B0 RID: 688
		public Certificate this[string issuedTo]
		{
			get
			{
				foreach (object obj in base.List)
				{
					Certificate certificate = (Certificate)obj;
					if (string.Compare(certificate.IssuedTo, issuedTo, true) == 0)
					{
						return certificate;
					}
				}
				return null;
			}
		}

		/// <summary>
		/// Adds the specified certificate to the collection.
		/// <seealso cref="T:MailBee.Security.Certificate" />
		/// <seealso cref="M:MailBee.Security.CertificateStore.AddCertificate(MailBee.Security.Certificate,System.Boolean)" />
		/// </summary>
		/// <param name="cert">The certificate that should be added to the collection.</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="cert" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		// Token: 0x0600087E RID: 2174 RVA: 0x0002779C File Offset: 0x0002679C
		public void Add(Certificate cert)
		{
			if (cert == null)
			{
				throw new MailBeeInvalidArgumentException(21);
			}
			base.List.Add(cert);
		}

		/// <overloads>Removes the specified certificate from the collection.</overloads>
		/// <summary>
		/// Removes the specified <see cref="T:MailBee.Security.Certificate" /> from the collection.
		/// <seealso cref="T:MailBee.Security.Certificate" />
		/// <seealso cref="M:MailBee.Security.CertificateStore.DeleteCertificate(MailBee.Security.Certificate)" />
		/// </summary>
		/// <param name="cert">The certificate that should be removed from the collection.</param>
		/// <returns><b>true</b> if the certificate was removed from the collection; <b>false</b> if the certificate is not contained in the collection.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="cert" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		/// <example>The sample removes all the certificates without private key from the collection.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespace at the top of your code
		/// using MailBee.Security;
		///
		/// // The actual code (put it into a method of your class)
		///
		/// CertificateStore store = new CertificateStore(@"C:\Temp\certificate.pfx", CertStoreType.PfxFile, "password");
		/// CertificateCollection col = store.GetAllCertificates();
		///
		/// // Remove all certificates which don't have any private key
		/// for (int i = col.Count - 1; i &gt;= 0 ; i--)
		/// {
		/// 	if (!col[i].HasPrivateKey)
		/// 	{
		/// 		col.Remove(col[i]);
		/// 	}
		/// }
		/// // Save changes to disk
		/// if (col.Count &gt; 0)
		/// {
		/// 	CertificateStore newStore = new CertificateStore();
		/// 	newStore.AddCertificates(col, true);
		/// 	newStore.SaveToFile(@"C:\Temp\private.sst", CertStoreFileType.Sst, null);
		/// }
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespace at the top of your code
		/// Imports MailBee.Security
		///
		/// ' The actual code (put it into a method of your class)
		///
		/// Dim store As CertificateStore = New CertificateStore("C:\Temp\certificate.pfx", CertStoreType.PfxFile, "password")
		/// Dim col As CertificateCollection = store.GetAllCertificates()
		///
		/// ' Remove all certificates that do not have any private key
		/// For i As Integer = col.Count - 1 To 0 Step -1
		/// 	If Not col(i).HasPrivateKey Then
		/// 		col.Remove(col(i))
		/// 	End If
		/// Next
		///
		/// ' Save changes to disk
		/// If col.Count &gt; 0 Then
		/// 	Dim newStore As CertificateStore = New CertificateStore
		/// 	newStore.AddCertificates(col, True)
		/// 	newStore.SaveToFile("C:\Temp\private.sst", CertStoreFileType.Sst, Nothing)
		/// End If
		/// </code>
		/// </example>
		// Token: 0x0600087F RID: 2175 RVA: 0x000277B6 File Offset: 0x000267B6
		public bool Remove(Certificate cert)
		{
			if (cert == null)
			{
				throw new MailBeeInvalidArgumentException(21);
			}
			if (this.Contains(cert))
			{
				base.List.Remove(cert);
				return true;
			}
			return false;
		}

		/// <summary>
		/// Removes the certificate with the specified name of the entity this certificate was issued to.
		/// <seealso cref="T:MailBee.Security.Certificate" />
		/// <seealso cref="M:MailBee.Security.CertificateStore.DeleteCertificate(MailBee.Security.Certificate)" />
		/// </summary>
		/// <param name="issuedTo">The name of the person/organization this certificate was issued to.</param>
		/// <returns><b>true</b> if at least one item was removed from the collection;
		/// <b>false</b> if the collection does not contain any certificates with the given principal name.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="issuedTo" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		/// <remarks>All the certificates having <see cref="P:MailBee.Security.Certificate.IssuedTo" /> equal to <paramref name="issuedTo" />
		/// will be removed from the collection. The string comparison is case-insensitive (no difference between
		/// <i>abc</i> and <i>ABC</i>).</remarks>
		// Token: 0x06000880 RID: 2176 RVA: 0x000277DC File Offset: 0x000267DC
		public bool Remove(string issuedTo)
		{
			if (issuedTo == null)
			{
				throw new MailBeeInvalidArgumentException(21);
			}
			bool flag = false;
			for (int i = 0; i < base.List.Count; i++)
			{
				if (string.Compare(((Certificate)base.List[i]).IssuedTo, issuedTo, true) == 0)
				{
					base.List.RemoveAt(i);
					flag = true;
				}
			}
			return flag;
		}

		/// <summary>
		/// Checks whether the specified certificate is contained in the collection or not.
		/// <seealso cref="T:MailBee.Security.Certificate" />
		/// <seealso cref="M:MailBee.Security.CertificateStore.FindCertificates(System.String,MailBee.Security.CertificateFields)" />
		/// </summary>
		/// <param name="cert">The certificate that should be checked.</param>
		/// <returns><b>true</b> if the certificate was found in the collection; otherwise, <b>false</b>.</returns>
		/// <example>This sample adds the certificate to the collection if it's not already present there.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespace at the top of your code
		/// using MailBee.Security;
		///
		/// // The actual code (put it into a method of your class)
		/// Certificate cert = new Certificate(@"C:\Temp\certificate.cer", CertFileType.Cer, null);
		/// CertificateStore store = new CertificateStore(@"C:\Temp\my_store.p7b", CertStoreType.PublicFile, null);
		/// CertificateCollection collection = store.GetAllCertificates();
		///
		/// // Add certificate to the collection if it doesn't contain such certificate
		/// if (!collection.Contains(cert))
		/// {
		/// 	store.AddCertificate(cert, false);
		/// }
		/// store.SaveToFile(@"C:\Temp\my_store.p7b", CertStoreFileType.P7b, null);
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespace at the top of your code
		/// Imports MailBee.Security
		///
		/// ' The actual code (put it into a method of your class)
		/// Dim cert As Certificate = New Certificate("C:\Temp\certificate.cer", CertFileType.Cer, Nothing)
		/// Dim store As CertificateStore = New CertificateStore("C:\Temp\my_store.p7b", CertStoreType.PublicFile, Nothing)
		/// Dim Collection As CertificateCollection = store.GetAllCertificates()
		///
		/// ' Add certificate to the collection if it doesn't contain such certificate
		/// If Not Collection.Contains(cert) Then
		/// 	store.AddCertificate(cert, False)
		/// End If
		///
		/// store.SaveToFile("C:\Temp\my_store.p7b", CertStoreFileType.P7b, Nothing)
		/// </code>
		/// </example>
		// Token: 0x06000881 RID: 2177 RVA: 0x0002783C File Offset: 0x0002683C
		public bool Contains(Certificate cert)
		{
			using (IEnumerator enumerator = base.List.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if ((Certificate)enumerator.Current == cert)
					{
						return true;
					}
				}
			}
			return false;
		}
	}
}
