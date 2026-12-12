using System;
using System.Collections;

// Token: 0x0200072C RID: 1836
internal class spr\u22F0
{
	// Token: 0x0600360C RID: 13836 RVA: 0x002BBBA0 File Offset: 0x002BABA0
	public spr\u22F0(int A_0)
	{
		int num = 2 * A_0;
		this.ᜁ = new spr\u258E[num];
		for (int i = 1; i < num; i++)
		{
			spr\u258E spr_u258E = new spr\u258E();
			spr_u258E.ᜀ = i;
			this.ᜁ[i] = spr_u258E;
		}
		for (int j = 1; j < num; j++)
		{
			spr\u258E spr_u258E2 = this.ᜁ[j];
			if (j > 1)
			{
				spr_u258E2.ᜂ = this.ᜁ[j / 2];
			}
			if (j < A_0)
			{
				spr_u258E2.ᜁ = this.ᜁ[2 * j];
				spr_u258E2.ᜃ = this.ᜁ[2 * j + 1];
			}
			if (j >= A_0)
			{
				spr_u258E2.ᜄ = j - A_0;
				spr_u258E2.ᜅ = 1L;
				this.ᜀ.Add(spr_u258E2.ᜄ, spr_u258E2);
			}
		}
		this.ᜂ = this.ᜁ[1];
		this.ᜂ.ᜁ();
	}

	// Token: 0x0600360D RID: 13837 RVA: 0x002BBCA8 File Offset: 0x002BACA8
	public void ᜀ(int A_0)
	{
		for (;;)
		{
			spr\u258E spr_u258E = (spr\u258E)this.ᜀ[A_0];
			int num = 0;
			for (;;)
			{
				int num2;
				switch (num)
				{
				case 0:
					goto IL_00AE;
				case 1:
					goto IL_0055;
				case 2:
					if (spr_u258E == this.ᜂ)
					{
						num = 8;
						continue;
					}
					num = 9;
					continue;
				case 3:
					goto IL_0055;
				case 4:
					this.ᜀ(spr_u258E.ᜀ, num2);
					num = 5;
					continue;
				case 5:
					goto IL_0158;
				case 6:
					goto IL_007E;
				case 7:
					if (this.ᜁ[num2 - 1].ᜅ >= spr_u258E.ᜅ)
					{
						num = 4;
						continue;
					}
					num2--;
					num = 3;
					continue;
				case 8:
					return;
				case 9:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_007E;
					}
					if (false)
					{
					}
					if (this.ᜁ[spr_u258E.ᜀ - 1].ᜅ == spr_u258E.ᜅ - 1L)
					{
						num = 6;
						continue;
					}
					goto IL_0158;
				case 10:
					goto IL_00AE;
				}
				break;
				IL_0055:
				num = 7;
				continue;
				IL_007E:
				if (true)
				{
				}
				num2 = spr_u258E.ᜀ - 1;
				num = 1;
				continue;
				IL_00AE:
				spr_u258E.ᜅ += 1L;
				num = 2;
				continue;
				IL_0158:
				spr_u258E = spr_u258E.ᜂ;
				num = 10;
			}
		}
	}

	// Token: 0x0600360E RID: 13838 RVA: 0x002BBE24 File Offset: 0x002BAE24
	private void ᜀ(int A_0, int A_1)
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
		spr\u258E spr_u258E = this.ᜁ[A_0];
		spr\u258E spr_u258E2 = this.ᜁ[A_1];
		this.ᜁ[A_0] = spr_u258E2;
		this.ᜁ[A_1] = spr_u258E;
		this.ᜁ[A_0].ᜀ = A_0;
		this.ᜁ[A_1].ᜀ = A_1;
		this.ᜀ(spr_u258E, spr_u258E2);
	}

	// Token: 0x0600360F RID: 13839 RVA: 0x002BBEA8 File Offset: 0x002BAEA8
	private void ᜀ(spr\u258E A_0, spr\u258E A_1)
	{
		spr\u258E spr_u258E2;
		for (;;)
		{
			spr\u258E spr_u258E = A_0.ᜂ;
			spr_u258E2 = A_1.ᜂ;
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (spr_u258E.ᜁ == A_0)
					{
						num = 5;
						continue;
					}
					spr_u258E.ᜁ(A_1);
					num = 4;
					continue;
				case 1:
					if (spr_u258E2.ᜁ == A_1)
					{
						num = 2;
						continue;
					}
					goto IL_00C5;
				case 2:
					goto IL_008B;
				case 3:
					goto IL_00BB;
				case 4:
					goto IL_0065;
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00BB;
					default:
						if (false)
						{
						}
						if (true)
						{
						}
						spr_u258E.ᜀ(A_1);
						num = 3;
						continue;
					}
					break;
				}
				break;
				IL_0065:
				num = 1;
				continue;
				IL_00BB:
				goto IL_0065;
			}
		}
		IL_008B:
		spr_u258E2.ᜀ(A_0);
		return;
		IL_00C5:
		spr_u258E2.ᜁ(A_0);
	}

	// Token: 0x06003610 RID: 13840 RVA: 0x002BBF84 File Offset: 0x002BAF84
	public int ᜀ(spr\u24C4 A_0)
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
		int num = this.ᜁ(A_0);
		this.ᜀ(num);
		return num;
	}

	// Token: 0x06003611 RID: 13841 RVA: 0x002BBFD0 File Offset: 0x002BAFD0
	public int ᜁ(spr\u24C4 A_0)
	{
		spr\u258E spr_u258E;
		for (;;)
		{
			spr_u258E = this.ᜂ;
			int num = 5;
			for (;;)
			{
				spr\u258E ᜃ;
				bool flag;
				switch (num)
				{
				case 0:
					goto IL_0051;
				case 1:
					ᜃ = spr_u258E.ᜃ;
					goto IL_00BC;
				case 2:
					if (flag)
					{
						num = 1;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0041;
					default:
						if (false)
						{
						}
						if (true)
						{
						}
						num = 3;
						continue;
					}
					break;
				case 3:
					num = 6;
					continue;
				case 4:
					goto IL_0041;
				case 5:
					goto IL_0039;
				case 6:
					ᜃ = spr_u258E.ᜁ;
					goto IL_00BC;
				case 7:
					goto IL_0039;
				}
				break;
				IL_0039:
				num = 4;
				continue;
				IL_0041:
				if (spr_u258E.ᜀ())
				{
					num = 0;
					continue;
				}
				flag = A_0.ᜂ();
				num = 2;
				continue;
				IL_00BC:
				spr_u258E = ᜃ;
				num = 7;
			}
		}
		IL_0051:
		return spr_u258E.ᜄ;
	}

	// Token: 0x0400296D RID: 10605
	private readonly Hashtable ᜀ = new Hashtable();

	// Token: 0x0400296E RID: 10606
	private readonly spr\u258E[] ᜁ;

	// Token: 0x0400296F RID: 10607
	private readonly spr\u258E ᜂ;
}
