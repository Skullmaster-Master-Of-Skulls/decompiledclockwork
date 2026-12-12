using System;
using System.Collections;
using Spire.Pdf.Actions;

// Token: 0x0200066C RID: 1644
internal abstract class sprᲫ
{
	// Token: 0x06002F89 RID: 12169 RVA: 0x00252410 File Offset: 0x00251410
	public sprᲫ()
	{
		this.ᜂ = new Hashtable();
		this.ᜃ = new Hashtable();
	}

	// Token: 0x06002F8A RID: 12170 RVA: 0x0025243C File Offset: 0x0025143C
	public int ᜁ(string A_0)
	{
		while (this.ᜂ.ContainsKey(A_0))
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
				return ((int[])this.ᜂ[A_0])[0];
			}
		}
		return 0;
	}

	// Token: 0x06002F8B RID: 12171 RVA: 0x0025249C File Offset: 0x0025149C
	public int[] ᜀ(string A_0)
	{
		while (this.ᜂ.ContainsKey(A_0))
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
				return (int[])this.ᜂ[A_0];
			}
		}
		return new int[1];
	}

	// Token: 0x06002F8C RID: 12172 RVA: 0x00252504 File Offset: 0x00251504
	public string ᜁ(int A_0)
	{
		int num = 1;
		while (this.ᜃ.ContainsKey(A_0))
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				if (true)
				{
				}
				return (string)((ArrayList)this.ᜃ[A_0])[0];
			}
		}
		return PdfNamedAction.b("兾\uef80\uec82\uf184\ue386\uec88\ued8a", num);
	}

	// Token: 0x06002F8D RID: 12173 RVA: 0x00252590 File Offset: 0x00251590
	public string[] ᜀ(int A_0)
	{
		int num = 15;
		while (this.ᜃ.ContainsKey(A_0))
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				if (true)
				{
				}
				return (string[])((ArrayList)this.ᜃ[A_0]).ToArray(typeof(string));
			}
		}
		return new string[] { PdfNamedAction.b("ꎌ\ue18eﺐ\ue792\uf194\uf296ﾘ", num) };
	}

	// Token: 0x06002F8E RID: 12174 RVA: 0x00252630 File Offset: 0x00251630
	internal void ᜀ(string A_0, params int[] A_1)
	{
		for (;;)
		{
			IL_0040:
			this.ᜂ[A_0] = A_1;
			int num = 0;
			int num2 = 0;
			for (;;)
			{
				int num3;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					switch (num2)
					{
					case 0:
						goto IL_00F3;
					case 1:
						if (num >= A_1.Length)
						{
							num2 = 3;
							continue;
						}
						num3 = A_1[num];
						num2 = 2;
						continue;
					case 2:
						if (true)
						{
						}
						if (!this.ᜃ.ContainsKey(num3))
						{
							num2 = 6;
							continue;
						}
						goto IL_005E;
					case 3:
						return;
					case 4:
						goto IL_005E;
					case 5:
						goto IL_00F3;
					case 6:
						this.ᜃ.Add(num3, new ArrayList());
						num2 = 4;
						continue;
					}
					goto IL_0040;
					IL_00F3:
					num2 = 1;
					continue;
				}
				IL_005E:
				((ArrayList)this.ᜃ[num3]).Add(A_0);
				num++;
				num2 = 5;
			}
		}
	}

	// Token: 0x06002F8F RID: 12175 RVA: 0x00252750 File Offset: 0x00251750
	internal int[] ᜁ()
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			ArrayList arrayList = new ArrayList();
			IEnumerator enumerator = this.ᜃ.Keys.GetEnumerator();
			try
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_008E;
						default:
							if (false)
							{
							}
							num = 4;
							continue;
						}
						break;
					case 3:
						goto IL_008E;
					case 4:
						goto IL_00C9;
					}
					goto IL_005F;
					IL_008E:
					if (!enumerator.MoveNext())
					{
						num = 0;
						continue;
					}
					int num2 = (int)enumerator.Current;
					arrayList.Add(num2);
					num = 2;
					continue;
					IL_0085:
					num = 3;
					continue;
					IL_005F:
					goto IL_0085;
				}
				IL_00C9:;
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable = enumerator as IDisposable;
					int num = 1;
					for (;;)
					{
						switch (num)
						{
						case 0:
							disposable.Dispose();
							num = 2;
							continue;
						case 1:
							if (disposable != null)
							{
								num = 0;
								continue;
							}
							goto IL_010F;
						case 2:
							goto IL_010D;
						}
						break;
					}
				}
				IL_010D:
				IL_010F:;
			}
			return (int[])arrayList.ToArray(typeof(int));
		}
		}
	}

	// Token: 0x040026FF RID: 9983
	protected const int ᜀ = 0;

	// Token: 0x04002700 RID: 9984
	public const string ᜁ = ".notdef";

	// Token: 0x04002701 RID: 9985
	private Hashtable ᜂ;

	// Token: 0x04002702 RID: 9986
	private Hashtable ᜃ;
}
