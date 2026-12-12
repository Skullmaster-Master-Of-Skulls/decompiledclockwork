using System;
using System.IO;
using System.Text;

// Token: 0x020002D4 RID: 724
internal class sprẸ
{
	// Token: 0x06002775 RID: 10101 RVA: 0x0027A980 File Offset: 0x00279980
	public sprẸ(Stream A_0, Encoding A_1)
	{
		if (A_1 == null)
		{
			A_1 = Encoding.Default;
		}
		this.ᜀ = new StreamReader(A_0, A_1, true);
	}

	// Token: 0x06002776 RID: 10102 RVA: 0x0027A9BC File Offset: 0x002799BC
	public sprẸ(TextReader A_0)
	{
		this.ᜀ = A_0;
	}

	// Token: 0x06002777 RID: 10103 RVA: 0x0027A9E4 File Offset: 0x002799E4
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
		return this.ᜀ.Peek() == -1;
	}

	// Token: 0x06002778 RID: 10104 RVA: 0x0027AA30 File Offset: 0x00279A30
	public char ᜂ()
	{
		int num = 0;
		char c;
		for (;;)
		{
			switch (num)
			{
			case 1:
				c = (char)this.ᜁ.Value;
				this.ᜁ = null;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return c;
				default:
					if (false)
					{
					}
					num = 3;
					continue;
				}
				break;
			case 2:
				return c;
			case 3:
				return c;
			}
			if (this.ᜁ != null)
			{
				if (true)
				{
				}
				num = 1;
			}
			else
			{
				c = (char)this.ᜀ.Read();
				num = 2;
			}
		}
		return c;
	}

	// Token: 0x06002779 RID: 10105 RVA: 0x0027AAE0 File Offset: 0x00279AE0
	public string ᜀ()
	{
		StringBuilder stringBuilder;
		for (;;)
		{
			stringBuilder = new StringBuilder();
			int num = 9;
			for (;;)
			{
				int num2;
				switch (num)
				{
				case 0:
					goto IL_0088;
				case 1:
					if (num2 != 10)
					{
						if (true)
						{
						}
						num = 7;
						continue;
					}
					goto IL_0088;
				case 2:
					if ((num2 = this.ᜀ.Read()) <= -1)
					{
						num = 10;
						continue;
					}
					num = 8;
					continue;
				case 3:
					num = 1;
					continue;
				case 4:
					if (num2 == 13)
					{
						num = 3;
						continue;
					}
					goto IL_0044;
				case 5:
					goto IL_00FB;
				case 6:
					this.ᜁ = new int?(num2);
					num = 5;
					continue;
				case 7:
					goto IL_0044;
				case 8:
					IL_0076:
					if (num2 == 125)
					{
						num = 6;
						continue;
					}
					num = 4;
					continue;
				case 9:
					goto IL_0088;
				case 10:
					goto IL_00FB;
				}
				break;
				IL_0044:
				stringBuilder.Append((char)num2);
				num = 0;
				continue;
				IL_00FB:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0076;
				default:
					goto IL_0111;
				}
				IL_0088:
				num = 2;
			}
		}
		IL_0111:
		if (false)
		{
		}
		return stringBuilder.ToString();
	}

	// Token: 0x040022D7 RID: 8919
	private TextReader ᜀ;

	// Token: 0x040022D8 RID: 8920
	private int? ᜁ = null;
}
