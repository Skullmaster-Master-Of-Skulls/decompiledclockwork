using System;
using System.Drawing;
using System.Runtime.CompilerServices;

// Token: 0x02000ACE RID: 2766
internal class spr\u220E
{
	// Token: 0x0600567B RID: 22139 RVA: 0x0045681C File Offset: 0x0045581C
	public spr\u220E()
	{
	}

	// Token: 0x0600567C RID: 22140 RVA: 0x00456830 File Offset: 0x00455830
	public spr\u220E(RectangleF A_0, double A_1, double A_2)
	{
		this.ᜀ(A_0.Location);
		this.ᜀ(A_0.Size);
		this.ᜃ(A_1);
		this.ᜂ(A_2);
	}

	// Token: 0x0600567D RID: 22141 RVA: 0x0045686C File Offset: 0x0045586C
	public spr\u220E(RectangleF A_0)
		: this(A_0, 0.0, 360.0)
	{
	}

	// Token: 0x0600567E RID: 22142 RVA: 0x00456894 File Offset: 0x00455894
	[CompilerGenerated]
	public PointF ᜇ()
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

	// Token: 0x0600567F RID: 22143 RVA: 0x004568D8 File Offset: 0x004558D8
	[CompilerGenerated]
	public void ᜀ(PointF A_0)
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

