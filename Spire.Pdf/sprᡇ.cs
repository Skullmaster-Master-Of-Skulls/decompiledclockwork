using System;
using System.Collections;
using System.Drawing;
using System.Drawing.Drawing2D;

// Token: 0x02000703 RID: 1795
internal class sprᡇ
{
	// Token: 0x060034C6 RID: 13510 RVA: 0x002B1874 File Offset: 0x002B0874
	public sprᡇ(sprᝈ A_0, bool A_1)
	{
		this.ᜂ = A_0;
		this.ᜃ = A_1;
	}

	// Token: 0x060034C7 RID: 13511 RVA: 0x002B18A0 File Offset: 0x002B08A0
	public spr\u24A6 ᜀ(spr\u1DB3 A_0, sprᤔ A_1)
	{
		switch (0)
		{
		default:
		{
			spr\u24A6 spr_u24A2;
			RectangleF rectangleF;
			for (;;)
			{
				int num = sprᢕ.ᜀ(A_0.ᜅ(), null);
				int num2 = 8;
				for (;;)
				{
					spr\u24A6 spr_u24A3;
					switch (num2)
					{
					case 0:
					{
						spr\u24A6 spr_u24A;
						if (spr_u24A == null)
						{
							num2 = 2;
							continue;
						}
						spr_u24A = (spr\u24A6)spr_u24A.ᜄ();
						spr_u24A2 = new spr\u24A6();
						spr_u24A2.ᜁ(spr_u24A);
						rectangleF = new RectangleF(0f, 0f, 1000f, 1000f);
						num2 = 5;
						continue;
					}
					case 1:
						goto IL_01E4;
					case 2:
						goto IL_00D7;
					case 3:
						rectangleF = A_0.ᜆ().ᜀ(rectangleF);
						spr_u24A2.ᜀ(spr\u1B70.ᜀ(rectangleF));
						num2 = 7;
						continue;
					case 4:
						sprᡇ.ᜁ(spr_u24A3);
						num2 = 1;
						continue;
					case 5:
						if (!sprᢕ.ᜀ(A_0.ᜆ()))
						{
							num2 = 3;
							continue;
						}
						goto IL_0208;
					case 6:
						IL_0203:
						goto IL_007C;
					case 7:
						goto IL_011A;
					case 8:
						if (!this.ᜁ.ContainsKey(num))
						{
							num2 = 9;
							continue;
						}
						goto IL_007C;
					case 9:
					{
						byte[] array = A_0.ᜅ();
						SizeF sizeF = new SizeF(1000f, 1000f);
						spr\u18A9 spr_u18A = spr\u18A9.ᜀ(array, A_1);
						spr_u24A3 = spr_u18A.ᜁ(sizeF, this.ᜂ);
						num2 = 10;
						continue;
					}
					case 10:
						if (this.ᜃ)
						{
							num2 = 4;
							continue;
						}
						goto IL_01E4;
					}
					break;
					IL_007C:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0203;
					default:
					{
						if (true)
						{
						}
						if (false)
						{
						}
						spr\u24A6 spr_u24A = (spr\u24A6)this.ᜁ[num];
						num2 = 0;
						continue;
					}
					}
					IL_01E4:
					this.ᜁ.Add(num, spr_u24A3);
					num2 = 6;
				}
			}
			IL_00D7:
			return null;
			IL_011A:
			IL_0208:
			spr_u24A2.ᜀ(new spr\u25FD());
			spr_u24A2.ᜀ().ᜀ(A_0.ᜊ().X, A_0.ᜊ().Y, MatrixOrder.Prepend);
			spr_u24A2.ᜀ().ᜁ(A_0.ᜂ().Width / rectangleF.Width, A_0.ᜂ().Height / rectangleF.Height, MatrixOrder.Prepend);
			spr_u24A2.ᜀ().ᜀ(-rectangleF.X, -rectangleF.Y, MatrixOrder.Prepend);
			spr_u24A2.ᜀ(A_0.ᜇ());
			return spr_u24A2;
		}
		}
	}

	// Token: 0x060034C8 RID: 13512 RVA: 0x002B1B54 File Offset: 0x002B0B54
	private static void ᜁ(spr\u24A6 A_0)
	{
		int num = 3;
		float num2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0032;
				default:
					if (false)
					{
					}
					if (spr\u25FD.ᜁ(A_0.ᜀ(), null))
					{
						num = 6;
						continue;
					}
					goto IL_00E7;
				}
				break;
			case 1:
			{
				if (num2 >= 1f)
				{
					num = 4;
					continue;
				}
				sprὫ sprὫ = new sprὫ();
				sprὫ.ᜀ(true);
				sprὫ.ᜀ(A_0, (double)num2);
				if (true)
				{
				}
				num = 0;
				continue;
			}
			case 2:
				goto IL_00BB;
			case 4:
				return;
			case 5:
				return;
			case 6:
				A_0.ᜀ(new spr\u25FD());
				num = 2;
				continue;
			}
			goto IL_002C;
			IL_0032:
			num = 5;
			continue;
			IL_002C:
			if (A_0 == null)
			{
				goto IL_0032;
			}
			num2 = sprᡇ.ᜀ(A_0);
			num = 1;
		}
		return;
		IL_00BB:
		IL_00E7:
		A_0.ᜀ().ᜁ(1f / num2, 1f / num2, MatrixOrder.Prepend);
	}

	// Token: 0x060034C9 RID: 13513 RVA: 0x002B1C64 File Offset: 0x002B0C64
	private static float ᜀ(spr\u24A6 A_0)
	{
		sprṢ sprṢ = new sprṢ();
		sprṢ.ᜀ(A_0);
		float num = sprṢ.ᜂ();
		if (num < 32767f)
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
				return 1f;
			}
		}
		return 32766f / num;
	}

	// Token: 0x040028C1 RID: 10433
	internal const float ᜀ = 32767f;

	// Token: 0x040028C2 RID: 10434
	private readonly Hashtable ᜁ = new Hashtable();

	// Token: 0x040028C3 RID: 10435
	private readonly sprᝈ ᜂ;

	// Token: 0x040028C4 RID: 10436
	private readonly bool ᜃ;
}
