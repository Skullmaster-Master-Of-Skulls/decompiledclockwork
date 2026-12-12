using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Crmf
{
	// Token: 0x02000072 RID: 114
	public class PkiArchiveOptions : Asn1Encodable, IAsn1Choice
	{
		// Token: 0x06000320 RID: 800 RVA: 0x0000C7B8 File Offset: 0x0000B7B8
		public static PkiArchiveOptions GetInstance(object obj)
		{
			if (obj is PkiArchiveOptions)
			{
				return (PkiArchiveOptions)obj;
			}
			if (obj is Asn1TaggedObject)
			{
				return new PkiArchiveOptions((Asn1TaggedObject)obj);
			}
			throw new ArgumentException("Invalid object: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x06000321 RID: 801 RVA: 0x0000C804 File Offset: 0x0000B804
		private PkiArchiveOptions(Asn1TaggedObject tagged)
		{
			switch (tagged.TagNo)
			{
			case 0:
				this.value = EncryptedKey.GetInstance(tagged.GetObject());
				return;
			case 1:
				this.value = Asn1OctetString.GetInstance(tagged, false);
				return;
			case 2:
				this.value = DerBoolean.GetInstance(tagged, false);
				return;
			default:
				throw new ArgumentException("unknown tag number: " + tagged.TagNo, "tagged");
			}
		}

		// Token: 0x06000322 RID: 802 RVA: 0x0000C880 File Offset: 0x0000B880
		public PkiArchiveOptions(EncryptedKey encKey)
		{
			this.value = encKey;
		}

		// Token: 0x06000323 RID: 803 RVA: 0x0000C89C File Offset: 0x0000B89C
		public PkiArchiveOptions(Asn1OctetString keyGenParameters)
		{
			this.value = keyGenParameters;
		}

		// Token: 0x06000324 RID: 804 RVA: 0x0000C8B8 File Offset: 0x0000B8B8
		public PkiArchiveOptions(bool archiveRemGenPrivKey)
		{
			this.value = DerBoolean.GetInstance(archiveRemGenPrivKey);
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x06000325 RID: 805 RVA: 0x0000C8D8 File Offset: 0x0000B8D8
		public virtual int Type
		{
			get
			{
				if (this.value is EncryptedKey)
				{
					return 0;
				}
				if (this.value is Asn1OctetString)
				{
					return 1;
				}
				return 2;
			}
		}

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x06000326 RID: 806 RVA: 0x0000C904 File Offset: 0x0000B904
		public virtual Asn1Encodable Value
		{
			get
			{
				return this.value;
			}
		}

		// Token: 0x06000327 RID: 807 RVA: 0x0000C918 File Offset: 0x0000B918
		public override Asn1Object ToAsn1Object()
		{
			if (this.value is EncryptedKey)
			{
				return new DerTaggedObject(true, 0, this.value);
			}
			if (this.value is Asn1OctetString)
			{
				return new DerTaggedObject(false, 1, this.value);
			}
			return new DerTaggedObject(false, 2, this.value);
		}

		// Token: 0x040001BD RID: 445
		public const int encryptedPrivKey = 0;

		// Token: 0x040001BE RID: 446
		public const int keyGenParameters = 1;

		// Token: 0x040001BF RID: 447
		public const int archiveRemGenPrivKey = 2;

		// Token: 0x040001C0 RID: 448
		private readonly Asn1Encodable value;
	}
}
