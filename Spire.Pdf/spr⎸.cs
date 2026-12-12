using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Spire.Pdf.Actions;
using Spire.Pdf.Exceptions;
using Spire.Pdf.Security;

// Token: 0x02000BCC RID: 3020
internal class spr\u23B8
{
	// Token: 0x06005EDF RID: 24287 RVA: 0x004B6C70 File Offset: 0x004B5C70
	public spr\u2077 \u1714()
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
		sprᡧ sprᡧ = new sprᡧ(this.\u1716());
		spr\u2077 spr_u = new spr\u2077();
		spr_u.ᜃ(sprᡧ);
		spr_u.ᜃ(sprᡧ);
		return spr_u;
	}

	// Token: 0x06005EE0 RID: 24288 RVA: 0x004B6CCC File Offset: 0x004B5CCC
	public string ᜟ()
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
		return SecurityHandlers.Standard.ToString();
	}

	// Token: 0x06005EE1 RID: 24289 RVA: 0x004B6D14 File Offset: 0x004B5D14
	public PdfEncryptionKeySize ᜏ()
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
		return this.\u1719;
	}

	// Token: 0x06005EE2 RID: 24290 RVA: 0x004B6D58 File Offset: 0x004B5D58
	public void ᜀ(PdfEncryptionKeySize A_0)
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				return;
			case 2:
				this.\u1719 = A_0;
				this.\u171C = true;
				this.ᜐ = false;
				goto IL_0060;
			}
			if (this.\u1719 == A_0)
			{
				break;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				num = 2;
				continue;
			}
			IL_0060:
			if (true)
			{
			}
			num = 0;
		}
	}

	// Token: 0x06005EE3 RID: 24291 RVA: 0x004B6DE4 File Offset: 0x004B5DE4
	public PdfEncryptionAlgorithm ᜎ()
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
		return this.ᜢ;
	}

	// Token: 0x06005EE4 RID: 24292 RVA: 0x004B6E28 File Offset: 0x004B5E28
	public void ᜀ(PdfEncryptionAlgorithm A_0)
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
		this.ᜢ = A_0;
	}

	// Token: 0x06005EE5 RID: 24293 RVA: 0x004B6E6C File Offset: 0x004B5E6C
	internal PdfPermissionsFlags ᜐ()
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
		return this.\u171A;
	}

	// Token: 0x06005EE6 RID: 24294 RVA: 0x004B6EB0 File Offset: 0x004B5EB0
	internal void ᜀ(PdfPermissionsFlags A_0)
	{
		for (;;)
		{
			this.\u171C = true;
			this.\u171A = A_0;
			this.ᜠ = (int)((this.\u171A | (PdfPermissionsFlags)(-3904)) & (PdfPermissionsFlags)(-4));
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (this.\u1719() > 2)
					{
						num = 2;
						continue;
					}
					goto IL_0080;
				case 1:
					goto IL_0080;
				case 2:
					goto IL_005C;
				}
				break;
				IL_005C:
				this.ᜠ &= 4095;
				if (true)
				{
				}
				num = 1;
				continue;
				IL_0080:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_005C;
				default:
					goto IL_0096;
				}
			}
		}
		IL_0096:
		if (false)
		{
		}
		this.ᜐ = false;
	}

	// Token: 0x06005EE7 RID: 24295 RVA: 0x004B6F60 File Offset: 0x004B5F60
	public int \u1719()
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				num = 3;
				continue;
			case 1:
				return 3;
			case 3:
				if (this.ᜏ() != PdfEncryptionKeySize.Key40Bit)
				{
					num = 1;
					continue;
				}
				return 2;
			}
			if (true)
			{
			}
			if (this.\u171B != 0)
			{
				goto IL_007F;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_007F;
			default:
				if (false)
				{
				}
				num = 0;
				break;
			}
		}
		return 2;
		IL_007F:
		return this.\u171B;
	}

	// Token: 0x06005EE8 RID: 24296 RVA: 0x004B6FF4 File Offset: 0x004B5FF4
	internal string \u1712()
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
		return this.\u1714;
	}

	// Token: 0x06005EE9 RID: 24297 RVA: 0x004B7038 File Offset: 0x004B6038
	internal void ᜈ(string A_0)
	{
		int num = 16;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0101;
			case 1:
				goto IL_00DE;
			case 2:
				this.\u171C = true;
				this.\u1714 = A_0;
				this.ᜐ = false;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0043;
				default:
					if (false)
					{
					}
					num2 = 1;
					continue;
				}
				break;
			case 3:
				if (true)
				{
				}
				break;
			case 4:
				if (this.ᜑ() == null)
				{
					num2 = 0;
					continue;
				}
				num2 = 6;
				continue;
			case 5:
				goto IL_004B;
			case 6:
				if (this.\u1714 != A_0)
				{
					num2 = 2;
					continue;
				}
				return;
			}
			goto IL_003D;
			IL_0043:
			num2 = 5;
			continue;
			IL_003D:
			if (A_0 == null)
			{
				goto IL_0043;
			}
			num2 = 4;
		}
		IL_004B:
		throw new ArgumentNullException(PdfNamedAction.b("속\ue78fﲑ\uf193\ue495좗ﮙ\uef9b\ued9d힟춡횣슥", num));
		IL_00DE:
		return;
		IL_0101:
		throw new NotSupportedException(PdfNamedAction.b("쪍ﾏ\uf191\ue193ﮕﶗ\uf499\ue89b뺝얟첡잣풥톧\udaa9\ud8ab잭\udfaf\udcb1钳\udfb5쮷骹튻톽뒿\ue2c1ꗃ\uaac5\ua4c7ꗉ믋ꯍ듏\uf2d1뷓룕\uf8d7鳙闛軝돟싡解觥賧迩싫", num));
	}

	// Token: 0x06005EEA RID: 24298 RVA: 0x004B714C File Offset: 0x004B614C
	internal string \u171B()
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
		return this.\u1715;
	}

	// Token: 0x06005EEB RID: 24299 RVA: 0x004B7190 File Offset: 0x004B6190
	internal void ᜇ(string A_0)
	{
		int num = 6;
		int num2 = 6;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (this.\u1715 != A_0)
				{
					num2 = 5;
					continue;
				}
				return;
			case 1:
				if (this.ᜑ() == null)
				{
					num2 = 2;
					continue;
				}
				num2 = 0;
				continue;
			case 2:
				goto IL_0101;
			case 3:
				goto IL_00DE;
			case 4:
				goto IL_0043;
			case 5:
				this.\u171C = true;
				this.\u1715 = A_0;
				this.ᜐ = false;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_003B;
				default:
					if (false)
					{
					}
					num2 = 3;
					continue;
				}
				break;
			}
			goto IL_0035;
			IL_003B:
			num2 = 4;
			continue;
			IL_0035:
			if (A_0 == null)
			{
				goto IL_003B;
			}
			num2 = 1;
		}
		IL_0043:
		if (true)
		{
		}
		throw new ArgumentNullException(PdfNamedAction.b("톃\uf585\ued87\uf889\udc8b\uef8d\ue38f\ue191\ue393秊\uea97ﺙ", num));
		IL_00DE:
		return;
		IL_0101:
		throw new NotSupportedException(PdfNamedAction.b("삃\ue985\ueb87ﾉ\ue18b\ueb8dﺏ\ue691뒓\uf395\uf697蓮\uee9b\ue79d킟횡춣즥욧誩얫\uddad邯\udcb1\udbb3습颷\udbb9킻튽꾿뗁ꇃꋅ\ue8c7ꏉꋋ\ueecd雏鯑蓓藕\uf8d7럙돛뫝藟쳡", num));
	}

	// Token: 0x06005EEC RID: 24300 RVA: 0x004B72A4 File Offset: 0x004B62A4
	protected byte[] \u1716()
	{
		int num = 3;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_0045;
			case 1:
				goto IL_0076;
			case 2:
			{
				if (true)
				{
				}
				this.\u1713 = new byte[16];
				byte b = 0;
				num = 5;
				continue;
			}
			case 4:
			{
				byte b;
				if (b < 16)
				{
					this.\u1713[(int)b] = b;
					b += 1;
					num = 0;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0045;
				default:
					if (false)
					{
					}
					num = 1;
					continue;
				}
				break;
			}
			case 5:
				goto IL_0045;
			}
			if (this.\u1713 == null)
			{
				num = 2;
				continue;
			}
			break;
			IL_0045:
			num = 4;
		}
		IL_0076:
		return this.\u1713;
	}

	// Token: 0x06005EED RID: 24301 RVA: 0x004B7370 File Offset: 0x004B6370
	protected byte[] ᜠ()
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
		return this.\u1712;
	}

	// Token: 0x06005EEE RID: 24302 RVA: 0x004B73B4 File Offset: 0x004B63B4
	protected void ᜇ(byte[] A_0)
	{
		if (true)
		{
		}
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				this.\u1712 = A_0;
				goto IL_005A;
			case 2:
				return;
			}
			if (this.\u1712 == A_0)
			{
				break;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				num = 1;
				continue;
			}
			IL_005A:
			num = 2;
		}
	}

	// Token: 0x06005EEF RID: 24303 RVA: 0x004B7430 File Offset: 0x004B6430
	protected MD5CryptoServiceProvider ᜑ()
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
		return this.ᜑ;
	}

	// Token: 0x06005EF0 RID: 24304 RVA: 0x004B7474 File Offset: 0x004B6474
	protected Encoding \u1713()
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
		return Encoding.Default;
	}

	// Token: 0x06005EF1 RID: 24305 RVA: 0x004B74B4 File Offset: 0x004B64B4
	protected byte[] \u171D()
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
		return this.\u1718;
	}

	// Token: 0x06005EF2 RID: 24306 RVA: 0x004B74F8 File Offset: 0x004B64F8
	protected void ᜆ(byte[] A_0)
	{
		int num = 2;
		for (;;)
		{
			if (true)
			{
			}
			switch (num)
			{
			case 0:
				this.\u1718 = A_0;
				goto IL_005A;
			case 1:
				return;
			}
			if (this.\u1718 == A_0)
			{
				break;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				num = 0;
				continue;
			}
			IL_005A:
			num = 1;
		}
	}

	// Token: 0x06005EF3 RID: 24307 RVA: 0x004B7574 File Offset: 0x004B6574
	internal bool \u171C()
	{
		for (;;)
		{
			PdfPermissionsFlags pdfPermissionsFlags = this.ᜐ();
			int num = 3;
			for (;;)
			{
				bool flag;
				bool flag2;
				switch (num)
				{
				case 0:
					if (this.ᜟ)
					{
						return flag;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0046;
					default:
						if (false)
						{
						}
						num = 4;
						continue;
					}
					break;
				case 1:
					if (true)
					{
					}
					flag2 = true;
					goto IL_009E;
				case 2:
					goto IL_0046;
				case 3:
					if (pdfPermissionsFlags == PdfPermissionsFlags.Default)
					{
						num = 5;
						continue;
					}
					goto IL_007E;
				case 4:
					return false;
				case 5:
					num = 6;
					continue;
				case 6:
					if (this.\u1715.Length <= 0)
					{
						num = 2;
						continue;
					}
					goto IL_007E;
				case 7:
					flag2 = this.\u1714.Length > 0;
					goto IL_009E;
				}
				break;
				IL_0046:
				num = 7;
				continue;
				IL_007E:
				num = 1;
				continue;
				IL_009E:
				flag = flag2;
				num = 0;
			}
		}
		return false;
	}

	// Token: 0x06005EF4 RID: 24308 RVA: 0x004B7660 File Offset: 0x004B6660
	internal void ᜀ(bool A_0)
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
		this.ᜟ = A_0;
	}

	// Token: 0x06005EF5 RID: 24309 RVA: 0x004B76A4 File Offset: 0x004B66A4
	internal byte[] \u1717()
	{
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		this.ᜁ();
		return this.\u1717;
	}

	// Token: 0x06005EF6 RID: 24310 RVA: 0x004B76EC File Offset: 0x004B66EC
	internal byte[] \u171E()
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
		this.ᜁ();
		return this.\u1716;
	}

	// Token: 0x06005EF7 RID: 24311 RVA: 0x004B7734 File Offset: 0x004B6734
	internal bool \u1715()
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
		return this.\u171C;
	}

	// Token: 0x06005EF8 RID: 24312 RVA: 0x004B7778 File Offset: 0x004B6778
	internal bool \u171A()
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
		return this.ᜫ;
	}

	// Token: 0x06005EF9 RID: 24313 RVA: 0x004B77BC File Offset: 0x004B67BC
	internal void ᜁ(bool A_0)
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
		this.ᜫ = A_0;
	}

	// Token: 0x06005EFA RID: 24314 RVA: 0x004B7800 File Offset: 0x004B6800
	protected static byte[] ᜍ()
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
		return spr\u23B8.\u171D;
	}

	// Token: 0x06005EFB RID: 24315 RVA: 0x004B7840 File Offset: 0x004B6840
	protected static void ᜅ(byte[] A_0)
	{
		lock (spr\u23B8.\u171E)
		{
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					spr\u23B8.\u171D = A_0;
					goto IL_0046;
				case 1:
					goto IL_0050;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0046;
					default:
						goto IL_006E;
					}
					break;
				}
				if (spr\u23B8.\u171D != A_0)
				{
					num = 0;
					continue;
				}
				goto IL_0050;
				IL_0046:
				num = 1;
				continue;
				IL_0050:
				num = 2;
			}
			IL_006E:
			if (false)
			{
			}
		}
		if (true)
		{
		}
	}

	// Token: 0x06005EFC RID: 24316 RVA: 0x004B78EC File Offset: 0x004B68EC
	internal spr\u23B8()
	{
		spr\u23B8.ᜅ(new byte[]
		{
			40, 191, 78, 94, 78, 117, 138, 65, 100, 0,
			78, 86, byte.MaxValue, 250, 1, 8, 46, 46, 0, 182,
			208, 104, 62, 128, 47, 12, 169, 254, 100, 83,
			105, 122
		});
		this.ᜇ(new byte[256]);
		this.ᜀ(true);
		this.ᜀ(PdfPermissionsFlags.Default);
		try
		{
			this.ᜑ = new MD5CryptoServiceProvider();
		}
		catch
		{
		}
	}

	// Token: 0x06005EFD RID: 24317 RVA: 0x004B7998 File Offset: 0x004B6998
	internal spr\u23B8 ᜡ()
	{
		spr\u23B8 spr_u23B;
		for (;;)
		{
			if (true)
			{
			}
			spr_u23B = base.MemberwiseClone() as spr\u23B8;
			spr_u23B.ᜀ(this.\u1719);
			spr_u23B.ᜇ(this.\u171B());
			spr_u23B.ᜈ(this.\u1712());
			spr_u23B.ᜀ(this.ᜐ());
			spr_u23B.\u1713 = this.\u1713.Clone() as byte[];
			spr_u23B.\u1712 = this.\u1712.Clone() as byte[];
			spr_u23B.\u171B = this.\u171B;
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_00BA;
				case 1:
					goto IL_00DD;
				case 2:
					if (this.\u1718 != null)
					{
						num = 0;
						continue;
					}
					goto IL_00DD;
				}
				break;
				IL_00BA:
				spr_u23B.\u1718 = this.\u1718.Clone() as byte[];
				num = 1;
				continue;
				IL_00DD:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00BA;
				default:
					goto IL_00F3;
				}
			}
		}
		IL_00F3:
		if (false)
		{
		}
		spr_u23B.\u1712 = this.\u1712.Clone() as byte[];
		spr_u23B.\u1716 = this.\u1716.Clone() as byte[];
		spr_u23B.\u1717 = this.\u1717.Clone() as byte[];
		spr_u23B.ᜐ = this.ᜐ;
		spr_u23B.\u171C = this.\u171C;
		return spr_u23B;
	}

	// Token: 0x06005EFE RID: 24318 RVA: 0x004B7AFC File Offset: 0x004B6AFC
	internal void ᜁ(spr\u1C3E A_0)
	{
		int num = 12;
		switch (0)
		{
		default:
		{
			int num2 = 7;
			spr\u2017 spr_u2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_020E;
				case 1:
				{
					int num3;
					if (num3 == 40)
					{
						num2 = 38;
						continue;
					}
					goto IL_030B;
				}
				case 2:
					this.\u1719 = PdfEncryptionKeySize.Key128Bit;
					this.ᜢ = PdfEncryptionAlgorithm.RC4;
					num2 = 30;
					continue;
				case 3:
					num2 = 32;
					continue;
				case 4:
					if (A_0.ᜄ(PdfNamedAction.b("\ud889", num)) == 4)
					{
						num2 = 11;
						continue;
					}
					goto IL_0125;
				case 5:
					if (A_0.ᜆ(PdfNamedAction.b("욉\ue98b\ue08d\uf78f\ue691ﲓ", num)))
					{
						num2 = 51;
						continue;
					}
					num2 = 12;
					continue;
				case 6:
					goto IL_0736;
				case 8:
					goto IL_058A;
				case 9:
					num2 = 1;
					continue;
				case 10:
				{
					spr\u2017 spr_u;
					if (spr_u.ᜅ() != PdfNamedAction.b("\udc89뺋", num))
					{
						num2 = 26;
						continue;
					}
					this.ᜢ = PdfEncryptionAlgorithm.RC4;
					num2 = 49;
					continue;
				}
				case 11:
				{
					this.\u1719 = PdfEncryptionKeySize.Key128Bit;
					spr\u1C3E spr_u1C3E = A_0.ᜈ(PdfNamedAction.b("즉쪋", num)) as spr\u1C3E;
					spr\u1C3E spr_u1C3E2 = spr_u1C3E.ᜈ(PdfNamedAction.b("\ud989\uf88b\uea8d펏풑", num)) as spr\u1C3E;
					spr\u2017 spr_u = spr_u1C3E2.ᜀ(new spr\u2017(PdfNamedAction.b("즉쪋쎍", num))) as spr\u2017;
					num2 = 10;
					continue;
				}
				case 12:
					if (this.\u1719 == PdfEncryptionKeySize.Key40Bit)
					{
						num2 = 23;
						continue;
					}
					num2 = 17;
					continue;
				case 13:
				{
					int num3;
					if (num3 == 128)
					{
						num2 = 45;
						continue;
					}
					goto IL_0125;
				}
				case 14:
					goto IL_058A;
				case 15:
					num2 = 44;
					continue;
				case 16:
					goto IL_076F;
				case 17:
				{
					if (this.\u1719 == PdfEncryptionKeySize.Key128Bit)
					{
						num2 = 46;
						continue;
					}
					int num3 = 256;
					num2 = 14;
					continue;
				}
				case 18:
					this.ᜣ = A_0.ᜉ(PdfNamedAction.b("\udf89즋", num)).ᜇ();
					this.ᜤ = A_0.ᜉ(PdfNamedAction.b("얉즋", num)).ᜇ();
					this.ᜥ = A_0.ᜉ(PdfNamedAction.b("\uda89\ue98bﲍﶏ\ue191", num)).ᜇ();
					num2 = 48;
					continue;
				case 19:
					goto IL_01F1;
				case 20:
					num2 = 29;
					continue;
				case 21:
					goto IL_06C1;
				case 22:
				{
					int num3;
					if (num3 != 256)
					{
						num2 = 6;
						continue;
					}
					goto IL_078F;
				}
				case 23:
				{
					int num3 = 40;
					num2 = 8;
					continue;
				}
				case 24:
					goto IL_076F;
				case 25:
					if (spr_u2.ᜅ() != PdfNamedAction.b("\ud989\uf88b\uef8dﺏ\uf691\uf593\ue495ﲗ", num))
					{
						num2 = 21;
						continue;
					}
					this.ᜠ = A_0.ᜄ(PdfNamedAction.b("\uda89", num));
					this.\u171A = (PdfPermissionsFlags)(this.ᜠ & 3903);
					this.\u1719 = (PdfEncryptionKeySize)A_0.ᜄ(PdfNamedAction.b("\udc89", num));
					this.ᜬ = A_0.ᜄ(PdfNamedAction.b("\ud889", num));
					this.ᜭ = A_0.ᜄ(PdfNamedAction.b("\udc89", num));
					num2 = 40;
					continue;
				case 26:
					this.ᜢ = PdfEncryptionAlgorithm.AES;
					num2 = 24;
					continue;
				case 27:
					num2 = 50;
					continue;
				case 28:
					if (this.\u1719 == (PdfEncryptionKeySize)5)
					{
						num2 = 18;
						continue;
					}
					goto IL_026E;
				case 29:
					if (this.\u1719 != (PdfEncryptionKeySize)A_0.ᜄ(PdfNamedAction.b("\ud889", num)))
					{
						num2 = 19;
						continue;
					}
					goto IL_016F;
				case 30:
					goto IL_076F;
				case 31:
					this.\u1719 = PdfEncryptionKeySize.Key40Bit;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_078F;
					default:
						if (false)
						{
						}
						num2 = 16;
						continue;
					}
					break;
				case 32:
					if (this.\u1719 == PdfEncryptionKeySize.Key40Bit)
					{
						num2 = 9;
						continue;
					}
					goto IL_02E2;
				case 33:
				{
					int num3;
					if (num3 == 40)
					{
						num2 = 31;
						continue;
					}
					this.\u1719 = PdfEncryptionKeySize.Key256Bit;
					num2 = 39;
					continue;
				}
				case 34:
					goto IL_0118;
				case 35:
					goto IL_058A;
				case 36:
					if (this.\u1719 == PdfEncryptionKeySize.Key256Bit)
					{
						num2 = 37;
						continue;
					}
					goto IL_078F;
				case 37:
					num2 = 22;
					continue;
				case 38:
					goto IL_02E2;
				case 39:
					goto IL_076F;
				case 40:
					if (this.\u1719 == (PdfEncryptionKeySize)4)
					{
						num2 = 20;
						continue;
					}
					goto IL_016F;
				case 41:
					if (this.\u1719 == PdfEncryptionKeySize.Key128Bit)
					{
						num2 = 15;
						continue;
					}
					goto IL_020E;
				case 42:
					goto IL_058A;
				case 43:
				{
					int num3;
					if (num3 == 128)
					{
						num2 = 27;
						continue;
					}
					goto IL_014A;
				}
				case 44:
				{
					int num3;
					if (num3 == 128)
					{
						num2 = 0;
						continue;
					}
					goto IL_030B;
				}
				case 45:
					num2 = 4;
					continue;
				case 46:
				{
					int num3 = 128;
					num2 = 42;
					continue;
				}
				case 47:
				{
					int num3;
					if (num3 != 0)
					{
						num2 = 3;
						continue;
					}
					goto IL_078F;
				}
				case 48:
					goto IL_026E;
				case 49:
					goto IL_076F;
				case 50:
					if (A_0.ᜄ(PdfNamedAction.b("\ud889", num)) < 4)
					{
						num2 = 2;
						continue;
					}
					goto IL_014A;
				case 51:
				{
					int num3 = A_0.ᜄ(PdfNamedAction.b("욉\ue98b\ue08d\uf78f\ue691ﲓ", num));
					num2 = 35;
					continue;
				}
				}
				if (A_0 == null)
				{
					num2 = 34;
					continue;
				}
				spr\u23E2 spr_u23E = spr\u202B.ᜂ(A_0.ᜈ(PdfNamedAction.b("첉\ue58b\ue28d\ue48f\uf791\ue693", num)));
				spr_u2 = spr_u23E as spr\u2017;
				num2 = 25;
				continue;
				IL_0125:
				num2 = 33;
				continue;
				IL_014A:
				num2 = 13;
				continue;
				IL_016F:
				num2 = 28;
				continue;
				IL_020E:
				num2 = 36;
				continue;
				IL_026E:
				this.\u1717 = A_0.ᜉ(PdfNamedAction.b("\udf89", num)).ᜇ();
				this.\u1716 = A_0.ᜉ(PdfNamedAction.b("얉", num)).ᜇ();
				num2 = 5;
				continue;
				IL_02E2:
				num2 = 41;
				continue;
				IL_058A:
				num2 = 43;
				continue;
				IL_076F:
				num2 = 47;
			}
			IL_0118:
			if (true)
			{
			}
			throw new ArgumentNullException(PdfNamedAction.b("\uee89\ue58b\ued8d\ue48fﮑﮓ\uf895聯\ue899\ue59b", num));
			IL_01F1:
			throw new PdfDocumentException(PdfNamedAction.b("쎉\ue28b\uf88d\uf18fﺑﶓ\uf295뢗\udc99\uf39b\uec9d춟쎡킣鲥袧ﲩ貫쾭\udeaf횱钳\ue4b5颷\udfb9튻쪽늿ꯁꇃ뗅\ue8c7ꗉ\uaacb\ueecd\ua4cf뫑뇓\uf6d5鷗듙뿛곝駟鋡郣迥蟧蓩쳫諭駯釱胳鿵韷铹鷻賽秿∁怃椅洇礉戋⤍搏㈑礓眕気礙琛〝", num));
			IL_030B:
			throw new PdfDocumentException(PdfNamedAction.b("쎉\ue28b\uf88d\uf18fﺑﶓ\uf295뢗ﲙ\uf39b\uec9d춟쎡킣鲥袧\ue3a9슫\ud8ad톯\udeb1\uddb3튵鞷\uefb9튻춽떿닁듃꧅뫇뻉꧋\uaacd\uf0cfꇑ뇓뗕귗꣙뗛ꫝ駟싡胣迥诧黩藫臭黯鏱蛳迵훷", num));
			IL_06C1:
			throw new PdfDocumentException(PdfNamedAction.b("쎉\ue28b\uf88d\uf18fﺑﶓ\uf295뢗\udc99\uf39b\uec9d춟쎡킣鲥袧ﾩ슫\uddad얯슱쒳\ud9b5쪷캹\ud9bb\udabd\ue0bf뇁ꇃꗅ뷇룉ꗋ뫍ꧏ\uf2d1닓뿕듗껙맛곝\udadf싡", num) + spr_u2.ᜅ());
			IL_0736:
			goto IL_030B;
			IL_078F:
			this.ᜐ = true;
			this.\u171C = false;
			return;
		}
		}
	}

	// Token: 0x06005EFF RID: 24319 RVA: 0x004B82A8 File Offset: 0x004B72A8
	internal bool ᜀ(string A_0, sprᡧ A_1)
	{
		int num = 6;
		int num2 = 8;
		for (;;)
		{
			bool flag;
			switch (num2)
			{
			case 0:
			{
				byte[] u;
				this.\u1713 = u;
				num2 = 9;
				continue;
			}
			case 1:
				goto IL_00C6;
			case 2:
				goto IL_0078;
			case 3:
				if (this.ᜃ(A_0))
				{
					num2 = 5;
					continue;
				}
				num2 = 13;
				continue;
			case 4:
				goto IL_00C1;
			case 5:
				this.\u1715 = A_0;
				flag = true;
				num2 = 7;
				continue;
			case 6:
				goto IL_00C6;
			case 7:
				goto IL_00C6;
			case 8:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00F8;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			case 9:
				return flag;
			case 10:
				if (!flag)
				{
					num2 = 0;
					continue;
				}
				return flag;
			case 11:
				goto IL_00F8;
			case 12:
			{
				if (A_1 == null)
				{
					num2 = 4;
					continue;
				}
				flag = false;
				byte[] u = this.\u1713;
				this.\u1713 = A_1.ᜇ().Clone() as byte[];
				num2 = 3;
				continue;
			}
			case 13:
				if (this.ᜁ(A_0))
				{
					num2 = 11;
					continue;
				}
				this.\u1718 = null;
				flag = false;
				num2 = 6;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 2;
				continue;
			}
			num2 = 12;
			continue;
			IL_00C6:
			num2 = 10;
			continue;
			IL_00F8:
			this.\u1714 = A_0;
			flag = true;
			if (true)
			{
			}
			num2 = 1;
		}
		IL_0078:
		throw new ArgumentNullException(PdfNamedAction.b("\uf483\ue785ﮇ黎ﮋ\ue18d\ue28f\uf691", num));
		IL_00C1:
		throw new ArgumentNullException(PdfNamedAction.b("\uef83\ue385\uf187", num));
	}

	// Token: 0x06005F00 RID: 24320 RVA: 0x004B845C File Offset: 0x004B745C
	internal byte[] ᜀ(long A_0, byte[] A_1, bool A_2)
	{
		int num = 5;
		switch (0)
		{
		default:
		{
			byte[] array;
			int num5;
			for (;;)
			{
				IL_0017:
				int num2 = 13;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (this.ᜎ() == PdfEncryptionAlgorithm.AES)
						{
							num2 = 19;
							continue;
						}
						goto IL_03AC;
					case 1:
					{
						int num3 = this.\u171D().Length - 1;
						array[++num3] = (byte)A_0;
						array[++num3] = (byte)(A_0 >> 8);
						array[++num3] = (byte)(A_0 >> 16);
						int num4;
						array[++num3] = (byte)num4;
						array[num3 + 1] = (byte)(num4 >> 8);
						num5 = array.Length;
						array = this.ᜁ(array);
						num2 = 20;
						continue;
					}
					case 2:
					{
						if (this.\u171D().Length == 5)
						{
							num2 = 18;
							continue;
						}
						array = new byte[5];
						this.ᜑ().Initialize();
						int num6 = -1;
						array[++num6] = (byte)A_0;
						array[++num6] = (byte)(A_0 >> 8);
						array[++num6] = (byte)(A_0 >> 16);
						int num4;
						array[++num6] = (byte)num4;
						array[num6 + 1] = (byte)(num4 >> 8);
						this.ᜑ().TransformBlock(this.\u171D(), 0, this.\u171D().Length, this.\u171D(), 0);
						this.ᜑ().TransformBlock(array, 0, array.Length, array, 0);
						num2 = 7;
						continue;
					}
					case 3:
						goto IL_02D6;
					case 4:
						goto IL_02D6;
					case 5:
						if (A_2)
						{
							if (true)
							{
							}
							num2 = 9;
							continue;
						}
						goto IL_0238;
					case 6:
						this.ᜑ().TransformBlock(spr\u23B8.ᜡ, 0, spr\u23B8.ᜡ.Length, spr\u23B8.ᜡ, 0);
						num2 = 10;
						continue;
					case 7:
						if (this.ᜎ() == PdfEncryptionAlgorithm.AES)
						{
							num2 = 6;
							continue;
						}
						goto IL_0181;
					case 8:
						goto IL_0205;
					case 9:
						goto IL_0156;
					case 10:
						goto IL_0181;
					case 11:
						if (A_2)
						{
							num2 = 16;
							continue;
						}
						goto IL_01FD;
					case 12:
					{
						int num7;
						int num8;
						if (num7 >= num8)
						{
							num2 = 1;
							continue;
						}
						array[num7] = this.\u171D()[num7];
						num7++;
						num2 = 3;
						continue;
					}
					case 14:
						goto IL_008C;
					case 15:
						num2 = 11;
						continue;
					case 16:
						goto IL_02A7;
					case 17:
					{
						if (this.ᜏ() == PdfEncryptionKeySize.Key256Bit)
						{
							num2 = 15;
							continue;
						}
						this.ᜁ();
						int num4 = 0;
						num5 = 0;
						array = null;
						num2 = 2;
						continue;
					}
					case 18:
					{
						array = new byte[this.\u171D().Length + 5];
						int num7 = 0;
						int num8 = this.\u171D().Length;
						num2 = 4;
						continue;
					}
					case 19:
						num2 = 5;
						continue;
					case 20:
						goto IL_0205;
					}
					if (A_1 == null)
					{
						num2 = 14;
						continue;
					}
					num2 = 17;
					continue;
					IL_0181:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0017;
					default:
						if (false)
						{
						}
						this.ᜑ().TransformFinalBlock(array, 0, 0);
						array = this.ᜑ().Hash;
						num5 = array.Length;
						num2 = 8;
						continue;
					}
					IL_0205:
					num5 = Math.Min(num5, array.Length);
					num2 = 0;
					continue;
					IL_02D6:
					num2 = 12;
				}
			}
			IL_008C:
			throw new ArgumentNullException(PdfNamedAction.b("\ue782\ue484\uf386\ue888", num));
			IL_0156:
			return this.ᜂ(A_1, array);
			IL_01FD:
			return this.ᜂ(A_1);
			IL_0238:
			return this.ᜁ(A_1, array);
			IL_02A7:
			return this.ᜃ(A_1);
			IL_03AC:
			return this.ᜁ(A_1, array, num5);
		}
		}
	}

	// Token: 0x06005F01 RID: 24321 RVA: 0x004B8820 File Offset: 0x004B7820
	internal void ᜀ(spr\u1C3E A_0)
	{
		int num = 13;
		for (;;)
		{
			A_0.ᜀ(PdfNamedAction.b("춊\ue48c\ue38e\ue590\uf692\ue794", num), PdfNamedAction.b("\ud88a歷\uee8eﾐ\uf792\uf494\ue596ﶘ", num));
			A_0.ᜀ(PdfNamedAction.b("\udb8a", num), this.ᜠ);
			A_0.ᜁ(PdfNamedAction.b("\ude8a", num), new sprᡧ(this.\u1717()));
			A_0.ᜁ(PdfNamedAction.b("쒊", num), new sprᡧ(this.\u171E()));
			A_0.ᜀ(PdfNamedAction.b("잊\ue88c\ue18e\uf690\ue792ﶔ", num), this.\u1718() * 8);
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0235;
				case 1:
					goto IL_0211;
				case 2:
					if (this.ᜢ != PdfEncryptionAlgorithm.AES)
					{
						num2 = 16;
						continue;
					}
					goto IL_0235;
				case 3:
					goto IL_035D;
				case 4:
					if (this.ᜭ > 0)
					{
						num2 = 12;
						continue;
					}
					A_0.ᜀ(PdfNamedAction.b("\udd8a", num), (int)(this.\u1719 + 2));
					num2 = 10;
					continue;
				case 5:
					A_0.ᜁ(PdfNamedAction.b("\ude8a좌", num), new sprᡧ(this.ᜣ));
					A_0.ᜁ(PdfNamedAction.b("쒊좌", num), new sprᡧ(this.ᜤ));
					A_0.ᜁ(PdfNamedAction.b("\udb8a\ue88cﶎﲐ\ue092", num), new sprᡧ(this.ᜥ));
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						if (false)
						{
						}
						num2 = 8;
						continue;
					}
					break;
				case 6:
					goto IL_0211;
				case 7:
					goto IL_03CF;
				case 8:
					goto IL_01E2;
				case 9:
					goto IL_02AD;
				case 10:
					goto IL_03CF;
				case 11:
					if (this.ᜏ() == PdfEncryptionKeySize.Key256Bit)
					{
						num2 = 5;
						continue;
					}
					goto IL_0459;
				case 12:
					A_0.ᜀ(PdfNamedAction.b("\udd8a", num), this.ᜭ);
					num2 = 7;
					continue;
				case 13:
					if (this.ᜏ() == PdfEncryptionKeySize.Key256Bit)
					{
						num2 = 0;
						continue;
					}
					num2 = 19;
					continue;
				case 14:
					goto IL_035D;
				case 15:
					A_0.ᜀ(PdfNamedAction.b("\ud98a", num), this.ᜬ);
					num2 = 1;
					continue;
				case 16:
					num2 = 13;
					continue;
				case 17:
					if (this.ᜬ > 0)
					{
						num2 = 22;
						continue;
					}
					A_0.ᜀ(PdfNamedAction.b("\ud98a", num), (int)(this.\u1719 + 2));
					num2 = 3;
					continue;
				case 18:
					if (this.ᜭ > 0)
					{
						num2 = 20;
						continue;
					}
					if (true)
					{
					}
					A_0.ᜀ(PdfNamedAction.b("\udd8a", num), (int)this.\u1719);
					num2 = 9;
					continue;
				case 19:
					if (this.ᜬ > 0)
					{
						num2 = 15;
						continue;
					}
					A_0.ᜀ(PdfNamedAction.b("\ud98a", num), (int)(this.\u1719 + 1));
					num2 = 6;
					continue;
				case 20:
					A_0.ᜀ(PdfNamedAction.b("\udd8a", num), this.ᜭ);
					num2 = 21;
					continue;
				case 21:
					goto IL_032C;
				case 22:
					A_0.ᜀ(PdfNamedAction.b("\ud98a", num), this.ᜬ);
					num2 = 14;
					continue;
				}
				break;
				IL_0211:
				num2 = 18;
				continue;
				IL_0235:
				num2 = 17;
				continue;
				IL_035D:
				num2 = 4;
				continue;
				IL_03CF:
				A_0.ᜀ(PdfNamedAction.b("\ud88a歷\ue28e힐", num), PdfNamedAction.b("\ud88a歷\ueb8e튐햒", num));
				A_0.ᜀ(PdfNamedAction.b("\ud88a歷ﶎ힐", num), PdfNamedAction.b("\ud88a歷\ueb8e튐햒", num));
				A_0.ᜁ(PdfNamedAction.b("좊쮌", num), new spr\u1C3E(this.ᜀ()));
				num2 = 11;
			}
		}
		IL_01E2:
		IL_02AD:
		IL_032C:
		IL_0459:
		A_0.ᜅ(false);
	}

	// Token: 0x06005F02 RID: 24322 RVA: 0x004B8C90 File Offset: 0x004B7C90
	private byte[] ᜆ(string A_0)
	{
		int num = 18;
		if (A_0 != null)
		{
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
			{
				if (false)
				{
				}
				byte[] bytes = this.\u1713().GetBytes(A_0);
				return this.ᜄ(bytes);
			}
			}
		}
		throw new ArgumentNullException(PdfNamedAction.b("\ue38f\ufd91\ue193\ue495ﮗﾙ", num));
	}

	// Token: 0x06005F03 RID: 24323 RVA: 0x004B8D04 File Offset: 0x004B7D04
	private byte[] ᜄ(byte[] A_0)
	{
		int num = 12;
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_006D;
			case 2:
			{
				byte[] array;
				int num3;
				Array.Copy(spr\u23B8.ᜍ(), 0, array, num3, 32 - num3);
				num2 = 4;
				continue;
			}
			case 3:
				goto IL_006B;
			case 4:
			{
				byte[] array;
				return array;
			}
			case 5:
			{
				byte[] array;
				int num3;
				Array.Copy(A_0, 0, array, 0, Math.Min(num3, 32));
				num2 = 0;
				continue;
			}
			case 6:
			{
				int num3;
				if (num3 < 32)
				{
					num2 = 2;
					continue;
				}
				byte[] array;
				return array;
			}
			case 7:
			{
				int num3;
				if (num3 > 0)
				{
					num2 = 5;
					continue;
				}
				goto IL_006D;
			}
			}
			if (A_0 != null)
			{
				byte[] array = new byte[32];
				int num3 = A_0.Length;
				num2 = 7;
				continue;
			}
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				num2 = 3;
				continue;
			}
			IL_006D:
			num2 = 6;
		}
		IL_006B:
		throw new ArgumentNullException(PdfNamedAction.b("黎\ue38bﮍ\ue28f\uf191\uf193풕\ue197\uee99鍊\ued9d", num));
	}

	// Token: 0x06005F04 RID: 24324 RVA: 0x004B8E24 File Offset: 0x004B7E24
	private byte[] ᜃ(byte[] A_0, byte[] A_1)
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
		return this.ᜁ(A_0, A_1, A_1.Length);
	}

	// Token: 0x06005F05 RID: 24325 RVA: 0x004B8E6C File Offset: 0x004B7E6C
	private byte[] ᜁ(byte[] A_0, byte[] A_1, int A_2)
	{
		if (true)
		{
		}
		switch (0)
		{
		default:
		{
			byte[] array;
			for (;;)
			{
				array = new byte[A_0.Length];
				this.ᜀ(A_1, A_2);
				A_2 = A_0.Length;
				int num = 0;
				int num2 = 0;
				int num3 = 0;
				int num4 = 1;
				for (;;)
				{
					switch (num4)
					{
					case 0:
						goto IL_0056;
					case 1:
						goto IL_0056;
					case 2:
						goto IL_006C;
					case 3:
					{
						if (num3 >= A_2)
						{
							num4 = 2;
							continue;
						}
						num = (num + 1) % 256;
						num2 = (num2 + (int)this.ᜠ()[num]) % 256;
						byte b = this.ᜠ()[num];
						this.ᜠ()[num] = this.ᜠ()[num2];
						this.ᜠ()[num2] = b;
						int num5 = (int)(this.ᜠ()[num] + this.ᜠ()[num2]) % 256;
						byte b2 = this.ᜠ()[num5];
						array[num3] = A_0[num3] ^ b2;
						num3++;
						num4 = 0;
						continue;
					}
					}
					break;
					IL_0056:
					num4 = 3;
				}
			}
			for (;;)
			{
				IL_006C:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0109;
				}
			}
			IL_0109:
			if (false)
			{
			}
			return array;
		}
		}
	}

	// Token: 0x06005F06 RID: 24326 RVA: 0x004B8F94 File Offset: 0x004B7F94
	private byte[] ᜂ(byte[] A_0, byte[] A_1)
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
		MemoryStream memoryStream = new MemoryStream();
		byte[] array = this.ᜌ();
		sprᾶ sprᾶ = new sprᾶ(A_1, array, true);
		int num = sprᾶ.ᜀ(A_0.Length);
		byte[] array2 = new byte[num];
		sprᾶ.ᜀ(A_0, 0, A_0.Length, array2, 0);
		memoryStream.Write(array2, 0, array2.Length);
		num = sprᾶ.ᜀ();
		array2 = new byte[num];
		sprᾶ.ᜁ(array2);
		memoryStream.Write(array2, 0, array2.Length);
		memoryStream.Close();
		return memoryStream.ToArray();
	}

	// Token: 0x06005F07 RID: 24327 RVA: 0x004B9044 File Offset: 0x004B8044
	private byte[] ᜁ(byte[] A_0, byte[] A_1)
	{
		switch (0)
		{
		default:
		{
			MemoryStream memoryStream;
			for (;;)
			{
				memoryStream = new MemoryStream();
				byte[] array = new byte[16];
				int num = A_0.Length;
				int num2 = 0;
				int num3 = Math.Min(array.Length - num2, num);
				Array.Copy(A_0, 0, array, num2, num3);
				num -= num3;
				num2 += num3;
				int num4 = 0;
				for (;;)
				{
					byte[] array2;
					switch (num4)
					{
					case 0:
						if (num2 == array.Length)
						{
							num4 = 2;
							continue;
						}
						goto IL_0174;
					case 1:
						goto IL_00F6;
					case 2:
					{
						sprᾶ sprᾶ = new sprᾶ(A_1, array, false);
						int num5 = sprᾶ.ᜀ(num);
						array2 = new byte[num5];
						sprᾶ.ᜀ(A_0, num2, num, array2, 0);
						memoryStream.Write(array2, 0, array2.Length);
						num5 = sprᾶ.ᜀ();
						array2 = new byte[num5];
						num = sprᾶ.ᜁ(array2);
						num4 = 4;
						continue;
					}
					case 3:
						goto IL_016F;
					case 4:
						if (array2.Length != num)
						{
							if (true)
							{
							}
							num4 = 3;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_016F;
						default:
							if (false)
							{
							}
							memoryStream.Write(array2, 0, array2.Length);
							num4 = 5;
							continue;
						}
						break;
					case 5:
						goto IL_00C5;
					}
					break;
					IL_016F:
					byte[] array3 = new byte[num];
					Array.Copy(array2, 0, array3, 0, num);
					memoryStream.Write(array3, 0, array3.Length);
					num4 = 1;
				}
			}
			IL_00C5:
			IL_00F6:
			IL_0174:
			memoryStream.Close();
			return memoryStream.ToArray();
		}
		}
	}

	// Token: 0x06005F08 RID: 24328 RVA: 0x004B91D4 File Offset: 0x004B81D4
	private byte[] ᜃ(byte[] A_0)
	{
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		return this.ᜂ(A_0, this.ᜦ);
	}

	// Token: 0x06005F09 RID: 24329 RVA: 0x004B921C File Offset: 0x004B821C
	private byte[] ᜂ(byte[] A_0)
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
		return this.ᜁ(A_0, this.ᜦ);
	}

	// Token: 0x06005F0A RID: 24330 RVA: 0x004B9264 File Offset: 0x004B8264
	private byte[] ᜌ()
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
		byte[] array = new byte[16];
		this.ᜩ.NextBytes(array);
		return array;
	}

	// Token: 0x06005F0B RID: 24331 RVA: 0x004B92B4 File Offset: 0x004B82B4
	private void ᜀ(byte[] A_0, int A_1)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				byte[] array = new byte[256];
				int num = 0;
				int num2 = 7;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return;
					case 1:
						goto IL_0101;
					case 2:
					{
						int num3 = 0;
						int num4 = 0;
						num2 = 1;
						continue;
					}
					case 3:
					{
						int num4;
						if (num4 >= 256)
						{
							num2 = 0;
							continue;
						}
						int num3 = (num3 + (int)this.ᜠ()[num4] + (int)array[num4]) % 256;
						byte b = this.ᜠ()[num4];
						this.ᜠ()[num4] = this.ᜠ()[num3];
						this.ᜠ()[num3] = b;
						num4++;
						num2 = 5;
						continue;
					}
					case 4:
						if (num >= 256)
						{
							num2 = 2;
							continue;
						}
						if (true)
						{
						}
						array[num] = A_0[num % A_1];
						this.ᜠ()[num] = (byte)num;
						num++;
						num2 = 6;
						continue;
					case 5:
						goto IL_0101;
					case 6:
						goto IL_0126;
					case 7:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return;
						default:
							if (false)
							{
							}
							goto IL_0126;
						}
						break;
					}
					break;
					IL_0101:
					num2 = 3;
					continue;
					IL_0126:
					num2 = 4;
				}
			}
			return;
		}
	}

	// Token: 0x06005F0C RID: 24332 RVA: 0x004B940C File Offset: 0x004B840C
	protected internal int \u1718()
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				return 5;
			case 2:
				if (this.ᜏ() == PdfEncryptionKeySize.Key128Bit)
				{
					num = 3;
					continue;
				}
				goto IL_0065;
			case 3:
				return 16;
			}
			if (this.ᜏ() == PdfEncryptionKeySize.Key40Bit)
			{
				num = 1;
			}
			else
			{
				if (true)
				{
				}
				num = 2;
			}
		}
		return 5;
		IL_0065:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			return 16;
		default:
			if (false)
			{
			}
			return 32;
		}
	}

	// Token: 0x06005F0D RID: 24333 RVA: 0x004B949C File Offset: 0x004B849C
	private byte[] ᜋ()
	{
		switch (0)
		{
		default:
		{
			int num = 10;
			byte[] array;
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
				{
					if (false)
					{
					}
					string text;
					byte[] array3;
					switch (num)
					{
					case 0:
					{
						byte b = 1;
						num = 2;
						continue;
					}
					case 1:
						text = this.\u171B();
						goto IL_0151;
					case 2:
						goto IL_00C2;
					case 3:
						return array;
					case 4:
						text = this.\u1712();
						goto IL_0151;
					case 5:
						if (true)
						{
						}
						num = 4;
						continue;
					case 6:
						goto IL_0111;
					case 7:
						if (this.\u1712().Length != 0)
						{
							num = 5;
							continue;
						}
						goto IL_0113;
					case 8:
						if (this.\u1719() > 2)
						{
							num = 0;
							continue;
						}
						return array;
					case 9:
						num = 7;
						continue;
					case 11:
					{
						byte b;
						if (b >= 20)
						{
							num = 3;
							continue;
						}
						byte[] array2 = this.ᜀ(array3, b);
						array = this.ᜁ(array, array2, array2.Length);
						b += 1;
						num = 6;
						continue;
					}
					}
					if (this.\u1712() != null)
					{
						num = 9;
						continue;
					}
					IL_0113:
					num = 1;
					continue;
					IL_0151:
					string text2 = text;
					array3 = this.ᜅ(text2);
					byte[] array4 = this.ᜆ(this.\u171B());
					array = this.ᜁ(array4, array3, array3.Length);
					num = 8;
					continue;
				}
				}
				IL_00C2:
				num = 11;
				continue;
				IL_0111:
				goto IL_00C2;
			}
			return array;
		}
		}
	}

	// Token: 0x06005F0E RID: 24334 RVA: 0x004B9644 File Offset: 0x004B8644
	private byte[] ᜊ()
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
		byte[] array = new byte[8];
		byte[] array2 = new byte[8];
		this.ᜨ = new byte[16];
		this.ᜩ.NextBytes(this.ᜨ);
		byte[] bytes = Encoding.UTF8.GetBytes(this.\u1714.Normalize(NormalizationForm.FormKC));
		Array.Copy(this.ᜨ, 0, array, 0, 8);
		Array.Copy(this.ᜨ, 8, array2, 0, 8);
		byte[] array3 = new byte[bytes.Length + array.Length + this.\u1717.Length];
		Array.Copy(bytes, 0, array3, 0, bytes.Length);
		Array.Copy(array, 0, array3, bytes.Length, array.Length);
		Array.Copy(this.\u1717, 0, array3, bytes.Length + array.Length, this.\u1717.Length);
		byte[] array4 = this.ᜪ.ComputeHash(array3);
		byte[] array5 = new byte[array4.Length + array.Length + array2.Length];
		Array.Copy(array4, 0, array5, 0, array4.Length);
		Array.Copy(array, 0, array5, array4.Length, array.Length);
		Array.Copy(array2, 0, array5, array4.Length + array.Length, array2.Length);
		return array5;
	}

	// Token: 0x06005F0F RID: 24335 RVA: 0x004B9784 File Offset: 0x004B8784
	private byte[] ᜉ()
	{
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		byte[] array = new byte[8];
		byte[] array2 = new byte[8];
		byte[] bytes = Encoding.UTF8.GetBytes(this.\u1714);
		Array.Copy(this.ᜨ, 0, array, 0, 8);
		Array.Copy(this.ᜨ, 8, array2, 0, 8);
		byte[] array3 = new byte[bytes.Length + array.Length + this.\u1717.Length];
		Array.Copy(bytes, 0, array3, 0, bytes.Length);
		Array.Copy(array2, 0, array3, bytes.Length, array.Length);
		Array.Copy(this.\u1717, 0, array3, bytes.Length + array.Length, this.\u1717.Length);
		byte[] array4 = this.ᜪ.ComputeHash(array3);
		Rijndael rijndael = Rijndael.Create();
		rijndael.Mode = CipherMode.CBC;
		rijndael.KeySize = 256;
		rijndael.Key = array4;
		rijndael.IV = new byte[16];
		rijndael.Padding = PaddingMode.None;
		MemoryStream memoryStream = new MemoryStream();
		CryptoStream cryptoStream = new CryptoStream(memoryStream, rijndael.CreateEncryptor(), CryptoStreamMode.Write);
		cryptoStream.Write(this.ᜦ, 0, this.ᜦ.Length);
		cryptoStream.Close();
		memoryStream.Close();
		return memoryStream.ToArray();
	}

	// Token: 0x06005F10 RID: 24336 RVA: 0x004B98D4 File Offset: 0x004B88D4
	private byte[] ᜅ(string A_0)
	{
		switch (0)
		{
		default:
		{
			for (;;)
			{
				IL_002F:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_00D7:
					goto IL_008F;
				case 1:
					goto IL_004F;
				default:
					goto IL_004F;
				}
				int num;
				for (;;)
				{
					IL_0010:
					switch (num)
					{
					case 0:
						if (true)
						{
						}
						if (this.\u1719() > 2)
						{
							num = 4;
							continue;
						}
						goto IL_00E9;
					case 1:
						goto IL_00D7;
					case 2:
						goto IL_00E7;
					case 3:
					{
						int num2;
						if (num2 >= 50)
						{
							num = 5;
							continue;
						}
						byte[] hash = this.ᜑ().Hash;
						this.ᜑ().ComputeHash(hash);
						num2++;
						num = 1;
						continue;
					}
					case 4:
					{
						int num2 = 0;
						num = 2;
						continue;
					}
					case 5:
						goto IL_00AC;
					}
					goto IL_002F;
				}
				IL_00E7:
				goto IL_008F;
				IL_004F:
				if (false)
				{
				}
				byte[] array = this.ᜆ(A_0);
				this.ᜑ().ComputeHash(array);
				num = 0;
				goto IL_0010;
				IL_008F:
				num = 3;
				goto IL_0010;
			}
			IL_00AC:
			IL_00E9:
			byte[] array2 = new byte[this.\u1718()];
			Array.Copy(this.ᜑ().Hash, array2, array2.Length);
			return array2;
		}
		}
	}

	// Token: 0x06005F11 RID: 24337 RVA: 0x004B99EC File Offset: 0x004B89EC
	private void ᜄ(string A_0)
	{
		switch (0)
		{
		default:
		{
			byte[] array4;
			byte[] array5;
			for (;;)
			{
				IL_002F:
				int num;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
				{
					IL_012E:
					if (true)
					{
					}
					byte[] array = new byte[8];
					byte[] array2 = new byte[8];
					byte[] bytes = Encoding.UTF8.GetBytes(A_0);
					Array.Copy(this.ᜧ, 0, array, 0, 8);
					Array.Copy(this.ᜧ, 8, array2, 0, 8);
					byte[] array3 = new byte[bytes.Length + array2.Length];
					Array.Copy(bytes, 0, array3, 0, bytes.Length);
					Array.Copy(array2, 0, array3, bytes.Length, array2.Length);
					array4 = this.ᜪ.ComputeHash(array3);
					array5 = this.ᜣ;
					num = 1;
					break;
				}
				case 1:
					goto IL_004F;
				default:
					goto IL_004F;
				}
				for (;;)
				{
					IL_0010:
					switch (num)
					{
					case 0:
						goto IL_01F7;
					case 1:
						goto IL_0106;
					case 2:
						goto IL_012E;
					case 3:
						if (this.ᜨ != null)
						{
							num = 5;
							continue;
						}
						num = 4;
						continue;
					case 4:
						if (this.ᜧ != null)
						{
							num = 2;
							continue;
						}
						goto IL_01FC;
					case 5:
					{
						byte[] array6 = new byte[8];
						byte[] array7 = new byte[8];
						byte[] bytes2 = Encoding.UTF8.GetBytes(A_0);
						byte[] array8 = new byte[48];
						Array.Copy(this.\u1717, 0, array8, 0, 48);
						Array.Copy(this.ᜨ, 0, array6, 0, 8);
						Array.Copy(this.ᜨ, 8, array7, 0, 8);
						byte[] array3 = new byte[bytes2.Length + array6.Length + array8.Length];
						Array.Copy(bytes2, 0, array3, 0, bytes2.Length);
						Array.Copy(array7, 0, array3, bytes2.Length, array7.Length);
						Array.Copy(array8, 0, array3, bytes2.Length + array6.Length, array8.Length);
						array4 = this.ᜪ.ComputeHash(array3);
						array5 = this.ᜤ;
						num = 0;
						continue;
					}
					}
					goto IL_002F;
				}
				IL_004F:
				if (false)
				{
				}
				array4 = null;
				array5 = null;
				num = 3;
				goto IL_0010;
			}
			IL_0106:
			IL_01F7:
			IL_01FC:
			Rijndael rijndael = Rijndael.Create();
			rijndael.Mode = CipherMode.CBC;
			rijndael.KeySize = 256;
			rijndael.Key = array4;
			rijndael.IV = new byte[16];
			rijndael.Padding = PaddingMode.None;
			MemoryStream memoryStream = new MemoryStream();
			CryptoStream cryptoStream = new CryptoStream(memoryStream, rijndael.CreateDecryptor(), CryptoStreamMode.Write);
			cryptoStream.Write(array5, 0, array5.Length);
			cryptoStream.Close();
			memoryStream.Close();
			this.ᜦ = memoryStream.ToArray();
			return;
		}
		}
	}

	// Token: 0x06005F12 RID: 24338 RVA: 0x004B9C70 File Offset: 0x004B8C70
	private byte[] ᜀ(byte[] A_0, byte A_1)
	{
		int num = 13;
		int num2 = 2;
		byte[] array;
		for (;;)
		{
			int num3;
			int num4;
			switch (num2)
			{
			case 0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_008E;
				default:
					goto IL_00AF;
				}
				break;
			case 1:
				goto IL_0082;
			case 3:
				goto IL_003C;
			case 4:
				if (num3 >= num4)
				{
					goto IL_008E;
				}
				array[num3] = A_0[num3] ^ A_1;
				num3++;
				num2 = 5;
				continue;
			case 5:
				goto IL_0082;
			}
			if (A_0 == null)
			{
				num2 = 3;
				continue;
			}
			array = new byte[A_0.Length];
			num3 = 0;
			num4 = A_0.Length;
			num2 = 1;
			continue;
			IL_0082:
			num2 = 4;
			continue;
			IL_008E:
			num2 = 0;
		}
		IL_003C:
		throw new ArgumentNullException(PdfNamedAction.b("\ue48aﾌ\ue68e\uf690朗ﮔ\uf696\uf598킚\uf89c\ue69e", num));
		IL_00AF:
		if (true)
		{
		}
		if (false)
		{
		}
		return array;
	}

	// Token: 0x06005F13 RID: 24339 RVA: 0x004B9D48 File Offset: 0x004B8D48
	private byte[] ᜀ(string A_0, byte[] A_1)
	{
		int num = 16;
		switch (0)
		{
		default:
		{
			int num2 = 10;
			for (;;)
			{
				List<byte> list;
				byte[] array;
				switch (num2)
				{
				case 0:
					list.Add(byte.MaxValue);
					list.Add(byte.MaxValue);
					list.Add(byte.MaxValue);
					list.Add(byte.MaxValue);
					num2 = 11;
					continue;
				case 1:
					num2 = 2;
					continue;
				case 2:
					if (!this.\u171A())
					{
						num2 = 0;
						continue;
					}
					goto IL_00D3;
				case 3:
					goto IL_007C;
				case 4:
					goto IL_0185;
				case 5:
					if (this.\u1719() > 2)
					{
						num2 = 1;
						continue;
					}
					goto IL_00D3;
				case 6:
					goto IL_01A6;
				case 7:
					goto IL_016F;
				case 8:
				{
					int num3;
					if (num3 >= 50)
					{
						num2 = 6;
						continue;
					}
					byte[] hash = this.ᜑ().Hash;
					this.ᜑ().ComputeHash(hash);
					num3++;
					num2 = 15;
					continue;
				}
				case 9:
					goto IL_00FA;
				case 11:
					goto IL_00D3;
				case 12:
					if (this.ᜑ() == null)
					{
						num2 = 9;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0185;
					default:
						if (false)
						{
						}
						this.ᜑ().ComputeHash(array);
						num2 = 16;
						continue;
					}
					break;
				case 13:
				{
					if (true)
					{
					}
					if (A_1 == null)
					{
						num2 = 7;
						continue;
					}
					byte[] array2 = this.ᜆ(A_0);
					list = new List<byte>();
					list.AddRange(array2);
					list.AddRange(A_1);
					byte[] array3 = new byte[]
					{
						(byte)this.ᜠ,
						(byte)(this.ᜠ >> 8),
						(byte)(this.ᜠ >> 16),
						(byte)(this.ᜠ >> 24)
					};
					list.AddRange(array3);
					list.AddRange(this.\u1716());
					num2 = 5;
					continue;
				}
				case 14:
				{
					int num3 = 0;
					num2 = 4;
					continue;
				}
				case 15:
					goto IL_0185;
				case 16:
					if (this.\u1719() > 2)
					{
						num2 = 14;
						continue;
					}
					goto IL_02C9;
				}
				if (A_0 == null)
				{
					num2 = 3;
					continue;
				}
				num2 = 13;
				continue;
				IL_00D3:
				array = list.ToArray();
				num2 = 12;
				continue;
				IL_0185:
				num2 = 8;
			}
			IL_007C:
			throw new ArgumentNullException(PdfNamedAction.b("\ue78dﺏ\ue291\ue193\ue295좗ﮙ\uef9b\ued9d", num));
			IL_00FA:
			throw new NotSupportedException(PdfNamedAction.b("쪍ﾏ\uf191\ue193ﮕﶗ\uf499\ue89b뺝얟첡잣풥톧\udaa9\ud8ab잭\udfaf\udcb1钳\udfb5쮷骹튻톽뒿\ue2c1ꗃ\uaac5\ua4c7ꗉ믋ꯍ듏\uf2d1뷓룕\uf8d7鳙闛軝돟싡解觥賧迩싫", num));
			IL_016F:
			throw new ArgumentNullException(PdfNamedAction.b("\ue18d\ue78fﲑ\uf193\ue495좗ﮙ\uef9b\ued9d", num));
			IL_01A6:
			IL_02C9:
			this.ᜆ(new byte[this.\u1718()]);
			Array.Copy(this.ᜑ().Hash, this.\u171D(), this.\u171D().Length);
			return this.\u171D();
		}
		}
	}

	// Token: 0x06005F14 RID: 24340 RVA: 0x004BA054 File Offset: 0x004B9054
	private void ᜈ()
	{
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		this.ᜦ = new byte[32];
		this.ᜩ.NextBytes(this.ᜦ);
	}

	// Token: 0x06005F15 RID: 24341 RVA: 0x004BA0B0 File Offset: 0x004B90B0
	private byte[] ᜇ()
	{
		byte[] array;
		for (;;)
		{
			array = null;
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_003F;
					default:
						goto IL_0075;
					}
					break;
				case 1:
					array = this.ᜃ();
					num = 0;
					continue;
				case 2:
					if (this.\u1719() == 2)
					{
						num = 1;
						continue;
					}
					goto IL_003F;
				case 3:
					goto IL_004E;
				}
				break;
				IL_003F:
				array = this.ᜂ();
				num = 3;
			}
		}
		IL_004E:
		goto IL_007D;
		IL_0075:
		if (false)
		{
		}
		IL_007D:
		if (true)
		{
		}
		return array;
	}

	// Token: 0x06005F16 RID: 24342 RVA: 0x004BA144 File Offset: 0x004B9144
	private byte[] ᜆ()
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
		byte[] array = new byte[8];
		byte[] array2 = new byte[8];
		this.ᜧ = new byte[16];
		this.ᜩ.NextBytes(this.ᜧ);
		byte[] bytes = Encoding.UTF8.GetBytes(this.\u1715);
		Array.Copy(this.ᜧ, 0, array, 0, 8);
		Array.Copy(this.ᜧ, 8, array2, 0, 8);
		byte[] array3 = new byte[this.\u171B().Length + array.Length];
		Array.Copy(bytes, 0, array3, 0, bytes.Length);
		Array.Copy(array, 0, array3, this.\u171B().Length, array.Length);
		byte[] array4 = this.ᜪ.ComputeHash(array3);
		byte[] array5 = new byte[array4.Length + array.Length + array2.Length];
		Array.Copy(array4, 0, array5, 0, array4.Length);
		Array.Copy(array, 0, array5, array4.Length, array.Length);
		Array.Copy(array2, 0, array5, array4.Length + array.Length, array2.Length);
		return array5;
	}

	// Token: 0x06005F17 RID: 24343 RVA: 0x004BA268 File Offset: 0x004B9268
	private byte[] ᜅ()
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
		byte[] array = new byte[8];
		byte[] array2 = new byte[8];
		byte[] bytes = Encoding.UTF8.GetBytes(this.\u1715);
		Array.Copy(this.ᜧ, 0, array, 0, 8);
		Array.Copy(this.ᜧ, 8, array2, 0, 8);
		byte[] array3 = new byte[bytes.Length + array2.Length];
		Array.Copy(bytes, 0, array3, 0, bytes.Length);
		Array.Copy(array2, 0, array3, bytes.Length, array2.Length);
		byte[] array4 = this.ᜪ.ComputeHash(array3);
		Rijndael rijndael = Rijndael.Create();
		rijndael.Mode = CipherMode.CBC;
		rijndael.KeySize = 256;
		rijndael.Key = array4;
		rijndael.IV = new byte[16];
		rijndael.Padding = PaddingMode.None;
		MemoryStream memoryStream = new MemoryStream();
		CryptoStream cryptoStream = new CryptoStream(memoryStream, rijndael.CreateEncryptor(), CryptoStreamMode.Write);
		cryptoStream.Write(this.ᜦ, 0, this.ᜦ.Length);
		cryptoStream.Close();
		memoryStream.Close();
		return memoryStream.ToArray();
	}

	// Token: 0x06005F18 RID: 24344 RVA: 0x004BA394 File Offset: 0x004B9394
	private byte[] ᜄ()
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
		byte[] array = new byte[16];
		byte[] array2 = new byte[]
		{
			(byte)this.ᜠ,
			(byte)(this.ᜠ >> 8),
			(byte)(this.ᜠ >> 16),
			(byte)(this.ᜠ >> 24)
		};
		Array.Copy(array2, 0, array, 0, array2.Length);
		int num = array2.Length;
		array[num++] = byte.MaxValue;
		array[num++] = byte.MaxValue;
		array[num++] = byte.MaxValue;
		array[num++] = byte.MaxValue;
		array[num++] = 70;
		array[num++] = 97;
		array[num++] = 100;
		array[num++] = 98;
		array[num++] = 98;
		array[num++] = 98;
		array[num++] = 98;
		array[num++] = 98;
		Rijndael rijndael = Rijndael.Create();
		rijndael.Mode = CipherMode.ECB;
		rijndael.KeySize = 256;
		rijndael.Key = this.ᜦ;
		rijndael.IV = new byte[16];
		rijndael.Padding = PaddingMode.None;
		MemoryStream memoryStream = new MemoryStream();
		CryptoStream cryptoStream = new CryptoStream(memoryStream, rijndael.CreateEncryptor(), CryptoStreamMode.Write);
		cryptoStream.Write(array, 0, array.Length);
		cryptoStream.Close();
		memoryStream.Close();
		return memoryStream.ToArray();
	}

	// Token: 0x06005F19 RID: 24345 RVA: 0x004BA510 File Offset: 0x004B9510
	private byte[] ᜃ()
	{
		int num = 14;
		for (;;)
		{
			if (true)
			{
			}
			if (this.\u171D() == null)
			{
				break;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_004F;
			}
		}
		throw new ArgumentNullException(PdfNamedAction.b("즋\ue08d\uf38f\ue091\ued93\ue695\uec97\uf399\uf39b\uf09d\ueb9f잡\udda3", num));
		IL_004F:
		if (false)
		{
		}
		byte[] array = this.ᜆ(string.Empty);
		return this.ᜃ(array, this.\u171D());
	}

	// Token: 0x06005F1A RID: 24346 RVA: 0x004BA590 File Offset: 0x004B9590
	private byte[] ᜂ()
	{
		int num = 0;
		switch (0)
		{
		default:
		{
			int num2 = 0;
			byte[] array2;
			for (;;)
			{
				switch (num2)
				{
				case 1:
					goto IL_013F;
				case 2:
					goto IL_0168;
				case 3:
				{
					byte b;
					if (b >= 20)
					{
						if (true)
						{
						}
						num2 = 2;
						continue;
					}
					byte[] array = this.ᜀ(this.\u171D(), b);
					array2 = this.ᜁ(array2, array, array.Length);
					b += 1;
					num2 = 1;
					continue;
				}
				case 4:
					goto IL_013F;
				case 5:
					goto IL_005C;
				}
				if (this.\u171D() == null)
				{
					num2 = 5;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
				{
					if (false)
					{
					}
					List<byte> list = new List<byte>();
					byte[] array3 = this.ᜆ(string.Empty);
					list.AddRange(array3);
					list.AddRange(this.\u1716());
					byte[] array4 = list.ToArray();
					byte[] array5 = this.ᜑ().ComputeHash(array4);
					byte[] array6 = new byte[16];
					Array.Copy(array5, 0, array6, 0, array6.Length);
					array2 = this.ᜃ(array6, this.\u171D());
					byte[] array = this.\u171D();
					byte b = 1;
					num2 = 4;
					continue;
				}
				}
				IL_013F:
				num2 = 3;
			}
			IL_005C:
			throw new ArgumentNullException(PdfNamedAction.b("㭽\uee7f\ue181\uf683ﾅ\uf887ﺉ\ue58b\ue18dﺏ\ud991\uf193\uef95", num));
			IL_0168:
			return this.ᜄ(array2);
		}
		}
	}

	// Token: 0x06005F1B RID: 24347 RVA: 0x004BA714 File Offset: 0x004B9714
	private void ᜁ()
	{
		int num = 14;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 4;
				continue;
			case 1:
				goto IL_00C9;
			case 3:
				this.\u1717 = this.ᜆ();
				this.\u1716 = this.ᜊ();
				this.ᜈ();
				this.ᜣ = this.ᜅ();
				this.ᜤ = this.ᜉ();
				this.ᜥ = this.ᜄ();
				num2 = 6;
				continue;
			case 4:
				if (this.ᜏ() == PdfEncryptionKeySize.Key256Bit)
				{
					num2 = 3;
					continue;
				}
				num2 = 5;
				continue;
			case 5:
				if (this.ᜑ() == null)
				{
					num2 = 1;
					continue;
				}
				this.\u1716 = this.ᜋ();
				this.\u1718 = this.ᜀ(this.\u171B(), this.\u1716);
				this.\u1717 = this.ᜇ();
				num2 = 8;
				continue;
			case 6:
				goto IL_00F9;
			case 7:
				goto IL_010B;
			case 8:
				goto IL_00A9;
			}
			if (this.ᜐ)
			{
				return;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				num2 = 0;
				continue;
			}
			IL_00F9:
			this.ᜐ = true;
			num2 = 7;
			continue;
			IL_00A9:
			goto IL_00F9;
		}
		IL_00C9:
		throw new NotSupportedException(PdfNamedAction.b("좋\ue18d\uf38f\ue791煉\uf395\uf697\uee99벛ﮝ캟송횣\udfa5\ud8a7\udea9얫솭\udeaf銱\uddb3억颷풹펻쪽\ue0bfꏁ\ua8c3\uaac5Ꟈ뷉꧋\uaacd\uf0cf믑뫓\uf6d5黗鏙賛距샟迡诣若跧쓩", num));
		IL_010B:
		if (true)
		{
		}
	}

	// Token: 0x06005F1C RID: 24348 RVA: 0x004BA89C File Offset: 0x004B989C
	private byte[] ᜁ(byte[] A_0)
	{
		int num = 2;
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			int num2 = 1;
			byte[] array;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					int num3;
					if (num3 > 16)
					{
						num2 = 4;
						continue;
					}
					return array;
				}
				case 2:
					goto IL_007D;
				case 3:
					goto IL_0051;
				case 4:
				{
					int num4 = Math.Min(this.\u1718() + 5, 16);
					array = new byte[num4];
					byte[] array2;
					Array.Copy(array2, 0, array, 0, num4);
					num2 = 2;
					continue;
				}
				}
				if (A_0 == null)
				{
					num2 = 3;
				}
				else
				{
					int num3 = A_0.Length;
					byte[] array2 = this.ᜑ().ComputeHash(A_0);
					array = array2;
					num2 = 0;
				}
			}
			IL_0051:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_007D:
				break;
			default:
				if (false)
				{
				}
				throw new ArgumentNullException(PdfNamedAction.b("\uef7f\uf081\ued83\ue185\ue187\ue489\ued8b\ue28d\udb8f\uf791\ued93", num));
			}
			return array;
		}
		}
	}

	// Token: 0x06005F1D RID: 24349 RVA: 0x004BA990 File Offset: 0x004B9990
	private bool ᜃ(string A_0)
	{
		int num = 2;
		bool flag;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_005B;
			case 1:
			{
				byte[] array;
				flag = this.ᜀ(array, this.\u1717);
				num = 0;
				continue;
			}
			case 3:
			{
				if (this.\u1719() == 2)
				{
					num = 1;
					continue;
				}
				byte[] array;
				flag = this.ᜀ(array, this.\u1717, 16);
				num = 4;
				continue;
			}
			case 4:
				return flag;
			case 5:
				goto IL_0043;
			}
			if (this.\u1719 == PdfEncryptionKeySize.Key256Bit)
			{
				num = 5;
			}
			else
			{
				this.\u1718 = this.ᜀ(A_0, this.\u1716);
				byte[] array = this.ᜇ();
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00BF;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					num = 3;
					break;
				}
			}
		}
		IL_0043:
		goto IL_00BF;
		IL_005B:
		return flag;
		IL_00BF:
		return this.ᜂ(A_0);
	}

	// Token: 0x06005F1E RID: 24350 RVA: 0x004BAA84 File Offset: 0x004B9A84
	private bool ᜂ(string A_0)
	{
		switch (0)
		{
		default:
		{
			bool flag;
			for (;;)
			{
				int num;
				byte[] array3;
				byte[] array5;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_015E:
					flag = true;
					num = 7;
					break;
				default:
				{
					if (false)
					{
					}
					byte[] array = new byte[8];
					byte[] array2 = new byte[8];
					array3 = new byte[32];
					this.ᜧ = new byte[16];
					byte[] bytes = Encoding.UTF8.GetBytes(A_0);
					Array.Copy(this.\u1717, 0, array3, 0, array3.Length);
					Array.Copy(this.\u1717, 0, this.ᜧ, 0, 16);
					Array.Copy(this.ᜧ, 0, array, 0, array.Length);
					Array.Copy(this.ᜧ, array.Length, array2, 0, array2.Length);
					byte[] array4 = new byte[bytes.Length + array.Length];
					Array.Copy(bytes, 0, array4, 0, bytes.Length);
					Array.Copy(array, 0, array4, bytes.Length, array.Length);
					array5 = this.ᜪ.ComputeHash(array4);
					flag = false;
					num = 4;
					break;
				}
				}
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0160;
					case 1:
					{
						int num2;
						if (num2 == array5.Length)
						{
							num = 8;
							continue;
						}
						goto IL_01F2;
					}
					case 2:
						goto IL_013B;
					case 3:
					{
						int num2;
						if (num2 < array5.Length)
						{
							num = 5;
							continue;
						}
						goto IL_013B;
					}
					case 4:
						if (array5.Length == array3.Length)
						{
							num = 9;
							continue;
						}
						goto IL_01F2;
					case 5:
						num = 6;
						continue;
					case 6:
					{
						int num2;
						if (array5[num2] != array3[num2])
						{
							num = 2;
							continue;
						}
						if (true)
						{
						}
						num2++;
						num = 10;
						continue;
					}
					case 7:
						goto IL_01A2;
					case 8:
						goto IL_015E;
					case 9:
					{
						int num2 = 0;
						num = 0;
						continue;
					}
					case 10:
						goto IL_0160;
					}
					break;
					IL_013B:
					num = 1;
					continue;
					IL_0160:
					num = 3;
				}
			}
			IL_01A2:
			IL_01F2:
			this.ᜄ(A_0);
			return flag;
		}
		}
	}

	// Token: 0x06005F1F RID: 24351 RVA: 0x004BAC8C File Offset: 0x004B9C8C
	private bool ᜁ(string A_0)
	{
		switch (0)
		{
		default:
		{
			int num = 6;
			string text;
			for (;;)
			{
				byte[] array2;
				switch (num)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01B1;
					default:
						if (false)
						{
						}
						if (this.ᜃ(text))
						{
							num = 8;
							continue;
						}
						return false;
					}
					break;
				case 1:
					goto IL_007D;
				case 2:
				{
					int num2;
					if (num2 >= 20)
					{
						num = 5;
						continue;
					}
					byte[] array = this.ᜀ(this.\u1718, (byte)(20 - num2 - 1));
					array2 = this.ᜃ(array2, array);
					num2++;
					num = 11;
					continue;
				}
				case 3:
					goto IL_01B1;
				case 4:
				{
					array2 = this.\u1716;
					int num2 = 0;
					num = 1;
					continue;
				}
				case 5:
					goto IL_00ED;
				case 7:
					goto IL_00ED;
				case 8:
					goto IL_013C;
				case 9:
					goto IL_0078;
				case 10:
					if (this.\u1719() > 2)
					{
						num = 4;
						continue;
					}
					goto IL_00ED;
				case 11:
					goto IL_007D;
				case 12:
					if (this.\u1719() == 2)
					{
						num = 3;
						continue;
					}
					num = 10;
					continue;
				}
				if (true)
				{
				}
				if (this.\u1719 == PdfEncryptionKeySize.Key256Bit)
				{
					num = 9;
					continue;
				}
				this.\u1718 = this.ᜅ(A_0);
				array2 = this.\u1716;
				num = 12;
				continue;
				IL_007D:
				num = 2;
				continue;
				IL_00ED:
				this.\u1718 = null;
				text = this.ᜀ(array2);
				num = 0;
				continue;
				IL_01B1:
				array2 = this.ᜃ(array2, this.\u1718);
				num = 7;
			}
			IL_0078:
			return this.ᜀ(A_0);
			IL_013C:
			this.\u1715 = text;
			this.\u1714 = A_0;
			return true;
		}
		}
	}

	// Token: 0x06005F20 RID: 24352 RVA: 0x004BAE6C File Offset: 0x004B9E6C
	private bool ᜀ(string A_0)
	{
		switch (0)
		{
		default:
		{
			bool flag;
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_01D7;
				default:
				{
					if (false)
					{
					}
					byte[] array = new byte[8];
					byte[] array2 = new byte[8];
					byte[] array3 = new byte[32];
					this.ᜨ = new byte[16];
					byte[] array4 = new byte[48];
					Array.Copy(this.\u1717, 0, array4, 0, 48);
					byte[] bytes = Encoding.UTF8.GetBytes(A_0);
					Array.Copy(this.\u1716, 0, array3, 0, array3.Length);
					Array.Copy(this.\u1716, 32, this.ᜨ, 0, 16);
					Array.Copy(this.ᜨ, 0, array, 0, array.Length);
					Array.Copy(this.ᜨ, array.Length, array2, 0, array2.Length);
					byte[] array5 = new byte[bytes.Length + array.Length + array4.Length];
					Array.Copy(bytes, 0, array5, 0, bytes.Length);
					Array.Copy(array, 0, array5, bytes.Length, array.Length);
					Array.Copy(array4, 0, array5, bytes.Length + array.Length, array4.Length);
					byte[] array6 = this.ᜪ.ComputeHash(array5);
					flag = false;
					int num = 2;
					for (;;)
					{
						switch (num)
						{
						case 0:
						{
							int num2;
							if (array6[num2] != array3[num2])
							{
								num = 7;
								continue;
							}
							num2++;
							num = 3;
							continue;
						}
						case 1:
							num = 0;
							continue;
						case 2:
							if (array6.Length == array3.Length)
							{
								num = 4;
								continue;
							}
							goto IL_0227;
						case 3:
							goto IL_0195;
						case 4:
						{
							int num2 = 0;
							num = 8;
							continue;
						}
						case 5:
						{
							int num2;
							if (num2 == array6.Length)
							{
								num = 9;
								continue;
							}
							goto IL_0227;
						}
						case 6:
							goto IL_01D7;
						case 7:
							goto IL_0170;
						case 8:
							goto IL_0195;
						case 9:
							flag = true;
							num = 6;
							continue;
						case 10:
						{
							int num2;
							if (num2 < array6.Length)
							{
								num = 1;
								continue;
							}
							goto IL_0170;
						}
						}
						break;
						IL_0170:
						num = 5;
						continue;
						IL_0195:
						num = 10;
					}
					break;
				}
				}
			}
			IL_01D7:
			if (true)
			{
			}
			IL_0227:
			this.ᜄ(A_0);
			return flag;
		}
		}
	}

	// Token: 0x06005F21 RID: 24353 RVA: 0x004BB0AC File Offset: 0x004BA0AC
	private string ᜀ(byte[] A_0)
	{
		int num;
		for (;;)
		{
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				num = A_0.Length;
				num2 = 0;
				break;
			}
			int num3 = 0;
			for (;;)
			{
				switch (num3)
				{
				case 0:
					goto IL_00BD;
				case 1:
					if (num2 < num - 1)
					{
						num3 = 5;
						continue;
					}
					goto IL_0060;
				case 2:
					if (num2 >= num)
					{
						num3 = 4;
						continue;
					}
					num3 = 3;
					continue;
				case 3:
					if (A_0[num2] == spr\u23B8.\u171D[0])
					{
						num3 = 9;
						continue;
					}
					goto IL_0060;
				case 4:
					goto IL_00D7;
				case 5:
					num3 = 7;
					continue;
				case 6:
					goto IL_0114;
				case 7:
					if (true)
					{
					}
					if (A_0[num2 + 1] == spr\u23B8.\u171D[1])
					{
						num3 = 10;
						continue;
					}
					goto IL_0060;
				case 8:
					goto IL_00BD;
				case 9:
					num3 = 1;
					continue;
				case 10:
					num = num2;
					num3 = 6;
					continue;
				}
				break;
				IL_0060:
				num2++;
				num3 = 8;
				continue;
				IL_00BD:
				num3 = 2;
			}
		}
		IL_00D7:
		IL_0114:
		return sprᡧ.ᜀ(A_0, num);
	}

	// Token: 0x06005F22 RID: 24354 RVA: 0x004BB1D8 File Offset: 0x004BA1D8
	private bool ᜀ(byte[] A_0, byte[] A_1)
	{
		bool flag;
		for (;;)
		{
			if (true)
			{
			}
			flag = true;
			int num = 10;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return flag;
				case 1:
					flag = false;
					num = 7;
					continue;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return flag;
					default:
						if (false)
						{
						}
						flag = false;
						num = 5;
						continue;
					}
					break;
				case 3:
					goto IL_00E3;
				case 4:
					goto IL_00E3;
				case 5:
					return flag;
				case 6:
					return flag;
				case 7:
					return flag;
				case 8:
				{
					if (A_0.Length != A_1.Length)
					{
						num = 2;
						continue;
					}
					int num2 = 0;
					int num3 = A_0.Length;
					num = 4;
					continue;
				}
				case 9:
					num = 12;
					continue;
				case 10:
					if (A_0 != null)
					{
						num = 9;
						continue;
					}
					goto IL_0082;
				case 11:
					goto IL_0082;
				case 12:
					if (A_1 == null)
					{
						num = 11;
						continue;
					}
					num = 8;
					continue;
				case 13:
				{
					int num2;
					if (A_0[num2] != A_1[num2])
					{
						num = 1;
						continue;
					}
					num2++;
					num = 3;
					continue;
				}
				case 14:
				{
					int num2;
					int num3;
					if (num2 >= num3)
					{
						num = 6;
						continue;
					}
					num = 13;
					continue;
				}
				}
				break;
				IL_0082:
				flag = A_0 == A_1;
				num = 0;
				continue;
				IL_00E3:
				num = 14;
			}
		}
		return flag;
	}

	// Token: 0x06005F23 RID: 24355 RVA: 0x004BB340 File Offset: 0x004BA340
	private bool ᜀ(byte[] A_0, byte[] A_1, int A_2)
	{
		int num = 5;
		bool flag;
		for (;;)
		{
			flag = true;
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num2 = 11;
					continue;
				case 1:
				{
					if (A_0.Length != A_1.Length)
					{
						num2 = 16;
						continue;
					}
					int num3 = 0;
					num2 = 10;
					continue;
				}
				case 2:
					num2 = 13;
					continue;
				case 3:
					if (A_0 != null)
					{
						num2 = 2;
						continue;
					}
					goto IL_00E5;
				case 4:
					goto IL_00F5;
				case 5:
					goto IL_0109;
				case 6:
					goto IL_0126;
				case 7:
					goto IL_00AE;
				case 8:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00A3;
					default:
						if (false)
						{
						}
						goto IL_00E5;
					}
					break;
				case 9:
				{
					int num3;
					if (num3 >= A_2)
					{
						num2 = 6;
						continue;
					}
					num2 = 17;
					continue;
				}
				case 10:
					goto IL_0109;
				case 11:
					if (A_1.Length < A_2)
					{
						num2 = 14;
						continue;
					}
					num2 = 1;
					continue;
				case 12:
					if (true)
					{
					}
					flag = false;
					num2 = 18;
					continue;
				case 13:
					if (A_1 == null)
					{
						num2 = 8;
						continue;
					}
					num2 = 15;
					continue;
				case 14:
					goto IL_01D5;
				case 15:
					if (A_0.Length >= A_2)
					{
						num2 = 0;
						continue;
					}
					goto IL_012B;
				case 16:
					flag = false;
					goto IL_00A3;
				case 17:
				{
					int num3;
					if (A_0[num3] != A_1[num3])
					{
						num2 = 12;
						continue;
					}
					num3++;
					num2 = 5;
					continue;
				}
				case 18:
					goto IL_0191;
				}
				break;
				IL_00A3:
				num2 = 7;
				continue;
				IL_00E5:
				flag = A_0 == A_1;
				num2 = 4;
				continue;
				IL_0109:
				num2 = 9;
			}
		}
		IL_00AE:
		IL_00F5:
		IL_0126:
		return flag;
		IL_012B:
		throw new ArgumentException(PdfNamedAction.b("킂\uec84ﶆ\uec88ꮊ\ue28c\ue98e놐ﲒﮔ\uf296릘\uf49aﮜ뾞햠쮢삤螦좨\ud9aa\udfac캮좰삲閴횶쮸\udeba鶼펾꓀냂뛄\ue7c6뷈ꏊ\ua8ccꇎ\uf1d0ꇒ냔ꛖ곘닚껜ꯞ蓠蟢엤铦胨釪裬쇮", num));
		IL_0191:
		return flag;
		IL_01D5:
		goto IL_012B;
	}

	// Token: 0x06005F24 RID: 24356 RVA: 0x004BB528 File Offset: 0x004BA528
	private spr\u1C3E ᜀ()
	{
		int num = 16;
		spr\u1C3E spr_u1C3E;
		for (;;)
		{
			spr_u1C3E = new spr\u1C3E();
			spr\u1C3E spr_u1C3E2 = new spr\u1C3E();
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return spr_u1C3E;
				case 1:
					if (!spr_u1C3E.ᜁ(new spr\u2017(PdfNamedAction.b("\udd8d\ue48f\uf691힓킕", num))))
					{
						num2 = 15;
						continue;
					}
					return spr_u1C3E;
				case 2:
					if (!spr_u1C3E2.ᜁ(new spr\u2017(PdfNamedAction.b("춍횏\udf91", num))))
					{
						num2 = 16;
						continue;
					}
					goto IL_02B4;
				case 3:
					if (this.ᜏ() == PdfEncryptionKeySize.Key256Bit)
					{
						num2 = 12;
						continue;
					}
					spr_u1C3E2.ᜀ(new spr\u2017(PdfNamedAction.b("슍\uf58fﲑ\uf393\ue295\uf097", num)), new spr\u22BC(128));
					num2 = 9;
					continue;
				case 4:
					if (this.ᜏ() == PdfEncryptionKeySize.Key256Bit)
					{
						num2 = 17;
						continue;
					}
					if (true)
					{
					}
					spr_u1C3E2.ᜀ(new spr\u2017(PdfNamedAction.b("춍횏\udf91", num)), new spr\u2017(PdfNamedAction.b("쾍햏솑슓꒕", num)));
					num2 = 14;
					continue;
				case 5:
					spr_u1C3E2.ᜀ(new spr\u2017(PdfNamedAction.b("쾍\ue58f\ue691ﲓ펕\uee97ﾙ\uf29b\uea9d", num)), new spr\u2017(PdfNamedAction.b("쪍ﾏ\uf191\udb93\ue695ﶗ\uf499", num)));
					num2 = 13;
					continue;
				case 6:
					goto IL_00C6;
				case 7:
					goto IL_02B4;
				case 8:
					if (!spr_u1C3E2.ᜁ(new spr\u2017(PdfNamedAction.b("슍\uf58fﲑ\uf393\ue295\uf097", num))))
					{
						num2 = 11;
						continue;
					}
					goto IL_013A;
				case 9:
					goto IL_013A;
				case 10:
					if (!spr_u1C3E2.ᜁ(new spr\u2017(PdfNamedAction.b("쾍\ue58f\ue691ﲓ펕\uee97ﾙ\uf29b\uea9d", num))))
					{
						num2 = 5;
						continue;
					}
					goto IL_00C8;
				case 11:
					num2 = 3;
					continue;
				case 12:
					spr_u1C3E2.ᜀ(new spr\u2017(PdfNamedAction.b("슍\uf58fﲑ\uf393\ue295\uf097", num)), new spr\u22BC(32));
					num2 = 6;
					continue;
				case 13:
					goto IL_00C8;
				case 14:
					goto IL_02B4;
				case 15:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00C6;
					default:
						if (false)
						{
						}
						spr_u1C3E.ᜀ(new spr\u2017(PdfNamedAction.b("\udd8d\ue48f\uf691힓킕", num)), spr_u1C3E2);
						num2 = 0;
						continue;
					}
					break;
				case 16:
					num2 = 4;
					continue;
				case 17:
					spr_u1C3E2.ᜀ(new spr\u2017(PdfNamedAction.b("춍횏\udf91", num)), new spr\u2017(PdfNamedAction.b("쾍햏솑슓ꖕ", num)));
					num2 = 7;
					continue;
				}
				break;
				IL_00C8:
				num2 = 8;
				continue;
				IL_013A:
				num2 = 1;
				continue;
				IL_00C6:
				goto IL_013A;
				IL_02B4:
				num2 = 10;
			}
		}
		return spr_u1C3E;
	}

	// Token: 0x06005F25 RID: 24357 RVA: 0x004BB830 File Offset: 0x004BA830
	// Note: this type is marked as 'beforefieldinit'.
	static spr\u23B8()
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
		spr\u23B8.\u171E = new object();
		spr\u23B8.ᜡ = new byte[] { 115, 65, 108, 84 };
	}

	// Token: 0x040040EC RID: 16620
	private const int ᜀ = 5;

	// Token: 0x040040ED RID: 16621
	private const int ᜁ = 5;

	// Token: 0x040040EE RID: 16622
	private const int ᜂ = 16;

	// Token: 0x040040EF RID: 16623
	private const int ᜃ = 32;

	// Token: 0x040040F0 RID: 16624
	private const int ᜄ = 2;

	// Token: 0x040040F1 RID: 16625
	private const int ᜅ = 3;

	// Token: 0x040040F2 RID: 16626
	private const int ᜆ = 256;

	// Token: 0x040040F3 RID: 16627
	private const int ᜇ = 16;

	// Token: 0x040040F4 RID: 16628
	private const int ᜈ = 32;

	// Token: 0x040040F5 RID: 16629
	private const int ᜉ = 50;

	// Token: 0x040040F6 RID: 16630
	private const int ᜊ = 20;

	// Token: 0x040040F7 RID: 16631
	private const byte ᜋ = 255;

	// Token: 0x040040F8 RID: 16632
	internal const byte ᜌ = 8;

	// Token: 0x040040F9 RID: 16633
	private const int ᜍ = -3904;

	// Token: 0x040040FA RID: 16634
	private const int ᜎ = -4;

	// Token: 0x040040FB RID: 16635
	private const int ᜏ = 4095;

	// Token: 0x040040FC RID: 16636
	private bool ᜐ;

	// Token: 0x040040FD RID: 16637
	private MD5CryptoServiceProvider ᜑ;

	// Token: 0x040040FE RID: 16638
	private byte[] \u1712;

	// Token: 0x040040FF RID: 16639
	private byte[] \u1713;

	// Token: 0x04004100 RID: 16640
	private string \u1714 = string.Empty;

	// Token: 0x04004101 RID: 16641
	private string \u1715 = string.Empty;

	// Token: 0x04004102 RID: 16642
	private byte[] \u1716;

	// Token: 0x04004103 RID: 16643
	private byte[] \u1717;

	// Token: 0x04004104 RID: 16644
	private byte[] \u1718;

	// Token: 0x04004105 RID: 16645
	private PdfEncryptionKeySize \u1719 = PdfEncryptionKeySize.Key128Bit;

	// Token: 0x04004106 RID: 16646
	private PdfPermissionsFlags \u171A;

	// Token: 0x04004107 RID: 16647
	private int \u171B;

	// Token: 0x04004108 RID: 16648
	private bool \u171C;

	// Token: 0x04004109 RID: 16649
	private static byte[] \u171D;

	// Token: 0x0400410A RID: 16650
	private static object \u171E;

	// Token: 0x0400410B RID: 16651
	private bool ᜟ;

	// Token: 0x0400410C RID: 16652
	private int ᜠ;

	// Token: 0x0400410D RID: 16653
	private static readonly byte[] ᜡ;

	// Token: 0x0400410E RID: 16654
	private PdfEncryptionAlgorithm ᜢ = PdfEncryptionAlgorithm.RC4;

	// Token: 0x0400410F RID: 16655
	private byte[] ᜣ;

	// Token: 0x04004110 RID: 16656
	private byte[] ᜤ;

	// Token: 0x04004111 RID: 16657
	private byte[] ᜥ;

	// Token: 0x04004112 RID: 16658
	private byte[] ᜦ;

	// Token: 0x04004113 RID: 16659
	private byte[] ᜧ;

	// Token: 0x04004114 RID: 16660
	private byte[] ᜨ;

	// Token: 0x04004115 RID: 16661
	private Random ᜩ = new Random();

	// Token: 0x04004116 RID: 16662
	private SHA256Managed ᜪ = new SHA256Managed();

	// Token: 0x04004117 RID: 16663
	private bool ᜫ = true;

	// Token: 0x04004118 RID: 16664
	private int ᜬ;

	// Token: 0x04004119 RID: 16665
	private int ᜭ;
}
