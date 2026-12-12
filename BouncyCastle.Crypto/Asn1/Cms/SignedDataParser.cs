using System;
using System.IO;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Cms
{
	// Token: 0x0200005D RID: 93
	public class SignedDataParser
	{
		// Token: 0x06000281 RID: 641 RVA: 0x0000A7EC File Offset: 0x000097EC
		public static SignedDataParser GetInstance(object o)
		{
			if (o is Asn1Sequence)
			{
				return new SignedDataParser(((Asn1Sequence)o).Parser);
			}
			if (o is Asn1SequenceParser)
			{
				return new SignedDataParser((Asn1SequenceParser)o);
			}
			throw new IOException("unknown object encountered: " + Platform.GetTypeName(o));
		}

		// Token: 0x06000282 RID: 642 RVA: 0x0000A83C File Offset: 0x0000983C
		public SignedDataParser(Asn1SequenceParser seq)
		{
			this._seq = seq;
			this._version = (DerInteger)seq.ReadObject();
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x06000283 RID: 643 RVA: 0x0000A868 File Offset: 0x00009868
		public DerInteger Version
		{
			get
			{
				return this._version;
			}
		}

		// Token: 0x06000284 RID: 644 RVA: 0x0000A87C File Offset: 0x0000987C
		public Asn1SetParser GetDigestAlgorithms()
		{
			return (Asn1SetParser)this._seq.ReadObject();
		}

		// Token: 0x06000285 RID: 645 RVA: 0x0000A89C File Offset: 0x0000989C
		public ContentInfoParser GetEncapContentInfo()
		{
			return new ContentInfoParser((Asn1SequenceParser)this._seq.ReadObject());
		}

		// Token: 0x06000286 RID: 646 RVA: 0x0000A8C0 File Offset: 0x000098C0
		public Asn1SetParser GetCertificates()
		{
			this._certsCalled = true;
			this._nextObject = this._seq.ReadObject();
			if (this._nextObject is Asn1TaggedObjectParser && ((Asn1TaggedObjectParser)this._nextObject).TagNo == 0)
			{
				Asn1SetParser asn1SetParser = (Asn1SetParser)((Asn1TaggedObjectParser)this._nextObject).GetObjectParser(17, false);
				this._nextObject = null;
				return asn1SetParser;
			}
			return null;
		}

		// Token: 0x06000287 RID: 647 RVA: 0x0000A928 File Offset: 0x00009928
		public Asn1SetParser GetCrls()
		{
			if (!this._certsCalled)
			{
				throw new IOException("GetCerts() has not been called.");
			}
			this._crlsCalled = true;
			if (this._nextObject == null)
			{
				this._nextObject = this._seq.ReadObject();
			}
			if (this._nextObject is Asn1TaggedObjectParser && ((Asn1TaggedObjectParser)this._nextObject).TagNo == 1)
			{
				Asn1SetParser asn1SetParser = (Asn1SetParser)((Asn1TaggedObjectParser)this._nextObject).GetObjectParser(17, false);
				this._nextObject = null;
				return asn1SetParser;
			}
			return null;
		}

		// Token: 0x06000288 RID: 648 RVA: 0x0000A9AC File Offset: 0x000099AC
		public Asn1SetParser GetSignerInfos()
		{
			if (!this._certsCalled || !this._crlsCalled)
			{
				throw new IOException("GetCerts() and/or GetCrls() has not been called.");
			}
			if (this._nextObject == null)
			{
				this._nextObject = this._seq.ReadObject();
			}
			return (Asn1SetParser)this._nextObject;
		}

		// Token: 0x0400016C RID: 364
		private Asn1SequenceParser _seq;

		// Token: 0x0400016D RID: 365
		private DerInteger _version;

		// Token: 0x0400016E RID: 366
		private object _nextObject;

		// Token: 0x0400016F RID: 367
		private bool _certsCalled;

		// Token: 0x04000170 RID: 368
		private bool _crlsCalled;
	}
}
