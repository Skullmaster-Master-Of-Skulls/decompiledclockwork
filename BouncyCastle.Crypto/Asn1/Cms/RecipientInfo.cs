using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Cms
{
	// Token: 0x02000059 RID: 89
	public class RecipientInfo : Asn1Encodable, IAsn1Choice
	{
		// Token: 0x06000257 RID: 599 RVA: 0x00009CF0 File Offset: 0x00008CF0
		public RecipientInfo(KeyTransRecipientInfo info)
		{
			this.info = info;
		}

		// Token: 0x06000258 RID: 600 RVA: 0x00009D0C File Offset: 0x00008D0C
		public RecipientInfo(KeyAgreeRecipientInfo info)
		{
			this.info = new DerTaggedObject(false, 1, info);
		}

		// Token: 0x06000259 RID: 601 RVA: 0x00009D30 File Offset: 0x00008D30
		public RecipientInfo(KekRecipientInfo info)
		{
			this.info = new DerTaggedObject(false, 2, info);
		}

		// Token: 0x0600025A RID: 602 RVA: 0x00009D54 File Offset: 0x00008D54
		public RecipientInfo(PasswordRecipientInfo info)
		{
			this.info = new DerTaggedObject(false, 3, info);
		}

		// Token: 0x0600025B RID: 603 RVA: 0x00009D78 File Offset: 0x00008D78
		public RecipientInfo(OtherRecipientInfo info)
		{
			this.info = new DerTaggedObject(false, 4, info);
		}

		// Token: 0x0600025C RID: 604 RVA: 0x00009D9C File Offset: 0x00008D9C
		public RecipientInfo(Asn1Object info)
		{
			this.info = info;
		}

		// Token: 0x0600025D RID: 605 RVA: 0x00009DB8 File Offset: 0x00008DB8
		public static RecipientInfo GetInstance(object o)
		{
			if (o == null || o is RecipientInfo)
			{
				return (RecipientInfo)o;
			}
			if (o is Asn1Sequence)
			{
				return new RecipientInfo((Asn1Sequence)o);
			}
			if (o is Asn1TaggedObject)
			{
				return new RecipientInfo((Asn1TaggedObject)o);
			}
			throw new ArgumentException("unknown object in factory: " + Platform.GetTypeName(o));
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x0600025E RID: 606 RVA: 0x00009E14 File Offset: 0x00008E14
		public DerInteger Version
		{
			get
			{
				if (!(this.info is Asn1TaggedObject))
				{
					return KeyTransRecipientInfo.GetInstance(this.info).Version;
				}
				Asn1TaggedObject asn1TaggedObject = (Asn1TaggedObject)this.info;
				switch (asn1TaggedObject.TagNo)
				{
				case 1:
					return KeyAgreeRecipientInfo.GetInstance(asn1TaggedObject, false).Version;
				case 2:
					return this.GetKekInfo(asn1TaggedObject).Version;
				case 3:
					return PasswordRecipientInfo.GetInstance(asn1TaggedObject, false).Version;
				case 4:
					return new DerInteger(0);
				default:
					throw new InvalidOperationException("unknown tag");
				}
			}
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x0600025F RID: 607 RVA: 0x00009EA4 File Offset: 0x00008EA4
		public bool IsTagged
		{
			get
			{
				return this.info is Asn1TaggedObject;
			}
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x06000260 RID: 608 RVA: 0x00009EC0 File Offset: 0x00008EC0
		public Asn1Encodable Info
		{
			get
			{
				if (!(this.info is Asn1TaggedObject))
				{
					return KeyTransRecipientInfo.GetInstance(this.info);
				}
				Asn1TaggedObject asn1TaggedObject = (Asn1TaggedObject)this.info;
				switch (asn1TaggedObject.TagNo)
				{
				case 1:
					return KeyAgreeRecipientInfo.GetInstance(asn1TaggedObject, false);
				case 2:
					return this.GetKekInfo(asn1TaggedObject);
				case 3:
					return PasswordRecipientInfo.GetInstance(asn1TaggedObject, false);
				case 4:
					return OtherRecipientInfo.GetInstance(asn1TaggedObject, false);
				default:
					throw new InvalidOperationException("unknown tag");
				}
			}
		}

		// Token: 0x06000261 RID: 609 RVA: 0x00009F40 File Offset: 0x00008F40
		private KekRecipientInfo GetKekInfo(Asn1TaggedObject o)
		{
			return KekRecipientInfo.GetInstance(o, o.IsExplicit());
		}

		// Token: 0x06000262 RID: 610 RVA: 0x00009F5C File Offset: 0x00008F5C
		public override Asn1Object ToAsn1Object()
		{
			return this.info.ToAsn1Object();
		}

		// Token: 0x0400015A RID: 346
		internal Asn1Encodable info;
	}
}
