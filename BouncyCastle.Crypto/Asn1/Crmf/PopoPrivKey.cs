using System;
using Org.BouncyCastle.Asn1.Cms;

namespace Org.BouncyCastle.Asn1.Crmf
{
	// Token: 0x02000075 RID: 117
	public class PopoPrivKey : Asn1Encodable, IAsn1Choice
	{
		// Token: 0x06000335 RID: 821 RVA: 0x0000CBB0 File Offset: 0x0000BBB0
		private PopoPrivKey(Asn1TaggedObject obj)
		{
			this.tagNo = obj.TagNo;
			switch (this.tagNo)
			{
			case 0:
				this.obj = DerBitString.GetInstance(obj, false);
				return;
			case 1:
				this.obj = SubsequentMessage.ValueOf(DerInteger.GetInstance(obj, false).Value.IntValue);
				return;
			case 2:
				this.obj = DerBitString.GetInstance(obj, false);
				return;
			case 3:
				this.obj = PKMacValue.GetInstance(obj, false);
				return;
			case 4:
				this.obj = EnvelopedData.GetInstance(obj, false);
				return;
			default:
				throw new ArgumentException("unknown tag in PopoPrivKey", "obj");
			}
		}

		// Token: 0x06000336 RID: 822 RVA: 0x0000CC58 File Offset: 0x0000BC58
		public static PopoPrivKey GetInstance(Asn1TaggedObject tagged, bool isExplicit)
		{
			return new PopoPrivKey(Asn1TaggedObject.GetInstance(tagged.GetObject()));
		}

		// Token: 0x06000337 RID: 823 RVA: 0x0000CC78 File Offset: 0x0000BC78
		public PopoPrivKey(SubsequentMessage msg)
		{
			this.tagNo = 1;
			this.obj = msg;
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x06000338 RID: 824 RVA: 0x0000CC9C File Offset: 0x0000BC9C
		public virtual int Type
		{
			get
			{
				return this.tagNo;
			}
		}

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x06000339 RID: 825 RVA: 0x0000CCB0 File Offset: 0x0000BCB0
		public virtual Asn1Encodable Value
		{
			get
			{
				return this.obj;
			}
		}

		// Token: 0x0600033A RID: 826 RVA: 0x0000CCC4 File Offset: 0x0000BCC4
		public override Asn1Object ToAsn1Object()
		{
			return new DerTaggedObject(false, this.tagNo, this.obj);
		}

		// Token: 0x040001C5 RID: 453
		public const int thisMessage = 0;

		// Token: 0x040001C6 RID: 454
		public const int subsequentMessage = 1;

		// Token: 0x040001C7 RID: 455
		public const int dhMAC = 2;

		// Token: 0x040001C8 RID: 456
		public const int agreeMAC = 3;

		// Token: 0x040001C9 RID: 457
		public const int encryptedKey = 4;

		// Token: 0x040001CA RID: 458
		private readonly int tagNo;

		// Token: 0x040001CB RID: 459
		private readonly Asn1Encodable obj;
	}
}
