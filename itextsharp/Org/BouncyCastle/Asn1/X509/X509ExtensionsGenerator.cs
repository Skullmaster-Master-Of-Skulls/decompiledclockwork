using System;
using System.Collections;

namespace Org.BouncyCastle.Asn1.X509
{
	/// <remarks>Generator for X.509 extensions</remarks>
	// Token: 0x02000256 RID: 598
	public class X509ExtensionsGenerator
	{
		/// <summary>Reset the generator</summary>
		// Token: 0x060016B8 RID: 5816 RVA: 0x000836EE File Offset: 0x000826EE
		public void Reset()
		{
			this.extensions = new Hashtable();
			this.extOrdering = new ArrayList();
		}

		/// <summary>
		/// Add an extension with the given oid and the passed in value to be included
		/// in the OCTET STRING associated with the extension.
		/// </summary>
		/// <param name="oid">OID for the extension.</param>
		/// <param name="critical">True if critical, false otherwise.</param>
		/// <param name="extValue">The ASN.1 object to be included in the extension.</param>
		// Token: 0x060016B9 RID: 5817 RVA: 0x00083708 File Offset: 0x00082708
		public void AddExtension(DerObjectIdentifier oid, bool critical, Asn1Encodable extValue)
		{
			byte[] derEncoded;
			try
			{
				derEncoded = extValue.GetDerEncoded();
			}
			catch (Exception ex)
			{
				throw new ArgumentException("error encoding value: " + ex);
			}
			this.AddExtension(oid, critical, derEncoded);
		}

		/// <summary>
		/// Add an extension with the given oid and the passed in byte array to be wrapped
		/// in the OCTET STRING associated with the extension.
		/// </summary>
		/// <param name="oid">OID for the extension.</param>
		/// <param name="critical">True if critical, false otherwise.</param>
		/// <param name="extValue">The byte array to be wrapped.</param>
		// Token: 0x060016BA RID: 5818 RVA: 0x0008374C File Offset: 0x0008274C
		public void AddExtension(DerObjectIdentifier oid, bool critical, byte[] extValue)
		{
			if (this.extensions.ContainsKey(oid))
			{
				throw new ArgumentException("extension " + oid + " already added");
			}
			this.extOrdering.Add(oid);
			this.extensions.Add(oid, new X509Extension(critical, new DerOctetString(extValue)));
		}

		/// <summary>Return true if there are no extension present in this generator.</summary>
		/// <returns>True if empty, false otherwise</returns>
		// Token: 0x17000422 RID: 1058
		// (get) Token: 0x060016BB RID: 5819 RVA: 0x000837A2 File Offset: 0x000827A2
		public bool IsEmpty
		{
			get
			{
				return this.extOrdering.Count < 1;
			}
		}

		/// <summary>Generate an X509Extensions object based on the current state of the generator.</summary>
		/// <returns>An <c>X509Extensions</c> object</returns>
		// Token: 0x060016BC RID: 5820 RVA: 0x000837B2 File Offset: 0x000827B2
		public X509Extensions Generate()
		{
			return new X509Extensions(this.extOrdering, this.extensions);
		}

		// Token: 0x04000FA1 RID: 4001
		private Hashtable extensions = new Hashtable();

		// Token: 0x04000FA2 RID: 4002
		private ArrayList extOrdering = new ArrayList();
	}
}
