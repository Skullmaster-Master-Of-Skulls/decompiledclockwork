using System;
using System.Collections;
using System.Drawing;
using Spire.Pdf.General.Paper.Drawing.Rendering.Dml.Charts;
using Spire.Pdf.General.Paper.Drawing.Rendering.Dml.Charts.SimpleTypes;

// Token: 0x020005F2 RID: 1522
internal class sprḭ
{
	// Token: 0x06002BC4 RID: 11204 RVA: 0x0021B3D8 File Offset: 0x0021A3D8
	internal sprḭ(sprὛ A_0, sprᝨ A_1, RectangleF A_2)
	{
		this.ᜃ = spr\u1806.ᜀ(A_2, A_0.ᜃ(), A_1);
		this.ᜁ = A_1;
		this.ᜂ = A_0;
	}

	// Token: 0x06002BC5 RID: 11205 RVA: 0x0021B418 File Offset: 0x0021A418
	private float ᜅ()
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
		return this.ᜃ.Width - (this.ᜅ + this.ᜆ);
	}

	// Token: 0x06002BC6 RID: 11206 RVA: 0x0021B470 File Offset: 0x0021A470
	private float ᜄ()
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
		return this.ᜃ.Height - (this.ᜇ + this.ᜄ);
	}

	// Token: 0x06002BC7 RID: 11207 RVA: 0x0021B4C8 File Offset: 0x0021A4C8
	private bool ᜃ()
	{
		while (this.ᜂ.ᜃ() != null)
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
				return this.ᜂ.ᜃ().ᜃ() == LayoutTarget.Inner;
			}
		}
		return false;
	}

	// Token: 0x06002BC8 RID: 11208 RVA: 0x0021B528 File Offset: 0x0021A528
	internal void ᜆ()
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
		spr\u24A6 spr_u24A = new spr\u24A6();
		this.ᜁ.ᜀ(spr_u24A);
		this.ᜁ();
		this.ᜂ();
		this.ᜀ();
		spr_u24A.ᜀ(new spr\u25FD());
		spr_u24A.ᜀ().ᜀ(this.ᜃ.X, this.ᜃ.Y);
		this.ᜁ.ᜁ();
	}

	// Token: 0x06002BC9 RID: 11209 RVA: 0x0021B5C4 File Offset: 0x0021A5C4
	private void ᜂ()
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
		RectangleF rectangleF = this.ᜇ();
		spr\u1B70 spr_u1B = spr\u1B70.ᜀ(rectangleF);
		spr\u1806.ᜀ(spr_u1B, this.ᜂ.ᜂ(), this.ᜁ.ᜃ().ᜋ(), 1);
		this.ᜁ.ᜄ().ᜁ(spr_u1B);
	}

	// Token: 0x06002BCA RID: 11210 RVA: 0x0021B644 File Offset: 0x0021A644
	private void ᜁ()
	{
		switch (0)
		{
		default:
		{
			this.ᜂ.ᜀ(this.ᜃ, this.ᜁ);
			IEnumerator enumerator = this.ᜂ.ᜀ().GetEnumerator();
			try
			{
				int num = 4;
				for (;;)
				{
					switch (num)
					{
					case 0:
					{
						if (!enumerator.MoveNext())
						{
							num = 3;
							continue;
						}
						spr\u1D9D spr_u1D9D = (spr\u1D9D)enumerator.Current;
						sprṆ sprṆ = this.ᜁ(spr_u1D9D);
						this.ᜀ(sprṆ);
						num = 2;
						continue;
					}
					case 1:
						goto IL_01D6;
					case 3:
						num = 1;
						continue;
					}
					IL_0189:
					num = 0;
					continue;
					goto IL_0189;
				}
				IL_01D6:
				goto IL_014F;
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
								num = 2;
								continue;
							}
							goto IL_0223;
						case 1:
							goto IL_0221;
						case 2:
							disposable.Dispose();
							num = 1;
							continue;
						}
						break;
					}
				}
				IL_0221:
				IL_0223:;
			}
			return;
			for (;;)
			{
				IL_014F:
				IDictionaryEnumerator enumerator2 = this.ᜀ.GetEnumerator();
				try
				{
					int num = 3;
					for (;;)
					{
						switch (num)
						{
						case 0:
							num = 1;
							continue;
						case 1:
							goto IL_00E5;
						case 2:
						{
							if (!enumerator2.MoveNext())
							{
								num = 0;
								continue;
							}
							DictionaryEntry dictionaryEntry = (DictionaryEntry)enumerator2.Current;
							sprṆ sprṆ2 = (sprṆ)dictionaryEntry.Value;
							sprṆ2.ᜀ(this.ᜅ, this.ᜆ, this.ᜇ, this.ᜄ);
							num = 4;
							continue;
						}
						case 4:
							goto IL_0076;
						}
						goto IL_006C;
						IL_0076:
						num = 2;
						continue;
						IL_006C:
						if (true)
						{
						}
						goto IL_0076;
					}
					IL_00E5:
					break;
				}
				finally
				{
					for (;;)
					{
						IDisposable disposable2 = enumerator2 as IDisposable;
						int num = 2;
						for (;;)
						{
							switch (num)
							{
							case 0:
								disposable2.Dispose();
								num = 1;
								continue;
							case 1:
								goto IL_0132;
							case 2:
								IL_0111:
								if (disposable2 != null)
								{
									num = 0;
									continue;
								}
								goto IL_0132;
							}
							break;
							IL_0132:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0111;
							default:
								goto IL_0148;
							}
						}
					}
					IL_0148:
					if (false)
					{
					}
				}
			}
			return;
		}
		}
	}

	// Token: 0x06002BCB RID: 11211 RVA: 0x0021B894 File Offset: 0x0021A894
	private void ᜀ(sprṆ A_0)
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
		this.ᜅ = Math.Max(this.ᜅ, A_0.ᜀ());
		this.ᜆ = Math.Max(this.ᜆ, A_0.ᜁ());
		this.ᜇ = Math.Max(this.ᜇ, A_0.ᜂ());
		this.ᜄ = Math.Max(this.ᜄ, A_0.ᜃ());
	}

	// Token: 0x06002BCC RID: 11212 RVA: 0x0021B92C File Offset: 0x0021A92C
	private sprṆ ᜁ(spr\u1D9D A_0)
	{
		switch (0)
		{
		default:
		{
			long num;
			for (;;)
			{
				num = 0L;
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (this.ᜀ[num] == null)
						{
							num2 = 5;
							continue;
						}
						goto IL_01F3;
					case 1:
						goto IL_0187;
					case 2:
					{
						sprṠ sprṠ;
						this.ᜀ[num] = new sprន(sprṠ.ᜀ(), sprṠ.ᜁ(), this.ᜁ, this.ᜃ, this.ᜃ());
						num2 = 9;
						continue;
					}
					case 3:
						goto IL_004F;
					case 4:
					{
						DmlChartType dmlChartType;
						if (dmlChartType == DmlChartType.RadarChart)
						{
							num2 = 2;
							continue;
						}
						sprṠ sprṠ;
						this.ᜀ[num] = new spr\u2286(sprṠ.ᜀ(), sprṠ.ᜁ(), this.ᜁ, this.ᜃ, this.ᜃ());
						num2 = 10;
						continue;
					}
					case 5:
					{
						DmlChartType dmlChartType = A_0.ᜀ();
						num2 = 4;
						continue;
					}
					case 6:
						if (this.ᜀ[num] == null)
						{
							num2 = 7;
							continue;
						}
						goto IL_01F3;
					case 7:
						this.ᜀ[num] = new spr\u1C2E(this.ᜃ.Size, this.ᜃ());
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_004F;
						default:
							if (false)
							{
							}
							num2 = 1;
							continue;
						}
						break;
					case 8:
					{
						sprṠ sprṠ = (sprṠ)A_0;
						num = sprḭ.ᜀ(sprṠ.ᜀ(), sprṠ.ᜁ());
						num2 = 0;
						continue;
					}
					case 9:
						goto IL_00E7;
					case 10:
						goto IL_01F1;
					}
					break;
					IL_004F:
					if (A_0.\u1715())
					{
						num2 = 8;
					}
					else
					{
						if (true)
						{
						}
						num2 = 6;
					}
				}
			}
			IL_00E7:
			IL_0187:
			IL_01F1:
			IL_01F3:
			return (sprṆ)this.ᜀ[num];
		}
		}
	}

	// Token: 0x06002BCD RID: 11213 RVA: 0x0021BB44 File Offset: 0x0021AB44
	private static long ᜀ(spr\u25BE A_0, spr\u25BE A_1)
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
		long num = (long)A_0.ᜢ();
		long num2 = (long)A_1.ᜢ();
		return (num << 32) + num2;
	}

	// Token: 0x06002BCE RID: 11214 RVA: 0x0021BB98 File Offset: 0x0021AB98
	private void ᜀ()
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
		{
			if (false)
			{
			}
			IEnumerator enumerator = this.ᜂ.ᜀ().GetEnumerator();
			try
			{
				int num = 4;
				for (;;)
				{
					switch (num)
					{
					case 0:
					{
						if (!enumerator.MoveNext())
						{
							num = 2;
							continue;
						}
						spr\u1D9D spr_u1D9D = (spr\u1D9D)enumerator.Current;
						this.ᜀ(spr_u1D9D);
						num = 3;
						continue;
					}
					case 1:
						goto IL_00A6;
					case 2:
						num = 1;
						continue;
					}
					IL_0084:
					num = 0;
					continue;
					goto IL_0084;
				}
				IL_00A6:;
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
							goto IL_00E8;
						case 1:
							disposable.Dispose();
							num = 2;
							continue;
						case 2:
							goto IL_00E6;
						}
						break;
					}
				}
				IL_00E6:
				IL_00E8:;
			}
			break;
		}
		}
	}

	// Token: 0x06002BCF RID: 11215 RVA: 0x0021BCA0 File Offset: 0x0021ACA0
	private void ᜀ(spr\u1D9D A_0)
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
		sprṆ sprṆ = this.ᜁ(A_0);
		sprṆ.ᜅ();
		spr\u24A6 spr_u24A = new spr\u24A6();
		spr_u24A.ᜀ(spr\u1B70.ᜀ(sprṆ.ᜆ()));
		this.ᜁ.ᜀ(spr_u24A);
		A_0.ᜀ(sprṆ, this.ᜁ);
		this.ᜁ.ᜁ();
		A_0.ᜀ(this.ᜁ);
		sprṆ.ᜄ();
	}

	// Token: 0x06002BD0 RID: 11216 RVA: 0x0021BD38 File Offset: 0x0021AD38
	internal RectangleF ᜇ()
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
		return new RectangleF(this.ᜅ, this.ᜇ, this.ᜅ(), this.ᜄ());
	}

	// Token: 0x040022DC RID: 8924
	private readonly Hashtable ᜀ = new Hashtable();

	// Token: 0x040022DD RID: 8925
	private readonly sprᝨ ᜁ;

	// Token: 0x040022DE RID: 8926
	private readonly sprὛ ᜂ;

	// Token: 0x040022DF RID: 8927
	private readonly RectangleF ᜃ;

	// Token: 0x040022E0 RID: 8928
	private float ᜄ;

	// Token: 0x040022E1 RID: 8929
	private float ᜅ;

	// Token: 0x040022E2 RID: 8930
	private float ᜆ;

	// Token: 0x040022E3 RID: 8931
	private float ᜇ;
}
