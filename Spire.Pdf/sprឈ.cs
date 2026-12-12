using System;
using System.Text;

// Token: 0x0200089C RID: 2204
internal class sprឈ
{
	// Token: 0x060043EA RID: 17386 RVA: 0x003660A4 File Offset: 0x003650A4
	public sprឈ(byte[] A_0, int A_1, int A_2)
	{
		this.ᜁ = Convert.ToBase64String(A_0, A_1, A_2);
	}

	// Token: 0x060043EB RID: 17387 RVA: 0x003660C8 File Offset: 0x003650C8
	public bool ᜁ()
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
		return this.ᜂ >= this.ᜁ.Length;
	}

	// Token: 0x060043EC RID: 17388 RVA: 0x0036611C File Offset: 0x0036511C
	public string ᜀ()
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
		int num = Math.Min(76, this.ᜁ.Length - this.ᜂ);
		string text = this.ᜁ.Substring(this.ᜂ, num);
		this.ᜂ += num;
		return text;
	}

	// Token: 0x060043ED RID: 17389 RVA: 0x00366194 File Offset: 0x00365194
	public static string ᜀ(byte[] A_0, string A_1)
	{
		StringBuilder stringBuilder;
		for (;;)
		{
			sprឈ sprឈ = new sprឈ(A_0, 0, A_0.Length);
			stringBuilder = new StringBuilder();
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_006B;
				case 1:
					if (true)
					{
					}
					if (!sprឈ.ᜁ())
					{
						num = 3;
						continue;
					}
					goto IL_009D;
				case 2:
					goto IL_006B;
				case 3:
					stringBuilder.Append(A_1);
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
				break;
				IL_006B:
				stringBuilder.Append(sprឈ.ᜀ());
				num = 1;
			}
		}
		IL_009D:
		stringBuilder.Append(A_1);
		return stringBuilder.ToString();
	}

	// Token: 0x040030DF RID: 12511
	private const int ᜀ = 76;

	// Token: 0x040030E0 RID: 12512
	private readonly string ᜁ;

	// Token: 0x040030E1 RID: 12513
	private int ᜂ;
}
