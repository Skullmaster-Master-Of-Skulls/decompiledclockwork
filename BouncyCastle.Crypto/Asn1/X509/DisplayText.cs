using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.X509
{
	// Token: 0x02000159 RID: 345
	public class DisplayText : Asn1Encodable, IAsn1Choice
	{
		// Token: 0x0600087C RID: 2172 RVA: 0x000223BC File Offset: 0x000213BC
		public DisplayText(int type, string text)
		{
			if (text.Length > 200)
			{
				text = text.Substring(0, 200);
			}
			this.contentType = type;
			switch (type)
			{
			case 0:
				this.contents = new DerIA5String(text);
				return;
			case 1:
				this.contents = new DerBmpString(text);
				return;
			case 2:
				this.contents = new DerUtf8String(text);
				return;
			case 3:
				this.contents = new DerVisibleString(text);
				return;
			default:
				this.contents = new DerUtf8String(text);
				return;
			}
		}

		// Token: 0x0600087D RID: 2173 RVA: 0x0002244C File Offset: 0x0002144C
		public DisplayText(string text)
		{
			if (text.Length > 200)
			{
				text = text.Substring(0, 200);
			}
			this.contentType = 2;
			this.contents = new DerUtf8String(text);
		}

		// Token: 0x0600087E RID: 2174 RVA: 0x00022490 File Offset: 0x00021490
		public DisplayText(IAsn1String contents)
		{
			this.contents = contents;
		}

		// Token: 0x0600087F RID: 2175 RVA: 0x000224AC File Offset: 0x000214AC
		public static DisplayText GetInstance(object obj)
		{
			if (obj is IAsn1String)
			{
				return new DisplayText((IAsn1String)obj);
			}
			if (obj is DisplayText)
			{
				return (DisplayText)obj;
			}
			throw new ArgumentException("unknown object in factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x06000880 RID: 2176 RVA: 0x000224F8 File Offset: 0x000214F8
		public override Asn1Object ToAsn1Object()
		{
			return (Asn1Object)this.contents;
		}

		// Token: 0x06000881 RID: 2177 RVA: 0x00022510 File Offset: 0x00021510
		public string GetString()
		{
			return this.contents.GetString();
		}

		// Token: 0x040005C3 RID: 1475
		public const int ContentTypeIA5String = 0;

		// Token: 0x040005C4 RID: 1476
		public const int ContentTypeBmpString = 1;

		// Token: 0x040005C5 RID: 1477
		public const int ContentTypeUtf8String = 2;

		// Token: 0x040005C6 RID: 1478
		public const int ContentTypeVisibleString = 3;

		// Token: 0x040005C7 RID: 1479
		public const int DisplayTextMaximumSize = 200;

		// Token: 0x040005C8 RID: 1480
		internal readonly int contentType;

		// Token: 0x040005C9 RID: 1481
		internal readonly IAsn1String contents;
	}
}
