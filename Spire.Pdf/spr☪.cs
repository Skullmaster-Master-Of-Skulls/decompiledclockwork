using System;
using System.Drawing;

// Token: 0x02000515 RID: 1301
internal class spr\u262A : spr\u1930
{
	// Token: 0x06002340 RID: 9024 RVA: 0x001B3DE4 File Offset: 0x001B2DE4
	internal spr\u262A()
	{
		this.ᜁ = RectangleF.Empty;
		this.ᜂ = new spr\u237E(this);
		this.ᜃ = new spr\u237E(this);
		this.ᜄ = new spr\u237E(this);
	}

	// Token: 0x06002341 RID: 9025 RVA: 0x001B3E34 File Offset: 0x001B2E34
	internal override void ᜀ(Graphics A_0, PointF A_1)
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
		this.ᜂ().ᜀ(A_0, A_1);
		this.ᜀ().ᜀ(A_0, A_1);
		this.ᜁ().ᜀ(A_0, A_1);
	}

	// Token: 0x06002342 RID: 9026 RVA: 0x001B3E98 File Offset: 0x001B2E98
	internal void ᜀ(spr\u262A A_0)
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
		this.ᜀ(A_0.ᜀ());
		this.ᜀ(A_0.ᜂ());
		this.ᜀ(A_0.ᜁ());
	}

	// Token: 0x06002343 RID: 9027 RVA: 0x001B3EF8 File Offset: 0x001B2EF8
	internal void ᜀ(spr\u237E A_0)
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_003E:
			goto IL_0040;
		default:
			if (false)
			{
			}
			goto IL_0034;
		}
		int num;
		int num2;
		for (;;)
		{
			IL_001E:
			switch (num)
			{
			case 0:
				return;
			case 1:
				if (num2 >= A_0.ᜁ())
				{
					num = 0;
					continue;
				}
				if (true)
				{
				}
				this.ᜂ(A_0.ᜀ(num2));
				num2++;
				num = 2;
				continue;
			case 2:
				goto IL_0086;
			case 3:
				goto IL_003E;
			}
			goto IL_0034;
		}
		return;
		IL_0086:
		goto IL_0040;
		IL_0034:
		num2 = 0;
		num = 3;
		goto IL_001E;
		IL_0040:
		num = 1;
		goto IL_001E;
	}

	// Token: 0x06002344 RID: 9028 RVA: 0x001B3F90 File Offset: 0x001B2F90
	internal bool ᜁ(spr\u259F A_0)
	{
		for (;;)
		{
			for (;;)
			{
				RectangleF rectangleF = this.ᜄ();
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_00A2;
					case 1:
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
							RectangleF rectangleF2 = this.ᜄ();
							num = 2;
							continue;
						}
						}
						break;
					case 2:
					{
						RectangleF rectangleF2;
						if (rectangleF2.Height != 0f)
						{
							if (true)
							{
							}
							num = 0;
							continue;
						}
						return true;
					}
					case 3:
						if (rectangleF.Width == 0f)
						{
							num = 1;
							continue;
						}
						goto IL_0065;
					}
					break;
				}
			}
		}
		IL_0065:
		return A_0.ᜀ(this.ᜄ());
		IL_00A2:
		goto IL_0065;
	}

	// Token: 0x06002345 RID: 9029 RVA: 0x001B4044 File Offset: 0x001B3044
	internal void ᜂ(spr\u259F A_0)
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_00A9;
			case 2:
				if (A_0.ᜇ())
				{
					num = 3;
					continue;
				}
				this.ᜁ().ᜂ(A_0);
				num = 5;
				continue;
			case 3:
				if (true)
				{
				}
				this.ᜂ().ᜂ(A_0);
				num = 4;
				continue;
			case 4:
				goto IL_006E;
			case 5:
				goto IL_00CC;
			case 6:
				this.ᜀ().ᜂ(A_0);
				goto IL_009E;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_009E:
				num = 0;
				break;
			default:
				if (false)
				{
				}
				if (A_0.ᜆ())
				{
					num = 6;
				}
				else
				{
					num = 2;
				}
				break;
			}
		}
		IL_006E:
		IL_00A9:
		IL_00CC:
		this.ᜀ(A_0);
	}

	// Token: 0x06002346 RID: 9030 RVA: 0x001B4128 File Offset: 0x001B3128
	internal void ᜀ(spr\u259F A_0)
	{
		switch (0)
		{
		default:
		{
			int num = 2;
			RectangleF rectangleF;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_008A;
				case 1:
					if (A_0.ᜇ())
					{
						num = 4;
						continue;
					}
					rectangleF = RectangleF.FromLTRB(A_0.ᜌ().X - A_0.ᜂ(), A_0.ᜉ().Y - A_0.ᜂ(), A_0.ᜍ().X + A_0.ᜂ(), A_0.ᜅ().Y + A_0.ᜂ());
					num = 5;
					continue;
				case 3:
					goto IL_0081;
				case 4:
					goto IL_0137;
				case 5:
					goto IL_0081;
				case 6:
					goto IL_0081;
				case 7:
					if (true)
					{
					}
					rectangleF = new RectangleF(A_0.ᜌ().X - A_0.ᜂ(), A_0.ᜉ().Y - A_0.ᜂ(), A_0.ᜍ().X - A_0.ᜌ().X + A_0.ᜂ(), A_0.ᜂ());
					num = 6;
					continue;
				}
				if (!A_0.ᜆ())
				{
					num = 1;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0137;
				default:
					if (false)
					{
					}
					num = 7;
					continue;
				}
				IL_0081:
				num = 0;
				continue;
				IL_0137:
				rectangleF = new RectangleF(A_0.ᜌ().X - A_0.ᜂ(), A_0.ᜉ().Y - A_0.ᜂ(), A_0.ᜂ(), A_0.ᜅ().Y - A_0.ᜉ().Y + A_0.ᜂ());
				num = 3;
			}
			IL_008A:
			this.ᜁ = ((this.ᜁ.Width == 0f && this.ᜁ.Height == 0f) ? rectangleF : RectangleF.Union(this.ᜁ, rectangleF));
			return;
		}
		}
	}

	// Token: 0x06002347 RID: 9031 RVA: 0x001B4378 File Offset: 0x001B3378
	internal void ᜅ()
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
		this.ᜃ.ᜁ(true, this.ᜂ);
		this.ᜂ.ᜁ(false, this.ᜃ);
	}

	// Token: 0x06002348 RID: 9032 RVA: 0x001B43D8 File Offset: 0x001B33D8
	internal void ᜃ()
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
		this.ᜃ.ᜀ(true);
		this.ᜂ.ᜀ(false);
	}

	// Token: 0x06002349 RID: 9033 RVA: 0x001B442C File Offset: 0x001B342C
	internal spr\u237E ᜂ()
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
		return this.ᜂ;
	}

	// Token: 0x0600234A RID: 9034 RVA: 0x001B4470 File Offset: 0x001B3470
	internal spr\u237E ᜀ()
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
		return this.ᜃ;
	}

	// Token: 0x0600234B RID: 9035 RVA: 0x001B44B4 File Offset: 0x001B34B4
	internal spr\u237E ᜁ()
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
		return this.ᜄ;
	}

	// Token: 0x0600234C RID: 9036 RVA: 0x001B44F8 File Offset: 0x001B34F8
	internal RectangleF ᜄ()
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

	// Token: 0x04001DD7 RID: 7639
	internal new Color ᜀ = Color.OrangeRed;

	// Token: 0x04001DD8 RID: 7640
	private RectangleF ᜁ;

	// Token: 0x04001DD9 RID: 7641
	private readonly spr\u237E ᜂ;

	// Token: 0x04001DDA RID: 7642
	private readonly spr\u237E ᜃ;

	// Token: 0x04001DDB RID: 7643
	private readonly spr\u237E ᜄ;
}
