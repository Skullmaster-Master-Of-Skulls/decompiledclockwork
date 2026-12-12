using System;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Cms
{
	// Token: 0x02000050 RID: 80
	public class OriginatorIdentifierOrKey : Asn1Encodable, IAsn1Choice
	{
		// Token: 0x0600020F RID: 527 RVA: 0x00009054 File Offset: 0x00008054
		public OriginatorIdentifierOrKey(IssuerAndSerialNumber id)
		{
			this.id = id;
		}

		// Token: 0x06000210 RID: 528 RVA: 0x00009070 File Offset: 0x00008070
		[Obsolete("Use version taking a 'SubjectKeyIdentifier'")]
		public OriginatorIdentifierOrKey(Asn1OctetString id)
			: this(new SubjectKeyIdentifier(id))
		{
		}

		// Token: 0x06000211 RID: 529 RVA: 0x0000908C File Offset: 0x0000808C
		public OriginatorIdentifierOrKey(SubjectKeyIdentifier id)
		{
			this.id = new DerTaggedObject(false, 0, id);
		}

		// Token: 0x06000212 RID: 530 RVA: 0x000090B0 File Offset: 0x000080B0
		public OriginatorIdentifierOrKey(OriginatorPublicKey id)
		{
			this.id = new DerTaggedObject(false, 1, id);
		}

		// Token: 0x06000213 RID: 531 RVA: 0x000090D4 File Offset: 0x000080D4
		[Obsolete("Use more specific version")]
		public OriginatorIdentifierOrKey(Asn1Object id)
		{
			this.id = id;
		}

		// Token: 0x06000214 RID: 532 RVA: 0x000090F0 File Offset: 0x000080F0
		private OriginatorIdentifierOrKey(Asn1TaggedObject id)
		{
			this.id = id;
		}

		// Token: 0x06000215 RID: 533 RVA: 0x0000910C File Offset: 0x0000810C
		public static OriginatorIdentifierOrKey GetInstance(Asn1TaggedObject o, bool explicitly)
		{
			if (!explicitly)
			{
				throw new ArgumentException("Can't implicitly tag OriginatorIdentifierOrKey");
			}
			return OriginatorIdentifierOrKey.GetInstance(o.GetObject());
		}

		// Token: 0x06000216 RID: 534 RVA: 0x00009134 File Offset: 0x00008134
		public static OriginatorIdentifierOrKey GetInstance(object o)
		{
			if (o == null || o is OriginatorIdentifierOrKey)
			{
				return (OriginatorIdentifierOrKey)o;
			}
			if (o is IssuerAndSerialNumber)
			{
				return new OriginatorIdentifierOrKey((IssuerAndSerialNumber)o);
			}
			if (o is SubjectKeyIdentifier)
			{
				return new OriginatorIdentifierOrKey((SubjectKeyIdentifier)o);
			}
			if (o is OriginatorPublicKey)
			{
				return new OriginatorIdentifierOrKey((OriginatorPublicKey)o);
			}
			if (o is Asn1TaggedObject)
			{
				return new OriginatorIdentifierOrKey((Asn1TaggedObject)o);
			}
			throw new ArgumentException("Invalid OriginatorIdentifierOrKey: " + Platform.GetTypeName(o));
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x06000217 RID: 535 RVA: 0x000091B8 File Offset: 0x000081B8
		public Asn1Encodable ID
		{
			get
			{
				return this.id;
			}
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x06000218 RID: 536 RVA: 0x000091CC File Offset: 0x000081CC
		public IssuerAndSerialNumber IssuerAndSerialNumber
		{
			get
			{
				if (this.id is IssuerAndSerialNumber)
				{
					return (IssuerAndSerialNumber)this.id;
				}
				return null;
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x06000219 RID: 537 RVA: 0x000091F4 File Offset: 0x000081F4
		public SubjectKeyIdentifier SubjectKeyIdentifier
		{
			get
			{
				if (this.id is Asn1TaggedObject && ((Asn1TaggedObject)this.id).TagNo == 0)
				{
					return SubjectKeyIdentifier.GetInstance((Asn1TaggedObject)this.id, false);
				}
				return null;
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x0600021A RID: 538 RVA: 0x00009234 File Offset: 0x00008234
		[Obsolete("Use 'OriginatorPublicKey' property")]
		public OriginatorPublicKey OriginatorKey
		{
			get
			{
				return this.OriginatorPublicKey;
			}
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x0600021B RID: 539 RVA: 0x00009248 File Offset: 0x00008248
		public OriginatorPublicKey OriginatorPublicKey
		{
			get
			{
				if (this.id is Asn1TaggedObject && ((Asn1TaggedObject)this.id).TagNo == 1)
				{
					return OriginatorPublicKey.GetInstance((Asn1TaggedObject)this.id, false);
				}
				return null;
			}
		}

		// Token: 0x0600021C RID: 540 RVA: 0x00009288 File Offset: 0x00008288
		public override Asn1Object ToAsn1Object()
		{
			return this.id.ToAsn1Object();
		}

		// Token: 0x04000148 RID: 328
		private Asn1Encodable id;
	}
}
