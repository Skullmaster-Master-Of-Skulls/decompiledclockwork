using System;
using System.Collections;
using System.Drawing;
using System.Reflection;
using Spire.Pdf.Actions;

// Token: 0x02000B69 RID: 2921
[DefaultMember("Item")]
internal class spr\u20F9 : spr\u1930
{
	// Token: 0x06005BE9 RID: 23529 RVA: 0x00499110 File Offset: 0x00498110
	internal spr\u20F9()
	{
		this.ᜀ = new ArrayList();
	}

	// Token: 0x06005BEA RID: 23530 RVA: 0x00499130 File Offset: 0x00498130
	internal spr\u20F9(int A_0)
	{
		this.ᜀ = new ArrayList(A_0);
	}

	// Token: 0x06005BEB RID: 23531 RVA: 0x00499150 File Offset: 0x00498150
	internal override void ᜀ(Graphics A_0, PointF A_1)
	{
		for (;;)
		{
			if (true)
			{
			}
			int num = 0;
			int num2 = 3;
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0063;
				}
				if (false)
				{
				}
				switch (num2)
				{
				case 0:
					goto IL_0052;
				case 1:
					if (num >= this.ᜀ())
					{
						goto IL_0063;
					}
					this.ᜁ(num).ᜀ(A_0, A_1);
					num++;
					num2 = 0;
					continue;
				case 2:
					return;
				case 3:
					goto IL_0052;
				}
				break;
				IL_0052:
				num2 = 1;
				continue;
				IL_0063:
				num2 = 2;
			}
		}
	}

	// Token: 0x06005BEC RID: 23532 RVA: 0x004991EC File Offset: 0x004981EC
	internal spr\u20DF ᜁ(int A_0)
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
		return (spr\u20DF)this.ᜀ[A_0];
	}

	// Token: 0x06005BED RID: 23533 RVA: 0x00499238 File Offset: 0x00498238
	internal void ᜀ(int A_0, spr\u20DF A_1)
	{
		int num = 2;
		if (A_0 < this.ᜀ())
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
				this.ᜀ[A_0] = A_1;
				return;
			}
		}
		throw new ArgumentException(PdfNamedAction.b("ꁿ쮁\uea83\ue285\ued87\uf289겋\ue18d\ue58f\ue691뒓秊ﺗ몙\uee9bﾝ캟얡솣袥", num));
	}

	// Token: 0x06005BEE RID: 23534 RVA: 0x004992A8 File Offset: 0x004982A8
	internal void ᜀ(spr\u20DF A_0)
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
		this.ᜀ.Add(A_0);
	}

	// Token: 0x06005BEF RID: 23535 RVA: 0x004992F0 File Offset: 0x004982F0
	internal void ᜀ(spr\u20F9 A_0)
	{
		IEnumerator enumerator = A_0.ᜀ.GetEnumerator();
		try
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0073;
				case 3:
					num = 0;
					continue;
				case 4:
				{
					if (!enumerator.MoveNext())
					{
						num = 3;
						continue;
					}
					spr\u20DF spr_u20DF = (spr\u20DF)enumerator.Current;
					this.ᜀ(spr_u20DF);
					num = 1;
					continue;
				}
				}
				IL_0051:
				num = 4;
				continue;
				goto IL_0051;
			}
			IL_0073:;
		}
		finally
		{
			for (;;)
			{
				IDisposable disposable = enumerator as IDisposable;
				if (true)
				{
				}
				int num = 2;
				for (;;)
				{
					IL_0077:
					switch (num)
					{
					case 0:
						disposable.Dispose();
						num = 1;
						continue;
					case 1:
						goto IL_00D7;
					case 2:
						while (disposable != null)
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
								num = 0;
								goto IL_0077;
							}
						}
						goto IL_00D9;
					}
					break;
				}
			}
			IL_00D7:
			IL_00D9:;
		}
	}

	// Token: 0x06005BF0 RID: 23536 RVA: 0x004993F4 File Offset: 0x004983F4
	internal void ᜀ(int A_0)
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
		this.ᜀ.RemoveAt(A_0);
	}

	// Token: 0x06005BF1 RID: 23537 RVA: 0x0049943C File Offset: 0x0049843C
	internal int ᜀ()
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
		return this.ᜀ.Count;
	}

	// Token: 0x04003FCF RID: 16335
	private new readonly ArrayList ᜀ;
}
