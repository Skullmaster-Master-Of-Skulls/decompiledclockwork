using System;
using Org.BouncyCastle.Asn1.Cms;

namespace Org.BouncyCastle.Asn1.Crmf
{
	// Token: 0x0200006F RID: 111
	public class EncryptedKey : Asn1Encodable, IAsn1Choice
	{
		// Token: 0x0600030A RID: 778 RVA: 0x0000C320 File Offset: 0x0000B320
		public static EncryptedKey GetInstance(object o)
		{
			if (o is EncryptedKey)
			{
				return (EncryptedKey)o;
			}
			if (o is Asn1TaggedObject)
			{
				return new EncryptedKey(EnvelopedData.GetInstance((Asn1TaggedObject)o, false));
			}
			if (o is EncryptedValue)
			{
				return new EncryptedKey((EncryptedValue)o);
			}
			return new EncryptedKey(EncryptedValue.GetInstance(o));
		}

		// Token: 0x0600030B RID: 779 RVA: 0x0000C378 File Offset: 0x0000B378
		public EncryptedKey(EnvelopedData envelopedData)
		{
			this.envelopedData = envelopedData;
		}

		// Token: 0x0600030C RID: 780 RVA: 0x0000C394 File Offset: 0x0000B394
		public EncryptedKey(EncryptedValue encryptedValue)
		{
			this.encryptedValue = encryptedValue;
		}

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x0600030D RID: 781 RVA: 0x0000C3B0 File Offset: 0x0000B3B0
		public virtual bool IsEncryptedValue
		{
			get
			{
				return this.encryptedValue != null;
			}
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x0600030E RID: 782 RVA: 0x0000C3CC File Offset: 0x0000B3CC
		public virtual Asn1Encodable Value
		{
			get
			{
				if (this.encryptedValue != null)
				{
					return this.encryptedValue;
				}
				return this.envelopedData;
			}
		}

		// Token: 0x0600030F RID: 783 RVA: 0x0000C3F0 File Offset: 0x0000B3F0
		public override Asn1Object ToAsn1Object()
		{
			if (this.encryptedValue != null)
			{
				return this.encryptedValue.ToAsn1Object();
			}
			return new DerTaggedObject(false, 0, this.envelopedData);
		}

		// Token: 0x040001B3 RID: 435
		private readonly EnvelopedData envelopedData;

		// Token: 0x040001B4 RID: 436
		private readonly EncryptedValue encryptedValue;
	}
}
