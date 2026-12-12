using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.CompilerServices;

// Token: 0x02000C6C RID: 3180
internal class sprᤔ : spr\u1DA7
{
	// Token: 0x06006272 RID: 25202 RVA: 0x004E3AAC File Offset: 0x004E2AAC
	public sprᤔ()
		: this(null)
	{
	}

	// Token: 0x06006273 RID: 25203 RVA: 0x004E3AC0 File Offset: 0x004E2AC0
	public sprᤔ(spr\u1DA7 A_0)
	{
		this.ᜀ = A_0;
	}

	// Token: 0x06006274 RID: 25204 RVA: 0x004E3ADC File Offset: 0x004E2ADC
	[CompilerGenerated]
	public bool ᜂ()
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
		return this.ᜃ;
	}

	// Token: 0x06006275 RID: 25205 RVA: 0x004E3B20 File Offset: 0x004E2B20
	[CompilerGenerated]
	public void ᜁ(bool A_0)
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
		this.ᜃ = A_0;
	}

	// Token: 0x06006276 RID: 25206 RVA: 0x004E3B64 File Offset: 0x004E2B64
	[CompilerGenerated]
	public bool ᜃ()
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
		return this.ᜄ;
	}

	// Token: 0x06006277 RID: 25207 RVA: 0x004E3BA8 File Offset: 0x004E2BA8
	[CompilerGenerated]
	public void ᜀ(bool A_0)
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
		this.ᜄ = A_0;
	}

	// Token: 0x06006278 RID: 25208 RVA: 0x004E3BEC File Offset: 0x004E2BEC
	public List<Dictionary<string, RectangleF>> ᜄ()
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

	// Token: 0x06006279 RID: 25209 RVA: 0x004E3C30 File Offset: 0x004E2C30
	public void ᜀ(List<Dictionary<string, RectangleF>> A_0)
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
		this.ᜁ = A_0;
	}

	// Token: 0x0600627A RID: 25210 RVA: 0x004E3C74 File Offset: 0x004E2C74
	public Dictionary<PointF, string> ᜁ()
	{
		switch (0)
		{
		default:
		{
			int num = 3;
			for (;;)
			{
				int num2;
				switch (num)
				{
				case 0:
					goto IL_0193;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0193;
					default:
						if (false)
						{
						}
						try
						{
							num = 4;
							for (;;)
							{
								switch (num)
								{
								case 0:
									goto IL_0128;
								case 1:
								{
									PointF pointF;
									if (!this.ᜂ.ContainsKey(pointF))
									{
										num = 3;
										continue;
									}
									break;
								}
								case 2:
								{
									Dictionary<string, RectangleF>.Enumerator enumerator;
									if (!enumerator.MoveNext())
									{
										num = 6;
										continue;
									}
									KeyValuePair<string, RectangleF> keyValuePair = enumerator.Current;
									RectangleF value = keyValuePair.Value;
									string key = keyValuePair.Key;
									PointF pointF = new PointF(value.X, value.Y);
									num = 1;
									continue;
								}
								case 3:
								{
									PointF pointF;
									string key;
									this.ᜂ.Add(pointF, key);
									num = 5;
									continue;
								}
								case 6:
									num = 0;
									continue;
								}
								IL_00F9:
								num = 2;
								continue;
								goto IL_00F9;
							}
							IL_0128:
							goto IL_01B8;
						}
						finally
						{
							if (true)
							{
							}
							Dictionary<string, RectangleF>.Enumerator enumerator;
							((IDisposable)enumerator).Dispose();
						}
						goto IL_0143;
						IL_01B8:
						num2++;
						num = 2;
						continue;
					}
					break;
				case 2:
					goto IL_015E;
				case 4:
				{
					if (num2 >= this.ᜄ().Count)
					{
						num = 6;
						continue;
					}
					Dictionary<string, RectangleF>.Enumerator enumerator = this.ᜄ()[num2].GetEnumerator();
					num = 1;
					continue;
				}
				case 5:
					if (this.ᜁ != null)
					{
						num = 8;
						continue;
					}
					goto IL_020A;
				case 6:
					goto IL_0191;
				case 7:
					goto IL_015E;
				case 8:
					goto IL_0143;
				}
				if (this.ᜂ == null)
				{
					num = 0;
					continue;
				}
				break;
				IL_0143:
				this.ᜂ = new Dictionary<PointF, string>();
				num2 = 0;
				num = 7;
				continue;
				IL_015E:
				num = 4;
				continue;
				IL_0193:
				num = 5;
			}
			IL_0191:
			IL_020A:
			return this.ᜂ;
		}
		}
	}

	// Token: 0x0600627B RID: 25211 RVA: 0x004E3EA4 File Offset: 0x004E2EA4
	public sprά ᜀ()
	{
		if (this.ᜀ == null)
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
				if (false)
				{
				}
				break;
			}
			return spr᭐.ᜀ;
		}
		return this.ᜀ.ᜀ();
	}

	// Token: 0x0400443E RID: 17470
	private readonly spr\u1DA7 ᜀ;

	// Token: 0x0400443F RID: 17471
	private List<Dictionary<string, RectangleF>> ᜁ;

	// Token: 0x04004440 RID: 17472
	private Dictionary<PointF, string> ᜂ;

	// Token: 0x04004441 RID: 17473
	[CompilerGenerated]
	private bool ᜃ;

	// Token: 0x04004442 RID: 17474
	[CompilerGenerated]
	private bool ᜄ;
}
