using System;
using System.IO;
using Spire.CompoundFile.Doc;

// Token: 0x02000390 RID: 912
[CLSCompliant(false)]
internal class spr᭑ : spr\u23F8
{
	// Token: 0x0600338E RID: 13198 RVA: 0x002F55CC File Offset: 0x002F45CC
	internal spr᭑()
	{
	}

	// Token: 0x0600338F RID: 13199 RVA: 0x002F55E0 File Offset: 0x002F45E0
	internal spr᭑(byte[] A_0)
		: base(A_0)
	{
	}

	// Token: 0x06003390 RID: 13200 RVA: 0x002F55F4 File Offset: 0x002F45F4
	internal spr᭑(byte[] A_0, int A_1)
		: base(A_0, A_1)
	{
	}

	// Token: 0x06003391 RID: 13201 RVA: 0x002F560C File Offset: 0x002F460C
	internal spr᭑(byte[] A_0, int A_1, int A_2)
		: base(A_0, A_1, A_2)
	{
	}

	// Token: 0x06003392 RID: 13202 RVA: 0x002F5624 File Offset: 0x002F4624
	internal spr᭑(Stream A_0, int A_1)
		: base(A_0, A_1)
	{
	}

	// Token: 0x06003393 RID: 13203 RVA: 0x002F563C File Offset: 0x002F463C
	internal override void ᜀ(byte[] A_0, int A_1, int A_2)
	{
		int num = 2;
		for (;;)
		{
			IL_0009:
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num2 = 14;
					continue;
				case 2:
					if (A_1 >= 0)
					{
						num2 = 3;
						continue;
					}
					goto IL_020D;
				case 3:
					num2 = 13;
					continue;
				case 4:
					goto IL_0208;
				case 5:
					return;
				case 6:
					goto IL_0145;
				case 7:
					goto IL_0145;
				case 8:
					return;
				case 9:
				{
					if (A_2 == 0)
					{
						num2 = 8;
						continue;
					}
					int num3 = (A_2 - 4) / 10;
					this.ᜀ = new uint[num3 + 1];
					this.ᜁ = new spr\u2243[num3];
					int num4 = (num3 + 1) * 4;
					Buffer.BlockCopy(A_0, 0, this.ᜀ, 0, num4);
					A_1 += num4;
					int num5 = 0;
					num2 = 7;
					continue;
				}
				case 10:
					goto IL_0071;
				case 11:
				{
					int num3;
					int num5;
					if (num5 >= num3)
					{
						num2 = 5;
						continue;
					}
					this.ᜁ[num5] = new spr\u2243(A_0, A_1);
					num5++;
					A_1 += 6;
					num2 = 6;
					continue;
				}
				case 12:
					if (A_2 >= 0)
					{
						num2 = 0;
						continue;
					}
					goto IL_0077;
				case 13:
					if (A_1 <= A_0.Length - 1)
					{
						num2 = 12;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0009;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						num2 = 15;
						continue;
					}
					break;
				case 14:
					if (A_2 + A_1 > A_0.Length)
					{
						num2 = 4;
						continue;
					}
					this.ᜁ = null;
					this.ᜀ = null;
					num2 = 9;
					continue;
				case 15:
					goto IL_00CD;
				}
				if (A_0 == null)
				{
					num2 = 10;
					continue;
				}
				num2 = 2;
				continue;
				IL_0145:
				num2 = 11;
			}
		}
		IL_0071:
		throw new ArgumentNullException(ClipboardData.b("१ᡩṫ⩭ᅯٱᕳ", num));
		IL_0077:
		throw new ArgumentOutOfRangeException(ClipboardData.b("ŧ⥩\u036b\u1b6dṯٱ", num));
		IL_00CD:
		goto IL_020D;
		IL_0208:
		goto IL_0077;
		IL_020D:
		throw new ArgumentOutOfRangeException(ClipboardData.b("ŧ╩੫\u086d\u036f\u1771s", num), ClipboardData.b("㹧୩k\u1b6dᕯ剱\u1773\u1775ᙷ婹ቻᅽ\uf47fꊁ\ue683\ue385ꢇ\ue689\ue98bﶍ\ue38f늑\ue093ﺕ聯\uf499벛꺝肟쎡쪣슥袧충\udeab쮭톯욱톳쒵颷캹풻\udfbd꺿\ue2c1ꗃ듅뫇軉귋뫍뇏ﳑ飓돕뛗뷙\ua8db뛝샟쿡쓣ퟥ", num));
	}

	// Token: 0x06003394 RID: 13204 RVA: 0x002F5878 File Offset: 0x002F4878
	internal override void ᜀ(Stream A_0, int A_1)
	{
		int num = 18;
		int num4;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
		{
			IL_019C:
			int num2;
			int num3;
			if (num2 >= num3)
			{
				num4 = 10;
			}
			else
			{
				byte[] array;
				A_0.Read(array, 0, 6);
				this.ᜁ[num2] = new spr\u2243(array, 0, 6);
				num2++;
				num4 = 1;
			}
			break;
		}
		default:
			if (false)
			{
			}
			switch (0)
			{
			default:
				num4 = 3;
				break;
			}
			break;
		}
		for (;;)
		{
			switch (num4)
			{
			case 0:
			{
				int num5;
				if (num5 < 6)
				{
					num4 = 8;
					continue;
				}
				goto IL_008D;
			}
			case 1:
				goto IL_0190;
			case 2:
				if (true)
				{
				}
				goto IL_0190;
			case 4:
				goto IL_0088;
			case 5:
				goto IL_008D;
			case 6:
				if (A_1 < 0)
				{
					num4 = 12;
					continue;
				}
				this.ᜁ = null;
				this.ᜀ = null;
				num4 = 7;
				continue;
			case 7:
			{
				if (A_1 == 0)
				{
					num4 = 9;
					continue;
				}
				int num3 = (A_1 - 4) / 10;
				this.ᜀ = new uint[num3 + 1];
				this.ᜁ = new spr\u2243[num3];
				int num5 = (num3 + 1) * 4;
				byte[] array = new byte[num5];
				A_0.Read(array, 0, num5);
				Buffer.BlockCopy(array, 0, this.ᜀ, 0, num5);
				num4 = 0;
				continue;
			}
			case 8:
			{
				byte[] array = new byte[6];
				num4 = 5;
				continue;
			}
			case 9:
				return;
			case 10:
				return;
			case 11:
				goto IL_019C;
			case 12:
				goto IL_0133;
			}
			if (A_0 == null)
			{
				num4 = 4;
				continue;
			}
			num4 = 6;
			continue;
			IL_008D:
			int num2 = 0;
			num4 = 2;
			continue;
			IL_0190:
			num4 = 11;
		}
		IL_0088:
		throw new ArgumentNullException(ClipboardData.b("୷\u0e79\u0e7b᭽\ue17f\uef81", num));
		IL_0133:
		throw new ArgumentOutOfRangeException(ClipboardData.b("ᅷ㥹፻\u0b7d\uee7f\uf681", num));
	}

	// Token: 0x06003395 RID: 13205 RVA: 0x002F5A78 File Offset: 0x002F4A78
	internal uint[] ᜁ()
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
		return this.ᜀ;
	}

	// Token: 0x06003396 RID: 13206 RVA: 0x002F5ABC File Offset: 0x002F4ABC
	internal spr\u2243[] ᜀ()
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
		return this.ᜁ;
	}

	// Token: 0x06003397 RID: 13207 RVA: 0x002F5B00 File Offset: 0x002F4B00
	internal override int ᜇ()
	{
		int num;
		for (;;)
		{
			num = 0;
			int num2 = 4;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return num;
				case 1:
					num += 6 * this.ᜁ.Length;
					num2 = 0;
					continue;
				case 2:
					num += this.ᜀ.Length + 4;
					num2 = 3;
					continue;
				case 3:
					goto IL_005D;
				case 4:
					if (this.ᜀ != null)
					{
						num2 = 2;
						continue;
					}
					goto IL_005D;
				case 5:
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
						if (this.ᜁ != null)
						{
							num2 = 1;
							continue;
						}
						return num;
					}
					break;
				}
				break;
				IL_005D:
				num2 = 5;
			}
		}
		return num;
	}

	// Token: 0x0400280C RID: 10252
	private new uint[] ᜀ;

	// Token: 0x0400280D RID: 10253
	private new spr\u2243[] ᜁ;
}
