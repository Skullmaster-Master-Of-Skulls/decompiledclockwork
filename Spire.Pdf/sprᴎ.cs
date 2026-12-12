using System;
using System.Collections;
using System.Drawing;

// Token: 0x0200087B RID: 2171
internal class sprᴎ : spr᪑, spr\u24AB, spr\u24D4
{
	// Token: 0x060042D0 RID: 17104 RVA: 0x0035D850 File Offset: 0x0035C850
	public sprᴎ()
	{
	}

	// Token: 0x060042D1 RID: 17105 RVA: 0x0035D870 File Offset: 0x0035C870
	public sprᴎ(PointF A_0, PointF A_1)
	{
		this.ᜀ.Add(A_0);
		this.ᜀ.Add(A_1);
	}

	// Token: 0x060042D2 RID: 17106 RVA: 0x0035D8B4 File Offset: 0x0035C8B4
	public sprᴎ(float[] A_0)
	{
		int num = A_0.Length / 2;
		for (int i = 0; i < num; i++)
		{
			this.ᜀ.Add(new PointF(A_0[i * 2], A_0[i * 2 + 1]));
		}
	}

	// Token: 0x060042D3 RID: 17107 RVA: 0x0035D90C File Offset: 0x0035C90C
	public sprᴎ(PointF[] A_0)
	{
		foreach (PointF pointF in A_0)
		{
			this.ᜀ.Add(pointF);
		}
	}

	// Token: 0x060042D4 RID: 17108 RVA: 0x0035D960 File Offset: 0x0035C960
	public ArrayList ᜀ()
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
		return this.ᜀ;
	}

	// Token: 0x060042D5 RID: 17109 RVA: 0x0035D9A4 File Offset: 0x0035C9A4
	public spr᪑ ᜁ()
	{
		sprᴎ sprᴎ;
		for (;;)
		{
			sprᴎ = new sprᴎ();
			int num = 0;
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (num < this.ᜀ.Count)
					{
						PointF pointF = (PointF)this.ᜀ[num];
						sprᴎ.ᜀ.Add(new PointF(pointF.X, pointF.Y));
						num++;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							num2 = 2;
							continue;
						}
					}
					num2 = 1;
					continue;
				case 1:
					return sprᴎ;
				case 2:
					goto IL_003C;
				case 3:
					if (true)
					{
					}
					goto IL_003C;
				}
				break;
				IL_003C:
				num2 = 0;
			}
		}
		return sprᴎ;
	}

	// Token: 0x060042D6 RID: 17110 RVA: 0x0035DA74 File Offset: 0x0035CA74
	public void ᜀ(spr\u25FD A_0)
	{
		for (;;)
		{
			PointF[] array = new PointF[this.ᜀ.Count];
			int num = 0;
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					A_0.ᜀ(array);
					int num3 = 0;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_011F;
					default:
						if (false)
						{
						}
						num2 = 2;
						continue;
					}
					break;
				}
				case 1:
					goto IL_00FE;
				case 2:
					goto IL_00D3;
				case 3:
					goto IL_00FE;
				case 4:
					if (num >= this.ᜀ.Count)
					{
						goto IL_011F;
					}
					array[num] = (PointF)this.ᜀ[num];
					num++;
					num2 = 1;
					continue;
				case 5:
					goto IL_00D3;
				case 6:
					return;
				case 7:
				{
					int num3;
					if (num3 >= array.Length)
					{
						num2 = 6;
						continue;
					}
					this.ᜀ[num3] = array[num3];
					num3++;
					num2 = 5;
					continue;
				}
				}
				break;
				IL_00D3:
				num2 = 7;
				continue;
				IL_00FE:
				if (true)
				{
				}
				num2 = 4;
				continue;
				IL_011F:
				num2 = 0;
			}
		}
	}

	// Token: 0x060042D7 RID: 17111 RVA: 0x0035DBB0 File Offset: 0x0035CBB0
	public override void ᜀ(sprᢿ A_0)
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
		A_0.ᜀ(this);
	}

	// Token: 0x060042D8 RID: 17112 RVA: 0x0035DBF4 File Offset: 0x0035CBF4
	public override spr᪑ ᜄ()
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
		return this.ᜁ();
	}

	// Token: 0x04003084 RID: 12420
	private new readonly ArrayList ᜀ = new ArrayList();
}
