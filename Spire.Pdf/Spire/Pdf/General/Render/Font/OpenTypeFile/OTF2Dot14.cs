using System;

namespace Spire.Pdf.General.Render.Font.OpenTypeFile
{
	// Token: 0x02000256 RID: 598
	public struct OTF2Dot14
	{
		// Token: 0x06000FC9 RID: 4041 RVA: 0x000E2C40 File Offset: 0x000E1C40
		public OTF2Dot14(short valAsShort)
		{
			this.ᜀ = valAsShort;
		}

		// Token: 0x17000514 RID: 1300
		// (get) Token: 0x06000FCA RID: 4042 RVA: 0x000E2C54 File Offset: 0x000E1C54
		// (set) Token: 0x06000FCB RID: 4043 RVA: 0x000E2C98 File Offset: 0x000E1C98
		public short ValAsShort
		{
			get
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
				return this.ᜀ;
			}
			set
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
				this.ᜀ = value;
			}
		}

		// Token: 0x17000515 RID: 1301
		// (get) Token: 0x06000FCC RID: 4044 RVA: 0x000E2CDC File Offset: 0x000E1CDC
		public ushort Mantissa
		{
			get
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
				int num = Math.Abs(this.ᜀ) >> 14;
				return (ushort)num;
			}
		}

		// Token: 0x17000516 RID: 1302
		// (get) Token: 0x06000FCD RID: 4045 RVA: 0x000E2D28 File Offset: 0x000E1D28
		public ushort Fraction
		{
			get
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
				int num = (int)(Math.Abs(this.ᜀ) & 16383);
				return (ushort)num;
			}
		}

		// Token: 0x06000FCE RID: 4046 RVA: 0x000E2D78 File Offset: 0x000E1D78
		public static explicit operator double(OTF2Dot14 valAsShort)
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
			return (double)valAsShort.ValAsShort / 16384.0;
		}

		// Token: 0x06000FCF RID: 4047 RVA: 0x000E2DC8 File Offset: 0x000E1DC8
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
			return (int)((uint)(double)this);
		}

		// Token: 0x06000FD0 RID: 4048 RVA: 0x000E2E10 File Offset: 0x000E1E10
		public static bool operator ==(OTF2Dot14 f1, OTF2Dot14 f2)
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
			return f1.ᜀ == f2.ᜀ;
		}

		// Token: 0x06000FD1 RID: 4049 RVA: 0x000E2E5C File Offset: 0x000E1E5C
		public static bool operator !=(OTF2Dot14 f1, OTF2Dot14 f2)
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
			return !(f1 == f2);
		}

		// Token: 0x06000FD2 RID: 4050 RVA: 0x000E2EA4 File Offset: 0x000E1EA4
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
			return this == (OTF2Dot14)obj;
		}

		// Token: 0x04001027 RID: 4135
		private byte \u2609\u00AF\u00AB\u008C;

		// Token: 0x04001028 RID: 4136
		private short ᜀ;
	}
}
