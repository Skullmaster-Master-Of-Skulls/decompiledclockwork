using System;

namespace Spire.Pdf.General.Render.Font.OpenTypeFile
{
	// Token: 0x02000213 RID: 531
	public struct OTFixed
	{
		// Token: 0x06000E55 RID: 3669 RVA: 0x000D5D88 File Offset: 0x000D4D88
		public OTFixed(short Mantissa, ushort Fraction)
		{
			this.mantissa = Mantissa;
			this.fraction = Fraction;
		}

		// Token: 0x06000E56 RID: 3670 RVA: 0x000D5DA4 File Offset: 0x000D4DA4
		public uint GetUint()
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			return (uint)(((int)this.mantissa << 16) | (int)this.fraction);
		}

		// Token: 0x06000E57 RID: 3671 RVA: 0x000D5DF0 File Offset: 0x000D4DF0
		public double GetDouble()
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			return (double)this.mantissa + (double)this.fraction / 65536.0;
		}

		// Token: 0x06000E58 RID: 3672 RVA: 0x000D5E44 File Offset: 0x000D4E44
		public static bool operator ==(OTFixed f1, OTFixed f2)
		{
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			return f1.GetUint() == f2.GetUint();
		}

		// Token: 0x06000E59 RID: 3673 RVA: 0x000D5E90 File Offset: 0x000D4E90
		public static bool operator !=(OTFixed f1, OTFixed f2)
		{
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			return !(f1 == f2);
		}

		// Token: 0x06000E5A RID: 3674 RVA: 0x000D5ED8 File Offset: 0x000D4ED8
		public override bool Equals(object obj)
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			return this == (OTFixed)obj;
		}

		// Token: 0x06000E5B RID: 3675 RVA: 0x000D5F24 File Offset: 0x000D4F24
		public override int GetHashCode()
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			return (int)this.GetUint();
		}

		// Token: 0x04000ED8 RID: 3800
		private float \u2609\u0093\u0084\u008A;

		// Token: 0x04000ED9 RID: 3801
		public short mantissa;

		// Token: 0x04000EDA RID: 3802
		private byte[] \u2593\u00A7\u0088\u008E;

		// Token: 0x04000EDB RID: 3803
		private string \u2593\u008F\u00A7\u0093;

		// Token: 0x04000EDC RID: 3804
		public ushort fraction;
	}
}
