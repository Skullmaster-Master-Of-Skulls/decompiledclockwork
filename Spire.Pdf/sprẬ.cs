using System;
using System.IO;
using Spire.Pdf.Actions;

// Token: 0x02000752 RID: 1874
internal class sprẬ : IDisposable
{
	// Token: 0x06003895 RID: 14485 RVA: 0x002DE000 File Offset: 0x002DD000
	public sprẬ()
	{
		this.ᜂ = new MemoryStream();
	}

	// Token: 0x06003896 RID: 14486 RVA: 0x002DE020 File Offset: 0x002DD020
	public sprẬ(byte[] A_0)
	{
		int num = 12;
		base..ctor();
		if (A_0 == null)
		{
			throw new ArgumentNullException(PdfNamedAction.b("\ue889曆\ue88d\uf68f\uf791\ue693", num));
		}
		this.ᜂ = new MemoryStream(A_0);
		this.ᜄ = this.ᜀ();
	}

	// Token: 0x06003897 RID: 14487 RVA: 0x002DE070 File Offset: 0x002DD070
	public void ᜃ()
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
		this.ᜀ(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06003898 RID: 14488 RVA: 0x002DE0B8 File Offset: 0x002DD0B8
	protected virtual void ᜀ(bool A_0)
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				num = 7;
				continue;
			case 2:
				if (this.ᜂ != null)
				{
					num = 3;
					continue;
				}
				goto IL_00C0;
			case 3:
				this.ᜂ.Dispose();
				num = 6;
				continue;
			case 4:
				num = 2;
				continue;
			case 5:
				return;
			case 6:
				goto IL_00C0;
			case 7:
				if (A_0)
				{
					num = 4;
					continue;
				}
				goto IL_00C0;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_00CE:
				num = 5;
				continue;
			default:
				if (false)
				{
				}
				if (!this.ᜁ)
				{
					if (true)
					{
					}
					num = 1;
					continue;
				}
				return;
			}
			IL_00C0:
			this.ᜂ = null;
			this.ᜁ = true;
			goto IL_00CE;
		}
	}

	// Token: 0x06003899 RID: 14489 RVA: 0x002DE1A0 File Offset: 0x002DD1A0
	public int ᜄ()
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
		return this.ᜄ;
	}

	// Token: 0x0600389A RID: 14490 RVA: 0x002DE1E4 File Offset: 0x002DD1E4
	public Stream ᜁ()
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
		return this.ᜂ;
	}

	// Token: 0x0600389B RID: 14491 RVA: 0x002DE228 File Offset: 0x002DD228
	public virtual int ᜃ(int A_0)
	{
		int num = 2;
		if (this.ᜂ() + A_0 <= this.ᜀ())
		{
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
				return this.ᜂ(A_0);
			}
		}
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ue27f\ueb81\uf083얅\ue787ﾉ\ue28b揄", num));
	}

	// Token: 0x0600389C RID: 14492 RVA: 0x002DE29C File Offset: 0x002DD29C
	public int ᜀ(int A_0, int A_1)
	{
		int num = 16;
		int num2 = 4;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_00CA;
			case 1:
			{
				if (A_1 > 32)
				{
					num2 = 0;
					continue;
				}
				int num3 = 0;
				num2 = 2;
				continue;
			}
			case 2:
				goto IL_00CC;
			case 3:
			{
				int num3;
				if (num3 >= A_1)
				{
					num2 = 7;
					continue;
				}
				byte b = (byte)(A_0 << 32 - (A_1 - num3) >> 31);
				num2 = 5;
				continue;
			}
			case 5:
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_010A;
				default:
				{
					if (false)
					{
					}
					byte b;
					if (!this.ᜀ(b))
					{
						num2 = 6;
						continue;
					}
					int num3;
					num3++;
					num2 = 8;
					continue;
				}
				}
				break;
			case 6:
			{
				int num3;
				return num3;
			}
			case 7:
				return A_1;
			case 8:
				goto IL_00CC;
			case 9:
				return 0;
			}
			if (A_1 == 0)
			{
				num2 = 9;
				continue;
			}
			num2 = 1;
			continue;
			IL_00CC:
			num2 = 3;
		}
		return 0;
		IL_00CA:
		IL_010A:
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("\uec8d憐\ue691힓秊\ued97\uf499\ue89b", num));
	}

	// Token: 0x0600389D RID: 14493 RVA: 0x002DE3C8 File Offset: 0x002DD3C8
	public void ᜀ(int A_0, SeekOrigin A_1)
	{
		switch (A_1)
		{
		case SeekOrigin.Begin:
			this.ᜁ(A_0);
			return;
		case SeekOrigin.Current:
			if (true)
			{
			}
			this.ᜀ(A_0);
			return;
		case SeekOrigin.End:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				this.ᜁ(this.ᜄ() + A_0);
				return;
			}
			break;
		}
	}

	// Token: 0x0600389E RID: 14494 RVA: 0x002DE438 File Offset: 0x002DD438
	public int ᜂ()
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
		return (int)this.ᜂ.Position * 8 + this.ᜃ;
	}

	// Token: 0x0600389F RID: 14495 RVA: 0x002DE488 File Offset: 0x002DD488
	private int ᜀ()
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
		return (int)this.ᜂ.Length * 8;
	}

	// Token: 0x060038A0 RID: 14496 RVA: 0x002DE4D4 File Offset: 0x002DD4D4
	private int ᜂ(int A_0)
	{
		int num = 5;
		switch (0)
		{
		default:
		{
			int num2 = 15;
			int num3;
			for (;;)
			{
				int num4;
				byte[] array;
				switch (num2)
				{
				case 0:
					if (this.ᜃ != 0)
					{
						num2 = 3;
						continue;
					}
					goto IL_00FB;
				case 1:
					goto IL_019B;
				case 2:
					if (A_0 < 32)
					{
						num2 = 11;
						continue;
					}
					return num3;
				case 3:
					num3 >>= 8 - this.ᜃ;
					this.ᜂ.Seek(-1L, SeekOrigin.Current);
					num2 = 5;
					continue;
				case 4:
					if (num4 != 0)
					{
						num2 = 8;
						continue;
					}
					goto IL_0217;
				case 5:
					goto IL_00FB;
				case 6:
					goto IL_00B8;
				case 7:
					goto IL_01E4;
				case 8:
					num2 = 16;
					continue;
				case 9:
					return 0;
				case 10:
					if (A_0 > 32)
					{
						if (true)
						{
						}
						num2 = 7;
						continue;
					}
					num2 = 17;
					continue;
				case 11:
				{
					int num5 = (1 << A_0) - 1;
					num3 &= num5;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00EA;
					default:
						if (false)
						{
						}
						num2 = 1;
						continue;
					}
					break;
				}
				case 12:
					goto IL_00B8;
				case 13:
					this.ᜃ = (this.ᜃ + A_0) % 8;
					num2 = 0;
					continue;
				case 14:
					num2 = 10;
					continue;
				case 16:
					if (num4 - this.ᜃ >= A_0)
					{
						num2 = 13;
						continue;
					}
					goto IL_0217;
				case 17:
					if (A_0 == 0)
					{
						goto IL_00EA;
					}
					num4 = 0;
					num3 = 0;
					array = new byte[1];
					num2 = 6;
					continue;
				}
				if (A_0 >= 0)
				{
					num2 = 14;
					continue;
				}
				goto IL_011D;
				IL_00B8:
				num2 = 4;
				continue;
				IL_00EA:
				num2 = 9;
				continue;
				IL_00FB:
				num2 = 2;
				continue;
				IL_0217:
				this.ᜂ.Read(array, 0, 1);
				num3 <<= 8;
				num3 += (int)array[0];
				num4 += 8;
				num2 = 12;
			}
			return 0;
			IL_011D:
			throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ue182\uec84\uf386愈좊\ue28c搜ﾐ\ue792", num));
			IL_019B:
			return num3;
			IL_01E4:
			goto IL_011D;
		}
		}
	}

	// Token: 0x060038A1 RID: 14497 RVA: 0x002DE72C File Offset: 0x002DD72C
	private bool ᜀ(byte A_0)
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
			{
				IL_0081:
				byte[] array = new byte[] { (byte)(A_0 << 7) };
				this.ᜂ.Write(array, 0, 1);
				this.ᜂ.Seek(-1L, SeekOrigin.Current);
				num = 2;
				break;
			}
			default:
				if (false)
				{
				}
				num = 0;
				break;
			}
			for (;;)
			{
				int num2;
				switch (num)
				{
				case 1:
					this.ᜄ = num2;
					num = 3;
					continue;
				case 2:
					goto IL_0086;
				case 3:
					return true;
				case 4:
					if (num2 > this.ᜄ)
					{
						num = 1;
						continue;
					}
					return true;
				case 5:
					goto IL_0081;
				case 6:
					goto IL_0086;
				}
				if (this.ᜂ.Position == this.ᜂ.Length)
				{
					num = 5;
					continue;
				}
				byte[] array2 = new byte[1];
				byte[] array3 = array2;
				this.ᜂ.Read(array3, 0, 1);
				this.ᜂ.Seek(-1L, SeekOrigin.Current);
				int num3 = (8 - this.ᜃ - 1) % 8;
				byte b = (byte)(A_0 << num3);
				byte[] array4 = array3;
				int num4 = 0;
				array4[num4] |= b;
				this.ᜂ.Write(array3, 0, 1);
				this.ᜂ.Seek(-1L, SeekOrigin.Current);
				num = 6;
				continue;
				IL_0086:
				this.ᜀ(1, SeekOrigin.Current);
				num2 = this.ᜂ();
				num = 4;
			}
			return true;
		}
		}
	}

	// Token: 0x060038A2 RID: 14498 RVA: 0x002DE8D8 File Offset: 0x002DD8D8
	private void ᜁ(int A_0)
	{
		int num = 18;
		if (A_0 < 0)
		{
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
					goto IL_002D;
				}
			}
			IL_002D:
			if (false)
			{
			}
			throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ue08f\ufd91\ue793", num));
		}
		int num2 = A_0 / 8;
		this.ᜂ.Seek((long)num2, SeekOrigin.Begin);
		int num3 = A_0 - num2 * 8;
		this.ᜃ = num3;
	}

	// Token: 0x060038A3 RID: 14499 RVA: 0x002DE958 File Offset: 0x002DD958
	private void ᜀ(int A_0)
	{
		int num = 1;
		int num2;
		for (;;)
		{
			num2 = this.ᜂ() + A_0;
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_00A0;
			default:
			{
				if (false)
				{
				}
				int num3 = 3;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						if (num2 > this.ᜀ())
						{
							num3 = 2;
							continue;
						}
						goto IL_00A0;
					case 1:
						num3 = 0;
						continue;
					case 2:
						goto IL_009E;
					case 3:
						if (num2 >= 0)
						{
							num3 = 1;
							continue;
						}
						goto IL_006E;
					}
					break;
				}
				break;
			}
			}
		}
		IL_006E:
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("\u0f7e\uee80\uf082", num));
		IL_009E:
		goto IL_006E;
		IL_00A0:
		this.ᜁ(num2);
	}

	// Token: 0x04002A6F RID: 10863
	private const int ᜀ = 8;

	// Token: 0x04002A70 RID: 10864
	private bool ᜁ;

	// Token: 0x04002A71 RID: 10865
	private Stream ᜂ;

	// Token: 0x04002A72 RID: 10866
	private int ᜃ;

	// Token: 0x04002A73 RID: 10867
	private int ᜄ;
}
