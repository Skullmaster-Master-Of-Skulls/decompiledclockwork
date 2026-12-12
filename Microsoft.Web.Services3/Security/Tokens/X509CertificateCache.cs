using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Security.Cryptography.X509Certificates;
using Microsoft.Web.Services3.Configuration;
using Microsoft.Web.Services3.Security.X509;

namespace Microsoft.Web.Services3.Security.Tokens
{
	// Token: 0x02000240 RID: 576
	internal class X509CertificateCache
	{
		// Token: 0x0600112E RID: 4398 RVA: 0x0004B7E4 File Offset: 0x0004A7E4
		private X509CertificateCache(string storeName)
		{
			this._storeName = storeName;
		}

		// Token: 0x0600112F RID: 4399 RVA: 0x0004B838 File Offset: 0x0004A838
		public X509Certificate2 GetCertificateByIssuerSerial(string issuerName, string serialNumber)
		{
			if (issuerName == null)
			{
				throw new ArgumentNullException("issuerName");
			}
			if (serialNumber == null)
			{
				throw new ArgumentNullException("serialNumber");
			}
			X509Certificate2 x509Certificate = null;
			string text = string.Format(CultureInfo.InvariantCulture, "i({0})-s({1})", new object[] { issuerName, serialNumber });
			if (this.issuerSerialCache.ContainsKey(text))
			{
				x509Certificate = this.issuerSerialCache[text];
			}
			else
			{
				X509Store x509Store = new X509Store(this._storeName, WebServicesConfiguration.SecurityConfiguration.StoreLocation);
				x509Store.Open(OpenFlags.ReadOnly);
				try
				{
					X509Certificate2Collection certificates = x509Store.Certificates;
					bool flag = false;
					foreach (X509Certificate2 x509Certificate2 in certificates)
					{
						if (!flag && issuerName.Equals(x509Certificate2.IssuerName) && serialNumber.Equals(x509Certificate2.GetSerialNumberString()))
						{
							x509Certificate = x509Certificate2;
							flag = true;
						}
						else
						{
							x509Certificate2.Reset();
						}
					}
				}
				finally
				{
					x509Store.Close();
				}
				if (x509Certificate != null)
				{
					lock (this.issuerSerialCache)
					{
						if (this.issuerSerialCache.ContainsKey(text))
						{
							x509Certificate = this.issuerSerialCache[text];
						}
						else
						{
							this.issuerSerialCache[text] = x509Certificate;
						}
					}
				}
			}
			return x509Certificate;
		}

		// Token: 0x06001130 RID: 4400 RVA: 0x0004B988 File Offset: 0x0004A988
		public X509Certificate2 GetCertificateByKeyId(byte[] keyId)
		{
			ByteArrayWrapper byteArrayWrapper = new ByteArrayWrapper(keyId);
			X509Certificate2 x509Certificate;
			lock (this._keyIdentifierCacheLock)
			{
				if (this._keyIdentifierCache.Contains(byteArrayWrapper))
				{
					x509Certificate = this._keyIdentifierCache[byteArrayWrapper] as X509Certificate2;
				}
				else
				{
					X509Certificate2 x509Certificate2 = null;
					X509Certificate2Collection x509Certificate2Collection = X509Util.FindCertificateByKeyIdentifier(keyId, WebServicesConfiguration.SecurityConfiguration.StoreLocation, this._storeName);
					if (x509Certificate2Collection != null && x509Certificate2Collection.Count == 1)
					{
						x509Certificate2 = x509Certificate2Collection[0];
					}
					if (x509Certificate2 != null)
					{
						this._keyIdentifierCache[byteArrayWrapper] = x509Certificate2;
					}
					x509Certificate = x509Certificate2;
				}
			}
			return x509Certificate;
		}

		// Token: 0x06001131 RID: 4401 RVA: 0x0004BA28 File Offset: 0x0004AA28
		public X509Certificate2Collection GetCertificateByExactSubjectName(string subjectName)
		{
			X509Certificate2Collection x509Certificate2Collection;
			lock (this._exactSubjectCacheLock)
			{
				if (this._exactSubjectCache.Contains(subjectName))
				{
					x509Certificate2Collection = this._exactSubjectCache[subjectName] as X509Certificate2Collection;
				}
				else
				{
					X509Certificate2Collection x509Certificate2Collection2 = X509Util.FindCertificateBySubjectName(subjectName, WebServicesConfiguration.SecurityConfiguration.StoreLocation, this._storeName);
					if (x509Certificate2Collection2 != null)
					{
						this._exactSubjectCache[subjectName] = x509Certificate2Collection2;
					}
					x509Certificate2Collection = x509Certificate2Collection2;
				}
			}
			return x509Certificate2Collection;
		}

		// Token: 0x040009B8 RID: 2488
		private string _storeName;

		// Token: 0x040009B9 RID: 2489
		private HybridDictionary _exactSubjectCache = new HybridDictionary();

		// Token: 0x040009BA RID: 2490
		private object _exactSubjectCacheLock = new object();

		// Token: 0x040009BB RID: 2491
		private HybridDictionary _keyIdentifierCache = new HybridDictionary();

		// Token: 0x040009BC RID: 2492
		private object _keyIdentifierCacheLock = new object();

		// Token: 0x040009BD RID: 2493
		private Dictionary<string, X509Certificate2> issuerSerialCache = new Dictionary<string, X509Certificate2>();

		// Token: 0x040009BE RID: 2494
		public static X509CertificateCache My = new X509CertificateCache("My");

		// Token: 0x040009BF RID: 2495
		public static X509CertificateCache OtherPeople = new X509CertificateCache("AddressBook");
	}
}