	// Token: 0x06005680 RID: 22144 RVA: 0x0045691C File Offset: 0x0045591C
	[CompilerGenerated]
	public SizeF ᜂ()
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
		return this.ᜂ;
	}

	// Token: 0x06005681 RID: 22145 RVA: 0x00456960 File Offset: 0x00455960
	[CompilerGenerated]
	public void ᜀ(SizeF A_0)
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
		this.ᜂ = A_0;
	}

	// Token: 0x06005682 RID: 22146 RVA: 0x004569A4 File Offset: 0x004559A4
	[CompilerGenerated]
	public double ᜁ()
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

	// Token: 0x06005683 RID: 22147 RVA: 0x004569E8 File Offset: 0x004559E8
	[CompilerGenerated]
	public void ᜃ(double A_0)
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

	// Token: 0x06005684 RID: 22148 RVA: 0x00456A2C File Offset: 0x00455A2C
	[CompilerGenerated]
	public double ᜈ()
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

	// Token: 0x06005685 RID: 22149 RVA: 0x00456A70 File Offset: 0x00455A70
	[CompilerGenerated]
	public void ᜂ(double A_0)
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
		this.ᜄ = A_0;
	}

	// Token: 0x06005686 RID: 22150 RVA: 0x00456AB4 File Offset: 0x00455AB4
	public SizeF ᜅ()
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
		return new SizeF(this.ᜂ().Width / 2f, this.ᜂ().Height / 2f);
	}

	// Token: 0x06005687 RID: 22151 RVA: 0x00456B1C File Offset: 0x00455B1C
	public PointF ᜆ()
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
		return new PointF(this.ᜇ().X + this.ᜅ().Width, this.ᜇ().Y + this.ᜅ().Height);
	}

	// Token: 0x06005688 RID: 22152 RVA: 0x00456B98 File Offset: 0x00455B98
	public PointF ᜄ()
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
		return this.ᜁ(spr\u2109.ᜄ(this.ᜁ()));
	}

	// Token: 0x06005689 RID: 22153 RVA: 0x00456BE4 File Offset: 0x00455BE4
	public PointF ᜀ()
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
		return this.ᜁ(spr\u2109.ᜄ(this.ᜁ() + this.ᜈ()));
	}

	// Token: 0x0600568A RID: 22154 RVA: 0x00456C38 File Offset: 0x00455C38
	public spr\u1A68[] ᜃ()
	{
		switch (0)
		{
		default:
		{
			spr\u1A68[] array;
			for (;;)
			{
				int num = (int)(Math.Abs(this.ᜈ()) / 45.0);
				int num2 = 2;
				for (;;)
				{
					int num3;
					double num5;
					double num6;
					switch (num2)
					{
					case 0:
						goto IL_012D;
					case 1:
						num++;
						num2 = 4;
						continue;
					case 2:
						if (this.ᜈ() % 45.0 != 0.0)
						{
							if (true)
							{
							}
							num2 = 1;
							continue;
						}
						goto IL_00DD;
					case 3:
						goto IL_012D;
					case 4:
						goto IL_00DD;
					case 5:
						return array;
					case 6:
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
							if (num3 >= num)
							{
								num2 = 5;
								continue;
							}
							break;
						}
						double num4 = Math.Min(45.0, Math.Abs(this.ᜁ() + this.ᜈ() - num5));
						num4 *= num6;
						array[num3] = this.ᜀ(num5, num4);
						num5 += num4;
						num3++;
						num2 = 3;
						continue;
					}
					}
					break;
					IL_00DD:
					num = Math.Min(num, 8);
					array = new spr\u1A68[num];
					num5 = this.ᜁ();
					num6 = (double)Math.Sign(this.ᜈ());
					num3 = 0;
					num2 = 0;
					continue;
					IL_012D:
					num2 = 6;
				}
			}
			return array;
		}
		}
	}

	// Token: 0x0600568B RID: 22155 RVA: 0x00456DB4 File Offset: 0x00455DB4
	private spr\u1A68 ᜀ(double A_0, double A_1)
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
		A_0 = spr\u2109.ᜄ(A_0);
		A_1 = spr\u2109.ᜄ(A_1);
		double num = this.ᜀ(A_0);
		double num2 = this.ᜀ(A_0 + A_1);
		double num3 = num2 - num;
		double num4 = num3 / 2.0;
		double num5 = Math.Sin(num3) * (Math.Sqrt(4.0 + 3.0 * Math.Pow(Math.Tan(num4), 2.0)) - 1.0) / 3.0;
		spr\u1A68 spr_u1A = default(spr\u1A68);
		spr_u1A.ᜁ(this.ᜁ(A_0));
		spr_u1A.ᜀ(this.ᜁ(A_0 + A_1));
		spr_u1A.ᜃ(new PointF((float)((double)spr_u1A.ᜂ().X - num5 * (double)this.ᜅ().Width * Math.Sin(num)), (float)((double)spr_u1A.ᜂ().Y + num5 * (double)this.ᜅ().Height * Math.Cos(num))));
		spr_u1A.ᜂ(new PointF((float)((double)spr_u1A.ᜀ().X + num5 * (double)this.ᜅ().Width * Math.Sin(num2)), (float)((double)spr_u1A.ᜀ().Y - num5 * (double)this.ᜅ().Height * Math.Cos(num2))));
		return spr_u1A;
	}

	// Token: 0x0600568C RID: 22156 RVA: 0x00456F60 File Offset: 0x00455F60
	private PointF ᜁ(double A_0)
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
		double num = this.ᜀ(A_0);
		return new PointF((float)((double)this.ᜆ().X + (double)this.ᜅ().Width * Math.Cos(num)), (float)((double)this.ᜆ().Y + (double)this.ᜅ().Height * Math.Sin(num)));
	}

	// Token: 0x0600568D RID: 22157 RVA: 0x00456FF8 File Offset: 0x00455FF8
	private double ᜀ(double A_0)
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
		return Math.Atan2(1.0 / (double)this.ᜅ().Height * Math.Sin(A_0), 1.0 / (double)this.ᜅ().Width * Math.Cos(A_0));
	}

	// Token: 0x04003D98 RID: 15768
	private const double ᜀ = 45.0;

	// Token: 0x04003D99 RID: 15769
	[CompilerGenerated]
	private PointF ᜁ;

	// Token: 0x04003D9A RID: 15770
	[CompilerGenerated]
	private SizeF ᜂ;

	// Token: 0x04003D9B RID: 15771
	[CompilerGenerated]
	private double ᜃ;

	// Token: 0x04003D9C RID: 15772
	[CompilerGenerated]
	private double ᜄ;
}
