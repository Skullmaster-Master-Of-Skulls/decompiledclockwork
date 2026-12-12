using System;
using System.Collections;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Text;
using Spire.Pdf.Actions;

// Token: 0x0200042A RID: 1066
internal class spr\u23EB : spr᪑, spr\u24F9
{
	// Token: 0x06001B24 RID: 6948 RVA: 0x00153F94 File Offset: 0x00152F94
	public spr\u23EB(sprᝊ A_0, sprᤕ A_1, RectangleF A_2, string A_3, float A_4)
		: this(A_0, (A_1 is spr\u253E) ? ((spr\u253E)A_1).ᜀ() : spr\u2262.ᜋ, spr\u2262.ទ, new PointF(A_2.X, A_2.Y + A_0.ᜃ()), A_3, A_2.Size, A_4)
	{
	}

	// Token: 0x06001B25 RID: 6949 RVA: 0x00153FF0 File Offset: 0x00152FF0
	public spr\u23EB(sprᝊ A_0, sprᤕ A_1, PointF A_2, string A_3, float A_4)
		: this(A_0, (A_1 is spr\u253E) ? ((spr\u253E)A_1).ᜀ() : spr\u2262.ᜋ, spr\u2262.ទ, A_2, A_3, A_4)
	{
	}

	// Token: 0x06001B26 RID: 6950 RVA: 0x0015402C File Offset: 0x0015302C
	public spr\u23EB(sprᝊ A_0, spr\u2262 A_1, spr\u2262 A_2, PointF A_3, string A_4, float A_5)
		: this(A_0, A_1, A_2, A_3, A_4, A_0.ᜃ(A_4), A_5, false)
	{
	}

	// Token: 0x06001B27 RID: 6951 RVA: 0x00154054 File Offset: 0x00153054
	public spr\u23EB(sprᝊ A_0, spr\u2262 A_1, spr\u2262 A_2, PointF A_3, string A_4, SizeF A_5, float A_6)
		: this(A_0, A_1, A_2, A_3, A_4, A_5, A_6, false)
	{
	}

	// Token: 0x06001B28 RID: 6952 RVA: 0x00154074 File Offset: 0x00153074
	public spr\u23EB(sprᝊ A_0, spr\u2262 A_1, spr\u2262 A_2, PointF A_3, string A_4, SizeF A_5, float A_6, bool A_7)
	{
		int num = 0;
		this.ᜅ = PointF.Empty;
		this.ᜆ = SizeF.Empty;
		base..ctor();
		if (A_0 == null)
		{
			throw new ArgumentNullException(PdfNamedAction.b("\u187d\uef7f\uec81\uf083", num));
		}
		if (spr\u2262.ᜁ(A_1, null))
		{
			throw new ArgumentNullException(PdfNamedAction.b("ᵽ\uef7f\uee81\ueb83\uf485", num));
		}
		if (spr\u2262.ᜁ(A_2, null))
		{
			throw new ArgumentNullException(PdfNamedAction.b("ᅽ\uf57f\uf681\ue883\uef85\ue687\uef89쾋\ue18dﲏ\ufd91\ue693", num));
		}
		if (A_4 == null)
		{
			throw new ArgumentNullException(PdfNamedAction.b("\u0a7d\ue57f嬨\uf083", num));
		}
		this.ᜂ = A_0;
		this.ᜁ = A_1;
		this.ᜄ = A_2;
		this.ᜅ = A_3;
		this.ᜇ = A_0.ᜊ().ᜀ(A_4);
		this.ᜆ = A_5;
		this.ᜀ = A_6;
		this.ᜃ = A_7;
	}

	// Token: 0x06001B29 RID: 6953 RVA: 0x00154160 File Offset: 0x00153160
	public sprᝊ ᜐ()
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

	// Token: 0x06001B2A RID: 6954 RVA: 0x001541A4 File Offset: 0x001531A4
	public spr\u2262 \u1714()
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

	// Token: 0x06001B2B RID: 6955 RVA: 0x001541E8 File Offset: 0x001531E8
	public spr\u2262 ᜌ()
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

