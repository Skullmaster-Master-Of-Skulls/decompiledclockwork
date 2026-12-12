using System;
using System.Collections.Generic;

// Token: 0x02000421 RID: 1057
internal class sprᦎ
{
	// Token: 0x06003F18 RID: 16152 RVA: 0x00239E24 File Offset: 0x00238E24
	public int ᜀ()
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
		return this.ᜄ;
	}

	// Token: 0x06003F19 RID: 16153 RVA: 0x00239E68 File Offset: 0x00238E68
	public static int ᜂ(int A_0)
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
		int num = A_0 % 1024;
		return A_0 - num;
	}

	// Token: 0x06003F1A RID: 16154 RVA: 0x00239EB0 File Offset: 0x00238EB0
	public bool ᜆ(int A_0)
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
		int num = sprᦎ.ᜂ(A_0);
		return this.ᜁ.ContainsKey(num);
	}

	// Token: 0x06003F1B RID: 16155 RVA: 0x00239F00 File Offset: 0x00238F00
	public bool ᜃ(int A_0, int A_1)
	{
		int num;
		bool flag;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0078:
			if (num >= A_1)
			{
				return flag;
			}
			num2 = 2;
			break;
		default:
			if (false)
			{
			}
			goto IL_0046;
		}
		int num3;
		for (;;)
		{
			IL_0028:
			switch (num2)
			{
			case 0:
				goto IL_0078;
			case 1:
				if (!flag)
				{
					num2 = 3;
					continue;
				}
				if (true)
				{
				}
				flag = !this.ᜁ.ContainsKey(num3);
				num++;
				num3 += 1024;
				num2 = 5;
				continue;
			case 2:
				num2 = 1;
				continue;
			case 3:
				goto IL_006E;
			case 4:
				goto IL_0070;
			case 5:
				goto IL_0070;
			}
			goto IL_0046;
			IL_0070:
			num2 = 0;
		}
		IL_006E:
		return flag;
		IL_0046:
		num3 = sprᦎ.ᜂ(A_0);
		flag = true;
		num = 0;
		num2 = 4;
		goto IL_0028;
	}

	// Token: 0x06003F1C RID: 16156 RVA: 0x00239FC8 File Offset: 0x00238FC8
	public int ᜄ(int A_0)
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
		int num = A_0 % 1024;
		int num2 = A_0 - num;
		int num3;
		this.ᜁ.TryGetValue(num2, out num3);
		return num3;
	}

	// Token: 0x06003F1D RID: 16157 RVA: 0x0023A020 File Offset: 0x00239020
	public bool ᜁ(int A_0, int A_1, int A_2)
	{
		switch (0)
		{
		default:
		{
			bool flag;
			for (;;)
			{
				int num = A_0;
				A_0 = sprᦎ.ᜂ(A_0);
				this.ᜄ = Math.Max(this.ᜄ, A_1);
				int num2 = sprᦎ.ᜂ(A_1);
				flag = false;
				int num3 = (num2 - A_0) / 1024 + 1;
				int num4 = 2;
				for (;;)
				{
					int num5;
					int num6;
					switch (num4)
					{
					case 0:
						goto IL_027F;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0249;
						default:
							goto IL_01C8;
						}
						break;
					case 2:
						if (this.ᜃ(A_0, num3))
						{
							num4 = 5;
							continue;
						}
						flag = this.ᜀ(A_0, num2, A_2);
						num4 = 1;
						continue;
					case 3:
						if (num5 > A_1)
						{
							goto IL_0249;
						}
						this.ᜁ(num5);
						num5++;
						num4 = 6;
						continue;
					case 4:
						goto IL_025A;
					case 5:
						flag = true;
						num4 = 13;
						continue;
					case 6:
						goto IL_0235;
					case 7:
						num4 = 10;
						continue;
					case 8:
						this.ᜃ.Add(A_2, new KeyValuePair<int, int>(num3, A_0));
						num4 = 15;
						continue;
					case 9:
						goto IL_025A;
					case 10:
						if (!flag)
						{
							num4 = 16;
							continue;
						}
						this.ᜁ.Add(num6, A_2);
						num6 += 1024;
						num4 = 4;
						continue;
					case 11:
						goto IL_0235;
					case 12:
						num4 = 14;
						continue;
					case 13:
					{
						KeyValuePair<int, int> keyValuePair;
						if (!this.ᜃ.TryGetValue(A_2, out keyValuePair))
						{
							num4 = 8;
							continue;
						}
						int num7 = keyValuePair.Key + (int)Math.Ceiling((double)(num2 - A_0 + 1) / 1024.0);
						KeyValuePair<int, int> keyValuePair2 = new KeyValuePair<int, int>(num7, keyValuePair.Value);
						this.ᜃ[A_2] = keyValuePair2;
						if (true)
						{
						}
						num4 = 0;
						continue;
					}
					case 14:
						goto IL_015F;
					case 15:
						goto IL_027F;
					case 16:
						goto IL_0188;
					case 17:
						if (num6 <= A_1)
						{
							num4 = 7;
							continue;
						}
						goto IL_0188;
					}
					break;
					IL_0188:
					num5 = num;
					num4 = 11;
					continue;
					IL_0235:
					num4 = 3;
					continue;
					IL_0249:
					num4 = 12;
					continue;
					IL_025A:
					num4 = 17;
					continue;
					IL_027F:
					num6 = A_0;
					num4 = 9;
				}
			}
			IL_015F:
			return flag;
			IL_01C8:
			if (false)
			{
			}
			return flag;
		}
		}
	}

	// Token: 0x06003F1E RID: 16158 RVA: 0x0023A2C0 File Offset: 0x002392C0
	private void ᜁ(int A_0)
	{
		int num;
		int num3;
		for (;;)
		{
			num = sprᦎ.ᜂ(A_0);
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_007B;
				case 1:
					if (true)
					{
					}
					if (!this.ᜂ.TryGetValue(num, out num3))
					{
						num3 = 1;
						num2 = 3;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_007B;
					default:
						if (false)
						{
						}
						num2 = 0;
						continue;
					}
					break;
				case 2:
					goto IL_0087;
				case 3:
					goto IL_0079;
				}
				break;
				IL_007B:
				num3++;
				num2 = 2;
			}
		}
		IL_0079:
		IL_0087:
		this.ᜂ[num] = num3;
	}

	// Token: 0x06003F1F RID: 16159 RVA: 0x0023A364 File Offset: 0x00239364
	private bool ᜀ(int A_0, int A_1, int A_2)
	{
		int num;
		bool flag;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0079:
			if (num > A_1)
			{
				return flag;
			}
			num2 = 5;
			break;
		default:
			if (false)
			{
			}
			goto IL_0046;
		}
		for (;;)
		{
			IL_0028:
			switch (num2)
			{
			case 0:
				goto IL_0069;
			case 1:
				if (!flag)
				{
					num2 = 3;
					continue;
				}
				flag = this.ᜄ(A_0) == A_2;
				num += 1024;
				num2 = 0;
				continue;
			case 2:
				goto IL_0079;
			case 3:
				goto IL_0067;
			case 4:
				goto IL_0069;
			case 5:
				num2 = 1;
				continue;
			}
			goto IL_0046;
			IL_0069:
			if (true)
			{
			}
			num2 = 2;
		}
		IL_0067:
		return flag;
		IL_0046:
		flag = true;
		num = A_0;
		num2 = 4;
		goto IL_0028;
	}

	// Token: 0x06003F20 RID: 16160 RVA: 0x0023A418 File Offset: 0x00239418
	private void ᜀ(int A_0)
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
		int num = sprᦎ.ᜂ(A_0);
		this.ᜁ.Remove(num);
	}

	// Token: 0x06003F21 RID: 16161 RVA: 0x0023A468 File Offset: 0x00239468
	public void ᜂ(int A_0, int A_1)
	{
		int num = 3;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (this.ᜄ(A_0) != A_1)
				{
					num = 1;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return;
				default:
					if (false)
					{
					}
					if (true)
					{
					}
					this.ᜀ(A_0);
					A_0 += 1024;
					num = 2;
					continue;
				}
				break;
			case 1:
				return;
			}
			IL_0022:
			num = 0;
			continue;
			goto IL_0022;
		}
	}

	// Token: 0x06003F22 RID: 16162 RVA: 0x0023A4FC File Offset: 0x002394FC
	public void ᜇ(int A_0)
	{
		if (true)
		{
		}
		int num = 2;
		for (;;)
		{
			KeyValuePair<int, int> keyValuePair;
			switch (num)
			{
			case 0:
				return;
			case 1:
				this.ᜂ(keyValuePair.Value, A_0);
				num = 0;
				continue;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				return;
			}
			if (false)
			{
			}
			if (!this.ᜃ.TryGetValue(A_0, out keyValuePair))
			{
				break;
			}
			num = 1;
		}
	}

	// Token: 0x06003F23 RID: 16163 RVA: 0x0023A588 File Offset: 0x00239588
	public int ᜀ(int A_0, int A_1)
	{
		int num;
		int num3;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_007B:
			if (this.ᜁ(num, num + A_0, A_1))
			{
				int num2;
				return num2;
			}
			num3 = 0;
			break;
		default:
			if (false)
			{
			}
			goto IL_0046;
		}
		int num4;
		for (;;)
		{
			IL_001E:
			switch (num3)
			{
			case 0:
				goto IL_0090;
			case 1:
				if (this.ᜃ(num, num4))
				{
					num3 = 4;
					continue;
				}
				num += 1024;
				num3 = 3;
				continue;
			case 2:
				goto IL_007B;
			case 3:
				goto IL_0092;
			case 4:
			{
				int num2 = num;
				num3 = 2;
				continue;
			}
			case 5:
				goto IL_0092;
			}
			goto IL_0046;
			IL_0092:
			num3 = 1;
		}
		IL_0090:
		throw new InvalidOperationException();
		IL_0046:
		num = 1024;
		num4 = (int)Math.Ceiling((double)A_0 / 1024.0);
		if (true)
		{
		}
		num3 = 5;
		goto IL_001E;
	}

	// Token: 0x06003F24 RID: 16164 RVA: 0x0023A664 File Offset: 0x00239664
	public int ᜃ(int A_0)
	{
		KeyValuePair<int, int> keyValuePair;
		if (!this.ᜃ.TryGetValue(A_0, out keyValuePair))
		{
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0042;
			}
			if (false)
			{
			}
			return 0;
		}
		IL_0042:
		return keyValuePair.Key * 1024;
	}

	// Token: 0x06003F25 RID: 16165 RVA: 0x0023A6C0 File Offset: 0x002396C0
	public int ᜅ(int A_0)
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
		A_0 = sprᦎ.ᜂ(A_0);
		int num;
		this.ᜂ.TryGetValue(A_0, out num);
		return num;
	}

	// Token: 0x06003F26 RID: 16166 RVA: 0x0023A714 File Offset: 0x00239714
	public void ᜁ(int A_0, int A_1)
	{
		int num = 2;
		int num2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_006E;
			case 1:
				num2 = 0;
				num = 0;
				continue;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0070;
			default:
				if (true)
				{
				}
				if (false)
				{
				}
				if (this.ᜅ.TryGetValue(A_0, out num2))
				{
					goto IL_0070;
				}
				num = 1;
				break;
			}
		}
		IL_006E:
		IL_0070:
		this.ᜅ[A_0] = num2 + A_1;
	}

	// Token: 0x06003F27 RID: 16167 RVA: 0x0023A7A0 File Offset: 0x002397A0
	public int ᜈ(int A_0)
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
		int num;
		this.ᜅ.TryGetValue(A_0, out num);
		return num;
	}

	// Token: 0x04001CB5 RID: 7349
	public const int ᜀ = 1024;

	// Token: 0x04001CB6 RID: 7350
	private Dictionary<int, int> ᜁ = new Dictionary<int, int>();

	// Token: 0x04001CB7 RID: 7351
	private Dictionary<int, int> ᜂ = new Dictionary<int, int>();

	// Token: 0x04001CB8 RID: 7352
	private Dictionary<int, KeyValuePair<int, int>> ᜃ = new Dictionary<int, KeyValuePair<int, int>>();

	// Token: 0x04001CB9 RID: 7353
	private int ᜄ;

	// Token: 0x04001CBA RID: 7354
	private Dictionary<int, int> ᜅ = new Dictionary<int, int>();
}
