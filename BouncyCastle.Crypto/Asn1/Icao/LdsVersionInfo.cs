using System;

namespace Org.BouncyCastle.Asn1.Icao
{
	// Token: 0x020000AC RID: 172
	public class LdsVersionInfo : Asn1Encodable
	{
		// Token: 0x06000492 RID: 1170 RVA: 0x000126C4 File Offset: 0x000116C4
		public LdsVersionInfo(string ldsVersion, string unicodeVersion)
		{
			this.ldsVersion = new DerPrintableString(ldsVersion);
			this.unicodeVersion = new DerPrintableString(unicodeVersion);
		}

		// Token: 0x06000493 RID: 1171 RVA: 0x000126F0 File Offset: 0x000116F0
		private LdsVersionInfo(Asn1Sequence seq)
		{
			if (seq.Count != 2)
			{
				throw new ArgumentException("sequence wrong size for LDSVersionInfo", "seq");
			}
			this.ldsVersion = DerPrintableString.GetInstance(seq[0]);
			this.unicodeVersion = DerPrintableString.GetInstance(seq[1]);
		}

		// Token: 0x06000494 RID: 1172 RVA: 0x00012740 File Offset: 0x00011740
		public static LdsVersionInfo GetInstance(object obj)
		{
			if (obj is LdsVersionInfo)
			{
				return (LdsVersionInfo)obj;
			}
			if (obj != null)
			{
				return new LdsVersionInfo(Asn1Sequence.GetInstance(obj));
			}
			return null;
		}

		// Token: 0x06000495 RID: 1173 RVA: 0x0001276C File Offset: 0x0001176C
		public virtual string GetLdsVersion()
		{
			return this.ldsVersion.GetString();
		}

		// Token: 0x06000496 RID: 1174 RVA: 0x00012784 File Offset: 0x00011784
		public virtual string GetUnicodeVersion()
		{
			return this.unicodeVersion.GetString();
		}

		// Token: 0x06000497 RID: 1175 RVA: 0x0001279C File Offset: 0x0001179C
		public override Asn1Object ToAsn1Object()
		{
			return new DerSequence(new Asn1Encodable[] { this.ldsVersion, this.unicodeVersion });
		}

		// Token: 0x040002A4 RID: 676
		private DerPrintableString ldsVersion;

		// Token: 0x040002A5 RID: 677
		private DerPrintableString unicodeVersion;
	}
}
