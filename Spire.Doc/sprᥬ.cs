using System;
using System.IO;
using Spire.CompoundFile.Doc;

// Token: 0x020002DE RID: 734
[CLSCompliant(false)]
internal class sprᥬ
{
	// Token: 0x0600285B RID: 10331 RVA: 0x00283B48 File Offset: 0x00282B48
	internal MemoryStream ᜄ()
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
		return this.ᜎ;
	}

	// Token: 0x0600285C RID: 10332 RVA: 0x00283B8C File Offset: 0x00282B8C
	internal MemoryStream ᜇ()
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
		return this.ᜐ;
	}

	// Token: 0x0600285D RID: 10333 RVA: 0x00283BD0 File Offset: 0x00282BD0
	internal MemoryStream ᜅ()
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
		return this.ᜏ;
	}

	// Token: 0x0600285E RID: 10334 RVA: 0x00283C14 File Offset: 0x00282C14
	internal sprᥬ()
	{
	}

	// Token: 0x0600285F RID: 10335 RVA: 0x00283C68 File Offset: 0x00282C68
	internal sprᥬ(MemoryStream A_0, MemoryStream A_1, MemoryStream A_2, sprᾱ A_3)
	{
		this.ᜎ = A_0;
		this.ᜐ = A_1;
		this.ᜏ = A_2;
		this.ᜍ = A_3;
		this.ᜑ = A_3.ឰ();
	}

	// Token: 0x06002860 RID: 10336 RVA: 0x00283CE4 File Offset: 0x00282CE4
	public void ᜁ(ref MemoryStream A_0, string A_1, ref byte[] A_2, ref byte[] A_3, ref byte[] A_4)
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
		this.ᜈ = A_2;
		this.ᜃ(A_1);
		this.ᜀ();
		Buffer.BlockCopy(this.ᜈ, 0, this.ᜉ, 0, 16);
		this.ᜉ[16] = 128;
		Array.Clear(this.ᜉ, 17, 47);
		this.ᜉ[56] = 128;
		spr\u180F spr_u180F = new spr\u180F();
		spr_u180F.ᜀ(this.ᜉ, 64U);
		spr_u180F.ᜅ();
		Buffer.BlockCopy(spr_u180F.ᜂ(), 0, this.ᜊ, 0, 16);
		this.ᜁ(0U);
		this.ᜀ(this.ᜉ, 16);
		this.ᜀ(this.ᜊ, 16);
		A_0 = this.ᜀ(A_0);
		A_2 = this.ᜈ;
		A_3 = this.ᜉ;
		A_4 = this.ᜊ;
	}

	// Token: 0x06002861 RID: 10337 RVA: 0x00283DEC File Offset: 0x00282DEC
	public void ᜀ(ref MemoryStream A_0, string A_1, ref byte[] A_2, ref byte[] A_3, ref byte[] A_4)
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
		Buffer.BlockCopy(A_2, 0, this.ᜈ, 0, 16);
		Buffer.BlockCopy(A_3, 0, this.ᜉ, 0, 16);
		Buffer.BlockCopy(A_4, 0, this.ᜊ, 0, 16);
		this.ᜃ(A_1);
		this.ᜁ();
		A_0 = this.ᜀ(A_0);
	}

	// Token: 0x06002862 RID: 10338 RVA: 0x00283E74 File Offset: 0x00282E74
	internal bool ᜅ(string A_0)
	{
		int num = 19;
		if (this.ᜎ == null)
		{
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0055;
			}
			if (false)
			{
			}
			throw new ArgumentNullException(ClipboardData.b("\u2d78\u1a7aὼ\u137e\ue480ꎂ횄\uf386ﮈ\uee8a\uec8c\ue28e놐朗\ue694랖\uf798\uee9a\uf19c\uf39e膠톢삤솦첨\ud9aa좬솮튰횲톴馶", num));
		}
		IL_0055:
		this.ᜎ.Position = 4L;
		this.ᜎ.Read(this.ᜈ, 0, 16);
		this.ᜎ.Read(this.ᜉ, 0, 16);
		this.ᜎ.Read(this.ᜊ, 0, 16);
		this.ᜃ(A_0);
		return this.ᜁ();
	}

	// Token: 0x06002863 RID: 10339 RVA: 0x00283F30 File Offset: 0x00282F30
	internal void ᜆ()
	{
		for (;;)
		{
			this.ᜎ = this.ᜀ(this.ᜎ);
			this.ᜐ = this.ᜀ(this.ᜐ);
			if (true)
			{
			}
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
						goto IL_0050;
					}
					if (false)
					{
					}
					this.ᜏ = this.ᜀ(this.ᜏ);
					num = 2;
					continue;
				case 1:
					if (this.ᜏ != null)
					{
						goto IL_0050;
					}
					goto IL_009F;
				case 2:
					goto IL_009D;
				}
				break;
				IL_0050:
				num = 0;
			}
		}
		IL_009D:
		IL_009F:
		this.ᜃ();
	}

	// Token: 0x06002864 RID: 10340 RVA: 0x00283FE4 File Offset: 0x00282FE4
	internal void ᜄ(string A_0)
	{
		for (;;)
		{
			this.ᜈ = Guid.NewGuid().ToByteArray();
			this.ᜃ(A_0);
			this.ᜀ();
			Buffer.BlockCopy(this.ᜈ, 0, this.ᜉ, 0, 16);
			this.ᜉ[16] = 128;
			Array.Clear(this.ᜉ, 17, 47);
			this.ᜉ[56] = 128;
			spr\u180F spr_u180F = new spr\u180F();
			spr_u180F.ᜀ(this.ᜉ, 64U);
			spr_u180F.ᜅ();
			Buffer.BlockCopy(spr_u180F.ᜂ(), 0, this.ᜊ, 0, 16);
			this.ᜁ(0U);
			this.ᜀ(this.ᜉ, 16);
			this.ᜀ(this.ᜊ, 16);
			this.ᜎ = this.ᜀ(this.ᜎ);
			this.ᜎ.Position = 0L;
			this.ᜎ.WriteByte(1);
			this.ᜎ.WriteByte(0);
			this.ᜎ.WriteByte(1);
			this.ᜎ.WriteByte(0);
			this.ᜎ.Write(this.ᜈ, 0, 16);
			this.ᜎ.Write(this.ᜉ, 0, 16);
			this.ᜎ.Write(this.ᜊ, 0, 16);
			this.ᜐ = this.ᜀ(this.ᜐ);
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (this.ᜏ != null)
					{
						goto IL_0176;
					}
					goto IL_01D0;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0176;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						this.ᜏ = this.ᜀ(this.ᜏ);
						num = 2;
						continue;
					}
					break;
				case 2:
					goto IL_01CE;
				}
				break;
				IL_0176:
				num = 1;
			}
		}
		IL_01CE:
		IL_01D0:
		this.ᜂ();
	}

	// Token: 0x06002865 RID: 10341 RVA: 0x002841C8 File Offset: 0x002831C8
	private void ᜃ()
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
		this.ᜐ.Position = 0L;
		this.ᜍ.ᜂ(this.ᜐ);
		this.ᜍ.ᜍ(false);
		this.ᜍ.ᜋ(this.ᜑ);
	}

	// Token: 0x06002866 RID: 10342 RVA: 0x00284240 File Offset: 0x00283240
	private void ᜂ()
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
		this.ᜐ.Position = 0L;
		this.ᜍ.ᜀ(this.ᜐ);
	}

	// Token: 0x06002867 RID: 10343 RVA: 0x0028429C File Offset: 0x0028329C
	private MemoryStream ᜀ(MemoryStream A_0)
	{
		byte[] array;
		int num;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0118:
			array[num] = 1;
			num++;
			num2 = 0;
			break;
		default:
			if (true)
			{
			}
			if (false)
			{
			}
			switch (0)
			{
			default:
				goto IL_0063;
			}
			break;
		}
		int num3;
		long length;
		MemoryStream memoryStream;
		uint num5;
		for (;;)
		{
			IL_0034:
			switch (num2)
			{
			case 0:
				goto IL_00B1;
			case 1:
				goto IL_00EF;
			case 2:
			{
				if ((long)num3 >= length)
				{
					num2 = 9;
					continue;
				}
				int num4 = A_0.Read(array, 0, 16);
				num = num4;
				num2 = 5;
				continue;
			}
			case 3:
				if (num >= 16)
				{
					num2 = 7;
					continue;
				}
				goto IL_0118;
			case 4:
				goto IL_00EF;
			case 5:
				goto IL_00B1;
			case 6:
				if (num3 % 512 == 0)
				{
					num2 = 8;
					continue;
				}
				goto IL_00EF;
			case 7:
				this.ᜀ(array, 16);
				memoryStream.Write(array, 0, 16);
				num3 += 16;
				num2 = 6;
				continue;
			case 8:
				num5 += 1U;
				this.ᜁ(num5);
				num2 = 4;
				continue;
			case 9:
				goto IL_0116;
			}
			goto IL_0063;
			IL_00B1:
			num2 = 3;
			continue;
			IL_00EF:
			num2 = 2;
		}
		IL_0116:
		memoryStream.Position = 0L;
		return memoryStream;
		IL_0063:
		array = new byte[16];
		memoryStream = new MemoryStream();
		length = A_0.Length;
		num3 = 0;
		A_0.Position = (long)num3;
		num5 = 0U;
		this.ᜁ(num5);
		num2 = 1;
		goto IL_0034;
	}

	// Token: 0x06002868 RID: 10344 RVA: 0x00284424 File Offset: 0x00283424
	private void ᜀ(ref byte A_0, ref byte A_1)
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
		byte b = A_0;
		A_0 = A_1;
		A_1 = b;
	}

	// Token: 0x06002869 RID: 10345 RVA: 0x0028446C File Offset: 0x0028346C
	private void ᜃ(string A_0)
	{
		int num;
		for (;;)
		{
			num = 0;
			if (true)
			{
			}
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (num < A_0.Length)
					{
						this.ᜋ[2 * num] = (byte)(A_0[num] & 'ÿ');
						this.ᜋ[2 * num + 1] = (byte)((A_0[num] >> 8) & 'ÿ');
						num++;
						num2 = 3;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_002A;
					default:
						if (false)
						{
						}
						num2 = 2;
						continue;
					}
					break;
				case 1:
					goto IL_002A;
				case 2:
					goto IL_006B;
				case 3:
					goto IL_002C;
				}
				break;
				IL_002C:
				num2 = 0;
				continue;
				IL_002A:
				goto IL_002C;
			}
		}
		IL_006B:
		this.ᜋ[2 * num] = 128;
		this.ᜋ[56] = (byte)(num << 4);
	}

	// Token: 0x0600286A RID: 10346 RVA: 0x0028454C File Offset: 0x0028354C
	private void ᜀ(byte[] A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				this.\u1712 = new spr\u222B();
				byte b = 0;
				byte b2 = 0;
				int num = 0;
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (true)
						{
						}
						goto IL_00F6;
					case 1:
					{
						int num3 = 0;
						num2 = 5;
						continue;
					}
					case 2:
						goto IL_011B;
					case 3:
						if (num >= 256)
						{
							num2 = 1;
							continue;
						}
						this.\u1712.ᜁ()[num] = (byte)num;
						num++;
						num2 = 6;
						continue;
					case 4:
					{
						int num3;
						if (num3 >= 256)
						{
							num2 = 7;
							continue;
						}
						b2 = (byte)((int)(A_0[(int)b] + this.\u1712.ᜁ()[num3] + b2) % 256);
						this.ᜀ(ref this.\u1712.ᜁ()[num3], ref this.\u1712.ᜁ()[(int)b2]);
						b = (b + 1) % 16;
						num3++;
						goto IL_00AF;
					}
					case 5:
						goto IL_00F6;
					case 6:
						goto IL_011B;
					case 7:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00AF;
						default:
							goto IL_0153;
						}
						break;
					}
					break;
					IL_00AF:
					num2 = 0;
					continue;
					IL_00F6:
					num2 = 4;
					continue;
					IL_011B:
					num2 = 3;
				}
			}
			IL_0153:
			if (false)
			{
			}
			return;
		}
	}

	// Token: 0x0600286B RID: 10347 RVA: 0x002846B4 File Offset: 0x002836B4
	private void ᜁ(uint A_0)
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
		spr\u180F spr_u180F = new spr\u180F();
		byte[] array = new byte[64];
		Buffer.BlockCopy(this.ᜌ.ᜂ(), 0, array, 0, 5);
		array[5] = (byte)(A_0 & 255U);
		array[6] = (byte)((A_0 >> 8) & 255U);
		array[7] = (byte)((A_0 >> 16) & 255U);
		array[8] = (byte)((A_0 >> 24) & 255U);
		array[9] = 128;
		array[56] = 72;
		spr_u180F.ᜀ(array, 64U);
		spr_u180F.ᜅ();
		this.ᜀ(spr_u180F.ᜂ());
	}

	// Token: 0x0600286C RID: 10348 RVA: 0x00284770 File Offset: 0x00283770
	private bool ᜀ(byte[] A_0, byte[] A_1, int A_2)
	{
		for (;;)
		{
			int num = 0;
			int num2 = 1;
			for (;;)
			{
				if (true)
				{
				}
				switch (num2)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						if (A_0[num] != A_1[num])
						{
							num2 = 2;
							continue;
						}
						num++;
						break;
					}
					num2 = 4;
					continue;
				case 1:
					goto IL_0084;
				case 2:
					return false;
				case 3:
					if (num >= A_2)
					{
						num2 = 5;
						continue;
					}
					num2 = 0;
					continue;
				case 4:
					goto IL_0084;
				case 5:
					return true;
				}
				break;
				IL_0084:
				num2 = 3;
			}
		}
		return false;
	}

	// Token: 0x0600286D RID: 10349 RVA: 0x00284820 File Offset: 0x00283820
	private bool ᜁ()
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
		this.ᜀ();
		this.ᜁ(0U);
		this.ᜀ(this.ᜉ, 16);
		this.ᜀ(this.ᜊ, 16);
		this.ᜉ[16] = 128;
		Array.Clear(this.ᜉ, 17, 47);
		this.ᜉ[56] = 128;
		spr\u180F spr_u180F = new spr\u180F();
		spr_u180F.ᜀ(this.ᜉ, 64U);
		spr_u180F.ᜅ();
		return this.ᜀ(spr_u180F.ᜂ(), this.ᜊ, 16);
	}

	// Token: 0x0600286E RID: 10350 RVA: 0x002848E0 File Offset: 0x002838E0
	private void ᜀ()
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_013B:
			num = 8;
			break;
		default:
			if (false)
			{
			}
			switch (0)
			{
			default:
				goto IL_005B;
			}
			break;
		}
		int num2;
		int num3;
		int num4;
		spr\u180F spr_u180F;
		for (;;)
		{
			IL_002C:
			switch (num)
			{
			case 0:
				if (num2 == 64)
				{
					num = 1;
					continue;
				}
				num3 = 0;
				num4 = 5;
				Buffer.BlockCopy(this.ᜈ, 0, this.ᜋ, num2, 16);
				num2 += 16;
				if (true)
				{
				}
				num = 6;
				continue;
			case 1:
				this.ᜌ.ᜀ(this.ᜋ, 64U);
				num3 = num4;
				num4 = 5 - num4;
				num2 = 0;
				num = 4;
				continue;
			case 2:
				goto IL_0120;
			case 3:
				goto IL_00C8;
			case 4:
				goto IL_0120;
			case 5:
				if (num2 == 16)
				{
					goto IL_013B;
				}
				num = 7;
				continue;
			case 6:
				goto IL_0120;
			case 7:
				if (64 - num2 < 5)
				{
					num = 9;
					continue;
				}
				goto IL_00C8;
			case 8:
				goto IL_0147;
			case 9:
				num4 = 64 - num2;
				num = 3;
				continue;
			}
			goto IL_005B;
			IL_00C8:
			Buffer.BlockCopy(spr_u180F.ᜂ(), num3, this.ᜋ, num2, num4);
			num2 += num4;
			num = 0;
			continue;
			IL_0120:
			num = 5;
		}
		IL_0147:
		this.ᜋ[16] = 128;
		Array.Clear(this.ᜋ, 17, 47);
		this.ᜋ[56] = 128;
		this.ᜋ[57] = 10;
		this.ᜌ.ᜀ(this.ᜋ, 64U);
		this.ᜌ.ᜅ();
		return;
		IL_005B:
		spr_u180F = new spr\u180F();
		spr_u180F.ᜀ(this.ᜋ, 64U);
		spr_u180F.ᜅ();
		this.ᜌ = new spr\u180F();
		num2 = 0;
		num3 = 0;
		num4 = 5;
		num = 2;
		goto IL_002C;
	}

	// Token: 0x0600286F RID: 10351 RVA: 0x00284ACC File Offset: 0x00283ACC
	private void ᜀ(byte[] A_0, int A_1)
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_003E:
			goto IL_0043;
		default:
			if (false)
			{
			}
			goto IL_0034;
		}
		int num;
		int num2;
		for (;;)
		{
			IL_001E:
			switch (num)
			{
			case 0:
			{
				if (num2 >= A_1)
				{
					num = 2;
					continue;
				}
				this.\u1712.ᜁ((byte)((int)(this.\u1712.ᜀ() + 1) % 256));
				this.\u1712.ᜀ((byte)((int)(this.\u1712.ᜁ()[(int)this.\u1712.ᜀ()] + this.\u1712.ᜂ()) % 256));
				this.ᜀ(ref this.\u1712.ᜁ()[(int)this.\u1712.ᜀ()], ref this.\u1712.ᜁ()[(int)this.\u1712.ᜂ()]);
				byte b = (byte)((int)(this.\u1712.ᜁ()[(int)this.\u1712.ᜀ()] + this.\u1712.ᜁ()[(int)this.\u1712.ᜂ()]) % 256);
				int num3 = num2;
				A_0[num3] ^= this.\u1712.ᜁ()[(int)b];
				num2++;
				num = 3;
				continue;
			}
			case 1:
				goto IL_003E;
			case 2:
				goto IL_005A;
			case 3:
				goto IL_0156;
			}
			goto IL_0034;
		}
		IL_005A:
		if (true)
		{
		}
		return;
		IL_0156:
		goto IL_0043;
		IL_0034:
		num2 = 0;
		num = 1;
		goto IL_001E;
		IL_0043:
		num = 0;
		goto IL_001E;
	}

	// Token: 0x06002870 RID: 10352 RVA: 0x00284C48 File Offset: 0x00283C48
	internal static uint ᜂ(string A_0)
	{
		for (;;)
		{
			IL_0000:
			int num = 3;
			for (;;)
			{
				if (true)
				{
				}
				switch (num)
				{
				case 0:
					goto IL_005B;
				case 1:
					if (A_0.Length > 15)
					{
						num = 2;
						continue;
					}
					goto IL_0097;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0000;
					default:
						if (false)
						{
						}
						A_0 = A_0.Substring(0, 15);
						num = 0;
						continue;
					}
					break;
				case 4:
					return 0U;
				}
				if (string.IsNullOrEmpty(A_0))
				{
					num = 4;
				}
				else
				{
					num = 1;
				}
			}
		}
		return 0U;
		IL_005B:
		IL_0097:
		ushort num2 = sprᥬ.ᜀ(A_0);
		ushort num3 = sprᥬ.ᜁ(A_0);
		uint num4 = (uint)num3;
		num4 <<= 16;
		return num4 | (uint)num2;
	}

	// Token: 0x06002871 RID: 10353 RVA: 0x00284D08 File Offset: 0x00283D08
	private static uint ᜀ(uint A_0)
	{
		uint num;
		for (;;)
		{
			num = 0U;
			int num2 = 0;
			int num3 = 6;
			for (;;)
			{
				switch (num3)
				{
				case 0:
					goto IL_0032;
				case 1:
					if (num2 >= 4)
					{
						num3 = 4;
						continue;
					}
					num |= A_0 & 255U;
					num3 = 2;
					continue;
				case 2:
					if (num2 < 3)
					{
						num3 = 3;
						continue;
					}
					goto IL_0032;
				case 3:
					goto IL_0071;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0071;
					}
					goto Block_3;
				case 5:
					goto IL_007B;
				case 6:
					goto IL_007B;
				}
				break;
				IL_0032:
				num2++;
				num3 = 5;
				continue;
				IL_0071:
				if (true)
				{
				}
				num <<= 8;
				A_0 >>= 8;
				num3 = 0;
				continue;
				IL_007B:
				num3 = 1;
			}
		}
		Block_3:
		if (false)
		{
		}
		return num;
	}

	// Token: 0x06002872 RID: 10354 RVA: 0x00284DD4 File Offset: 0x00283DD4
	private static ushort ᜁ(string A_0)
	{
		switch (0)
		{
		default:
		{
			ushort num;
			for (;;)
			{
				num = sprᥬ.ᜆ[A_0.Length - 1];
				int num2 = 15 - A_0.Length;
				int num3 = 0;
				int length = A_0.Length;
				int num4 = 10;
				for (;;)
				{
					int num5;
					switch (num4)
					{
					case 0:
						goto IL_0071;
					case 1:
						goto IL_0071;
					case 2:
						goto IL_008A;
					case 3:
						goto IL_00BF;
					case 4:
					{
						bool[] array;
						if (array[num5])
						{
							num4 = 6;
							continue;
						}
						goto IL_008A;
					}
					case 5:
						goto IL_007A;
					case 6:
						num ^= sprᥬ.ᜇ[num5, num2 + num3];
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_007A;
						default:
							if (false)
							{
							}
							num4 = 2;
							continue;
						}
						break;
					case 7:
					{
						if (num3 >= length)
						{
							num4 = 8;
							continue;
						}
						char c = A_0[num3];
						bool[] array = sprᥬ.ᜁ(c);
						num5 = 0;
						num4 = 0;
						continue;
					}
					case 8:
						return num;
					case 9:
						num3++;
						num4 = 3;
						continue;
					case 10:
						goto IL_00BF;
					}
					break;
					IL_0071:
					num4 = 5;
					continue;
					IL_007A:
					if (num5 >= 7)
					{
						num4 = 9;
						continue;
					}
					num4 = 4;
					continue;
					IL_008A:
					num5++;
					num4 = 1;
					continue;
					IL_00BF:
					num4 = 7;
				}
			}
			return num;
		}
		}
	}

	// Token: 0x06002873 RID: 10355 RVA: 0x00284F4C File Offset: 0x00283F4C
	private static ushort ᜀ(string A_0)
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			int num = 3;
			ushort num4;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_00C6;
				case 1:
					goto IL_00E2;
				case 2:
				{
					int num2;
					int length;
					if (num2 >= length)
					{
						num = 1;
						continue;
					}
					bool[] array = sprᥬ.ᜀ(A_0[num2]);
					array = sprᥬ.ᜀ(array, num2 + 1);
					ushort num3 = sprᥬ.ᜀ(array);
					num4 ^= num3;
					num2++;
					num = 4;
					continue;
				}
				case 4:
					goto IL_00C6;
				case 5:
					return 0;
				}
				if (A_0 != null)
				{
					num4 = 0;
					int num2 = 0;
					int length = A_0.Length;
					num = 0;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return 0;
				default:
					if (false)
					{
					}
					num = 5;
					continue;
				}
				IL_00C6:
				num = 2;
			}
			return 0;
			IL_00E2:
			return (ushort)((long)((int)num4 ^ A_0.Length) ^ 52811L);
		}
		}
	}

	// Token: 0x06002874 RID: 10356 RVA: 0x00285050 File Offset: 0x00284050
	private static bool[] ᜁ(char A_0)
	{
		switch (0)
		{
		default:
		{
			bool[] array;
			for (;;)
			{
				ushort num = 1;
				array = new bool[7];
				ushort num2 = Convert.ToUInt16(A_0);
				int num3 = 10;
				for (;;)
				{
					bool flag;
					bool flag2;
					int num4;
					switch (num3)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_006E;
						default:
							goto IL_00DD;
						}
						break;
					case 1:
						goto IL_00A0;
					case 2:
						flag = false;
						goto IL_011F;
					case 3:
						goto IL_00A0;
					case 4:
						if (flag2)
						{
							num3 = 6;
							continue;
						}
						goto IL_0070;
					case 5:
						flag = true;
						goto IL_011F;
					case 6:
						num2 = (ushort)(num2 >> 8);
						num3 = 8;
						continue;
					case 7:
						if (num4 >= 7)
						{
							num3 = 0;
							continue;
						}
						array[num4] = (num2 & num) == num;
						num = (ushort)(num << 1);
						num4++;
						if (true)
						{
						}
						num3 = 3;
						continue;
					case 8:
						goto IL_0070;
					case 9:
						goto IL_006E;
					case 10:
						if ((num2 & 255) != 0)
						{
							num3 = 9;
							continue;
						}
						num3 = 5;
						continue;
					}
					break;
					IL_006E:
					num3 = 2;
					continue;
					IL_0070:
					num4 = 0;
					num3 = 1;
					continue;
					IL_00A0:
					num3 = 7;
					continue;
					IL_011F:
					flag2 = flag;
					num3 = 4;
				}
			}
			IL_00DD:
			if (false)
			{
			}
			return array;
		}
		}
	}

	// Token: 0x06002875 RID: 10357 RVA: 0x002851A4 File Offset: 0x002841A4
	private static bool[] ᜀ(char A_0)
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_009F:
			goto IL_006B;
		default:
			if (false)
			{
			}
			switch (0)
			{
			default:
				goto IL_0043;
			}
			break;
		}
		int num;
		int num2;
		bool[] array;
		ushort num3;
		ushort num4;
		for (;;)
		{
			IL_002C:
			switch (num)
			{
			case 0:
				if (num2 >= 15)
				{
					num = 2;
					continue;
				}
				array[num2] = (num3 & num4) == num4;
				num4 = (ushort)(num4 << 1);
				num2++;
				num = 3;
				continue;
			case 1:
				goto IL_0069;
			case 2:
				goto IL_0082;
			case 3:
				goto IL_009F;
			}
			goto IL_0043;
		}
		IL_0069:
		goto IL_006B;
		IL_0082:
		if (true)
		{
		}
		return array;
		IL_0043:
		array = new bool[15];
		num3 = Convert.ToUInt16(A_0);
		num4 = 1;
		num2 = 0;
		num = 1;
		goto IL_002C;
		IL_006B:
		num = 0;
		goto IL_002C;
	}

	// Token: 0x06002876 RID: 10358 RVA: 0x0028525C File Offset: 0x0028425C
	private static ushort ᜀ(bool[] A_0)
	{
		int num = 17;
		switch (0)
		{
		default:
		{
			int num2 = 2;
			for (;;)
			{
				ushort num3;
				int num4;
				ushort num6;
				switch (num2)
				{
				case 0:
					return num3;
				case 1:
				{
					int num5;
					if (num4 >= num5)
					{
						num2 = 0;
						continue;
					}
					num2 = 5;
					continue;
				}
				case 3:
					goto IL_0063;
				case 4:
					goto IL_00AD;
				case 5:
					if (A_0[num4])
					{
						num2 = 3;
						continue;
					}
					goto IL_00E2;
				case 6:
					goto IL_00A8;
				case 7:
				{
					if (A_0.Length > 16)
					{
						num2 = 6;
						continue;
					}
					num3 = 0;
					num6 = 1;
					num4 = 0;
					int num5 = A_0.Length;
					num2 = 10;
					continue;
				}
				case 8:
					goto IL_0061;
				case 9:
					goto IL_00E2;
				case 10:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0063;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						goto IL_00AD;
					}
					break;
				}
				if (A_0 == null)
				{
					num2 = 8;
					continue;
				}
				num2 = 7;
				continue;
				IL_0063:
				num3 += num6;
				num2 = 9;
				continue;
				IL_00AD:
				num2 = 1;
				continue;
				IL_00E2:
				num6 = (ushort)(num6 << 1);
				num4++;
				num2 = 4;
			}
			IL_0061:
			throw new ArgumentNullException(ClipboardData.b("ᕶၸ\u0f7a\u0e7c", num));
			IL_00A8:
			throw new ArgumentOutOfRangeException(ClipboardData.b("⍶ᅸṺ\u0f7c\u1a7eꆀ\ue082\ue484\ue986꺈ﾊ권\ued8e\uf490뎒\uf894\uf896\ueb98ﺚ붜\ueb9e즠슢쮤螦風鶪趬춮\ud8b0잲운", num));
		}
		}
	}

	// Token: 0x06002877 RID: 10359 RVA: 0x002853C0 File Offset: 0x002843C0
	private static bool[] ᜀ(bool[] A_0, int A_1)
	{
		int num = 11;
		switch (0)
		{
		default:
		{
			int num2 = 0;
			bool[] array;
			for (;;)
			{
				switch (num2)
				{
				case 1:
					goto IL_005D;
				case 2:
					goto IL_014F;
				case 3:
				{
					if (A_1 < 0)
					{
						num2 = 2;
						continue;
					}
					array = new bool[A_0.Length];
					int num3 = 0;
					int num4 = A_0.Length;
					if (true)
					{
					}
					num2 = 4;
					continue;
				}
				case 4:
					goto IL_00B7;
				case 5:
					if (A_0.Length == 0)
					{
						num2 = 6;
						continue;
					}
					num2 = 3;
					continue;
				case 6:
					return A_0;
				case 7:
					goto IL_00B7;
				case 8:
					goto IL_00D3;
				case 9:
				{
					int num3;
					int num4;
					if (num3 >= num4)
					{
						num2 = 8;
						continue;
					}
					int num5 = (num3 + A_1) % num4;
					array[num5] = A_0[num3];
					num3++;
					num2 = 7;
					continue;
				}
				}
				if (A_0 == null)
				{
					num2 = 1;
					continue;
				}
				num2 = 5;
				continue;
				IL_00B7:
				num2 = 9;
			}
			IL_005D:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				return array;
			default:
				if (false)
				{
				}
				throw new ArgumentNullException(ClipboardData.b("፰\u1a72ŴѶ", num));
			}
			return A_0;
			IL_00D3:
			return array;
			IL_014F:
			throw new ArgumentOutOfRangeException(ClipboardData.b("ተᱲt\u1976൸孺ṼṾ\uef80ꒂ\uf184Ꞇ\ueb88\uee8a권\ue38e\uf490\ue092\ue694랖\ued98\uf39aﲜ\uf19e膠\ud9a2삤햦욨", num));
		}
		}
	}

	// Token: 0x06002878 RID: 10360 RVA: 0x00285524 File Offset: 0x00284524
	public static int ᜀ(int A_0, int A_1)
	{
		int num = 5;
		if (A_1 != 0)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
			{
				if (true)
				{
				}
				if (false)
				{
				}
				int num2 = A_0 % A_1;
				return A_0 - num2 + A_1;
			}
			}
		}
		throw new ArgumentOutOfRangeException(ClipboardData.b("ཪ\u086c\u086eͰᙲ\u1074坶\u1a78\u1a7a፼塾\uf580ꎂ\ue784\ue286ꦈ뮊", num));
	}

	// Token: 0x06002879 RID: 10361 RVA: 0x0028558C File Offset: 0x0028458C
	// Note: this type is marked as 'beforefieldinit'.
	static sprᥬ()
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
		sprᥬ.ᜆ = new ushort[]
		{
			57840, 7439, 52380, 33984, 4364, 3600, 61902, 12606, 6258, 57657,
			54287, 34041, 10252, 43370, 20163
		};
		sprᥬ.ᜇ = new ushort[,]
		{
			{
				44796, 31585, 17763, 885, 55369, 28485, 60195, 18387, 47201, 17824,
				43601, 30388, 14128, 13105, 4129
			},
			{
				19929, 63170, 35526, 1770, 41139, 56970, 50791, 36774, 24803, 35648,
				17539, 60776, 28256, 26210, 8258
			},
			{
				39858, 64933, 1453, 3540, 20807, 44341, 40175, 3949, 49606, 1697,
				35078, 51953, 56512, 52420, 16516
			},
			{
				10053, 60267, 2906, 7080, 41614, 19019, 10751, 7898, 37805, 3394,
				557, 34243, 43425, 35241, 33032
			},
			{
				20106, 50935, 5812, 14160, 21821, 38038, 21502, 15796, 14203, 6788,
				1114, 7079, 17251, 883, 4657
			},
			{
				40212, 40399, 11624, 28320, 43642, 14605, 43004, 31592, 28406, 13576,
				2228, 14158, 34502, 1766, 9314
			},
			{
				10761, 11199, 23248, 56640, 17621, 29210, 24537, 63184, 56812, 27152,
				4456, 28316, 7597, 3532, 18628
			}
		};
	}

	// Token: 0x04002329 RID: 9001
	private const int ᜀ = 16;

	// Token: 0x0400232A RID: 9002
	private const int ᜁ = 64;

	// Token: 0x0400232B RID: 9003
	private const int ᜂ = 512;

	// Token: 0x0400232C RID: 9004
	private const int ᜃ = 0;

	// Token: 0x0400232D RID: 9005
	private const int ᜄ = 256;

	// Token: 0x0400232E RID: 9006
	private const uint ᜅ = 52811U;

	// Token: 0x0400232F RID: 9007
	private static readonly ushort[] ᜆ;

	// Token: 0x04002330 RID: 9008
	private static readonly ushort[,] ᜇ;

	// Token: 0x04002331 RID: 9009
	private byte[] ᜈ = new byte[16];

	// Token: 0x04002332 RID: 9010
	private byte[] ᜉ = new byte[64];

	// Token: 0x04002333 RID: 9011
	private byte[] ᜊ = new byte[16];

	// Token: 0x04002334 RID: 9012
	private byte[] ᜋ = new byte[64];

	// Token: 0x04002335 RID: 9013
	private spr\u180F ᜌ = new spr\u180F();

	// Token: 0x04002336 RID: 9014
	private sprᾱ ᜍ;

	// Token: 0x04002337 RID: 9015
	private MemoryStream ᜎ;

	// Token: 0x04002338 RID: 9016
	private MemoryStream ᜏ;

	// Token: 0x04002339 RID: 9017
	private MemoryStream ᜐ;

	// Token: 0x0400233A RID: 9018
	private bool ᜑ;

	// Token: 0x0400233B RID: 9019
	private spr\u222B \u1712;
}
