using System;

// Token: 0x02000588 RID: 1416
internal class sprẉ : spr᪖
{
	// Token: 0x06002784 RID: 10116 RVA: 0x001E3C58 File Offset: 0x001E2C58
	public sprẉ(string A_0)
	{
		this.ᜀ = A_0;
	}

	// Token: 0x06002785 RID: 10117 RVA: 0x001E3C74 File Offset: 0x001E2C74
	public string ᜀ(string A_0)
	{
		string text;
		for (;;)
		{
			text = A_0;
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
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
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (A_0.StartsWith(this.ᜀ))
					{
						num = 4;
						continue;
					}
					return text;
				case 1:
					num = 0;
					continue;
				case 2:
					return text;
				case 3:
					if (this.ᜀ != null)
					{
						num = 1;
						continue;
					}
					return text;
				case 4:
					text = A_0.Remove(0, this.ᜀ.Length);
					num = 2;
					continue;
				}
				break;
			}
		}
		return text;
	}

	// Token: 0x04001FB6 RID: 8118
	private string ᜀ;
}
