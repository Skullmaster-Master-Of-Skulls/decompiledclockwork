using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Ess
{
	// Token: 0x0200009E RID: 158
	public class ContentHints : Asn1Encodable
	{
		// Token: 0x0600043B RID: 1083 RVA: 0x000110E0 File Offset: 0x000100E0
		public static ContentHints GetInstance(object o)
		{
			if (o == null || o is ContentHints)
			{
				return (ContentHints)o;
			}
			if (o is Asn1Sequence)
			{
				return new ContentHints((Asn1Sequence)o);
			}
			throw new ArgumentException("unknown object in 'ContentHints' factory : " + Platform.GetTypeName(o) + ".");
		}

		// Token: 0x0600043C RID: 1084 RVA: 0x00011130 File Offset: 0x00010130
		private ContentHints(Asn1Sequence seq)
		{
			IAsn1Convertible asn1Convertible = seq[0];
			if (asn1Convertible.ToAsn1Object() is DerUtf8String)
			{
				this.contentDescription = DerUtf8String.GetInstance(asn1Convertible);
				this.contentType = DerObjectIdentifier.GetInstance(seq[1]);
				return;
			}
			this.contentType = DerObjectIdentifier.GetInstance(seq[0]);
		}

		// Token: 0x0600043D RID: 1085 RVA: 0x0001118C File Offset: 0x0001018C
		public ContentHints(DerObjectIdentifier contentType)
		{
			this.contentType = contentType;
			this.contentDescription = null;
		}

		// Token: 0x0600043E RID: 1086 RVA: 0x000111B0 File Offset: 0x000101B0
		public ContentHints(DerObjectIdentifier contentType, DerUtf8String contentDescription)
		{
			this.contentType = contentType;
			this.contentDescription = contentDescription;
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x0600043F RID: 1087 RVA: 0x000111D4 File Offset: 0x000101D4
		public DerObjectIdentifier ContentType
		{
			get
			{
				return this.contentType;
			}
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x06000440 RID: 1088 RVA: 0x000111E8 File Offset: 0x000101E8
		public DerUtf8String ContentDescription
		{
			get
			{
				return this.contentDescription;
			}
		}

		// Token: 0x06000441 RID: 1089 RVA: 0x000111FC File Offset: 0x000101FC
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[0]);
			if (this.contentDescription != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[] { this.contentDescription });
			}
			asn1EncodableVector.Add(new Asn1Encodable[] { this.contentType });
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x04000264 RID: 612
		private readonly DerUtf8String contentDescription;

		// Token: 0x04000265 RID: 613
		private readonly DerObjectIdentifier contentType;
	}
}
