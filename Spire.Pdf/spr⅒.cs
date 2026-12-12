using System;
using System.IO;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg;
using Spire.Pdf.General.Render.Decode.Jpeg.Classic;

// Token: 0x02000C3E RID: 3134
internal class spr\u2152 : spr\u20EC
{
	// Token: 0x0600611D RID: 24861 RVA: 0x004D4C98 File Offset: 0x004D3C98
	public spr\u2152(Stream A_0)
	{
		this.ᜀ = A_0;
	}

	// Token: 0x0600611E RID: 24862 RVA: 0x004D4CB4 File Offset: 0x004D3CB4
	public Stream ᜃ()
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

	// Token: 0x0600611F RID: 24863 RVA: 0x004D4CF8 File Offset: 0x004D3CF8
	public void ᜀ(spr\u2563 A_0)
	{
		int num = 14;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
			if (true)
			{
			}
			if (false)
			{
			}
			if (A_0 != null)
			{
				this.ᜄ = A_0;
				return;
			}
			break;
		}
		throw new ArgumentNullException(PdfNamedAction.b("ﲋ\uef8d\ue28f\uf391煉\uf395\uec97ﾙ\uee9b\ued9d", num));
	}

	// Token: 0x06006120 RID: 24864 RVA: 0x004D4D5C File Offset: 0x004D3D5C
	public void ᜂ()
	{
		for (;;)
		{
			for (;;)
			{
				this.ᜂ = this.ᜄ.ᜇ() * this.ᜄ.ᜃ();
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_00FB;
					case 1:
						goto IL_00FD;
					case 2:
						goto IL_00D9;
					case 3:
					{
						int num2;
						if (num2 >= this.ᜂ)
						{
							num = 0;
							continue;
						}
						this.ᜁ[num2] = new byte[this.ᜄ.ᜁ()];
						num2++;
						num = 6;
						continue;
					}
					case 4:
						if (this.ᜂ % 4 == 0)
						{
							num = 7;
							continue;
						}
						this.ᜂ++;
						num = 5;
						continue;
					case 5:
						goto IL_00FD;
					case 6:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							goto IL_00D9;
						}
						break;
					case 7:
					{
						this.ᜁ = new byte[this.ᜂ][];
						int num2 = 0;
						num = 2;
						continue;
					}
					}
					break;
					IL_00D9:
					num = 3;
					continue;
					IL_00FD:
					if (true)
					{
					}
					num = 4;
				}
			}
		}
		IL_00FB:
		this.ᜃ = 0;
	}

	// Token: 0x06006121 RID: 24865 RVA: 0x004D4E9C File Offset: 0x004D3E9C
	public void ᜃ(byte[] A_0)
	{
		int num = 4;
		for (;;)
		{
			switch (num)
			{
			case 0:
				this.ᜀ(A_0);
				num = 1;
				continue;
			case 1:
				goto IL_005E;
			case 2:
				if (this.ᜄ.ᜂ())
				{
					num = 7;
					continue;
				}
				num = 3;
				continue;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_005E;
				default:
					if (false)
					{
					}
					if (this.ᜄ.ᜄ() == Colorspace.CMYK)
					{
						num = 0;
						continue;
					}
					this.ᜁ(A_0);
					num = 8;
					continue;
				}
				break;
			case 5:
				goto IL_00F5;
			case 6:
				num = 2;
				continue;
			case 7:
				goto IL_00E3;
			case 8:
				goto IL_00D9;
			}
			if (this.ᜄ.ᜄ() != Colorspace.Grayscale)
			{
				num = 6;
				continue;
			}
			IL_00E3:
			this.ᜂ(A_0);
			num = 5;
		}
		IL_005E:
		goto IL_00F7;
		IL_00D9:
		if (true)
		{
		}
		IL_00F5:
		IL_00F7:
		this.ᜃ++;
	}

	// Token: 0x06006122 RID: 24866 RVA: 0x004D4FB8 File Offset: 0x004D3FB8
	public void ᜄ()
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
		this.ᜁ();
		this.ᜀ();
		this.ᜀ.Flush();
	}

	// Token: 0x06006123 RID: 24867 RVA: 0x004D500C File Offset: 0x004D400C
	private void ᜂ(byte[] A_0)
	{
		for (;;)
		{
			int num = 0;
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0042;
					default:
						goto IL_0060;
					}
					break;
				case 1:
					if (num >= this.ᜄ.ᜇ())
					{
						goto IL_0042;
					}
					this.ᜁ[num][this.ᜃ] = A_0[num];
					num++;
					num2 = 3;
					continue;
				case 2:
					if (true)
					{
					}
					goto IL_002C;
				case 3:
					goto IL_002C;
				}
				break;
				IL_002C:
				num2 = 1;
				continue;
				IL_0042:
				num2 = 0;
			}
		}
		IL_0060:
		if (false)
		{
		}
	}

	// Token: 0x06006124 RID: 24868 RVA: 0x004D50B0 File Offset: 0x004D40B0
	private void ᜁ(byte[] A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int num = 0;
				if (true)
				{
				}
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0061:
					if (num >= this.ᜄ.ᜇ())
					{
						num2 = 1;
					}
					else
					{
						int num3 = num * 3;
						byte b = A_0[num3];
						byte b2 = A_0[num3 + 1];
						byte b3 = A_0[num3 + 2];
						this.ᜁ[num3][this.ᜃ] = b3;
						this.ᜁ[num3 + 1][this.ᜃ] = b2;
						this.ᜁ[num3 + 2][this.ᜃ] = b;
						num++;
						num2 = 2;
					}
					break;
				default:
					if (false)
					{
					}
					num2 = 0;
					break;
				}
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0058;
					case 1:
						return;
					case 2:
						goto IL_0058;
					case 3:
						goto IL_0061;
					}
					break;
					IL_0058:
					num2 = 3;
				}
			}
			return;
		}
	}

	// Token: 0x06006125 RID: 24869 RVA: 0x004D51A0 File Offset: 0x004D41A0
	private void ᜀ(byte[] A_0)
	{
		for (;;)
		{
			int num = 0;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0024;
				case 1:
					goto IL_0024;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_003A;
					default:
						goto IL_0058;
					}
					break;
				case 3:
				{
					if (num >= this.ᜄ.ᜇ())
					{
						goto IL_003A;
					}
					int num3 = num * 4;
					this.ᜁ[num3][this.ᜃ] = A_0[num3 + 2];
					this.ᜁ[num3 + 1][this.ᜃ] = A_0[num3 + 1];
					this.ᜁ[num3 + 2][this.ᜃ] = A_0[num3];
					this.ᜁ[num3 + 3][this.ᜃ] = A_0[num3 + 3];
					num++;
					num2 = 0;
					continue;
				}
				}
				break;
				IL_0024:
				num2 = 3;
				continue;
				IL_003A:
				num2 = 2;
			}
		}
		IL_0058:
		if (true)
		{
		}
		if (false)
		{
		}
	}

	// Token: 0x06006126 RID: 24870 RVA: 0x004D528C File Offset: 0x004D428C
	private void ᜁ()
	{
		switch (0)
		{
		default:
			for (;;)
			{
				IL_000E:
				int num = 11;
				for (;;)
				{
					int num2;
					byte[] array;
					int num3;
					switch (num)
					{
					case 0:
						if (this.ᜄ.ᜄ() == Colorspace.RGB)
						{
							num = 10;
							continue;
						}
						array = this.ᜀ(num2);
						num = 13;
						continue;
					case 1:
						num2 = 24;
						num = 14;
						continue;
					case 2:
						goto IL_018C;
					case 3:
						goto IL_00E3;
					case 4:
						goto IL_0176;
					case 5:
						this.ᜀ(num3, 4);
						num = 6;
						continue;
					case 6:
						return;
					case 7:
						num2 = 32;
						num = 12;
						continue;
					case 8:
						if (this.ᜄ.ᜂ())
						{
							num = 4;
							continue;
						}
						num3 = 0;
						num = 9;
						continue;
					case 9:
						if (true)
						{
						}
						if (this.ᜄ.ᜄ() == Colorspace.RGB)
						{
							num = 1;
							continue;
						}
						num = 15;
						continue;
					case 10:
						array = this.ᜁ(num2, num3);
						num = 3;
						continue;
					case 12:
						goto IL_018C;
					case 13:
						goto IL_00E3;
					case 14:
						goto IL_018C;
					case 15:
						if (this.ᜄ.ᜄ() == Colorspace.CMYK)
						{
							num = 7;
							continue;
						}
						goto IL_00A5;
					case 16:
						num = 8;
						continue;
					case 17:
						if (num3 <= 0)
						{
							return;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_000E;
						default:
							if (false)
							{
							}
							num = 5;
							continue;
						}
						break;
					}
					if (this.ᜄ.ᜄ() != Colorspace.Grayscale)
					{
						num = 16;
						continue;
					}
					goto IL_0176;
					IL_00E3:
					int num4 = array.Length;
					int num5 = num3 * 4;
					int num6 = 14 + num4 + num5;
					int num7 = num6 + this.ᜂ * this.ᜄ.ᜁ();
					byte[] array2 = spr\u2152.ᜂ(num6, num7);
					this.ᜀ.Write(array2, 0, array2.Length);
					this.ᜀ.Write(array, 0, array.Length);
					num = 17;
					continue;
					IL_0176:
					num2 = 8;
					num3 = 256;
					num = 2;
					continue;
					IL_018C:
					array = null;
					num = 0;
				}
			}
			IL_00A5:
			throw new InvalidOperationException();
		}
	}

	// Token: 0x06006127 RID: 24871 RVA: 0x004D5508 File Offset: 0x004D4508
	private static byte[] ᜂ(int A_0, int A_1)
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
		byte[] array = new byte[14];
		array[0] = 66;
		array[1] = 77;
		spr\u2152.ᜀ(array, 2, A_1);
		spr\u2152.ᜀ(array, 10, A_0);
		return array;
	}

	// Token: 0x06006128 RID: 24872 RVA: 0x004D5568 File Offset: 0x004D4568
	private byte[] ᜁ(int A_0, int A_1)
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
		byte[] array = new byte[40];
		this.ᜀ(A_0, A_1, array);
		return array;
	}

	// Token: 0x06006129 RID: 24873 RVA: 0x004D55B8 File Offset: 0x004D45B8
	private void ᜀ(int A_0, int A_1, byte[] A_2)
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_00D1:
			num = 2;
			break;
		default:
			if (false)
			{
			}
			goto IL_003A;
		}
		for (;;)
		{
			IL_001E:
			switch (num)
			{
			case 0:
				if (this.ᜄ.ᜈ() == DensityUnit.DotsCm)
				{
					num = 1;
					continue;
				}
				goto IL_00DE;
			case 1:
				goto IL_00A3;
			case 2:
				goto IL_00DC;
			}
			goto IL_003A;
		}
		IL_00A3:
		spr\u2152.ᜀ(A_2, 24, this.ᜄ.ᜆ() * 100);
		spr\u2152.ᜀ(A_2, 28, this.ᜄ.ᜀ() * 100);
		goto IL_00D1;
		IL_00DC:
		IL_00DE:
		spr\u2152.ᜁ(A_2, 32, A_1);
		return;
		IL_003A:
		if (true)
		{
		}
		spr\u2152.ᜁ(A_2, 0, A_2.Length);
		spr\u2152.ᜀ(A_2, 4, this.ᜄ.ᜇ());
		spr\u2152.ᜀ(A_2, 8, this.ᜄ.ᜁ());
		spr\u2152.ᜁ(A_2, 12, 1);
		spr\u2152.ᜁ(A_2, 14, A_0);
		num = 0;
		goto IL_001E;
	}

	// Token: 0x0600612A RID: 24874 RVA: 0x004D56AC File Offset: 0x004D46AC
	private byte[] ᜀ(int A_0)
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
		byte[] array = new byte[108];
		this.ᜀ(A_0, 0, array);
		spr\u2152.ᜀ(array, 56, 2);
		return array;
	}

	// Token: 0x0600612B RID: 24875 RVA: 0x004D5704 File Offset: 0x004D4704
	private void ᜀ(int A_0, int A_1)
	{
		int num = 19;
		for (;;)
		{
			byte[][] array = this.ᜄ.ᜉ();
			int num2 = this.ᜄ.ᜅ();
			int num3 = 0;
			int num4 = 32;
			for (;;)
			{
				switch (num4)
				{
				case 0:
					if (A_1 == 4)
					{
						num4 = 33;
						continue;
					}
					goto IL_01DB;
				case 1:
					goto IL_0260;
				case 2:
					num4 = 27;
					continue;
				case 3:
					if (num3 > A_0)
					{
						num4 = 15;
						continue;
					}
					goto IL_0260;
				case 4:
					goto IL_00DB;
				case 5:
					if (A_1 == 4)
					{
						num4 = 24;
						continue;
					}
					goto IL_00DB;
				case 6:
					if (A_1 == 4)
					{
						num4 = 13;
						continue;
					}
					goto IL_036B;
				case 7:
					goto IL_036B;
				case 8:
					goto IL_0412;
				case 9:
					num4 = 8;
					continue;
				case 10:
					goto IL_03F0;
				case 11:
					goto IL_03DE;
				case 12:
					goto IL_01AD;
				case 13:
					this.ᜀ.WriteByte(0);
					num4 = 7;
					continue;
				case 14:
					if (num3 >= num2)
					{
						num4 = 9;
						continue;
					}
					this.ᜀ.WriteByte(array[2][num3]);
					this.ᜀ.WriteByte(array[1][num3]);
					this.ᜀ.WriteByte(array[0][num3]);
					num4 = 25;
					continue;
				case 15:
					goto IL_042F;
				case 16:
					this.ᜀ.WriteByte(0);
					num4 = 23;
					continue;
				case 17:
					goto IL_01AD;
				case 18:
					if (num3 >= num2)
					{
						num4 = 34;
						continue;
					}
					this.ᜀ.WriteByte(array[0][num3]);
					this.ᜀ.WriteByte(array[0][num3]);
					this.ᜀ.WriteByte(array[0][num3]);
					num4 = 6;
					continue;
				case 19:
					goto IL_0222;
				case 20:
					return;
				case 21:
					if (num3 >= A_0)
					{
						num4 = 20;
						continue;
					}
					this.ᜀ.WriteByte(0);
					this.ᜀ.WriteByte(0);
					this.ᜀ.WriteByte(0);
					num4 = 0;
					continue;
				case 22:
					if (true)
					{
					}
					goto IL_0412;
				case 23:
					goto IL_0101;
				case 24:
					this.ᜀ.WriteByte(0);
					num4 = 4;
					continue;
				case 25:
					if (A_1 == 4)
					{
						num4 = 16;
						continue;
					}
					goto IL_0101;
				case 26:
					goto IL_0222;
				case 27:
					if (this.ᜄ.ᜊ() == 3)
					{
						num4 = 11;
						continue;
					}
					num3 = 0;
					num4 = 10;
					continue;
				case 28:
					goto IL_0412;
				case 29:
					goto IL_01DB;
				case 30:
					if (num3 >= 256)
					{
						num4 = 22;
						continue;
					}
					this.ᜀ.WriteByte((byte)num3);
					this.ᜀ.WriteByte((byte)num3);
					this.ᜀ.WriteByte((byte)num3);
					num4 = 5;
					continue;
				case 31:
					goto IL_03F0;
				case 32:
					if (array != null)
					{
						num4 = 2;
						continue;
					}
					num3 = 0;
					num4 = 12;
					continue;
				case 33:
					this.ᜀ.WriteByte(0);
					num4 = 29;
					continue;
				case 34:
					num4 = 28;
					continue;
				}
				break;
				IL_00DB:
				num3++;
				num4 = 17;
				continue;
				IL_0101:
				num3++;
				num4 = 19;
				continue;
				IL_01AD:
				num4 = 30;
				continue;
				IL_01DB:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_03DE:
					num3 = 0;
					num4 = 26;
					continue;
				default:
					if (false)
					{
					}
					num3++;
					num4 = 1;
					continue;
				}
				IL_0222:
				num4 = 14;
				continue;
				IL_0260:
				num4 = 21;
				continue;
				IL_036B:
				num3++;
				num4 = 31;
				continue;
				IL_03F0:
				num4 = 18;
				continue;
				IL_0412:
				num4 = 3;
			}
		}
		return;
		IL_042F:
		throw new InvalidOperationException(PdfNamedAction.b("얐ﲒ杖랖\uf498漢\uf39c\ue69e膠삢쪤쮦욨\ud9aa\udeac", num));
	}

	// Token: 0x0600612C RID: 24876 RVA: 0x004D5B48 File Offset: 0x004D4B48
	private void ᜀ()
	{
		for (;;)
		{
			int num = this.ᜄ.ᜁ() - 1;
			int num2 = 0;
			for (;;)
			{
				int num3;
				switch (num2)
				{
				case 0:
					goto IL_008A;
				case 1:
					goto IL_004E;
				case 2:
					return;
				case 3:
					if (num3 >= this.ᜂ)
					{
						num2 = 5;
						continue;
					}
					goto IL_00C2;
				case 4:
					goto IL_004E;
				case 5:
					if (true)
					{
					}
					num--;
					num2 = 6;
					continue;
				case 6:
					goto IL_008A;
				case 7:
					if (num >= 0)
					{
						num3 = 0;
						num2 = 4;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00C2;
					default:
						if (false)
						{
						}
						num2 = 2;
						continue;
					}
					break;
				}
				break;
				IL_004E:
				num2 = 3;
				continue;
				IL_008A:
				num2 = 7;
				continue;
				IL_00C2:
				this.ᜀ.WriteByte(this.ᜁ[num3][num]);
				num3++;
				num2 = 1;
			}
		}
	}

	// Token: 0x0600612D RID: 24877 RVA: 0x004D5C40 File Offset: 0x004D4C40
	private static void ᜁ(byte[] A_0, int A_1, int A_2)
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
		A_0[A_1] = (byte)(A_2 & 255);
		A_0[A_1 + 1] = (byte)((A_2 >> 8) & 255);
	}

	// Token: 0x0600612E RID: 24878 RVA: 0x004D5C98 File Offset: 0x004D4C98
	private static void ᜀ(byte[] A_0, int A_1, int A_2)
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
		A_0[A_1] = (byte)(A_2 & 255);
		A_0[A_1 + 1] = (byte)((A_2 >> 8) & 255);
		A_0[A_1 + 2] = (byte)((A_2 >> 16) & 255);
		A_0[A_1 + 3] = (byte)((A_2 >> 24) & 255);
	}

	// Token: 0x040043D0 RID: 17360
	private Stream ᜀ;

	// Token: 0x040043D1 RID: 17361
	private byte[][] ᜁ;

	// Token: 0x040043D2 RID: 17362
	private int ᜂ;

	// Token: 0x040043D3 RID: 17363
	private int ᜃ;

	// Token: 0x040043D4 RID: 17364
	private spr\u2563 ᜄ;
}
