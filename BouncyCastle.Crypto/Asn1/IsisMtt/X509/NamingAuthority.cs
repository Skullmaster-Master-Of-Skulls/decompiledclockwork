using System;
using System.Collections;
using Org.BouncyCastle.Asn1.X500;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.IsisMtt.X509
{
	// Token: 0x020000B6 RID: 182
	public class NamingAuthority : Asn1Encodable
	{
		// Token: 0x060004C9 RID: 1225 RVA: 0x00013418 File Offset: 0x00012418
		public static NamingAuthority GetInstance(object obj)
		{
			if (obj == null || obj is NamingAuthority)
			{
				return (NamingAuthority)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new NamingAuthority((Asn1Sequence)obj);
			}
			throw new ArgumentException("unknown object in factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x060004CA RID: 1226 RVA: 0x00013468 File Offset: 0x00012468
		public static NamingAuthority GetInstance(Asn1TaggedObject obj, bool isExplicit)
		{
			return NamingAuthority.GetInstance(Asn1Sequence.GetInstance(obj, isExplicit));
		}

		// Token: 0x060004CB RID: 1227 RVA: 0x00013484 File Offset: 0x00012484
		private NamingAuthority(Asn1Sequence seq)
		{
			if (seq.Count > 3)
			{
				throw new ArgumentException("Bad sequence size: " + seq.Count);
			}
			IEnumerator enumerator = seq.GetEnumerator();
			if (enumerator.MoveNext())
			{
				Asn1Encodable asn1Encodable = (Asn1Encodable)enumerator.Current;
				if (asn1Encodable is DerObjectIdentifier)
				{
					this.namingAuthorityID = (DerObjectIdentifier)asn1Encodable;
				}
				else if (asn1Encodable is DerIA5String)
				{
					this.namingAuthorityUrl = DerIA5String.GetInstance(asn1Encodable).GetString();
				}
				else
				{
					if (!(asn1Encodable is IAsn1String))
					{
						throw new ArgumentException("Bad object encountered: " + Platform.GetTypeName(asn1Encodable));
					}
					this.namingAuthorityText = DirectoryString.GetInstance(asn1Encodable);
				}
			}
			if (enumerator.MoveNext())
			{
				Asn1Encodable asn1Encodable2 = (Asn1Encodable)enumerator.Current;
				if (asn1Encodable2 is DerIA5String)
				{
					this.namingAuthorityUrl = DerIA5String.GetInstance(asn1Encodable2).GetString();
				}
				else
				{
					if (!(asn1Encodable2 is IAsn1String))
					{
						throw new ArgumentException("Bad object encountered: " + Platform.GetTypeName(asn1Encodable2));
					}
					this.namingAuthorityText = DirectoryString.GetInstance(asn1Encodable2);
				}
			}
			if (!enumerator.MoveNext())
			{
				return;
			}
			Asn1Encodable asn1Encodable3 = (Asn1Encodable)enumerator.Current;
			if (asn1Encodable3 is IAsn1String)
			{
				this.namingAuthorityText = DirectoryString.GetInstance(asn1Encodable3);
				return;
			}
			throw new ArgumentException("Bad object encountered: " + Platform.GetTypeName(asn1Encodable3));
		}

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x060004CC RID: 1228 RVA: 0x000135D0 File Offset: 0x000125D0
		public virtual DerObjectIdentifier NamingAuthorityID
		{
			get
			{
				return this.namingAuthorityID;
			}
		}

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x060004CD RID: 1229 RVA: 0x000135E4 File Offset: 0x000125E4
		public virtual DirectoryString NamingAuthorityText
		{
			get
			{
				return this.namingAuthorityText;
			}
		}

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x060004CE RID: 1230 RVA: 0x000135F8 File Offset: 0x000125F8
		public virtual string NamingAuthorityUrl
		{
			get
			{
				return this.namingAuthorityUrl;
			}
		}

		// Token: 0x060004CF RID: 1231 RVA: 0x0001360C File Offset: 0x0001260C
		public NamingAuthority(DerObjectIdentifier namingAuthorityID, string namingAuthorityUrl, DirectoryString namingAuthorityText)
		{
			this.namingAuthorityID = namingAuthorityID;
			this.namingAuthorityUrl = namingAuthorityUrl;
			this.namingAuthorityText = namingAuthorityText;
		}

		// Token: 0x060004D0 RID: 1232 RVA: 0x00013634 File Offset: 0x00012634
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[0]);
			if (this.namingAuthorityID != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[] { this.namingAuthorityID });
			}
			if (this.namingAuthorityUrl != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerIA5String(this.namingAuthorityUrl, true)
				});
			}
			if (this.namingAuthorityText != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[] { this.namingAuthorityText });
			}
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x040002BD RID: 701
		public static readonly DerObjectIdentifier IdIsisMttATNamingAuthoritiesRechtWirtschaftSteuern = new DerObjectIdentifier(IsisMttObjectIdentifiers.IdIsisMttATNamingAuthorities + ".1");

		// Token: 0x040002BE RID: 702
		private readonly DerObjectIdentifier namingAuthorityID;

		// Token: 0x040002BF RID: 703
		private readonly string namingAuthorityUrl;

		// Token: 0x040002C0 RID: 704
		private readonly DirectoryString namingAuthorityText;
	}
}
