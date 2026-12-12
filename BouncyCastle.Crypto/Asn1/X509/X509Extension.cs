using System;

namespace Org.BouncyCastle.Asn1.X509
{
	// Token: 0x02000189 RID: 393
	public class X509Extension
	{
		// Token: 0x060009F5 RID: 2549 RVA: 0x000279BC File Offset: 0x000269BC
		public X509Extension(DerBoolean critical, Asn1OctetString value)
		{
			if (critical == null)
			{
				throw new ArgumentNullException("critical");
			}
			this.critical = critical.IsTrue;
			this.value = value;
		}

		// Token: 0x060009F6 RID: 2550 RVA: 0x000279F0 File Offset: 0x000269F0
		public X509Extension(bool critical, Asn1OctetString value)
		{
			this.critical = critical;
			this.value = value;
		}

		// Token: 0x1700027E RID: 638
		// (get) Token: 0x060009F7 RID: 2551 RVA: 0x00027A14 File Offset: 0x00026A14
		public bool IsCritical
		{
			get
			{
				return this.critical;
			}
		}

		// Token: 0x1700027F RID: 639
		// (get) Token: 0x060009F8 RID: 2552 RVA: 0x00027A28 File Offset: 0x00026A28
		public Asn1OctetString Value
		{
			get
			{
				return this.value;
			}
		}

		// Token: 0x060009F9 RID: 2553 RVA: 0x00027A3C File Offset: 0x00026A3C
		public Asn1Encodable GetParsedValue()
		{
			return X509Extension.ConvertValueToObject(this);
		}

		// Token: 0x060009FA RID: 2554 RVA: 0x00027A50 File Offset: 0x00026A50
		public override int GetHashCode()
		{
			int hashCode = this.Value.GetHashCode();
			if (!this.IsCritical)
			{
				return ~hashCode;
			}
			return hashCode;
		}

		// Token: 0x060009FB RID: 2555 RVA: 0x00027A78 File Offset: 0x00026A78
		public override bool Equals(object obj)
		{
			X509Extension x509Extension = obj as X509Extension;
			return x509Extension != null && this.Value.Equals(x509Extension.Value) && this.IsCritical == x509Extension.IsCritical;
		}

		// Token: 0x060009FC RID: 2556 RVA: 0x00027AB4 File Offset: 0x00026AB4
		public static Asn1Object ConvertValueToObject(X509Extension ext)
		{
			Asn1Object asn1Object;
			try
			{
				asn1Object = Asn1Object.FromByteArray(ext.Value.GetOctets());
			}
			catch (Exception ex)
			{
				throw new ArgumentException("can't convert extension", ex);
			}
			return asn1Object;
		}

		// Token: 0x04000684 RID: 1668
		internal bool critical;

		// Token: 0x04000685 RID: 1669
		internal Asn1OctetString value;
	}
}
