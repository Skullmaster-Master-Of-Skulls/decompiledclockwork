using System;
using System.IO;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x020001E4 RID: 484
	public class BerTaggedObjectParser : Asn1TaggedObjectParser, IAsn1Convertible
	{
		// Token: 0x06000C01 RID: 3073 RVA: 0x0002FF3C File Offset: 0x0002EF3C
		[Obsolete]
		internal BerTaggedObjectParser(int baseTag, int tagNumber, Stream contentStream)
			: this((baseTag & 32) != 0, tagNumber, new Asn1StreamParser(contentStream))
		{
		}

		// Token: 0x06000C02 RID: 3074 RVA: 0x0002FF60 File Offset: 0x0002EF60
		internal BerTaggedObjectParser(bool constructed, int tagNumber, Asn1StreamParser parser)
		{
			this._constructed = constructed;
			this._tagNumber = tagNumber;
			this._parser = parser;
		}

		// Token: 0x170002BC RID: 700
		// (get) Token: 0x06000C03 RID: 3075 RVA: 0x0002FF88 File Offset: 0x0002EF88
		public bool IsConstructed
		{
			get
			{
				return this._constructed;
			}
		}

		// Token: 0x170002BD RID: 701
		// (get) Token: 0x06000C04 RID: 3076 RVA: 0x0002FF9C File Offset: 0x0002EF9C
		public int TagNo
		{
			get
			{
				return this._tagNumber;
			}
		}

		// Token: 0x06000C05 RID: 3077 RVA: 0x0002FFB0 File Offset: 0x0002EFB0
		public IAsn1Convertible GetObjectParser(int tag, bool isExplicit)
		{
			if (!isExplicit)
			{
				return this._parser.ReadImplicit(this._constructed, tag);
			}
			if (!this._constructed)
			{
				throw new IOException("Explicit tags must be constructed (see X.690 8.14.2)");
			}
			return this._parser.ReadObject();
		}

		// Token: 0x06000C06 RID: 3078 RVA: 0x0002FFF4 File Offset: 0x0002EFF4
		public Asn1Object ToAsn1Object()
		{
			Asn1Object asn1Object;
			try
			{
				asn1Object = this._parser.ReadTaggedObject(this._constructed, this._tagNumber);
			}
			catch (IOException ex)
			{
				throw new Asn1ParsingException(ex.Message);
			}
			return asn1Object;
		}

		// Token: 0x040007AF RID: 1967
		private bool _constructed;

		// Token: 0x040007B0 RID: 1968
		private int _tagNumber;

		// Token: 0x040007B1 RID: 1969
		private Asn1StreamParser _parser;
	}
}
