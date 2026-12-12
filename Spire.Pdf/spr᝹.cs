using System;
using System.IO;
using System.Text;
using Spire.Pdf;
using Spire.Pdf.Actions;

// Token: 0x02000624 RID: 1572
internal class spr\u1779 : spr\u1718
{
	// Token: 0x06002D1E RID: 11550 RVA: 0x0022B690 File Offset: 0x0022A690
	public spr\u1779()
	{
		this.ᜎ = new int[] { 511, 1023, 2047, 4095 };
	}

	// Token: 0x06002D1F RID: 11551 RVA: 0x0022B6BC File Offset: 0x0022A6BC
	public CompressionType ᜃ()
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
		return CompressionType.LZW;
	}

	// Token: 0x06002D20 RID: 11552 RVA: 0x0022B6F8 File Offset: 0x0022A6F8
	public void ᜀ(byte[] A_0, Stream A_1)
	{
		int num = 14;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_017C:
			num2 = 4;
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
			case 1:
				return;
			case 2:
				goto IL_0083;
			case 3:
			{
				int num3;
				if (num3 == 257)
				{
					num2 = 1;
					continue;
				}
				this.ᜁ(this.ᜆ[num3]);
				int num4 = num3;
				num2 = 13;
				continue;
			}
			case 4:
			{
				this.ᜁ();
				int num3 = this.ᜀ();
				num2 = 3;
				continue;
			}
			case 5:
				goto IL_0139;
			case 6:
			{
				int num3;
				if (num3 < this.ᜉ)
				{
					num2 = 9;
					continue;
				}
				int num4;
				byte[] array = this.ᜆ[num4];
				array = this.ᜀ(array, array[0]);
				this.ᜁ(array);
				this.ᜀ(array);
				num4 = num3;
				num2 = 15;
				continue;
			}
			case 7:
				return;
			case 8:
			{
				if (A_0 == null)
				{
					num2 = 11;
					continue;
				}
				this.ᜇ = A_0;
				this.ᜈ = A_1;
				this.ᜋ = 0;
				this.ᜌ = 0;
				this.ᜍ = 0;
				this.ᜊ = 9;
				int num3 = 0;
				int num4 = 0;
				num2 = 5;
				continue;
			}
			case 9:
			{
				int num3;
				byte[] array = this.ᜆ[num3];
				this.ᜁ(array);
				int num4;
				this.ᜁ(this.ᜆ[num4], array[0]);
				num4 = num3;
				num2 = 12;
				continue;
			}
			case 10:
			{
				int num3;
				if (num3 == 256)
				{
					goto IL_017C;
				}
				num2 = 6;
				continue;
			}
			case 11:
				goto IL_011A;
			case 12:
				goto IL_0139;
			case 13:
				goto IL_0139;
			case 14:
			{
				int num3;
				if ((num3 = this.ᜀ()) == 257)
				{
					num2 = 7;
					continue;
				}
				num2 = 10;
				continue;
			}
			case 15:
				goto IL_0139;
			}
			if (A_1 == null)
			{
				num2 = 2;
				continue;
			}
			num2 = 8;
			continue;
			IL_0139:
			num2 = 14;
		}
		IL_0083:
		throw new ArgumentNullException(PdfNamedAction.b("\ue38bﮍ\ue48f\ue291\ue193\ue295\udc97ﮙ\ue89bﾝ", num));
		IL_011A:
		if (true)
		{
		}
		throw new ArgumentNullException(PdfNamedAction.b("\ue58b\ue08d\ue08f\ue791\ue093튕聯\uee99ﶛ", num));
	}

	// Token: 0x06002D21 RID: 11553 RVA: 0x0022B948 File Offset: 0x0022A948
	public string ᜂ()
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
		return null;
	}

	// Token: 0x06002D22 RID: 11554 RVA: 0x0022B984 File Offset: 0x0022A984
	public byte[] ᜂ(byte[] A_0)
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
		return null;
	}

	// Token: 0x06002D23 RID: 11555 RVA: 0x0022B9C0 File Offset: 0x0022A9C0
	public byte[] ᜀ(string A_0)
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
		return null;
	}

	// Token: 0x06002D24 RID: 11556 RVA: 0x0022B9FC File Offset: 0x0022A9FC
	public Stream ᜀ(Stream A_0)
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
		return null;
	}

	// Token: 0x06002D25 RID: 11557 RVA: 0x0022BA38 File Offset: 0x0022AA38
	public byte[] ᜁ(string A_0)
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
		byte[] bytes = Encoding.UTF8.GetBytes(A_0);
		MemoryStream memoryStream = new MemoryStream();
		this.ᜀ(bytes, memoryStream);
		byte[] array = new byte[memoryStream.Length];
		memoryStream.Position = 0L;
		memoryStream.Read(array, 0, (int)memoryStream.Length - 1);
		return array;
	}

	// Token: 0x06002D26 RID: 11558 RVA: 0x0022BAB8 File Offset: 0x0022AAB8
	public byte[] ᜃ(byte[] A_0)
	{
		byte[] array;
		for (;;)
		{
			MemoryStream memoryStream = new MemoryStream();
			this.ᜀ(A_0, memoryStream);
			array = new byte[memoryStream.Length];
			memoryStream.Position = 0L;
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return array;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0093;
					default:
						if (false)
						{
						}
						if (memoryStream.Length > 0L)
						{
							if (true)
							{
							}
							num = 2;
							continue;
						}
						return array;
					}
					break;
				case 2:
					memoryStream.Read(array, 0, (int)memoryStream.Length - 1);
					goto IL_0093;
				}
				break;
				IL_0093:
				num = 0;
			}
		}
		return array;
	}

	// Token: 0x06002D27 RID: 11559 RVA: 0x0022BB68 File Offset: 0x0022AB68
	public Stream ᜁ(Stream A_0)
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
		MemoryStream memoryStream = new MemoryStream();
		byte[] array = new byte[A_0.Length];
		A_0.Position = 0L;
		A_0.Read(array, 0, (int)A_0.Length - 1);
		this.ᜀ(array, memoryStream);
		return memoryStream;
	}

	// Token: 0x06002D28 RID: 11560 RVA: 0x0022BBDC File Offset: 0x0022ABDC
	private void ᜁ()
	{
		for (;;)
		{
			this.ᜆ = new byte[8192][];
			int num = 0;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0068;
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
						goto IL_0050;
					}
					break;
				case 2:
					if (num >= 256)
					{
						num2 = 0;
						continue;
					}
					if (true)
					{
					}
					this.ᜆ[num] = new byte[1];
					this.ᜆ[num][0] = (byte)num;
					num++;
					num2 = 3;
					continue;
				case 3:
					goto IL_0050;
				}
				break;
				IL_0050:
				num2 = 2;
			}
		}
		IL_0068:
		this.ᜉ = 258;
		this.ᜊ = 9;
	}

	// Token: 0x06002D29 RID: 11561 RVA: 0x0022BCA4 File Offset: 0x0022ACA4
	private void ᜁ(byte[] A_0)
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
		this.ᜈ.Write(A_0, 0, A_0.Length);
	}

	// Token: 0x06002D2A RID: 11562 RVA: 0x0022BCF0 File Offset: 0x0022ACF0
	private void ᜁ(byte[] A_0, byte A_1)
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
		int num = A_0.Length;
		byte[] array = new byte[num + 1];
		Array.Copy(A_0, 0, array, 0, num);
		array[num] = A_1;
		this.ᜀ(array);
	}

	// Token: 0x06002D2B RID: 11563 RVA: 0x0022BD50 File Offset: 0x0022AD50
	private void ᜀ(byte[] A_0)
	{
		for (;;)
		{
			this.ᜆ[this.ᜉ++] = A_0;
			int num = 1;
			for (;;)
			{
				IL_0002:
				switch (num)
				{
				case 0:
					this.ᜊ = 12;
					num = 4;
					continue;
				case 1:
					if (this.ᜉ == 511)
					{
						num = 2;
						continue;
					}
					num = 3;
					continue;
				case 2:
					goto IL_005D;
				case 3:
					if (this.ᜉ == 1023)
					{
						num = 6;
						continue;
					}
					num = 5;
					continue;
				case 4:
					goto IL_00D4;
				case 5:
					while (this.ᜉ == 2047)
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
							num = 0;
							goto IL_0002;
						}
					}
					return;
				case 6:
					goto IL_00FC;
				}
				break;
			}
		}
		IL_005D:
		if (true)
		{
		}
		this.ᜊ = 10;
		return;
		IL_00D4:
		return;
		IL_00FC:
		this.ᜊ = 11;
	}

	// Token: 0x06002D2C RID: 11564 RVA: 0x0022BE5C File Offset: 0x0022AE5C
	private byte[] ᜀ(byte[] A_0, byte A_1)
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
		int num = A_0.Length;
		byte[] array = new byte[num + 1];
		Array.Copy(A_0, 0, array, 0, num);
		array[num] = A_1;
		return array;
	}

	// Token: 0x06002D2D RID: 11565 RVA: 0x0022BEB4 File Offset: 0x0022AEB4
	private int ᜀ()
	{
		for (;;)
		{
			this.ᜌ = (this.ᜌ << 8) | (int)this.ᜇ[this.ᜋ++];
			this.ᜍ += 8;
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_00D7;
				case 1:
					for (;;)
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
							goto IL_0091;
						}
					}
					IL_0091:
					if (false)
					{
					}
					this.ᜌ = (this.ᜌ << 8) | (int)this.ᜇ[this.ᜋ++];
					this.ᜍ += 8;
					num = 0;
					continue;
				case 2:
					if (this.ᜍ < this.ᜊ)
					{
						num = 1;
						continue;
					}
					goto IL_00D9;
				}
				break;
			}
		}
		IL_00D7:
		IL_00D9:
		int num2 = (this.ᜌ >> this.ᜍ - this.ᜊ) & this.ᜎ[this.ᜊ - 9];
		this.ᜍ -= this.ᜊ;
		return num2;
	}

	// Token: 0x04002395 RID: 9109
	private const int ᜀ = 257;

	// Token: 0x04002396 RID: 9110
	private const int ᜁ = 256;

	// Token: 0x04002397 RID: 9111
	private const int ᜂ = 258;

	// Token: 0x04002398 RID: 9112
	private const int ᜃ = 511;

	// Token: 0x04002399 RID: 9113
	private const int ᜄ = 1023;

	// Token: 0x0400239A RID: 9114
	private const int ᜅ = 2047;

	// Token: 0x0400239B RID: 9115
	private byte[][] ᜆ;

	// Token: 0x0400239C RID: 9116
	private byte[] ᜇ;

	// Token: 0x0400239D RID: 9117
	private Stream ᜈ;

	// Token: 0x0400239E RID: 9118
	private int ᜉ;

	// Token: 0x0400239F RID: 9119
	private int ᜊ;

	// Token: 0x040023A0 RID: 9120
	private int ᜋ;

	// Token: 0x040023A1 RID: 9121
	private int ᜌ;

	// Token: 0x040023A2 RID: 9122
	private int ᜍ;

	// Token: 0x040023A3 RID: 9123
	private int[] ᜎ;
}
