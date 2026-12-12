using System;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Digests;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.X509
{
	// Token: 0x0200014E RID: 334
	public class AuthorityKeyIdentifier : Asn1Encodable
	{
		// Token: 0x0600081F RID: 2079 RVA: 0x00020E54 File Offset: 0x0001FE54
		public static AuthorityKeyIdentifier GetInstance(Asn1TaggedObject obj, bool explicitly)
		{
			return AuthorityKeyIdentifier.GetInstance(Asn1Sequence.GetInstance(obj, explicitly));
		}

		// Token: 0x06000820 RID: 2080 RVA: 0x00020E70 File Offset: 0x0001FE70
		public static AuthorityKeyIdentifier GetInstance(object obj)
		{
			if (obj is AuthorityKeyIdentifier)
			{
				return (AuthorityKeyIdentifier)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new AuthorityKeyIdentifier((Asn1Sequence)obj);
			}
			if (obj is X509Extension)
			{
				return AuthorityKeyIdentifier.GetInstance(X509Extension.ConvertValueToObject((X509Extension)obj));
			}
			throw new ArgumentException("unknown object in factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x06000821 RID: 2081 RVA: 0x00020ED4 File Offset: 0x0001FED4
		protected internal AuthorityKeyIdentifier(Asn1Sequence seq)
		{
			foreach (object obj in seq)
			{
				Asn1TaggedObject asn1TaggedObject = (Asn1TaggedObject)obj;
				switch (asn1TaggedObject.TagNo)
				{
				case 0:
					this.keyidentifier = Asn1OctetString.GetInstance(asn1TaggedObject, false);
					break;
				case 1:
					this.certissuer = GeneralNames.GetInstance(asn1TaggedObject, false);
					break;
				case 2:
					this.certserno = DerInteger.GetInstance(asn1TaggedObject, false);
					break;
				default:
					throw new ArgumentException("illegal tag");
				}
			}
		}

		// Token: 0x06000822 RID: 2082 RVA: 0x00020F88 File Offset: 0x0001FF88
		public AuthorityKeyIdentifier(SubjectPublicKeyInfo spki)
		{
			IDigest digest = new Sha1Digest();
			byte[] array = new byte[digest.GetDigestSize()];
			byte[] bytes = spki.PublicKeyData.GetBytes();
			digest.BlockUpdate(bytes, 0, bytes.Length);
			digest.DoFinal(array, 0);
			this.keyidentifier = new DerOctetString(array);
		}

		// Token: 0x06000823 RID: 2083 RVA: 0x00020FDC File Offset: 0x0001FFDC
		public AuthorityKeyIdentifier(SubjectPublicKeyInfo spki, GeneralNames name, BigInteger serialNumber)
		{
			IDigest digest = new Sha1Digest();
			byte[] array = new byte[digest.GetDigestSize()];
			byte[] bytes = spki.PublicKeyData.GetBytes();
			digest.BlockUpdate(bytes, 0, bytes.Length);
			digest.DoFinal(array, 0);
			this.keyidentifier = new DerOctetString(array);
			this.certissuer = name;
			this.certserno = new DerInteger(serialNumber);
		}

		// Token: 0x06000824 RID: 2084 RVA: 0x00021040 File Offset: 0x00020040
		public AuthorityKeyIdentifier(GeneralNames name, BigInteger serialNumber)
		{
			this.keyidentifier = null;
			this.certissuer = GeneralNames.GetInstance(name.ToAsn1Object());
			this.certserno = new DerInteger(serialNumber);
		}

		// Token: 0x06000825 RID: 2085 RVA: 0x00021078 File Offset: 0x00020078
		public AuthorityKeyIdentifier(byte[] keyIdentifier)
		{
			this.keyidentifier = new DerOctetString(keyIdentifier);
			this.certissuer = null;
			this.certserno = null;
		}

		// Token: 0x06000826 RID: 2086 RVA: 0x000210A8 File Offset: 0x000200A8
		public AuthorityKeyIdentifier(byte[] keyIdentifier, GeneralNames name, BigInteger serialNumber)
		{
			this.keyidentifier = new DerOctetString(keyIdentifier);
			this.certissuer = GeneralNames.GetInstance(name.ToAsn1Object());
			this.certserno = new DerInteger(serialNumber);
		}

		// Token: 0x06000827 RID: 2087 RVA: 0x000210E4 File Offset: 0x000200E4
		public byte[] GetKeyIdentifier()
		{
			if (this.keyidentifier != null)
			{
				return this.keyidentifier.GetOctets();
			}
			return null;
		}

		// Token: 0x17000216 RID: 534
		// (get) Token: 0x06000828 RID: 2088 RVA: 0x00021108 File Offset: 0x00020108
		public GeneralNames AuthorityCertIssuer
		{
			get
			{
				return this.certissuer;
			}
		}

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x06000829 RID: 2089 RVA: 0x0002111C File Offset: 0x0002011C
		public BigInteger AuthorityCertSerialNumber
		{
			get
			{
				if (this.certserno != null)
				{
					return this.certserno.Value;
				}
				return null;
			}
		}

		// Token: 0x0600082A RID: 2090 RVA: 0x00021140 File Offset: 0x00020140
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[0]);
			if (this.keyidentifier != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(false, 0, this.keyidentifier)
				});
			}
			if (this.certissuer != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(false, 1, this.certissuer)
				});
			}
			if (this.certserno != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(false, 2, this.certserno)
				});
			}
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x0600082B RID: 2091 RVA: 0x000211D4 File Offset: 0x000201D4
		public override string ToString()
		{
			return "AuthorityKeyIdentifier: KeyID(" + this.keyidentifier.GetOctets() + ")";
		}

		// Token: 0x040005A6 RID: 1446
		internal readonly Asn1OctetString keyidentifier;

		// Token: 0x040005A7 RID: 1447
		internal readonly GeneralNames certissuer;

		// Token: 0x040005A8 RID: 1448
		internal readonly DerInteger certserno;
	}
}
