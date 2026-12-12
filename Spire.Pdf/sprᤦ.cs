using System;
using System.Drawing;

// Token: 0x0200054D RID: 1357
internal class spr\u1926 : spr\u248A
{
	// Token: 0x06002501 RID: 9473 RVA: 0x001C97B0 File Offset: 0x001C87B0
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
		return this.ᜀ;
	}

	// Token: 0x06002502 RID: 9474 RVA: 0x001C97F4 File Offset: 0x001C87F4
	public void ᜀ(bool A_0)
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
		this.ᜀ = A_0;
	}

	// Token: 0x06002503 RID: 9475 RVA: 0x001C9838 File Offset: 0x001C8838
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
		base.ᜀ(A_0);
		A_0.ᜁ(this);
	}

	// Token: 0x06002504 RID: 9476 RVA: 0x001C9888 File Offset: 0x001C8888
	public static spr\u1926 ᜀ(PointF[] A_0, bool A_1)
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
		spr\u1926 spr_u = new spr\u1926();
		spr_u.ᜀ(A_1);
		spr_u.ᜂ(A_0);
		return spr_u;
	}

	// Token: 0x06002505 RID: 9477 RVA: 0x001C98D8 File Offset: 0x001C88D8
	public static spr\u1926 ᜀ(PointF A_0, PointF A_1)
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
		spr\u1926 spr_u = new spr\u1926();
		spr_u.ᜁ(A_0, A_1);
		return spr_u;
	}

	// Token: 0x06002506 RID: 9478 RVA: 0x001C9924 File Offset: 0x001C8924
	public static spr\u1926 ᜀ(RectangleF A_0)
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
		spr\u1926 spr_u = new spr\u1926();
		spr_u.ᜀ(true);
		spr_u.ᜁ(A_0);
		return spr_u;
	}

	// Token: 0x06002507 RID: 9479 RVA: 0x001C9974 File Offset: 0x001C8974
	public static spr\u1926 ᜀ(PointF[] A_0)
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
		spr\u1926 spr_u = new spr\u1926();
		spr_u.ᜀ(false);
		spr_u.ᜁ(A_0);
		return spr_u;
	}

	// Token: 0x06002508 RID: 9480 RVA: 0x001C99C4 File Offset: 0x001C89C4
	public void ᜂ(PointF[] A_0)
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
		sprᴎ sprᴎ = new sprᴎ(A_0);
		base.ᜁ(sprᴎ);
	}

	// Token: 0x06002509 RID: 9481 RVA: 0x001C9A10 File Offset: 0x001C8A10
	public void ᜁ(PointF A_0, PointF A_1)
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
		sprᴎ sprᴎ = new sprᴎ();
		sprᴎ.ᜀ().Add(A_0);
		sprᴎ.ᜀ().Add(A_1);
		base.ᜁ(sprᴎ);
	}

	// Token: 0x0600250A RID: 9482 RVA: 0x001C9A80 File Offset: 0x001C8A80
	public void ᜁ(RectangleF A_0)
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
		sprᴎ sprᴎ = new sprᴎ();
		sprᴎ.ᜀ().Add(new PointF(A_0.Left, A_0.Top));
		sprᴎ.ᜀ().Add(new PointF(A_0.Right, A_0.Top));
		sprᴎ.ᜀ().Add(new PointF(A_0.Right, A_0.Bottom));
		sprᴎ.ᜀ().Add(new PointF(A_0.Left, A_0.Bottom));
		base.ᜁ(sprᴎ);
	}

	// Token: 0x0600250B RID: 9483 RVA: 0x001C9B5C File Offset: 0x001C8B5C
	public void ᜁ(PointF[] A_0)
	{
		for (;;)
		{
			IL_002A:
			int num = A_0.Length;
			int num2 = 0;
			int num3 = 0;
			for (;;)
			{
				if (true)
				{
				}
				switch (num3)
				{
				case 0:
					goto IL_003A;
				case 1:
					goto IL_0050;
				case 2:
					goto IL_003A;
				case 3:
					if (num2 >= num - 3)
					{
						num3 = 1;
						continue;
					}
					base.ᜁ(new spr\u17F0(A_0[num2], A_0[num2 + 1], A_0[num2 + 2], A_0[num2 + 3]));
					num2 += 3;
					num3 = 2;
					continue;
				}
				goto IL_002A;
				IL_003A:
				num3 = 3;
			}
			IL_0050:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0066;
			}
		}
		IL_0066:
		if (false)
		{
		}
	}

	// Token: 0x0600250C RID: 9484 RVA: 0x001C9C30 File Offset: 0x001C8C30
	public void ᜀ(spr\u220E A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				spr\u1A68[] array = A_0.ᜃ();
				spr\u1A68[] array2 = array;
				int i = 0;
				int num = 0;
				for (;;)
				{
					IL_0010:
					switch (num)
					{
					case 0:
						if (true)
						{
						}
						goto IL_0046;
					case 1:
						return;
					case 2:
						while (i < array2.Length)
						{
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
							{
								if (false)
								{
								}
								spr\u1A68 spr_u1A = array2[i];
								spr\u17F0 spr_u17F = new spr\u17F0(spr_u1A);
								base.ᜁ(spr_u17F);
								i++;
								num = 3;
								goto IL_0010;
							}
							}
						}
						num = 1;
						continue;
					case 3:
						goto IL_0046;
					}
					break;
					IL_0046:
					num = 2;
				}
			}
			return;
		}
	}

	// Token: 0x0600250D RID: 9485 RVA: 0x001C9CF8 File Offset: 0x001C8CF8
	public void ᜀ(spr\u25FD A_0)
	{
		for (;;)
		{
			IL_0022:
			int num = 0;
			if (true)
			{
			}
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					if (num >= base.ᜉ())
					{
						num2 = 3;
						continue;
					}
					spr\u24AB spr_u24AB = (spr\u24AB)base.ᜀ(num);
					spr_u24AB.ᜀ(A_0);
					num++;
					num2 = 2;
					continue;
				}
				case 1:
					goto IL_0036;
				case 2:
					goto IL_0036;
				case 3:
					goto IL_004F;
				}
				goto IL_0022;
				IL_0036:
				num2 = 0;
			}
			IL_004F:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0065;
			}
		}
		IL_0065:
		if (false)
		{
		}
	}

	// Token: 0x0600250E RID: 9486 RVA: 0x001C9D98 File Offset: 0x001C8D98
	public spr\u1926 ᜀ()
	{
		spr\u1926 spr_u;
		for (;;)
		{
			IL_0022:
			spr_u = new spr\u1926();
			spr_u.ᜀ = this.ᜀ;
			int num = 0;
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0048;
				case 1:
				{
					if (num >= base.ᜉ())
					{
						num2 = 3;
						continue;
					}
					spr\u24D4 spr_u24D = (spr\u24D4)base.ᜀ(num);
					spr_u.ᜁ(spr_u24D.ᜀ());
					num++;
					num2 = 0;
					continue;
				}
				case 2:
					if (true)
					{
					}
					goto IL_0048;
				case 3:
					goto IL_0061;
				}
				goto IL_0022;
				IL_0048:
				num2 = 1;
			}
			IL_0061:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0077;
			}
		}
		IL_0077:
		if (false)
		{
		}
		return spr_u;
	}

	// Token: 0x04001ED0 RID: 7888
	private new bool ᜀ;
}
