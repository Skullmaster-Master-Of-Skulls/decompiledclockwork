using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Cms
{
	// Token: 0x02000041 RID: 65
	public class ContentInfo : Asn1Encodable
	{
		// Token: 0x060001A2 RID: 418 RVA: 0x00007A64 File Offset: 0x00006A64
		public static ContentInfo GetInstance(object obj)
		{
			if (obj == null || obj is ContentInfo)
			{
				return (ContentInfo)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new ContentInfo((Asn1Sequence)obj);
			}
			throw new ArgumentException("unknown object in factory: " + Platform.GetTypeName(obj));
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x00007AAC File Offset: 0x00006AAC
		public static ContentInfo GetInstance(Asn1TaggedObject obj, bool isExplicit)
		{
			return ContentInfo.GetInstance(Asn1Sequence.GetInstance(obj, isExplicit));
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x00007AC8 File Offset: 0x00006AC8
		private ContentInfo(Asn1Sequence seq)
		{
			if (seq.Count < 1 || seq.Count > 2)
			{
				throw new ArgumentException("Bad sequence size: " + seq.Count, "seq");
			}
			this.contentType = (DerObjectIdentifier)seq[0];
			if (seq.Count > 1)
			{
				Asn1TaggedObject asn1TaggedObject = (Asn1TaggedObject)seq[1];
				if (!asn1TaggedObject.IsExplicit() || asn1TaggedObject.TagNo != 0)
				{
					throw new ArgumentException("Bad tag for 'content'", "seq");
				}
				this.content = asn1TaggedObject.GetObject();
			}
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x00007B64 File Offset: 0x00006B64
		public ContentInfo(DerObjectIdentifier contentType, Asn1Encodable content)
		{
			this.contentType = contentType;
			this.content = content;
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x060001A6 RID: 422 RVA: 0x00007B88 File Offset: 0x00006B88
		public DerObjectIdentifier ContentType
		{
			get
			{
				return this.contentType;
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x060001A7 RID: 423 RVA: 0x00007B9C File Offset: 0x00006B9C
		public Asn1Encodable Content
		{
			get
			{
				return this.content;
			}
		}

		// Token: 0x060001A8 RID: 424 RVA: 0x00007BB0 File Offset: 0x00006BB0
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[] { this.contentType });
			if (this.content != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new BerTaggedObject(0, this.content)
				});
			}
			return new BerSequence(asn1EncodableVector);
		}

		// Token: 0x04000119 RID: 281
		private readonly DerObjectIdentifier contentType;

		// Token: 0x0400011A RID: 282
		private readonly Asn1Encodable content;
	}
}
