using System;
using System.Runtime.InteropServices;
using System.Security.Cryptography.Pkcs;
using System.Security.Permissions;

namespace System.Security.Cryptography
{
	/// <summary>Contains a type and a collection of values associated with that type.</summary>
	// Token: 0x02000016 RID: 22
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public sealed class CryptographicAttributeObject
	{
		// Token: 0x0600009B RID: 155 RVA: 0x000044A9 File Offset: 0x000026A9
		private CryptographicAttributeObject()
		{
		}

		// Token: 0x0600009C RID: 156 RVA: 0x000044B1 File Offset: 0x000026B1
		[SecurityCritical]
		internal CryptographicAttributeObject(IntPtr pAttribute)
			: this((CAPI.CRYPT_ATTRIBUTE)Marshal.PtrToStructure(pAttribute, typeof(CAPI.CRYPT_ATTRIBUTE)))
		{
		}

		// Token: 0x0600009D RID: 157 RVA: 0x000044CE File Offset: 0x000026CE
		[SecurityCritical]
		internal CryptographicAttributeObject(CAPI.CRYPT_ATTRIBUTE cryptAttribute)
			: this(new Oid(cryptAttribute.pszObjId), PkcsUtils.GetAsnEncodedDataCollection(cryptAttribute))
		{
		}

		// Token: 0x0600009E RID: 158 RVA: 0x000044E7 File Offset: 0x000026E7
		[SecurityCritical]
		internal CryptographicAttributeObject(CAPI.CRYPT_ATTRIBUTE_TYPE_VALUE cryptAttribute)
			: this(new Oid(cryptAttribute.pszObjId), PkcsUtils.GetAsnEncodedDataCollection(cryptAttribute))
		{
		}

		// Token: 0x0600009F RID: 159 RVA: 0x00004500 File Offset: 0x00002700
		internal CryptographicAttributeObject(AsnEncodedData asnEncodedData)
			: this(asnEncodedData.Oid, new AsnEncodedDataCollection(asnEncodedData))
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.CryptographicAttributeObject" /> class using an attribute represented by the specified <see cref="T:System.Security.Cryptography.Oid" /> object.</summary>
		/// <param name="oid">The attribute to store in this <see cref="T:System.Security.Cryptography.CryptographicAttributeObject" /> object.</param>
		// Token: 0x060000A0 RID: 160 RVA: 0x00004514 File Offset: 0x00002714
		public CryptographicAttributeObject(Oid oid)
			: this(oid, new AsnEncodedDataCollection())
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.CryptographicAttributeObject" /> class using an attribute represented by the specified <see cref="T:System.Security.Cryptography.Oid" /> object and the set of values associated with that attribute represented by the specified <see cref="T:System.Security.Cryptography.AsnEncodedDataCollection" /> collection.</summary>
		/// <param name="oid">The attribute to store in this <see cref="T:System.Security.Cryptography.CryptographicAttributeObject" /> object.</param>
		/// <param name="values">The set of values associated with the attribute represented by the <paramref name="oid" /> parameter.</param>
		/// <exception cref="T:System.InvalidOperationException">The collection contains duplicate items.</exception>
		// Token: 0x060000A1 RID: 161 RVA: 0x00004524 File Offset: 0x00002724
		public CryptographicAttributeObject(Oid oid, AsnEncodedDataCollection values)
		{
			this.m_oid = new Oid(oid);
			if (values == null)
			{
				this.m_values = new AsnEncodedDataCollection();
				return;
			}
			foreach (AsnEncodedData asnEncodedData in values)
			{
				if (string.Compare(asnEncodedData.Oid.Value, oid.Value, StringComparison.Ordinal) != 0)
				{
					throw new InvalidOperationException(SecurityResources.GetResourceString("InvalidOperation_DuplicateItemNotAllowed"));
				}
			}
			this.m_values = values;
		}

		/// <summary>Gets the <see cref="T:System.Security.Cryptography.Oid" /> object that specifies the object identifier for the attribute.</summary>
		/// <returns>The object identifier for the attribute.</returns>
		// Token: 0x17000013 RID: 19
		// (get) Token: 0x060000A2 RID: 162 RVA: 0x0000459A File Offset: 0x0000279A
		public Oid Oid
		{
			get
			{
				return new Oid(this.m_oid);
			}
		}

		/// <summary>Gets the <see cref="T:System.Security.Cryptography.AsnEncodedDataCollection" /> collection that contains the set of values that are associated with the attribute.</summary>
		/// <returns>The set of values that is associated with the attribute.</returns>
		// Token: 0x17000014 RID: 20
		// (get) Token: 0x060000A3 RID: 163 RVA: 0x000045A7 File Offset: 0x000027A7
		public AsnEncodedDataCollection Values
		{
			get
			{
				return this.m_values;
			}
		}

		// Token: 0x0400037D RID: 893
		private Oid m_oid;

		// Token: 0x0400037E RID: 894
		private AsnEncodedDataCollection m_values;
	}
}
