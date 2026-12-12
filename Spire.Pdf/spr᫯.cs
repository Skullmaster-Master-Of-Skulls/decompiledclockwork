using System;
using System.Collections.Generic;
using System.Reflection;
using Spire.Pdf.Actions;

// Token: 0x0200073F RID: 1855
[DefaultMember("Item")]
internal class spr\u1AEF : spr\u254D
{
	// Token: 0x060037A4 RID: 14244 RVA: 0x002CF4E0 File Offset: 0x002CE4E0
	public spr\u1AEF(int A_0)
	{
		this.ᜀ = new List<spr\u24F4>();
		this.ᜁ = A_0;
	}

	// Token: 0x060037A5 RID: 14245 RVA: 0x002CF508 File Offset: 0x002CE508
	public int ᜂ()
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

	// Token: 0x060037A6 RID: 14246 RVA: 0x002CF54C File Offset: 0x002CE54C
	public override int ᜀ(int A_0)
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
		{
			if (true)
			{
			}
			if (false)
			{
			}
			num = this.ᜂ();
			using (List<spr\u24F4>.Enumerator enumerator = this.ᜀ.GetEnumerator())
			{
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 2:
					{
						spr\u24F4 spr_u24F;
						num = spr_u24F.ᜀ(A_0);
						num2 = 1;
						continue;
					}
					case 3:
					{
						spr\u24F4 spr_u24F;
						if (A_0 <= spr_u24F.ᜁ())
						{
							num2 = 2;
							continue;
						}
						break;
					}
					case 4:
						num2 = 8;
						continue;
					case 5:
					{
						if (!enumerator.MoveNext())
						{
							num2 = 4;
							continue;
						}
						spr\u24F4 spr_u24F = enumerator.Current;
						num2 = 7;
						continue;
					}
					case 6:
						num2 = 3;
						continue;
					case 7:
					{
						spr\u24F4 spr_u24F;
						if (A_0 >= spr_u24F.ᜀ())
						{
							num2 = 6;
							continue;
						}
						break;
					}
					case 8:
						goto IL_00F5;
					}
					IL_009C:
					num2 = 5;
					continue;
					goto IL_009C;
				}
				IL_00F5:;
			}
			break;
		}
		}
		return num;
	}

	// Token: 0x060037A7 RID: 14247 RVA: 0x002CF670 File Offset: 0x002CE670
	public void ᜀ(spr\u24F4 A_0)
	{
		int num = 9;
		while (A_0 == null)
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
				throw new ArgumentNullException(PdfNamedAction.b("\uf086\ue088\uef8a歷\ue78e\ue290", num));
			}
		}
		this.ᜀ.Add(A_0);
	}

	// Token: 0x060037A8 RID: 14248 RVA: 0x002CF6DC File Offset: 0x002CE6DC
	public override spr\u254D ᜁ()
	{
		spr\u1AEF spr_u1AEF;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			return spr_u1AEF;
		}
		if (false)
		{
		}
		spr_u1AEF = base.MemberwiseClone() as spr\u1AEF;
		spr_u1AEF.ᜀ = new List<spr\u24F4>(this.ᜀ.Count);
		List<spr\u24F4>.Enumerator enumerator = this.ᜀ.GetEnumerator();
		try
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 1:
					goto IL_00C2;
				case 3:
					num = 1;
					continue;
				case 4:
				{
					if (!enumerator.MoveNext())
					{
						num = 3;
						continue;
					}
					spr\u24F4 spr_u24F = enumerator.Current;
					spr_u1AEF.ᜀ.Add(spr_u24F.ᜂ());
					num = 0;
					continue;
				}
				}
				IL_009F:
				num = 4;
				continue;
				goto IL_009F;
			}
			IL_00C2:;
		}
		finally
		{
			if (true)
			{
			}
			((IDisposable)enumerator).Dispose();
		}
		return spr_u1AEF;
	}

	// Token: 0x060037A9 RID: 14249 RVA: 0x002CF7D4 File Offset: 0x002CE7D4
	internal override spr\u2077 ᜀ()
	{
		spr\u2077 spr_u;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
		{
			if (true)
			{
			}
			if (false)
			{
			}
			spr_u = new spr\u2077();
			using (List<spr\u24F4>.Enumerator enumerator = this.ᜀ.GetEnumerator())
			{
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
						num = 2;
						continue;
					case 2:
						goto IL_00A4;
					case 4:
					{
						if (!enumerator.MoveNext())
						{
							num = 0;
							continue;
						}
						spr\u24F4 spr_u24F = enumerator.Current;
						spr_u24F.ᜀ(spr_u);
						num = 1;
						continue;
					}
					}
					IL_0081:
					num = 4;
					continue;
					goto IL_0081;
				}
				IL_00A4:;
			}
			break;
		}
		}
		return spr_u;
	}

	// Token: 0x040029DB RID: 10715
	private new List<spr\u24F4> ᜀ;

	// Token: 0x040029DC RID: 10716
	private new int ᜁ;
}
