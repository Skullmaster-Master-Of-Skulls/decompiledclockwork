using System;
using System.Collections;
using System.Drawing;
using Spire.Pdf.General.Paper.Drawing.Rendering.Dml.Charts.SimpleTypes;

// Token: 0x020008F3 RID: 2291
internal class spr\u19E6 : spr\u2289
{
	// Token: 0x060046B8 RID: 18104 RVA: 0x003849C0 File Offset: 0x003839C0
	public spr\u19E6(spr\u1D9D A_0)
		: base(A_0)
	{
		this.ᜀ = (sprᨿ)A_0;
	}

	// Token: 0x060046B9 RID: 18105 RVA: 0x003849E0 File Offset: 0x003839E0
	internal override void ᜀ(sprṆ A_0, sprᝨ A_1)
	{
		for (;;)
		{
			Grouping grouping = this.ᜀ.ᜇ();
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0064;
				case 1:
					if (this.ᜀ.ᜃ())
					{
						num = 6;
						continue;
					}
					goto IL_0103;
				case 2:
					switch (grouping)
					{
					case Grouping.Clustered:
					case Grouping.Standard:
						goto IL_0089;
					case Grouping.PercentStacked:
					case Grouping.Stacked:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0103;
						default:
							if (false)
							{
							}
							this.ᜁ(A_0, A_1);
							num = 0;
							continue;
						}
						break;
					default:
						num = 4;
						continue;
					}
					break;
				case 3:
					goto IL_0064;
				case 4:
					if (true)
					{
					}
					num = 7;
					continue;
				case 5:
					goto IL_00CD;
				case 6:
					base.ᜃ((spr\u2286)A_0, A_1);
					num = 5;
					continue;
				case 7:
					goto IL_0089;
				}
				break;
				IL_0064:
				num = 1;
				continue;
				IL_0089:
				this.ᜂ(A_0, A_1);
				num = 3;
			}
		}
		IL_00CD:
		IL_0103:
		base.ᜅ().ᜀ(A_0, A_1);
	}

	// Token: 0x060046BA RID: 18106 RVA: 0x00384B00 File Offset: 0x00383B00
	private void ᜂ(sprṆ A_0, sprᝨ A_1)
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			return;
		}
		if (true)
		{
		}
		if (false)
		{
		}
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
					case 0:
						goto IL_00FB;
					case 2:
						num = 0;
						continue;
					case 3:
					{
						if (!enumerator.MoveNext())
						{
							num = 2;
							continue;
						}
						spr\u1F8A spr_u1F8A = (spr\u1F8A)enumerator.Current;
						PointF[] array = A_0.ᜀ(spr_u1F8A);
						spr\u1B70 spr_u1B = spr\u19E6.ᜀ(array, A_0, A_1, spr_u1F8A);
						A_1.ᜄ().ᜁ(spr_u1B);
						PointF[] array2 = spr\u19E6.ᜀ(A_0, array);
						spr\u2413[] array3 = spr\u2413.ᜀ(spr_u1F8A, this.ᜀ, A_1, array2);
						base.ᜀ(array3);
						num = 1;
						continue;
					}
					}
					IL_00CF:
					num = 3;
					continue;
					goto IL_00CF;
				}
				IL_00FB:;
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable = enumerator as IDisposable;
					int num = 1;
					for (;;)
					{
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
							goto IL_0145;
						case 2:
							goto IL_0143;
						}
						break;
					}
				}
				IL_0143:
				IL_0145:;
			}
			break;
		}
		}
	}

	// Token: 0x060046BB RID: 18107 RVA: 0x00384C64 File Offset: 0x00383C64
	private static PointF[] ᜀ(sprṆ A_0, PointF[] A_1)
	{
		PointF[] array;
		for (;;)
		{
			PointF pointF = A_0.ᜉ();
			array = new PointF[A_1.Length];
			int num = 0;
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (num >= A_1.Length)
					{
						num2 = 1;
						continue;
					}
					array[num] = new PointF(A_1[num].X, (pointF.Y + A_1[num].Y) / 2f);
					num++;
					num2 = 2;
					continue;
				case 1:
					return array;
				case 2:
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
						goto IL_0034;
					}
					break;
				case 3:
					goto IL_0034;
				}
				break;
				IL_0034:
				num2 = 0;
			}
		}
		return array;
	}

	// Token: 0x060046BC RID: 18108 RVA: 0x00384D38 File Offset: 0x00383D38
	private void ᜁ(sprṆ A_0, sprᝨ A_1)
	{
		switch (0)
		{
		default:
		{
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0286:
				num = 3;
				break;
			default:
				if (false)
				{
				}
				goto IL_0043;
			}
			Stack stack;
			for (;;)
			{
				IL_002C:
				switch (num)
				{
				case 0:
					return;
				case 1:
					goto IL_0097;
				case 2:
					goto IL_0075;
				case 3:
					if (true)
					{
					}
					if (stack.Count <= 0)
					{
						num = 0;
						continue;
					}
					A_1.ᜄ().ᜁ((spr\u1B70)stack.Pop());
					num = 1;
					continue;
				}
				goto IL_0043;
			}
			IL_0075:
			float[] array;
			IEnumerator enumerator;
			try
			{
				num = 7;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0178;
					case 1:
					{
						int num2;
						if (num2 >= this.ᜀ.\u1714())
						{
							num = 5;
							continue;
						}
						spr\u1F8A spr_u1F8A;
						float num3 = spr_u1F8A.ᜎ().ᜀ(num2).ᜀ();
						float num4 = spr_u1F8A.ᜌ().ᜀ(num2).ᜀ();
						float num5 = array[num2] + (num4 - array[num2]) / 2f;
						PointF[] array2;
						array2[num2] = A_0.ᜈ(num3, num5);
						PointF[] array3;
						array3[num2] = A_0.ᜈ(num3, num4);
						array[num2] = num4;
						num2++;
						num = 3;
						continue;
					}
					case 2:
						num = 4;
						continue;
					case 3:
						goto IL_0178;
					case 4:
						goto IL_023B;
					case 5:
					{
						spr\u1F8A spr_u1F8A;
						PointF[] array3;
						spr\u1B70 spr_u1B = spr\u19E6.ᜀ(array3, A_0, A_1, spr_u1F8A);
						stack.Push(spr_u1B);
						PointF[] array2;
						spr\u2413[] array4 = spr\u2413.ᜀ(spr_u1F8A, this.ᜀ, A_1, array2);
						base.ᜀ(array4);
						num = 8;
						continue;
					}
					case 6:
					{
						if (!enumerator.MoveNext())
						{
							num = 2;
							continue;
						}
						spr\u1F8A spr_u1F8A = (spr\u1F8A)enumerator.Current;
						PointF[] array3 = new PointF[this.ᜀ.\u1714()];
						PointF[] array2 = new PointF[this.ᜀ.\u1714()];
						int num2 = 0;
						num = 0;
						continue;
					}
					}
					IL_014F:
					num = 6;
					continue;
					goto IL_014F;
					IL_0178:
					num = 1;
				}
				IL_023B:;
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable = enumerator as IDisposable;
					num = 2;
					for (;;)
					{
						switch (num)
						{
						case 0:
							disposable.Dispose();
							num = 1;
							continue;
						case 1:
							goto IL_0283;
						case 2:
							if (disposable != null)
							{
								num = 0;
								continue;
							}
							goto IL_0285;
						}
						break;
					}
				}
				IL_0283:
				IL_0285:;
			}
			IL_0097:
			goto IL_0286;
			IL_0043:
			array = new float[this.ᜀ.\u1714()];
			stack = new Stack();
			enumerator = this.ᜀ.ᜎ().GetEnumerator();
			num = 2;
			goto IL_002C;
		}
		}
	}

	// Token: 0x060046BD RID: 18109 RVA: 0x00385020 File Offset: 0x00384020
	private static spr\u1B70 ᜀ(PointF[] A_0, sprṆ A_1, sprᝨ A_2, spr\u1F8A A_3)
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
		PointF[] array = new PointF[A_0.Length + 2];
		A_0.CopyTo(array, 1);
		PointF pointF = A_1.ᜉ();
		array[0] = new PointF(A_0[0].X, pointF.Y);
		array[array.Length - 1] = new PointF(A_0[A_0.Length - 1].X, pointF.Y);
		spr\u1B70 spr_u1B = spr\u1B70.ᜀ(array, true);
		spr\u1806.ᜀ(spr_u1B, A_3.ᜅ().ᜁ().ᜃ(), A_2.ᜃ().\u1714(), A_3.ᜊ());
		return spr_u1B;
	}

	// Token: 0x040032B7 RID: 12983
	private new readonly sprᨿ ᜀ;
}
