using System;
using System.Collections;
using System.Drawing;
using Spire.Pdf.General.Paper.Drawing.Rendering.Dml.Charts;

// Token: 0x020004EF RID: 1263
internal abstract class spr\u2289
{
	// Token: 0x060021B0 RID: 8624 RVA: 0x0019F3F8 File Offset: 0x0019E3F8
	internal spr\u2289(spr\u1D9D A_0)
	{
		this.ᜀ = A_0;
	}

	// Token: 0x060021B1 RID: 8625 RVA: 0x0019F420 File Offset: 0x0019E420
	protected spr\u23B4 ᜅ()
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				this.ᜂ = new spr\u23B4(this.ᜀ);
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					num = 1;
					continue;
				}
				break;
			case 1:
				goto IL_0075;
			}
			if (true)
			{
			}
			if (this.ᜂ != null)
			{
				break;
			}
			num = 0;
		}
		IL_0075:
		return this.ᜂ;
	}

	// Token: 0x060021B2 RID: 8626 RVA: 0x0019F4AC File Offset: 0x0019E4AC
	protected virtual spr\u1F8A ᜂ()
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				this.ᜀ();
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
					continue;
				}
				break;
			case 2:
				goto IL_006A;
			}
			if (true)
			{
			}
			if (this.ᜃ != null)
			{
				break;
			}
			num = 1;
		}
		IL_006A:
		return this.ᜃ;
	}

	// Token: 0x060021B3 RID: 8627 RVA: 0x0019F52C File Offset: 0x0019E52C
	protected virtual spr\u1F8A ᜃ()
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				this.ᜀ();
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
					num = 2;
					continue;
				}
				break;
			case 2:
				goto IL_006A;
			}
			if (this.ᜄ != null)
			{
				break;
			}
			num = 1;
		}
		IL_006A:
		return this.ᜄ;
	}

	// Token: 0x060021B4 RID: 8628
	internal abstract void ᜀ(sprṆ A_0, sprᝨ A_1);

	// Token: 0x060021B5 RID: 8629 RVA: 0x0019F5AC File Offset: 0x0019E5AC
	internal void ᜂ(spr\u1D51 A_0, sprᝨ A_1)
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
			if (A_0.ᜈ())
			{
				if (true)
				{
				}
				this.ᜀ(A_0, A_1);
				return;
			}
			break;
		}
		this.ᜁ(A_0, A_1);
	}

	// Token: 0x060021B6 RID: 8630 RVA: 0x0019F604 File Offset: 0x0019E604
	internal void ᜀ(sprᝨ A_0)
	{
		for (;;)
		{
			IEnumerator enumerator = this.ᜁ.GetEnumerator();
			try
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 2:
						num = 3;
						continue;
					case 3:
						goto IL_0072;
					case 4:
					{
						if (!enumerator.MoveNext())
						{
							num = 2;
							continue;
						}
						spr\u2413 spr_u = (spr\u2413)enumerator.Current;
						spr_u.ᜅ();
						num = 0;
						continue;
					}
					}
					IL_0050:
					num = 4;
					continue;
					goto IL_0050;
				}
				IL_0072:;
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
							goto IL_00B4;
						case 1:
							goto IL_00B2;
						case 2:
							disposable.Dispose();
							num = 1;
							continue;
						}
						break;
					}
				}
				IL_00B2:
				IL_00B4:;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_00D5;
			}
		}
		IL_00D5:
		if (true)
		{
		}
		if (false)
		{
		}
	}

	// Token: 0x060021B7 RID: 8631 RVA: 0x0019F704 File Offset: 0x0019E704
	protected virtual void ᜀ(spr\u1D51 A_0, sprᝨ A_1)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				IL_0027:
				int num;
				spr\u1F8A spr_u1F8A;
				string[] array;
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_00C6:
					num = 2;
					break;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					spr_u1F8A = (spr\u1F8A)this.ᜀ.ᜎ()[0];
					array = spr\u2289.ᜀ(this.ᜀ, spr_u1F8A);
					num2 = 0;
					num = 1;
					break;
				}
				for (;;)
				{
					switch (num)
					{
					case 0:
						return;
					case 1:
						goto IL_007C;
					case 2:
						goto IL_007C;
					case 3:
						if (num2 >= array.Length)
						{
							num = 0;
							continue;
						}
						goto IL_0099;
					}
					goto IL_0027;
					IL_007C:
					num = 3;
				}
				IL_0099:
				spr\u24A6 spr_u24A = spr\u24E4.ᜁ(spr_u1F8A.ᜊ(), spr_u1F8A.ᜅ().ᜀ(num2), A_0.ᜋ(), A_1);
				A_0.ᜀ(spr_u24A, array[num2]);
				num2++;
				goto IL_00C6;
			}
			return;
		}
	}

	// Token: 0x060021B8 RID: 8632 RVA: 0x0019F7F0 File Offset: 0x0019E7F0
	protected virtual void ᜁ(spr\u1D51 A_0, sprᝨ A_1)
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			IEnumerator enumerator = this.ᜀ.ᜎ().GetEnumerator();
			try
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (!enumerator.MoveNext())
						{
							num = 3;
							continue;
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
							spr\u1F8A spr_u1F8A = (spr\u1F8A)enumerator.Current;
							spr\u24A6 spr_u24A = spr\u24E4.ᜁ(spr_u1F8A.ᜊ(), spr_u1F8A.ᜈ(), A_0.ᜋ(), A_1);
							A_0.ᜀ(spr_u24A, spr_u1F8A.ᜇ());
							num = 1;
							continue;
						}
						}
						break;
					case 3:
						num = 4;
						continue;
					case 4:
						goto IL_00DF;
					}
					IL_00B4:
					num = 0;
					continue;
					IL_0059:
					goto IL_00B4;
					goto IL_0059;
				}
				IL_00DF:;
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
							goto IL_0125;
						case 1:
							goto IL_0123;
						case 2:
							disposable.Dispose();
							num = 1;
							continue;
						}
						break;
					}
				}
				IL_0123:
				IL_0125:;
			}
			return;
		}
		}
	}

	// Token: 0x060021B9 RID: 8633 RVA: 0x0019F934 File Offset: 0x0019E934
	protected void ᜃ(spr\u2286 A_0, sprᝨ A_1)
	{
		int num = 6;
		for (;;)
		{
			switch (num)
			{
			case 0:
				num = 9;
				continue;
			case 1:
				if (true)
				{
				}
				goto IL_0052;
			case 2:
				if (this.ᜀ.ᜀ() != DmlChartType.StockChart)
				{
					goto IL_011C;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0052;
				default:
					if (false)
					{
					}
					num = 3;
					continue;
				}
				break;
			case 3:
				return;
			case 4:
				if (this.ᜀ.ᜀ() == DmlChartType.LineChart)
				{
					num = 8;
					continue;
				}
				goto IL_011C;
			case 5:
				if (this.ᜀ.ᜀ() == DmlChartType.Line3DChart)
				{
					num = 1;
					continue;
				}
				goto IL_011C;
			case 7:
				num = 4;
				continue;
			case 8:
				num = 5;
				continue;
			case 9:
				if (this.ᜀ.ᜀ() == DmlChartType.Area3DChart)
				{
					num = 7;
					continue;
				}
				goto IL_011C;
			}
			if (this.ᜀ.ᜀ() == DmlChartType.AreaChart)
			{
				num = 0;
				continue;
			}
			goto IL_011C;
			IL_0052:
			num = 2;
		}
		return;
		IL_011C:
		this.ᜀ(A_0, A_1, true);
	}

	// Token: 0x060021BA RID: 8634 RVA: 0x0019FA68 File Offset: 0x0019EA68
	protected void ᜂ(spr\u2286 A_0, sprᝨ A_1)
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (this.ᜀ.ᜀ() == DmlChartType.StockChart)
				{
					num = 5;
					continue;
				}
				goto IL_00B2;
			case 1:
				num = 0;
				continue;
			case 3:
				if (this.ᜀ.ᜀ() == DmlChartType.Line3DChart)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0036;
					}
					if (false)
					{
					}
					num = 1;
					continue;
				}
				goto IL_00B2;
			case 4:
				num = 3;
				continue;
			case 5:
				return;
			}
			goto IL_0028;
			IL_0036:
			if (true)
			{
			}
			num = 4;
			continue;
			IL_0028:
			if (this.ᜀ.ᜀ() == DmlChartType.LineChart)
			{
				goto IL_0036;
			}
			goto IL_00B2;
		}
		return;
		IL_00B2:
		this.ᜀ(A_0, A_1, false);
	}

	// Token: 0x060021BB RID: 8635 RVA: 0x0019FB30 File Offset: 0x0019EB30
	private void ᜀ(spr\u2286 A_0, sprᝨ A_1, bool A_2)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				PointF pointF = A_0.ᜉ();
				int num = 0;
				for (;;)
				{
					spr\u2494 spr_u;
					spr\u2494 spr_u2;
					int num2;
					switch (num)
					{
					case 0:
						if (!A_2)
						{
							num = 8;
							continue;
						}
						num = 7;
						continue;
					case 1:
						goto IL_0101;
					case 2:
					{
						sprᡯ sprᡯ;
						if (sprᡯ != null)
						{
							num = 9;
							continue;
						}
						goto IL_0101;
					}
					case 3:
						num = 2;
						continue;
					case 4:
					{
						sprᡯ sprᡯ2;
						if (sprᡯ2 != null)
						{
							num = 6;
							continue;
						}
						goto IL_0101;
					}
					case 5:
						goto IL_0150;
					case 6:
					{
						sprᡯ sprᡯ;
						sprᡯ sprᡯ3;
						PointF pointF2 = A_0.ᜈ(sprᡯ3.ᜀ(), sprᡯ.ᜀ());
						sprᡯ sprᡯ2;
						PointF pointF3 = A_0.ᜈ(sprᡯ3.ᜀ(), sprᡯ2.ᜀ());
						num = 13;
						continue;
					}
					case 7:
						spr_u = (spr\u2494)this.ᜀ.\u1712().ᜀ(DmlChartAttrs.DropLines);
						goto IL_01A2;
					case 8:
						num = 12;
						continue;
					case 9:
						num = 4;
						continue;
					case 10:
						goto IL_0150;
					case 11:
						goto IL_0101;
					case 12:
						spr_u = (spr\u2494)this.ᜀ.\u1712().ᜀ(DmlChartAttrs.HiLowLines);
						goto IL_01A2;
					case 13:
					{
						if (A_2)
						{
							num = 15;
							continue;
						}
						PointF pointF2;
						PointF pointF3;
						spr\u2289.ᜀ(pointF2, pointF3, spr_u2, A_1);
						num = 1;
						continue;
					}
					case 14:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00AB;
						default:
						{
							if (false)
							{
							}
							sprᡯ sprᡯ3;
							if (sprᡯ3 != null)
							{
								num = 3;
								continue;
							}
							goto IL_0101;
						}
						}
						break;
					case 15:
					{
						if (true)
						{
						}
						PointF pointF2;
						PointF pointF4 = new PointF(pointF2.X, pointF.Y);
						spr\u2289.ᜀ(pointF2, pointF4, spr_u2, A_1);
						PointF pointF3;
						spr\u2289.ᜀ(pointF3, pointF4, spr_u2, A_1);
						goto IL_00AB;
					}
					case 16:
						return;
					case 17:
					{
						if (num2 >= this.ᜀ.\u1714())
						{
							num = 16;
							continue;
						}
						sprᡯ sprᡯ3 = this.ᜂ().ᜎ().ᜀ(num2);
						sprᡯ sprᡯ = this.ᜂ().ᜌ().ᜀ(num2);
						sprᡯ sprᡯ2 = this.ᜃ().ᜌ().ᜀ(num2);
						num = 14;
						continue;
					}
					}
					break;
					IL_00AB:
					num = 11;
					continue;
					IL_0101:
					num2++;
					num = 5;
					continue;
					IL_0150:
					num = 17;
					continue;
					IL_01A2:
					spr_u2 = spr_u;
					num2 = 0;
					num = 10;
				}
			}
			return;
		}
	}

	// Token: 0x060021BC RID: 8636 RVA: 0x0019FDCC File Offset: 0x0019EDCC
	internal static void ᜀ(PointF A_0, PointF A_1, spr\u2494 A_2, sprᝨ A_3)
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
		spr\u1B70 spr_u1B = spr\u1B70.ᜀ(A_0, A_1);
		spr_u1B.ᜀ(spr\u1806.ᜀ(A_2, A_3.ᜃ().ᜉ(), 0));
		A_3.ᜄ().ᜁ(spr_u1B);
	}

	// Token: 0x060021BD RID: 8637 RVA: 0x0019FE34 File Offset: 0x0019EE34
	internal static string[] ᜀ(spr\u1D9D A_0, spr\u1F8A A_1)
	{
		string[] array;
		for (;;)
		{
			array = new string[A_1.ᜉ()];
			int num = 0;
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						if (false)
						{
						}
						goto IL_0054;
					}
					break;
				case 1:
					goto IL_0054;
				case 2:
					return array;
				case 3:
					if (num >= A_1.ᜉ())
					{
						num2 = 2;
						continue;
					}
					array[num] = spr\u1806.ᜀ(A_1.ᜎ().ᜀ(num));
					num++;
					num2 = 1;
					continue;
				}
				break;
				IL_0054:
				num2 = 3;
			}
		}
		return array;
	}

	// Token: 0x060021BE RID: 8638 RVA: 0x0019FEE0 File Offset: 0x0019EEE0
	internal void ᜀ(spr\u2413 A_0)
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				return;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					this.ᜁ.Add(A_0);
					num = 0;
					continue;
				}
				break;
			}
			IL_001C:
			if (true)
			{
			}
			if (A_0 != null)
			{
				num = 1;
				continue;
			}
			break;
			goto IL_001C;
		}
	}

	// Token: 0x060021BF RID: 8639 RVA: 0x0019FF5C File Offset: 0x0019EF5C
	internal void ᜀ(spr\u2413[] A_0)
	{
		for (;;)
		{
			int num = 0;
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						if (false)
						{
						}
						goto IL_004A;
					}
					break;
				case 1:
					goto IL_004A;
				case 2:
				{
					if (num >= A_0.Length)
					{
						num2 = 3;
						continue;
					}
					spr\u2413 spr_u = A_0[num];
					this.ᜀ(spr_u);
					num++;
					num2 = 1;
					continue;
				}
				case 3:
					return;
				}
				break;
				IL_004A:
				num2 = 2;
			}
		}
	}

	// Token: 0x060021C0 RID: 8640 RVA: 0x0019FFF4 File Offset: 0x0019EFF4
	private void ᜀ()
	{
		switch (0)
		{
		default:
		{
			spr\u1F8A spr_u1F8A = (spr\u1F8A)this.ᜀ.ᜎ()[0];
			this.ᜃ = new spr\u1F8A();
			this.ᜃ.ᜎ().ᜀ(new spr\u1A64(spr_u1F8A.ᜎ().ᜁ().ᜁ(), false));
			this.ᜃ.ᜌ().ᜀ(new spr\u1A64(spr_u1F8A.ᜌ().ᜁ().ᜁ(), false));
			this.ᜄ = new spr\u1F8A();
			this.ᜄ.ᜎ().ᜀ(new spr\u1A64(spr_u1F8A.ᜌ().ᜁ().ᜁ(), false));
			this.ᜄ.ᜌ().ᜀ(new spr\u1A64(spr_u1F8A.ᜌ().ᜁ().ᜁ(), false));
			IEnumerator enumerator = this.ᜀ.ᜎ().GetEnumerator();
			try
			{
				int num = 8;
				for (;;)
				{
					int num2;
					spr\u1F8A spr_u1F8A2;
					sprᡯ sprᡯ2;
					sprᡯ sprᡯ3;
					sprᡯ sprᡯ4;
					switch (num)
					{
					case 0:
						num = 11;
						continue;
					case 1:
						num = 19;
						continue;
					case 2:
					{
						sprᡯ sprᡯ;
						if (sprᡯ != null)
						{
							num = 18;
							continue;
						}
						goto IL_0269;
					}
					case 3:
						goto IL_0241;
					case 4:
					{
						if (num2 >= this.ᜀ.\u1714())
						{
							num = 17;
							continue;
						}
						sprᡯ sprᡯ = spr_u1F8A2.ᜎ().ᜀ(num2);
						num = 2;
						continue;
					}
					case 5:
						if (!enumerator.MoveNext())
						{
							num = 0;
							continue;
						}
						spr_u1F8A2 = (spr\u1F8A)enumerator.Current;
						num2 = 0;
						num = 21;
						continue;
					case 6:
						goto IL_02C6;
					case 7:
						if (sprᡯ2.ᜀ() > sprᡯ3.ᜀ())
						{
							num = 3;
							continue;
						}
						goto IL_038B;
					case 9:
						goto IL_0269;
					case 10:
						goto IL_0298;
					case 11:
						goto IL_03CE;
					case 12:
						goto IL_01A9;
					case 13:
						if (sprᡯ2 != null)
						{
							num = 20;
							continue;
						}
						goto IL_0241;
					case 14:
						goto IL_038B;
					case 15:
						if (sprᡯ4 != null)
						{
							num = 1;
							continue;
						}
						goto IL_02C6;
					case 16:
						goto IL_0296;
					case 17:
						goto IL_0218;
					case 18:
					{
						sprᡯ sprᡯ;
						this.ᜃ.ᜎ().ᜁ().ᜀ(sprᡯ);
						this.ᜄ.ᜎ().ᜁ().ᜀ(sprᡯ);
						num = 9;
						continue;
					}
					case 19:
						if (sprᡯ4.ᜀ() < sprᡯ3.ᜀ())
						{
							num = 6;
							continue;
						}
						goto IL_01A9;
					case 20:
						num = 7;
						continue;
					case 21:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0296;
						default:
							if (false)
							{
							}
							goto IL_0298;
						}
						break;
					case 22:
						if (sprᡯ3 != null)
						{
							num = 16;
							continue;
						}
						goto IL_01A9;
					}
					goto IL_015F;
					IL_01A9:
					num2++;
					num = 10;
					continue;
					IL_0218:
					num = 5;
					continue;
					IL_015F:
					if (true)
					{
					}
					goto IL_0218;
					IL_0241:
					this.ᜄ.ᜌ().ᜁ().ᜀ(sprᡯ3);
					num = 14;
					continue;
					IL_0269:
					sprᡯ3 = spr_u1F8A2.ᜌ().ᜀ(num2);
					num = 22;
					continue;
					IL_0296:
					sprᡯ2 = this.ᜄ.ᜌ().ᜀ(num2);
					num = 13;
					continue;
					IL_0298:
					num = 4;
					continue;
					IL_02C6:
					this.ᜃ.ᜌ().ᜁ().ᜀ(sprᡯ3);
					num = 12;
					continue;
					IL_038B:
					sprᡯ4 = this.ᜃ.ᜌ().ᜀ(num2);
					num = 15;
				}
				IL_03CE:;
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
							goto IL_0418;
						case 1:
							goto IL_0416;
						case 2:
							disposable.Dispose();
							num = 1;
							continue;
						}
						break;
					}
				}
				IL_0416:
				IL_0418:;
			}
			return;
		}
		}
	}

	// Token: 0x04001CF0 RID: 7408
	private readonly spr\u1D9D ᜀ;

	// Token: 0x04001CF1 RID: 7409
	private readonly ArrayList ᜁ = new ArrayList();

	// Token: 0x04001CF2 RID: 7410
	private spr\u23B4 ᜂ;

	// Token: 0x04001CF3 RID: 7411
	private spr\u1F8A ᜃ;

	// Token: 0x04001CF4 RID: 7412
	private spr\u1F8A ᜄ;
}
