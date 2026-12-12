using System;
using System.Collections;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.X509.Store
{
	// Token: 0x0200065E RID: 1630
	public sealed class X509StoreFactory
	{
		// Token: 0x0600337E RID: 13182 RVA: 0x00119014 File Offset: 0x00118014
		private X509StoreFactory()
		{
		}

		// Token: 0x0600337F RID: 13183 RVA: 0x00119028 File Offset: 0x00118028
		public static IX509Store Create(string type, IX509StoreParameters parameters)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			string[] array = Platform.ToUpperInvariant(type).Split(new char[] { '/' });
			if (array.Length < 2)
			{
				throw new ArgumentException("type");
			}
			if (array[1] != "COLLECTION")
			{
				throw new NoSuchStoreException("X.509 store type '" + type + "' not available.");
			}
			X509CollectionStoreParameters x509CollectionStoreParameters = (X509CollectionStoreParameters)parameters;
			ICollection collection = x509CollectionStoreParameters.GetCollection();
			string text;
			if ((text = array[0]) != null)
			{
				text = string.IsInterned(text);
				if (text != "ATTRIBUTECERTIFICATE")
				{
					if (text != "CERTIFICATE")
					{
						if (text != "CERTIFICATEPAIR")
						{
							if (text != "CRL")
							{
								goto IL_0100;
							}
							X509StoreFactory.checkCorrectType(collection, typeof(X509Crl));
						}
						else
						{
							X509StoreFactory.checkCorrectType(collection, typeof(X509CertificatePair));
						}
					}
					else
					{
						X509StoreFactory.checkCorrectType(collection, typeof(X509Certificate));
					}
				}
				else
				{
					X509StoreFactory.checkCorrectType(collection, typeof(IX509AttributeCertificate));
				}
				return new X509CollectionStore(collection);
			}
			IL_0100:
			throw new NoSuchStoreException("X.509 store type '" + type + "' not available.");
		}

		// Token: 0x06003380 RID: 13184 RVA: 0x00119154 File Offset: 0x00118154
		private static void checkCorrectType(ICollection coll, Type t)
		{
			foreach (object obj in coll)
			{
				if (!t.IsInstanceOfType(obj))
				{
					throw new InvalidCastException("Can't cast object to type: " + t.FullName);
				}
			}
		}
	}
}
