using System;
using System.Collections;
using System.Drawing;
using Spire.Pdf.Actions;

// Token: 0x020005F1 RID: 1521
internal class spr\u1C79 : spr\u2289
{
	// Token: 0x06002BBA RID: 11194 RVA: 0x0021A994 File Offset: 0x00219994
	public spr\u1C79(spr\u1D9D A_0)
		: base(A_0)
	{
		this.ᜀ = (sprẦ)A_0;
	}

	// Token: 0x06002BBB RID: 11195 RVA: 0x0021A9B4 File Offset: 0x002199B4
	protected override spr\u1F8A ᜂ()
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

	// Token: 0x06002BBC RID: 11196 RVA: 0x0021A9F8 File Offset: 0x002199F8
	protected override spr\u1F8A ᜃ()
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

	// Token: 0x06002BBD RID: 11197 RVA: 0x0021AA3C File Offset: 0x00219A3C
	internal override void ᜀ(sprṆ A_0, sprᝨ A_1)
	{
		for (;;)
		{
			base.ᜅ().ᜀ(A_0, A_1);
			spr\u2286 spr_u = (spr\u2286)A_0;
			this.ᜀ(spr_u);
			int num = 10;
			for (;;)
			{
				switch (num)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00BE;
					default:
						goto IL_0152;
					}
					break;
				case 1:
					goto IL_00B3;
				case 2:
					goto IL_006D;
				case 3:
					goto IL_0079;
				case 4:
					if (true)
					{
					}
					base.ᜃ(spr_u, A_1);
					num = 3;
					continue;
				case 5:
					num = 9;
					continue;
				case 6:
					goto IL_00B3;
				case 7:
					goto IL_00BE;
				case 8:
					num = 11;
					continue;
				case 9:
					if (this.ᜀ.ᜁ())
					{
						num = 4;
						continue;
					}
					goto IL_0079;
				case 10:
					if (this.ᜂ() != null)
					{
						num = 8;
						continue;
					}
					goto IL_006D;
				case 11:
					if (this.ᜃ() != null)
					{
						num = 5;
						continue;
					}
					goto IL_006D;
				}
				break;
				IL_006D:
				int num2 = 0;
				num = 1;
				continue;
				IL_0079:
				base.ᜂ(spr_u, A_1);
				num = 2;
				continue;
				IL_00B3:
				num = 7;
				continue;
				IL_00BE:
				if (num2 >= this.ᜀ.\u1714())
				{
					num = 0;
				}
				else
				{
					this.ᜀ(num2, A_1);
					num2++;
					num = 6;
				}
			}
		}
		IL_0152:
		if (false)
		{
		}
		this.ᜀ(this.ᜉ, this.ᜈ, A_1);
		this.ᜀ(this.ᜃ, this.ᜂ, A_1);
		this.ᜀ(this.ᜅ, this.ᜄ, A_1);
		this.ᜀ(this.ᜇ, this.ᜆ, A_1);
	}

	// Token: 0x06002BBE RID: 11198 RVA: 0x0021ABF0 File Offset: 0x00219BF0
	protected override void ᜀ(spr\u1D51 A_0, sprᝨ A_1)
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
		this.ᜁ(A_0, A_1);
	}

	// Token: 0x06002BBF RID: 11199 RVA: 0x0021AC34 File Offset: 0x00219C34
	protected override void ᜁ(spr\u1D51 A_0, sprᝨ A_1)
	{
		switch (0)
		{
		default:
		{
			IEnumerator enumerator = this.ᜀ.ᜎ().GetEnumerator();
			try
			{
				int num = 4;
				for (;;)
				{
					switch (num)
					{
					case 1:
						goto IL_00B3;
					case 2:
					{
						if (!enumerator.MoveNext())
						{
							num = 3;
							continue;
						}
						spr\u1F8A spr_u1F8A = (spr\u1F8A)enumerator.Current;
						spr\u24A6 spr_u24A = spr\u24E4.ᜀ(spr_u1F8A.ᜊ(), spr_u1F8A.ᜅ().ᜁ(), A_0.ᜇ(), A_1);
						A_0.ᜀ(spr_u24A, spr_u1F8A.ᜇ());
						num = 0;
						continue;
					}
					case 3:
						num = 1;
						continue;
					}
					IL_008B:
					num = 2;
					continue;
					goto IL_008B;
				}
				IL_00B3:;
			}
			finally
			{
				for (;;)
				{
					IL_00EE:
					IDisposable disposable = enumerator as IDisposable;
					int num = 1;
					for (;;)
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00EE;
						default:
							if (false)
							{
							}
							if (true)
							{
							}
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
								goto IL_011D;
							case 2:
								goto IL_011B;
							}
							goto IL_00EE;
						}
					}
				}
				IL_011B:
				IL_011D:;
			}
			return;
		}
		}
	}

	// Token: 0x06002BC0 RID: 11200 RVA: 0x0021AD7C File Offset: 0x00219D7C
	private void ᜀ(int A_0, sprᝨ A_1)
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				return;
			case 2:
				spr\u1C79.ᜀ(this.ᜉ[A_0], this.ᜃ[A_0], this.ᜁ, this.ᜀ.ᜄ(), A_1);
				num = 1;
				continue;
			case 3:
				num = 4;
				continue;
			case 4:
				goto IL_00B8;
			}
			if (this.ᜈ == null)
			{
				break;
			}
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
				num = 3;
				continue;
			}
			IL_00B8:
			if (this.ᜂ == null)
			{
				break;
			}
			num = 2;
		}
	}

	// Token: 0x06002BC1 RID: 11201 RVA: 0x0021AE58 File Offset: 0x00219E58
	internal static void ᜀ(PointF A_0, PointF A_1, float A_2, spr\u1CF9 A_3, sprᝨ A_4)
	{
		switch (0)
		{
		default:
		{
			RectangleF rectangleF;
			spr\u2494 spr_u2;
			spr\u209E spr_u209E2;
			for (;;)
			{
				float num = A_1.Y - A_0.Y;
				float num2 = A_0.X - A_2 / 2f;
				float y = A_0.Y;
				rectangleF = new RectangleF(num2, y, A_2, num);
				int num3 = 8;
				for (;;)
				{
					spr\u209E spr_u209E;
					spr\u2494 spr_u;
					switch (num3)
					{
					case 0:
						spr_u209E = A_4.ᜃ().ᜀ();
						goto IL_0147;
					case 1:
						num3 = 10;
						continue;
					case 2:
						if (num >= 0f)
						{
							num3 = 1;
							continue;
						}
						num3 = 9;
						continue;
					case 3:
						goto IL_0117;
					case 4:
						num3 = 0;
						continue;
					case 5:
						if (A_3 != null)
						{
							num3 = 7;
							continue;
						}
						goto IL_0170;
					case 6:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_013F;
						default:
							if (false)
							{
							}
							spr_u209E = A_4.ᜃ().ᜆ();
							goto IL_0147;
						}
						break;
					case 7:
						num3 = 2;
						continue;
					case 8:
						if (num >= 0f)
						{
							num3 = 4;
							continue;
						}
						num3 = 6;
						continue;
					case 9:
						goto IL_013F;
					case 10:
						spr_u = A_3.ᜁ();
						goto IL_0101;
					}
					break;
					IL_0101:
					spr_u2 = spr_u;
					if (true)
					{
					}
					num3 = 3;
					continue;
					IL_013F:
					spr_u = A_3.ᜀ();
					goto IL_0101;
					IL_0147:
					spr_u209E2 = spr_u209E;
					spr_u2 = new spr\u2494();
					num3 = 5;
				}
			}
			IL_0117:
			IL_0170:
			spr\u1B70 spr_u1B = spr\u1B70.ᜀ(rectangleF);
			spr\u1806.ᜀ(spr_u1B, spr_u2, spr_u209E2, 0);
			A_4.ᜄ().ᜁ(spr_u1B);
			return;
		}
		}
	}

	// Token: 0x06002BC2 RID: 11202 RVA: 0x0021B004 File Offset: 0x0021A004
	private void ᜀ(PointF[] A_0, spr\u1F8A A_1, sprᝨ A_2)
	{
		int num = 0;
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
					if (true)
					{
					}
					if (false)
					{
					}
					break;
				}
				break;
			case 1:
			{
				sprί.ᜁ(A_0, A_2, A_1, false, false);
				sprί.ᜀ(A_0, A_2, A_1);
				spr\u2413[] array = spr\u2413.ᜀ(A_1, this.ᜀ, A_2, A_0);
				base.ᜀ(array);
				num = 2;
				continue;
			}
			case 2:
				return;
			}
			if (A_1 == null)
			{
				break;
			}
			num = 1;
		}
	}

	// Token: 0x06002BC3 RID: 11203 RVA: 0x0021B09C File Offset: 0x0021A09C
	private void ᜀ(spr\u2286 A_0)
	{
		int num = 15;
		if (true)
		{
		}
		switch (0)
		{
		default:
		{
			IEnumerator enumerator = this.ᜀ.ᜎ().GetEnumerator();
			try
			{
				int num2 = 9;
				for (;;)
				{
					switch (num2)
					{
					case 1:
						num2 = 16;
						continue;
					case 2:
						num2 = 18;
						continue;
					case 4:
					{
						string text;
						if (!(text == PdfNamedAction.b("얌\ue68e\uf690ﮒ", num)))
						{
							num2 = 1;
							continue;
						}
						spr\u1F8A spr_u1F8A;
						this.ᜄ = spr_u1F8A;
						this.ᜅ = A_0.ᜀ(this.ᜄ);
						num2 = 0;
						continue;
					}
					case 5:
						goto IL_027C;
					case 6:
					{
						string text;
						if (!(text == PdfNamedAction.b("슌ﾎ\uf490ﶒ", num)))
						{
							num2 = 12;
							continue;
						}
						spr\u1F8A spr_u1F8A;
						this.ᜈ = spr_u1F8A;
						this.ᜉ = A_0.ᜀ(this.ᜈ);
						num2 = 7;
						continue;
					}
					case 8:
						num2 = 5;
						continue;
					case 11:
						num2 = 10;
						continue;
					case 12:
						num2 = 4;
						continue;
					case 14:
					{
						string text;
						spr\u1F8A spr_u1F8A;
						if ((text = spr_u1F8A.ᜇ()) != null)
						{
							num2 = 15;
							continue;
						}
						break;
					}
					case 15:
						num2 = 6;
						continue;
					case 16:
					{
						string text;
						if (!(text == PdfNamedAction.b("소\ue08e\ue690", num)))
						{
							num2 = 2;
							continue;
						}
						spr\u1F8A spr_u1F8A;
						this.ᜆ = spr_u1F8A;
						this.ᜇ = A_0.ᜀ(this.ᜆ);
						num2 = 13;
						continue;
					}
					case 17:
					{
						if (!enumerator.MoveNext())
						{
							num2 = 8;
							continue;
						}
						spr\u1F8A spr_u1F8A = (spr\u1F8A)enumerator.Current;
						num2 = 14;
						continue;
					}
					case 18:
					{
						string text;
						if (!(text == PdfNamedAction.b("캌\ue38eﺐ\ue092\uf094", num)))
						{
							num2 = 11;
							continue;
						}
						spr\u1F8A spr_u1F8A;
						this.ᜂ = spr_u1F8A;
						this.ᜃ = A_0.ᜀ(this.ᜂ);
						num2 = 3;
						continue;
					}
					}
					IL_01B3:
					num2 = 17;
					continue;
					goto IL_01B3;
				}
				IL_027C:;
			}
			finally
			{
				for (;;)
				{
					IL_02AF:
					IDisposable disposable = enumerator as IDisposable;
					int num2 = 1;
					for (;;)
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_02AF;
						default:
							if (false)
							{
							}
							switch (num2)
							{
							case 0:
								goto IL_02DC;
							case 1:
								if (disposable != null)
								{
									num2 = 2;
									continue;
								}
								goto IL_02DE;
							case 2:
								disposable.Dispose();
								num2 = 0;
								continue;
							}
							goto IL_02AF;
						}
					}
				}
				IL_02DC:
				IL_02DE:;
			}
			this.ᜁ = A_0.ᜀ(1, (this.ᜀ.ᜄ() != null) ? this.ᜀ.ᜄ().ᜃ() : 0);
			return;
		}
		}
	}

	// Token: 0x040022D2 RID: 8914
	private new readonly sprẦ ᜀ;

	// Token: 0x040022D3 RID: 8915
	private new float ᜁ;

	// Token: 0x040022D4 RID: 8916
	private new spr\u1F8A ᜂ;

	// Token: 0x040022D5 RID: 8917
	private new PointF[] ᜃ;

	// Token: 0x040022D6 RID: 8918
	private spr\u1F8A ᜄ;

	// Token: 0x040022D7 RID: 8919
	private PointF[] ᜅ;

	// Token: 0x040022D8 RID: 8920
	private spr\u1F8A ᜆ;

	// Token: 0x040022D9 RID: 8921
	private PointF[] ᜇ;

	// Token: 0x040022DA RID: 8922
	private spr\u1F8A ᜈ;

	// Token: 0x040022DB RID: 8923
	private PointF[] ᜉ;
}
