using System;
using System.Collections;
using Spire.Pdf.Actions;

// Token: 0x02000633 RID: 1587
internal class spr\u22B8
{
	// Token: 0x06002D87 RID: 11655 RVA: 0x00231A88 File Offset: 0x00230A88
	public spr\u22B8()
		: this(false)
	{
	}

	// Token: 0x06002D88 RID: 11656 RVA: 0x00231A9C File Offset: 0x00230A9C
	public spr\u22B8(bool A_0)
	{
		this.ᜂ = new Hashtable();
		this.ᜃ = new Hashtable();
	}

	// Token: 0x06002D89 RID: 11657 RVA: 0x00231AC8 File Offset: 0x00230AC8
	public spr\u22B8(spr\u22B8 A_0)
	{
		this.ᜀ(A_0);
	}

	// Token: 0x06002D8A RID: 11658 RVA: 0x00231AE4 File Offset: 0x00230AE4
	public static int ᜁ(string A_0)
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
		return Convert.ToInt32(A_0, 8);
	}

	// Token: 0x06002D8B RID: 11659 RVA: 0x00231B28 File Offset: 0x00230B28
	public void ᜀ(spr\u22B8 A_0)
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
		this.ᜂ = (Hashtable)A_0.ᜂ.Clone();
		this.ᜃ = (Hashtable)A_0.ᜃ.Clone();
	}

	// Token: 0x06002D8C RID: 11660 RVA: 0x00231B90 File Offset: 0x00230B90
	public bool ᜂ(string A_0)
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
		return this.ᜃ.ContainsKey(A_0);
	}

	// Token: 0x06002D8D RID: 11661 RVA: 0x00231BD8 File Offset: 0x00230BD8
	public bool ᜁ(int A_0)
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
		return this.ᜂ.ContainsKey(A_0);
	}

	// Token: 0x06002D8E RID: 11662 RVA: 0x00231C24 File Offset: 0x00230C24
	public virtual string[] ᜀ()
	{
		ArrayList arrayList;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
			if (false)
			{
			}
			switch (0)
			{
			default:
			{
				arrayList = new ArrayList();
				IEnumerator enumerator = this.ᜃ.Keys.GetEnumerator();
				try
				{
					int num = 3;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_0092;
						case 1:
							num = 2;
							continue;
						case 2:
							goto IL_00B7;
						case 4:
						{
							if (!enumerator.MoveNext())
							{
								num = 1;
								continue;
							}
							string text = (string)enumerator.Current;
							arrayList.Add(text);
							num = 0;
							continue;
						}
						}
						goto IL_0069;
						IL_0092:
						num = 4;
						continue;
						IL_0069:
						if (true)
						{
						}
						goto IL_0092;
					}
					IL_00B7:;
				}
				finally
				{
					for (;;)
					{
						IDisposable disposable = enumerator as IDisposable;
						int num = 0;
						for (;;)
						{
							switch (num)
							{
							case 0:
								if (disposable != null)
								{
									num = 1;
									continue;
								}
								goto IL_00FD;
							case 1:
								disposable.Dispose();
								num = 2;
								continue;
							case 2:
								goto IL_00FB;
							}
							break;
						}
					}
					IL_00FB:
					IL_00FD:;
				}
				break;
			}
			}
			break;
		}
		return (string[])arrayList.ToArray(typeof(string));
	}

	// Token: 0x06002D8F RID: 11663 RVA: 0x00231D60 File Offset: 0x00230D60
	public virtual string ᜀ(int A_0)
	{
		int num = 6;
		object obj;
		for (;;)
		{
			obj = this.ᜂ[A_0];
			if (obj != null)
			{
				goto IL_005D;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0034;
			}
		}
		IL_0034:
		if (true)
		{
		}
		if (false)
		{
		}
		return PdfNamedAction.b("ꪃ\ue885\ue787ﺉ\ue88b\ueb8d\uf68f", num);
		IL_005D:
		return (string)obj;
	}

	// Token: 0x06002D90 RID: 11664 RVA: 0x00231DD0 File Offset: 0x00230DD0
	public virtual int ᜀ(string A_0)
	{
		object obj;
		for (;;)
		{
			obj = this.ᜃ[A_0];
			if (obj != null)
			{
				goto IL_0042;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0026;
			}
		}
		IL_0026:
		if (false)
		{
		}
		if (true)
		{
		}
		return 0;
		IL_0042:
		return (int)obj;
	}

	// Token: 0x06002D91 RID: 11665 RVA: 0x00231E28 File Offset: 0x00230E28
	public void ᜀ(string A_0, string A_1)
	{
		int num = 1;
		int num2 = 4;
		for (;;)
		{
			switch (num2)
			{
			case 0:
			{
				int num3 = Convert.ToInt32(A_0, 8);
				this.ᜀ(num3, A_1);
				num2 = 3;
				continue;
			}
			case 1:
				goto IL_0045;
			case 2:
				if (A_0 != PdfNamedAction.b("歞", num))
				{
					num2 = 0;
					continue;
				}
				return;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0045;
				default:
					goto IL_0075;
				}
				break;
			}
			if (true)
			{
			}
			if (!this.ᜄ)
			{
				num2 = 1;
				continue;
			}
			return;
			IL_0045:
			num2 = 2;
		}
		IL_0075:
		if (false)
		{
		}
	}

	// Token: 0x06002D92 RID: 11666 RVA: 0x00231EE8 File Offset: 0x00230EE8
	public void ᜀ(int A_0, string A_1)
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_0066;
			case 1:
				this.ᜂ[A_0] = A_1;
				this.ᜃ[A_1] = A_0;
				goto IL_0052;
			}
			if (!this.ᜄ)
			{
				num = 1;
				continue;
			}
			goto IL_0066;
			IL_0052:
			num = 0;
			continue;
			IL_0066:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0052;
			default:
				goto IL_007C;
			}
		}
		IL_007C:
		if (true)
		{
		}
		if (false)
		{
		}
	}

	// Token: 0x06002D93 RID: 11667 RVA: 0x00231F80 File Offset: 0x00230F80
	public void ᜁ(string A_0, string A_1)
	{
		int num = 14;
		int num2 = 4;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0045;
				default:
					goto IL_0075;
				}
				break;
			case 1:
				goto IL_0045;
			case 2:
			{
				int num3 = Convert.ToInt32(A_0, 8);
				this.ᜁ(num3, A_1);
				num2 = 0;
				continue;
			}
			case 3:
				if (A_0 != PdfNamedAction.b("颫", num))
				{
					num2 = 2;
					continue;
				}
				return;
			case 4:
				if (true)
				{
				}
				break;
			}
			if (!this.ᜄ)
			{
				num2 = 1;
				continue;
			}
			return;
			IL_0045:
			num2 = 3;
		}
		IL_0075:
		if (false)
		{
		}
	}

	// Token: 0x06002D94 RID: 11668 RVA: 0x00232040 File Offset: 0x00231040
	public void ᜁ(int A_0, string A_1)
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_003D;
			case 2:
				if (this.ᜂ.ContainsKey(A_0))
				{
					num = 4;
					continue;
				}
				goto IL_003D;
			case 3:
				num = 2;
				continue;
			case 4:
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0093;
					}
				}
				IL_0093:
				if (false)
				{
				}
				this.ᜂ.Remove(A_0);
				num = 0;
				continue;
			case 5:
				return;
			}
			if (!this.ᜄ)
			{
				num = 3;
				continue;
			}
			break;
			IL_003D:
			if (true)
			{
			}
			this.ᜂ[A_0] = A_1;
			this.ᜃ[A_1] = A_0;
			num = 5;
		}
	}

	// Token: 0x06002D95 RID: 11669 RVA: 0x00232134 File Offset: 0x00231134
	public virtual string ᜃ(string A_0)
	{
		switch (0)
		{
		default:
		{
			string text;
			for (;;)
			{
				text = string.Empty;
				int num = 0;
				if (true)
				{
				}
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return text;
					case 1:
						if (num < A_0.Length)
						{
							char c = A_0[num];
							int num3 = (int)this.ᜀ(c);
							text += (char)num3;
							num++;
							num2 = 3;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0040;
						default:
							if (false)
							{
							}
							num2 = 0;
							continue;
						}
						break;
					case 2:
						goto IL_0040;
					case 3:
						goto IL_0042;
					}
					break;
					IL_0042:
					num2 = 1;
					continue;
					IL_0040:
					goto IL_0042;
				}
			}
			return text;
		}
		}
	}

	// Token: 0x06002D96 RID: 11670 RVA: 0x002321F8 File Offset: 0x002311F8
	public virtual string ᜀ(string A_0, bool A_1)
	{
		switch (0)
		{
		default:
		{
			string text;
			for (;;)
			{
				text = string.Empty;
				int num = 0;
				if (true)
				{
				}
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return text;
					case 1:
						if (num < A_0.Length)
						{
							char c = A_0[num];
							int num3 = (int)this.ᜁ(c);
							text += (char)num3;
							num++;
							num2 = 3;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0040;
						default:
							if (false)
							{
							}
							num2 = 0;
							continue;
						}
						break;
					case 2:
						goto IL_0040;
					case 3:
						goto IL_0042;
					}
					break;
					IL_0042:
					num2 = 1;
					continue;
					IL_0040:
					goto IL_0042;
				}
			}
			return text;
		}
		}
	}

	// Token: 0x06002D97 RID: 11671 RVA: 0x002322BC File Offset: 0x002312BC
	public virtual char ᜀ(char A_0)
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
		return (char)sprẈ.ᜀ(A_0, this);
	}

	// Token: 0x06002D98 RID: 11672 RVA: 0x00232300 File Offset: 0x00231300
	public virtual char ᜁ(char A_0)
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
		return (char)sprẈ.ᜀ((int)A_0, this);
	}

	// Token: 0x0400242E RID: 9262
	protected const int ᜀ = 0;

	// Token: 0x0400242F RID: 9263
	public const string ᜁ = ".notdef";

	// Token: 0x04002430 RID: 9264
	protected Hashtable ᜂ;

	// Token: 0x04002431 RID: 9265
	protected Hashtable ᜃ;

	// Token: 0x04002432 RID: 9266
	private bool ᜄ;
}