	// Token: 0x06001B2C RID: 6956 RVA: 0x0015422C File Offset: 0x0015322C
	public PointF ᜀ()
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
		return this.ᜅ;
	}

	// Token: 0x06001B2D RID: 6957 RVA: 0x00154270 File Offset: 0x00153270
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
		this.ᜅ = A_0;
	}

	// Token: 0x06001B2E RID: 6958 RVA: 0x001542B4 File Offset: 0x001532B4
	public virtual string \u1712()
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
		return this.ᜇ;
	}

	// Token: 0x06001B2F RID: 6959 RVA: 0x001542F8 File Offset: 0x001532F8
	public string ᜈ()
	{
		switch (0)
		{
		default:
		{
			int num = 2;
			StringBuilder stringBuilder;
			for (;;)
			{
				ArrayList arrayList;
				IEnumerator enumerator2;
				switch (num)
				{
				case 0:
					try
					{
						num = 4;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_01AA;
							case 1:
								num = 0;
								continue;
							case 2:
							{
								IEnumerator enumerator;
								if (!enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								int num2 = (int)enumerator.Current;
								arrayList.Add(num2);
								num = 3;
								continue;
							}
							}
							IL_015F:
							num = 2;
							continue;
							goto IL_015F;
						}
						IL_01AA:
						goto IL_0112;
					}
					finally
					{
						for (;;)
						{
							IEnumerator enumerator;
							IDisposable disposable = enumerator as IDisposable;
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								if (false)
								{
								}
								num = 2;
								for (;;)
								{
									switch (num)
									{
									case 0:
										goto IL_0211;
									case 1:
										disposable.Dispose();
										num = 0;
										continue;
									case 2:
										if (disposable != null)
										{
											num = 1;
											continue;
										}
										goto IL_0213;
									}
									break;
								}
								break;
							}
						}
						IL_0211:
						IL_0213:;
					}
					goto IL_0214;
				case 1:
				{
					arrayList = new ArrayList();
					IEnumerator enumerator = new spr\u2333(this.ᜇ).ᜂ();
					num = 0;
					continue;
				}
				case 3:
					try
					{
						num = 0;
						for (;;)
						{
							switch (num)
							{
							case 1:
								num = 2;
								continue;
							case 2:
								goto IL_00C4;
							case 3:
							{
								if (!enumerator2.MoveNext())
								{
									num = 1;
									continue;
								}
								int num3 = (int)enumerator2.Current;
								stringBuilder.Append(sprᝅ.ᜂ(num3));
								num = 4;
								continue;
							}
							}
							IL_0079:
							num = 3;
							continue;
							goto IL_0079;
						}
						IL_00C4:
						goto IL_0214;
					}
					finally
					{
						for (;;)
						{
							IDisposable disposable2 = enumerator2 as IDisposable;
							num = 2;
							for (;;)
							{
								switch (num)
								{
								case 0:
									disposable2.Dispose();
									num = 1;
									continue;
								case 1:
									goto IL_010F;
								case 2:
									if (disposable2 != null)
									{
										num = 0;
										continue;
									}
									goto IL_0111;
								}
								break;
							}
						}
						IL_010F:
						IL_0111:;
					}
					goto IL_0112;
				}
				if (true)
				{
				}
				if (this.ᜃ)
				{
					num = 1;
					continue;
				}
				goto IL_024E;
				IL_0112:
				arrayList.Reverse();
				stringBuilder = new StringBuilder();
				enumerator2 = arrayList.GetEnumerator();
				num = 3;
			}
			IL_0214:
			return stringBuilder.ToString();
			IL_024E:
			return this.ᜇ;
		}
		}
	}

	// Token: 0x06001B30 RID: 6960 RVA: 0x00154578 File Offset: 0x00153578
	public PointF ᜑ()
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
		return new PointF(this.ᜍ(), this.ᜉ());
	}

	// Token: 0x06001B31 RID: 6961 RVA: 0x001545C4 File Offset: 0x001535C4
	public SizeF \u1713()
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
		return this.ᜆ;
	}

	// Token: 0x06001B32 RID: 6962 RVA: 0x00154608 File Offset: 0x00153608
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
		this.ᜆ = A_0;
	}

	// Token: 0x06001B33 RID: 6963 RVA: 0x0015464C File Offset: 0x0015364C
	public float ᜉ()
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
		return this.ᜅ.Y - this.ᜂ.ᜃ();
	}

	// Token: 0x06001B34 RID: 6964 RVA: 0x001546A0 File Offset: 0x001536A0
	public float ᜁ()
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
		return this.ᜅ.Y + this.ᜂ.ᜑ();
	}

	// Token: 0x06001B35 RID: 6965 RVA: 0x001546F4 File Offset: 0x001536F4
	public float ᜍ()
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
		return this.ᜅ.X;
	}

	// Token: 0x06001B36 RID: 6966 RVA: 0x0015473C File Offset: 0x0015373C
	[CompilerGenerated]
	public spr\u252E ᜆ()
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
		return this.ᜈ;
	}

	// Token: 0x06001B37 RID: 6967 RVA: 0x00154780 File Offset: 0x00153780
	[CompilerGenerated]
	public void ᜀ(spr\u252E A_0)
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
		this.ᜈ = A_0;
	}

	// Token: 0x06001B38 RID: 6968 RVA: 0x001547C4 File Offset: 0x001537C4
	public float ᜊ()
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
		return this.ᜀ;
	}

	// Token: 0x06001B39 RID: 6969 RVA: 0x00154808 File Offset: 0x00153808
	public RectangleF ᜅ()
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
		return new RectangleF(this.ᜍ(), this.ᜉ(), this.\u1713().Width, this.\u1713().Height);
	}

	// Token: 0x06001B3A RID: 6970 RVA: 0x00154870 File Offset: 0x00153870
	[CompilerGenerated]
	public object ᜂ()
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
		return this.ᜉ;
	}

	// Token: 0x06001B3B RID: 6971 RVA: 0x001548B4 File Offset: 0x001538B4
	[CompilerGenerated]
	public void ᜀ(object A_0)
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
		this.ᜉ = A_0;
	}

	// Token: 0x06001B3C RID: 6972 RVA: 0x001548F8 File Offset: 0x001538F8
	[CompilerGenerated]
	internal sprℨ ᜇ()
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
		return this.ᜊ;
	}

	// Token: 0x06001B3D RID: 6973 RVA: 0x0015493C File Offset: 0x0015393C
	[CompilerGenerated]
	internal void ᜀ(sprℨ A_0)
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
		this.ᜊ = A_0;
	}

	// Token: 0x06001B3E RID: 6974 RVA: 0x00154980 File Offset: 0x00153980
	[CompilerGenerated]
	public spr\u25FD ᜃ()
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
		return this.ᜋ;
	}

	// Token: 0x06001B3F RID: 6975 RVA: 0x001549C4 File Offset: 0x001539C4
	[CompilerGenerated]
	public void ᜀ(spr\u25FD A_0)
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
		this.ᜋ = A_0;
	}

	// Token: 0x06001B40 RID: 6976 RVA: 0x00154A08 File Offset: 0x00153A08
	[CompilerGenerated]
	public spr\u1B70 ᜏ()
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
		return this.ᜌ;
	}

	// Token: 0x06001B41 RID: 6977 RVA: 0x00154A4C File Offset: 0x00153A4C
	[CompilerGenerated]
	public void ᜀ(spr\u1B70 A_0)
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
		this.ᜌ = A_0;
	}

	// Token: 0x06001B42 RID: 6978 RVA: 0x00154A90 File Offset: 0x00153A90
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

	// Token: 0x06001B43 RID: 6979 RVA: 0x00154AD4 File Offset: 0x00153AD4
	public override spr᪑ ᜄ()
	{
		spr\u23EB spr_u23EB;
		for (;;)
		{
			spr_u23EB = (spr\u23EB)base.ᜄ();
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						if (false)
						{
						}
						spr_u23EB.ᜀ(this.ᜃ().ᜎ());
						num = 1;
						continue;
					}
					break;
				case 1:
					goto IL_007E;
				case 2:
					if (spr\u25FD.ᜀ(this.ᜃ(), null))
					{
						if (true)
						{
						}
						num = 0;
						continue;
					}
					goto IL_007E;
				case 3:
					if (this.ᜏ() != null)
					{
						num = 5;
						continue;
					}
					return spr_u23EB;
				case 4:
					return spr_u23EB;
				case 5:
					spr_u23EB.ᜀ((spr\u1B70)this.ᜏ().ᜄ());
					num = 4;
					continue;
				}
				break;
				IL_007E:
				num = 3;
			}
		}
		return spr_u23EB;
	}

	// Token: 0x06001B44 RID: 6980 RVA: 0x00154BBC File Offset: 0x00153BBC
	internal spr\u25FD ᜋ()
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
		spr\u25FD spr_u25FD = new spr\u25FD();
		spr_u25FD.ᜀ(this.ᜀ().X, this.ᜀ().Y);
		spr_u25FD.ᜁ(new spr\u25FD(1f, 0f, -0.34906587f, 1f, 0f, 0f));
		spr_u25FD.ᜀ(-this.ᜀ().X, -this.ᜀ().Y);
		return spr_u25FD;
	}

	// Token: 0x06001B45 RID: 6981 RVA: 0x00154C70 File Offset: 0x00153C70
	public void ᜀ(string A_0, float A_1)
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
		this.ᜇ += A_0;
		this.ᜆ = new SizeF(this.ᜆ.Width + A_1, this.ᜆ.Height);
	}

	// Token: 0x06001B46 RID: 6982 RVA: 0x00154CE0 File Offset: 0x00153CE0
	public void ᜎ()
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
		this.ᜇ = string.Empty;
		this.ᜆ = SizeF.Empty;
	}

	// Token: 0x0400190E RID: 6414
	private new readonly float ᜀ;

	// Token: 0x0400190F RID: 6415
	private readonly spr\u2262 ᜁ;

	// Token: 0x04001910 RID: 6416
	private readonly sprᝊ ᜂ;

	// Token: 0x04001911 RID: 6417
	private readonly bool ᜃ;

	// Token: 0x04001912 RID: 6418
	private new readonly spr\u2262 ᜄ;

	// Token: 0x04001913 RID: 6419
	private PointF ᜅ;

	// Token: 0x04001914 RID: 6420
	private SizeF ᜆ;

	// Token: 0x04001915 RID: 6421
	private string ᜇ;

	// Token: 0x04001916 RID: 6422
	[CompilerGenerated]
	private spr\u252E ᜈ;

	// Token: 0x04001917 RID: 6423
	[CompilerGenerated]
	private object ᜉ;

	// Token: 0x04001918 RID: 6424
	[CompilerGenerated]
	private sprℨ ᜊ;

	// Token: 0x04001919 RID: 6425
	[CompilerGenerated]
	private spr\u25FD ᜋ;

	// Token: 0x0400191A RID: 6426
	[CompilerGenerated]
	private spr\u1B70 ᜌ;
}
