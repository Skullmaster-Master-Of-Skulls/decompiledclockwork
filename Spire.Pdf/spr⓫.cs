using System;
using System.Drawing;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Drawing.Rendering.Metafiles.Player;

// Token: 0x0200067D RID: 1661
internal class spr\u24EB
{
	// Token: 0x06003015 RID: 12309 RVA: 0x0027F388 File Offset: 0x0027E388
	public spr\u24EB(sprᰅ A_0)
		: this(A_0.ᜄ(), A_0)
	{
	}

	// Token: 0x06003016 RID: 12310 RVA: 0x0027F3A4 File Offset: 0x0027E3A4
	public spr\u24EB(sprὯ A_0, sprᰅ A_1)
	{
		this.ᜀ = A_0;
		this.ᜁ = A_1;
	}

	// Token: 0x06003017 RID: 12311 RVA: 0x0027F3C8 File Offset: 0x0027E3C8
	public spr\u1B70 ᜃ()
	{
		switch (0)
		{
		default:
		{
			spr\u1B70 spr_u1B;
			PointF[] array;
			EmfPlusPathPointType[] array2;
			EmfPlusPathPointTypeFlags[] array3;
			for (;;)
			{
				spr_u1B = new spr\u1B70();
				this.ᜀ.ReadInt32();
				int num = this.ᜀ.ReadInt32();
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						if (num <= 1)
						{
							num2 = 1;
							continue;
						}
						spr\u2315 spr_u = new spr\u2315();
						spr_u.ᜀ(this.ᜀ);
						num2 = 6;
						continue;
					}
					case 1:
						goto IL_006A;
					case 2:
						if (this.ᜀ.BaseStream.Position % 4L != 0L)
						{
							num2 = 5;
							continue;
						}
						goto IL_0185;
					case 3:
						goto IL_0123;
					case 4:
						goto IL_0180;
					case 5:
						this.ᜀ.BaseStream.Position += this.ᜀ.BaseStream.Position % 4L;
						num2 = 3;
						continue;
					case 6:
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
							spr\u2315 spr_u;
							if (!spr_u.ᜃ())
							{
								this.ᜀ.ReadInt16();
								array = this.ᜀ(num, spr_u.ᜁ(), spr_u.ᜂ());
								array2 = new EmfPlusPathPointType[num];
								array3 = new EmfPlusPathPointTypeFlags[num];
								this.ᜀ(spr_u, array2, array3);
								num2 = 2;
								continue;
							}
							break;
						}
						}
						num2 = 4;
						continue;
					}
					break;
				}
			}
			IL_006A:
			if (true)
			{
			}
			return spr_u1B;
			IL_0123:
			goto IL_0185;
			IL_0180:
			this.ᜀ();
			return spr_u1B;
			IL_0185:
			this.ᜀ(spr_u1B, array, array2, array3);
			return spr_u1B;
		}
		}
	}

	// Token: 0x06003018 RID: 12312 RVA: 0x0027F568 File Offset: 0x0027E568
	public spr\u1B70 ᜂ()
	{
		switch (0)
		{
		default:
		{
			PointF[] array;
			for (;;)
			{
				for (;;)
				{
					int num = this.ᜀ.ReadInt32();
					array = new PointF[num];
					int num2 = 0;
					if (true)
					{
					}
					int num3 = 2;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							if (num2 >= num)
							{
								num3 = 3;
								continue;
							}
							array[num2] = this.ᜀ.ᜃ();
							num2++;
							num3 = 1;
							continue;
						case 1:
							goto IL_0059;
						case 2:
							goto IL_0059;
						case 3:
							goto IL_006F;
						}
						break;
						IL_0059:
						num3 = 0;
					}
				}
				IL_006F:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_00B0;
				}
			}
			IL_00B0:
			if (false)
			{
			}
			spr\u1B70 spr_u1B = new spr\u1B70();
			spr\u1926 spr_u = spr\u1926.ᜀ(array, true);
			spr_u1B.ᜁ(spr_u);
			return spr_u1B;
		}
		}
	}

	// Token: 0x06003019 RID: 12313 RVA: 0x0027F644 File Offset: 0x0027E644
	public PointF[] ᜀ(int A_0, bool A_1, bool A_2)
	{
		int num = 3;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_0076;
			case 1:
				goto IL_0059;
			case 2:
				goto IL_002B;
			}
			if (A_1)
			{
				num = 2;
				continue;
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
				num = 1;
				continue;
			}
			IL_0059:
			if (A_2)
			{
				goto IL_0080;
			}
			if (true)
			{
			}
			num = 0;
		}
		IL_002B:
		return this.ᜀ(A_0);
		IL_0076:
		return this.ᜁ(A_0);
		IL_0080:
		return this.ᜂ(A_0);
	}

	// Token: 0x0600301A RID: 12314 RVA: 0x0027F6D8 File Offset: 0x0027E6D8
	internal static int ᜀ(sprὯ A_0)
	{
		int num;
		for (;;)
		{
			IL_0028:
			num = 0;
			byte b = A_0.ReadByte();
			num |= (int)(b & 127);
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_00C0:
				num2 = 3;
				break;
			default:
				if (false)
				{
				}
				num2 = 5;
				break;
			}
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (num > 63)
					{
						num2 = 6;
						continue;
					}
					return num;
				case 1:
					if (num <= 143)
					{
						num2 = 7;
						continue;
					}
					return num;
				case 2:
					goto IL_00E6;
				case 3:
					if (num > 16383)
					{
						if (true)
						{
						}
						num2 = 2;
						continue;
					}
					return num;
				case 4:
					goto IL_0077;
				case 5:
					if ((b & 128) != 0)
					{
						num2 = 4;
						continue;
					}
					num2 = 0;
					continue;
				case 6:
					num2 = 1;
					continue;
				case 7:
					goto IL_0094;
				}
				goto IL_0028;
			}
			IL_0077:
			b = A_0.ReadByte();
			num |= (int)b << 7;
			goto IL_00C0;
		}
		IL_0094:
		return 63 - num;
		IL_00E6:
		return 16383 - num;
	}

	// Token: 0x0600301B RID: 12315 RVA: 0x0027F7DC File Offset: 0x0027E7DC
	private void ᜀ(spr\u1B70 A_0, PointF[] A_1, EmfPlusPathPointType[] A_2, EmfPlusPathPointTypeFlags[] A_3)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				PointF pointF = A_1[0];
				PointF pointF2 = A_1[0];
				int num = 0;
				spr\u1926 spr_u = new spr\u1926();
				A_0.ᜁ(spr_u);
				int num2 = 1;
				int num3 = 16;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						return;
					case 1:
						if (num == 3)
						{
							num3 = 4;
							continue;
						}
						goto IL_0202;
					case 2:
						if ((A_3[num2 - 1] & EmfPlusPathPointTypeFlags.PathPointTypeCloseSubpath) != (EmfPlusPathPointTypeFlags)0)
						{
							num3 = 19;
							continue;
						}
						goto IL_022F;
					case 3:
						if (num == 0)
						{
							num3 = 7;
							continue;
						}
						goto IL_00B9;
					case 4:
						spr_u.ᜁ(new spr\u17F0(pointF2, A_1[num2 - 2], A_1[num2 - 1], A_1[num2]));
						num = 0;
						num3 = 20;
						continue;
					case 5:
					{
						EmfPlusPathPointType emfPlusPathPointType;
						switch (emfPlusPathPointType)
						{
						case EmfPlusPathPointType.PathPointTypeStart:
							num3 = 2;
							continue;
						case EmfPlusPathPointType.PathPointTypeLine:
							spr_u.ᜁ(pointF, A_1[num2]);
							num3 = 17;
							continue;
						case (EmfPlusPathPointType)2:
							goto IL_00B3;
						case EmfPlusPathPointType.PathPointTypeBezier:
							num3 = 3;
							continue;
						default:
							num3 = 12;
							continue;
						}
						break;
					}
					case 6:
						if (true)
						{
						}
						goto IL_0109;
					case 7:
						pointF2 = pointF;
						num3 = 9;
						continue;
					case 8:
						goto IL_022F;
					case 9:
						goto IL_00B9;
					case 10:
					{
						if (num2 >= A_1.Length)
						{
							num3 = 15;
							continue;
						}
						EmfPlusPathPointType emfPlusPathPointType = A_2[num2];
						num3 = 5;
						continue;
					}
					case 11:
						goto IL_0202;
					case 12:
						num3 = 18;
						continue;
					case 13:
						if ((A_3[A_1.Length - 1] & EmfPlusPathPointTypeFlags.PathPointTypeCloseSubpath) != (EmfPlusPathPointTypeFlags)0)
						{
							num3 = 14;
							continue;
						}
						return;
					case 14:
						spr_u.ᜀ(true);
						num3 = 0;
						continue;
					case 15:
						goto IL_012B;
					case 16:
						goto IL_0109;
					case 17:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_012B;
						default:
							if (false)
							{
							}
							goto IL_0202;
						}
						break;
					case 18:
						goto IL_013C;
					case 19:
						spr_u.ᜀ(true);
						num3 = 8;
						continue;
					case 20:
						goto IL_0202;
					}
					break;
					IL_00B9:
					num++;
					num3 = 1;
					continue;
					IL_0109:
					num3 = 10;
					continue;
					IL_012B:
					num3 = 13;
					continue;
					IL_0202:
					pointF = A_1[num2];
					num2++;
					num3 = 6;
					continue;
					IL_022F:
					spr_u = new spr\u1926();
					A_0.ᜁ(spr_u);
					num3 = 11;
				}
			}
			IL_00B3:
			throw new ArgumentOutOfRangeException();
			IL_013C:
			goto IL_00B3;
		}
	}

	// Token: 0x0600301C RID: 12316 RVA: 0x0027FAC4 File Offset: 0x0027EAC4
	private void ᜀ(spr\u2315 A_0, EmfPlusPathPointType[] A_1, EmfPlusPathPointTypeFlags[] A_2)
	{
		int num = 2;
		for (;;)
		{
			int num2;
			switch (num)
			{
			case 0:
				if (num2 >= A_1.Length)
				{
					num = 5;
					continue;
				}
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0098;
				default:
				{
					if (false)
					{
					}
					byte b = this.ᜀ.ReadByte();
					A_2[num2] = (EmfPlusPathPointTypeFlags)((b & 240) >> 4);
					A_1[num2] = (EmfPlusPathPointType)(b & 15);
					num2++;
					num = 3;
					continue;
				}
				}
				break;
			case 1:
				goto IL_0038;
			case 3:
				goto IL_00AB;
			case 4:
				goto IL_0098;
			case 5:
				return;
			}
			if (A_0.ᜃ())
			{
				num = 1;
				continue;
			}
			num2 = 0;
			num = 4;
			continue;
			IL_00AB:
			num = 0;
			continue;
			IL_0098:
			goto IL_00AB;
		}
		IL_0038:
		this.ᜀ();
	}

	// Token: 0x0600301D RID: 12317 RVA: 0x0027FBA0 File Offset: 0x0027EBA0
	public PointF[] ᜁ(int A_0)
	{
		PointF[] array;
		for (;;)
		{
			array = new PointF[A_0];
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
					goto IL_0033;
				case 1:
					return array;
				case 2:
					if (num < A_0)
					{
						array[num] = this.ᜀ.ᜃ();
						num++;
						num2 = 3;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return array;
					default:
						if (false)
						{
						}
						num2 = 1;
						continue;
					}
					break;
				case 3:
					goto IL_0033;
				}
				break;
				IL_0033:
				num2 = 2;
			}
		}
		return array;
	}

	// Token: 0x0600301E RID: 12318 RVA: 0x0027FC48 File Offset: 0x0027EC48
	public PointF[] ᜂ(int A_0)
	{
		PointF[] array;
		for (;;)
		{
			array = new PointF[A_0];
			int num = 0;
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (num < A_0)
					{
						array[num] = new PointF((float)this.ᜀ.ReadInt16(), (float)this.ᜀ.ReadInt16());
						num++;
						num2 = 1;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return array;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						num2 = 2;
						continue;
					}
					break;
				case 1:
					goto IL_002B;
				case 2:
					return array;
				case 3:
					goto IL_002B;
				}
				break;
				IL_002B:
				num2 = 0;
			}
		}
		return array;
	}

	// Token: 0x0600301F RID: 12319 RVA: 0x0027FD00 File Offset: 0x0027ED00
	private PointF[] ᜀ(int A_0)
	{
		switch (0)
		{
		default:
		{
			PointF[] array;
			for (;;)
			{
				array = new PointF[A_0];
				PointF pointF = default(PointF);
				int num = 0;
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return array;
					case 1:
						if (true)
						{
						}
						goto IL_0100;
					case 2:
						goto IL_0064;
					case 3:
						if (num != 0)
						{
							goto IL_0064;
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
							num2 = 5;
							continue;
						}
						break;
					case 4:
					{
						if (num >= A_0)
						{
							num2 = 0;
							continue;
						}
						SizeF sizeF = this.ᜁ();
						array[num] = new PointF(pointF.X + sizeF.Width, pointF.Y + sizeF.Width);
						num2 = 3;
						continue;
					}
					case 5:
						pointF = array[0];
						num2 = 2;
						continue;
					case 6:
						goto IL_0100;
					}
					break;
					IL_0064:
					num++;
					num2 = 6;
					continue;
					IL_0100:
					num2 = 4;
				}
			}
			return array;
		}
		}
	}

	// Token: 0x06003020 RID: 12320 RVA: 0x0027FE30 File Offset: 0x0027EE30
	private SizeF ᜁ()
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
		return new SizeF((float)spr\u24EB.ᜀ(this.ᜀ), (float)spr\u24EB.ᜀ(this.ᜀ));
	}

	// Token: 0x06003021 RID: 12321 RVA: 0x0027FE88 File Offset: 0x0027EE88
	private void ᜀ()
	{
		int num = 18;
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		this.ᜁ.ᜀ(PdfNamedAction.b("슏\ude91톓뚕ﮗ\uf599\uf19b\uee9d튟잡힣향솧얩슫躭\ud9af솱钳\ud8b5ힷ캹鲻춽떿닁듃꧅뫇뻉꧋\uaacdﻏ", num));
	}

	// Token: 0x04002722 RID: 10018
	private readonly sprὯ ᜀ;

	// Token: 0x04002723 RID: 10019
	private readonly sprᰅ ᜁ;
}
