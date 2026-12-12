using System;
using Spire.Pdf.General.Paper.Drawing.Images;

// Token: 0x020004F9 RID: 1273
internal class spr\u2010
{
	// Token: 0x06002201 RID: 8705 RVA: 0x001A22E0 File Offset: 0x001A12E0
	public spr\u2010()
		: this(ImageColorModeCore.None, 0.5f, 0.5f)
	{
	}

	// Token: 0x06002202 RID: 8706 RVA: 0x001A2300 File Offset: 0x001A1300
	public spr\u2010(ImageColorModeCore A_0, float A_1, float A_2)
	{
		this.ᜁ = A_0;
		this.ᜀ = ((A_1 > 1f) ? 1f : ((A_1 < 0f) ? 0f : A_1));
		this.ᜂ = ((A_2 > 1f) ? 1f : ((A_2 < 0f) ? 0f : A_2));
	}

	// Token: 0x06002203 RID: 8707 RVA: 0x001A2370 File Offset: 0x001A1370
	public ImageColorModeCore ᜂ()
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
		return this.ᜁ;
	}

	// Token: 0x06002204 RID: 8708 RVA: 0x001A23B4 File Offset: 0x001A13B4
	public float ᜁ()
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

	// Token: 0x06002205 RID: 8709 RVA: 0x001A23F8 File Offset: 0x001A13F8
	public float ᜃ()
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
		return this.ᜂ;
	}

	// Token: 0x06002206 RID: 8710 RVA: 0x001A243C File Offset: 0x001A143C
	public bool ᜀ()
	{
		int num = 3;
		for (;;)
		{
			switch (num)
			{
			case 0:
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
				break;
			case 1:
				goto IL_0091;
			case 2:
				if (spr\u2010.ᜀ(this.ᜁ()))
				{
					if (true)
					{
					}
					num = 1;
					continue;
				}
				return false;
			}
			if (!spr\u2010.ᜀ(this.ᜂ()))
			{
				return false;
			}
			num = 0;
		}
		IL_0091:
		return spr\u2010.ᜁ(this.ᜃ());
	}

	// Token: 0x06002207 RID: 8711 RVA: 0x001A24E0 File Offset: 0x001A14E0
	public static bool ᜀ(ImageColorModeCore A_0)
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
		return A_0 == ImageColorModeCore.None;
	}

	// Token: 0x06002208 RID: 8712 RVA: 0x001A2520 File Offset: 0x001A1520
	public static bool ᜁ(float A_0)
	{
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
					break;
				default:
					if (false)
					{
					}
					num = 1;
					continue;
				}
				break;
			case 1:
				if (A_0 < 0.51f)
				{
					num = 3;
					continue;
				}
				return false;
			case 3:
				return true;
			}
			if (A_0 <= 0.49f)
			{
				return false;
			}
			if (true)
			{
			}
			num = 0;
		}
		return true;
	}

	// Token: 0x06002209 RID: 8713 RVA: 0x001A25AC File Offset: 0x001A15AC
	public static bool ᜀ(float A_0)
	{
		int num = 3;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (A_0 < 0.51f)
				{
					num = 1;
					continue;
				}
				return false;
			case 1:
				return true;
			case 2:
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
				break;
			}
			if (true)
			{
			}
			if (A_0 <= 0.49f)
			{
				return false;
			}
			num = 2;
		}
		return true;
	}

	// Token: 0x04001D03 RID: 7427
	private readonly float ᜀ;

	// Token: 0x04001D04 RID: 7428
	private readonly ImageColorModeCore ᜁ;

	// Token: 0x04001D05 RID: 7429
	private readonly float ᜂ;
}
