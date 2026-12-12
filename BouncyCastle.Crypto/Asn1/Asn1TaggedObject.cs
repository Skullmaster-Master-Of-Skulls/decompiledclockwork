using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x020001C9 RID: 457
	public abstract class Asn1TaggedObject : Asn1Object, Asn1TaggedObjectParser, IAsn1Convertible
	{
		// Token: 0x06000B6B RID: 2923 RVA: 0x0002E4DC File Offset: 0x0002D4DC
		internal static bool IsConstructed(bool isExplicit, Asn1Object obj)
		{
			if (isExplicit || obj is Asn1Sequence || obj is Asn1Set)
			{
				return true;
			}
			Asn1TaggedObject asn1TaggedObject = obj as Asn1TaggedObject;
			return asn1TaggedObject != null && Asn1TaggedObject.IsConstructed(asn1TaggedObject.IsExplicit(), asn1TaggedObject.GetObject());
		}

		// Token: 0x06000B6C RID: 2924 RVA: 0x0002E51C File Offset: 0x0002D51C
		public static Asn1TaggedObject GetInstance(Asn1TaggedObject obj, bool explicitly)
		{
			if (explicitly)
			{
				return (Asn1TaggedObject)obj.GetObject();
			}
			throw new ArgumentException("implicitly tagged tagged object");
		}

		// Token: 0x06000B6D RID: 2925 RVA: 0x0002E544 File Offset: 0x0002D544
		public static Asn1TaggedObject GetInstance(object obj)
		{
			if (obj == null || obj is Asn1TaggedObject)
			{
				return (Asn1TaggedObject)obj;
			}
			throw new ArgumentException("Unknown object in GetInstance: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x06000B6E RID: 2926 RVA: 0x0002E580 File Offset: 0x0002D580
		protected Asn1TaggedObject(int tagNo, Asn1Encodable obj)
		{
			this.explicitly = true;
			this.tagNo = tagNo;
			this.obj = obj;
		}

		// Token: 0x06000B6F RID: 2927 RVA: 0x0002E5B0 File Offset: 0x0002D5B0
		protected Asn1TaggedObject(bool explicitly, int tagNo, Asn1Encodable obj)
		{
			this.explicitly = explicitly || obj is IAsn1Choice;
			this.tagNo = tagNo;
			this.obj = obj;
		}

		// Token: 0x06000B70 RID: 2928 RVA: 0x0002E5F0 File Offset: 0x0002D5F0
		protected override bool Asn1Equals(Asn1Object asn1Object)
		{
			Asn1TaggedObject asn1TaggedObject = asn1Object as Asn1TaggedObject;
			return asn1TaggedObject != null && (this.tagNo == asn1TaggedObject.tagNo && this.explicitly == asn1TaggedObject.explicitly) && object.Equals(this.GetObject(), asn1TaggedObject.GetObject());
		}

		// Token: 0x06000B71 RID: 2929 RVA: 0x0002E638 File Offset: 0x0002D638
		protected override int Asn1GetHashCode()
		{
			int num = this.tagNo.GetHashCode();
			if (this.obj != null)
			{
				num ^= this.obj.GetHashCode();
			}
			return num;
		}

		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x06000B72 RID: 2930 RVA: 0x0002E668 File Offset: 0x0002D668
		public int TagNo
		{
			get
			{
				return this.tagNo;
			}
		}

		// Token: 0x06000B73 RID: 2931 RVA: 0x0002E67C File Offset: 0x0002D67C
		public bool IsExplicit()
		{
			return this.explicitly;
		}

		// Token: 0x06000B74 RID: 2932 RVA: 0x0002E690 File Offset: 0x0002D690
		public bool IsEmpty()
		{
			return false;
		}

		// Token: 0x06000B75 RID: 2933 RVA: 0x0002E6A0 File Offset: 0x0002D6A0
		public Asn1Object GetObject()
		{
			if (this.obj != null)
			{
				return this.obj.ToAsn1Object();
			}
			return null;
		}

		// Token: 0x06000B76 RID: 2934 RVA: 0x0002E6C4 File Offset: 0x0002D6C4
		public IAsn1Convertible GetObjectParser(int tag, bool isExplicit)
		{
			if (tag == 4)
			{
				return Asn1OctetString.GetInstance(this, isExplicit).Parser;
			}
			switch (tag)
			{
			case 16:
				return Asn1Sequence.GetInstance(this, isExplicit).Parser;
			case 17:
				return Asn1Set.GetInstance(this, isExplicit).Parser;
			default:
				if (isExplicit)
				{
					return this.GetObject();
				}
				throw Platform.CreateNotImplementedException("implicit tagging for tag: " + tag);
			}
		}

		// Token: 0x06000B77 RID: 2935 RVA: 0x0002E730 File Offset: 0x0002D730
		public override string ToString()
		{
			return string.Concat(new object[] { "[", this.tagNo, "]", this.obj });
		}

		// Token: 0x04000777 RID: 1911
		internal int tagNo;

		// Token: 0x04000778 RID: 1912
		internal bool explicitly = true;

		// Token: 0x04000779 RID: 1913
		internal Asn1Encodable obj;
	}
}
