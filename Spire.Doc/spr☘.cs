using System;
using System.IO;
using Spire.CompoundFile.Doc;

// Token: 0x020001AC RID: 428
[CLSCompliant(false)]
internal class spr\u2618 : sprᤒ
{
	// Token: 0x060010D3 RID: 4307 RVA: 0x000FCF70 File Offset: 0x000FBF70
	internal override int ᜇ()
	{
		int num = 1;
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
					goto IL_006D;
				}
				break;
			case 2:
				num = 0;
				continue;
			case 3:
				goto IL_0042;
			}
			if (true)
			{
			}
			if (!this.ᜀ())
			{
				num = 2;
			}
			else
			{
				num = 3;
			}
		}
		IL_0042:
		int num2 = 2;
		goto IL_0076;
		IL_006D:
		if (false)
		{
		}
		num2 = 1;
		IL_0076:
		return num2 + 2 + this.ᜁ.ᜇ();
	}

	// Token: 0x060010D4 RID: 4308 RVA: 0x000FD004 File Offset: 0x000FC004
	protected new bool ᜀ()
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
		return this.ᜁ.ᜇ() % 2 == 0;
	}

	// Token: 0x060010D5 RID: 4309 RVA: 0x000FD050 File Offset: 0x000FC050
	internal spr\u2618()
	{
	}

	// Token: 0x060010D6 RID: 4310 RVA: 0x000FD064 File Offset: 0x000FC064
	internal spr\u2618(sprᤒ A_0)
	{
		this.ᜀ = A_0.ᜄ();
		this.ᜁ = A_0.ᜁ();
	}

	// Token: 0x060010D7 RID: 4311 RVA: 0x000FD090 File Offset: 0x000FC090
	internal spr\u2618(byte[] A_0, int A_1)
		: base(A_0, A_1)
	{
	}

	// Token: 0x060010D8 RID: 4312 RVA: 0x000FD0A8 File Offset: 0x000FC0A8
	internal new int ᜁ(byte[] A_0, int A_1)
	{
		int num = 18;
		int num2 = 0;
		int num4;
		for (;;)
		{
			int num3;
			byte b;
			switch (num2)
			{
			case 1:
				if (A_1 >= num3)
				{
					if (true)
					{
					}
					num2 = 3;
					continue;
				}
				b = A_0[A_1];
				A_1++;
				num2 = 7;
				continue;
			case 2:
				if (A_1 + num4 > num3)
				{
					num2 = 9;
					continue;
				}
				goto IL_0192;
			case 3:
				goto IL_0166;
			case 4:
				if (A_1 >= 0)
				{
					num2 = 5;
					continue;
				}
				goto IL_0130;
			case 5:
				num2 = 1;
				continue;
			case 6:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0050;
				default:
					goto IL_00EE;
				}
				break;
			case 7:
				if (b == 0)
				{
					num2 = 12;
					continue;
				}
				goto IL_00A9;
			case 8:
				goto IL_0081;
			case 9:
				goto IL_00CC;
			case 10:
				if (A_1 >= num3)
				{
					num2 = 8;
					continue;
				}
				b = A_0[A_1++];
				num2 = 11;
				continue;
			case 11:
				goto IL_00A9;
			case 12:
				num2 = 10;
				continue;
			}
			goto IL_004D;
			IL_0050:
			num2 = 6;
			continue;
			IL_004D:
			if (A_0 == null)
			{
				goto IL_0050;
			}
			num3 = A_0.Length;
			num2 = 4;
			continue;
			IL_00A9:
			num4 = (int)(b * 2);
			num2 = 2;
		}
		IL_0081:
		throw new ArgumentOutOfRangeException(ClipboardData.b("ᅷ㕹\u1a7b\u187d\uf37f\ue781\uf083", num));
		IL_00CC:
		throw new ArgumentOutOfRangeException(ClipboardData.b("㱷᭹ࡻώꁿ\ue381\uf683\uf485\ue987\uf389겋\ue78d\ue38f늑\ue093秊\uf797몙\uef9b\uf69d쾟킡킣", num));
		IL_00EE:
		if (false)
		{
		}
		throw new ArgumentNullException(ClipboardData.b("\u1977ࡹ\u0e7b㩽\ue17f\uf681\ue583", num));
		IL_0130:
		throw new ArgumentOutOfRangeException(ClipboardData.b("ᅷ㕹\u1a7b\u187d\uf37f\ue781\uf083", num));
		IL_0166:
		goto IL_0130;
		IL_0192:
		this.ᜀ = BitConverter.ToUInt16(A_0, A_1);
		A_1 += 2;
		num4 -= 2;
		this.ᜁ.ᜀ(A_0, A_1, num4);
		return A_1;
	}

	// Token: 0x060010D9 RID: 4313 RVA: 0x000FD26C File Offset: 0x000FC26C
	internal override int ᜀ(byte[] A_0, int A_1)
	{
		int num;
		int num3;
		for (;;)
		{
			num = A_1;
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0046;
				case 1:
					if (this.ᜀ())
					{
						if (true)
						{
						}
						num2 = 3;
						continue;
					}
					goto IL_0098;
				case 2:
					num3 = this.ᜇ() - (this.ᜀ() ? 2 : 1);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0093;
					default:
						if (false)
						{
						}
						num2 = 1;
						continue;
					}
					break;
				case 3:
					goto IL_0093;
				}
				break;
				IL_0093:
				A_0[A_1++] = 0;
				num2 = 0;
			}
		}
		IL_0046:
		IL_0098:
		byte b = (byte)(num3 / 2);
		A_0[A_1++] = b;
		BitConverter.GetBytes(this.ᜀ).CopyTo(A_0, A_1);
		A_1 += 2;
		A_1 += this.ᜁ.ᜀ(A_0, A_1);
		return A_1 - num;
	}

	// Token: 0x060010DA RID: 4314 RVA: 0x000FD34C File Offset: 0x000FC34C
	internal new void ᜀ(BinaryWriter A_0, Stream A_1)
	{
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
					goto IL_0044;
				default:
					if (false)
					{
					}
					goto IL_00AE;
				}
				break;
			case 1:
				A_0.Write(0);
				num = 0;
				continue;
			case 3:
				return;
			case 4:
				if (this.ᜁ != null)
				{
					num = 6;
					continue;
				}
				return;
			case 5:
				if (this.ᜀ())
				{
					num = 1;
					continue;
				}
				goto IL_00AE;
			case 6:
				if (true)
				{
				}
				this.ᜁ.ᜀ(A_0, A_1);
				num = 3;
				continue;
			}
			goto IL_002C;
			IL_0044:
			num = 5;
			continue;
			IL_002C:
			int num2 = this.ᜇ() - (this.ᜀ() ? 2 : 1);
			goto IL_0044;
			IL_00AE:
			byte b = (byte)(num2 / 2);
			A_0.Write(b);
			A_0.Write(this.ᜀ);
			num = 4;
		}
	}
}
