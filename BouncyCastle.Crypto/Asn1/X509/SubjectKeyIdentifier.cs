using System;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Digests;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.X509
{
	// Token: 0x02000173 RID: 371
	public class SubjectKeyIdentifier : Asn1Encodable
	{
		// Token: 0x06000944 RID: 2372 RVA: 0x000258AC File Offset: 0x000248AC
		public static SubjectKeyIdentifier GetInstance(Asn1TaggedObject obj, bool explicitly)
		{
			return SubjectKeyIdentifier.GetInstance(Asn1OctetString.GetInstance(obj, explicitly));
		}

		// Token: 0x06000945 RID: 2373 RVA: 0x000258C8 File Offset: 0x000248C8
		public static SubjectKeyIdentifier GetInstance(object obj)
		{
			if (obj is SubjectKeyIdentifier)
			{
				return (SubjectKeyIdentifier)obj;
			}
			if (obj is SubjectPublicKeyInfo)
			{
				return new SubjectKeyIdentifier((SubjectPublicKeyInfo)obj);
			}
			if (obj is Asn1OctetString)
			{
				return new SubjectKeyIdentifier((Asn1OctetString)obj);
			}
			if (obj is X509Extension)
			{
				return SubjectKeyIdentifier.GetInstance(X509Extension.ConvertValueToObject((X509Extension)obj));
			}
			throw new ArgumentException("Invalid SubjectKeyIdentifier: " + Platform.GetTypeName(obj));
		}

		// Token: 0x06000946 RID: 2374 RVA: 0x0002593C File Offset: 0x0002493C
		public SubjectKeyIdentifier(byte[] keyID)
		{
			if (keyID == null)
			{
				throw new ArgumentNullException("keyID");
			}
			this.keyIdentifier = keyID;
		}

		// Token: 0x06000947 RID: 2375 RVA: 0x00025964 File Offset: 0x00024964
		public SubjectKeyIdentifier(Asn1OctetString keyID)
		{
			this.keyIdentifier = keyID.GetOctets();
		}

		// Token: 0x06000948 RID: 2376 RVA: 0x00025984 File Offset: 0x00024984
		public SubjectKeyIdentifier(SubjectPublicKeyInfo spki)
		{
			this.keyIdentifier = SubjectKeyIdentifier.GetDigest(spki);
		}

		// Token: 0x06000949 RID: 2377 RVA: 0x000259A4 File Offset: 0x000249A4
		public byte[] GetKeyIdentifier()
		{
			return this.keyIdentifier;
		}

		// Token: 0x0600094A RID: 2378 RVA: 0x000259B8 File Offset: 0x000249B8
		public override Asn1Object ToAsn1Object()
		{
			return new DerOctetString(this.keyIdentifier);
		}

		// Token: 0x0600094B RID: 2379 RVA: 0x000259D0 File Offset: 0x000249D0
		public static SubjectKeyIdentifier CreateSha1KeyIdentifier(SubjectPublicKeyInfo keyInfo)
		{
			return new SubjectKeyIdentifier(keyInfo);
		}

		// Token: 0x0600094C RID: 2380 RVA: 0x000259E4 File Offset: 0x000249E4
		public static SubjectKeyIdentifier CreateTruncatedSha1KeyIdentifier(SubjectPublicKeyInfo keyInfo)
		{
			byte[] digest = SubjectKeyIdentifier.GetDigest(keyInfo);
			byte[] array = new byte[8];
			Array.Copy(digest, digest.Length - 8, array, 0, array.Length);
			byte[] array2;
			(array2 = array)[0] = array2[0] & 15;
			(array2 = array)[0] = array2[0] | 64;
			return new SubjectKeyIdentifier(array);
		}

		// Token: 0x0600094D RID: 2381 RVA: 0x00025A30 File Offset: 0x00024A30
		private static byte[] GetDigest(SubjectPublicKeyInfo spki)
		{
			IDigest digest = new Sha1Digest();
			byte[] array = new byte[digest.GetDigestSize()];
			byte[] bytes = spki.PublicKeyData.GetBytes();
			digest.BlockUpdate(bytes, 0, bytes.Length);
			digest.DoFinal(array, 0);
			return array;
		}

		// Token: 0x04000631 RID: 1585
		private readonly byte[] keyIdentifier;
	}
}
