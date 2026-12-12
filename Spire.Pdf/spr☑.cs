using System;
using System.IO;
using System.Text;
using Spire.Pdf.Actions;

// Token: 0x02000BCA RID: 3018
internal class spr\u2611
{
	// Token: 0x06005EA6 RID: 24230 RVA: 0x004B3978 File Offset: 0x004B2978
	public spr\u2611(Stream A_0)
	{
		this.ᜉ();
		this.ᜉ = A_0;
		this.ᜊ = A_0.Position;
		this.ᜂ();
		this.ᜀ();
	}

	// Token: 0x06005EA7 RID: 24231 RVA: 0x004B39CC File Offset: 0x004B29CC
	private int ᜄ()
	{
		if (this.ᜎ != -1)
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
					goto IL_0029;
				}
			}
			IL_0029:
			if (false)
			{
			}
			return spr\u2611.ᜆ[this.ᜎ];
		}
		return this.ᜋ;
	}

	// Token: 0x06005EA8 RID: 24232 RVA: 0x004B3A28 File Offset: 0x004B2A28
	public void ᜊ()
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
		this.ᜉ.Position = this.ᜊ + (long)this.\u1714;
	}

	// Token: 0x06005EA9 RID: 24233 RVA: 0x004B3A7C File Offset: 0x004B2A7C
	private void ᜃ()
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
		this.ᜉ.Position = this.ᜊ;
		this.\u1712 = null;
		this.\u1713 = 0;
		this.ᜐ = true;
		this.ᜉ();
	}

	// Token: 0x06005EAA RID: 24234 RVA: 0x004B3AE4 File Offset: 0x004B2AE4
	private bool ᜂ()
	{
		int num2;
		for (;;)
		{
			IL_0000:
			if (true)
			{
			}
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return false;
				case 2:
					goto IL_006D;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0000;
				default:
					if (false)
					{
					}
					if (this.ᜅ())
					{
						num = 0;
					}
					else
					{
						num2 = this.ᜍ;
						num = 2;
					}
					break;
				}
			}
		}
		return false;
		IL_006D:
		this.ᜏ = new byte[(this.ᜏ.Length == 0) ? 512 : (this.ᜏ.Length * 4)];
		this.ᜁ();
		return this.ᜍ > num2;
	}

	// Token: 0x06005EAB RID: 24235 RVA: 0x004B3B98 File Offset: 0x004B2B98
	private void ᜁ()
	{
		for (;;)
		{
			this.ᜉ.Position = this.ᜊ;
			this.ᜍ = 0;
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
						goto IL_004C;
					default:
						if (false)
						{
						}
						goto IL_003A;
					}
					break;
				case 1:
					return;
				case 2:
					goto IL_003A;
				case 3:
					goto IL_004C;
				}
				break;
				IL_003A:
				num = 3;
				continue;
				IL_004C:
				int num2;
				if ((num2 = this.ᜉ.Read(this.ᜏ, this.ᜍ, this.ᜏ.Length - this.ᜍ)) <= 0)
				{
					num = 1;
				}
				else
				{
					this.ᜍ += num2;
					if (true)
					{
					}
					num = 0;
				}
			}
		}
	}

	// Token: 0x06005EAC RID: 24236 RVA: 0x004B3C68 File Offset: 0x004B2C68
	private void ᜀ()
	{
		int num = 8;
		for (;;)
		{
			int num2;
			switch (num)
			{
			case 0:
				this.ᜋ--;
				num = 9;
				continue;
			case 1:
				goto IL_016D;
			case 2:
				num = 7;
				continue;
			case 3:
				if (true)
				{
				}
				if (num2 != this.ᜌ)
				{
					num = 0;
					continue;
				}
				goto IL_0111;
			case 4:
				goto IL_014C;
			case 5:
				return;
			case 6:
				goto IL_016D;
			case 7:
			{
				byte[] array;
				if (array[num2] != this.ᜏ[num2])
				{
					num = 10;
					continue;
				}
				num2++;
				num = 6;
				continue;
			}
			case 9:
				goto IL_014C;
			case 10:
				goto IL_00A5;
			case 11:
				goto IL_0178;
			case 12:
				goto IL_011C;
			case 13:
			{
				if (this.ᜋ < 0)
				{
					num = 14;
					continue;
				}
				byte[] array = spr\u2611.ᜄ[this.ᜋ];
				this.ᜌ = array.Length;
				num2 = 0;
				num = 1;
				continue;
			}
			case 14:
				goto IL_0111;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0178:
				if (num2 < this.ᜌ)
				{
					num = 2;
					continue;
				}
				break;
			default:
				if (false)
				{
				}
				if (this.ᜍ < spr\u1934.ᜌ.Length)
				{
					num = 5;
					continue;
				}
				this.ᜋ = spr\u2611.ᜄ.Length - 1;
				num = 4;
				continue;
			}
			IL_00A5:
			num = 3;
			continue;
			IL_0111:
			num = 12;
			continue;
			IL_014C:
			num = 13;
			continue;
			IL_016D:
			num = 11;
		}
		return;
		IL_011C:
		this.\u1714 = ((this.ᜋ == spr\u2611.ᜈ) ? this.ᜌ : 0);
	}

	// Token: 0x06005EAD RID: 24237 RVA: 0x004B3E40 File Offset: 0x004B2E40
	public bool ᜁ(string A_0)
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				return true;
			case 2:
				return false;
			case 3:
			{
				int num2;
				if ((char)this.ᜏ[num2] != A_0[num2])
				{
					num = 6;
					continue;
				}
				num2++;
				goto IL_007A;
			}
			case 4:
				goto IL_00AC;
			case 5:
				goto IL_00AC;
			case 6:
				return false;
			case 7:
			{
				int num2;
				if (num2 >= A_0.Length)
				{
					num = 1;
					continue;
				}
				num = 3;
				continue;
			}
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_007A:
				num = 4;
				continue;
			default:
			{
				if (false)
				{
				}
				if (this.ᜍ < A_0.Length)
				{
					if (true)
					{
					}
					num = 2;
					continue;
				}
				int num2 = 0;
				num = 5;
				continue;
			}
			}
			IL_00AC:
			num = 7;
		}
		return false;
	}

	// Token: 0x06005EAE RID: 24238 RVA: 0x004B3F2C File Offset: 0x004B2F2C
	public spr\u232B ᜑ()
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
		this.ᜃ();
		return new spr\u232B(this.ᜉ);
	}

	// Token: 0x06005EAF RID: 24239 RVA: 0x004B3F78 File Offset: 0x004B2F78
	public sprḹ ᜆ()
	{
		int num = 16;
		for (;;)
		{
			this.ᜃ();
			if (!this.ᜁ(PdfNamedAction.b("\ude8d\udb8f", num)))
			{
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				}
				break;
			}
			goto IL_0057;
		}
		if (false)
		{
		}
		return null;
		IL_0057:
		return new sprḹ(this.ᜉ);
	}

	// Token: 0x06005EB0 RID: 24240 RVA: 0x004B3FE8 File Offset: 0x004B2FE8
	public bool ᜎ()
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (this.ᜂ())
				{
					num = 6;
					continue;
				}
				goto IL_0117;
			case 2:
				return false;
			case 3:
				if (this.\u1713 < this.\u1712.Length)
				{
					num = 5;
					continue;
				}
				num = 7;
				continue;
			case 4:
				num = 0;
				continue;
			case 5:
				goto IL_00E7;
			case 6:
				this.\u1712 = this.ᜐ().GetString(this.ᜏ, this.ᜌ, this.ᜍ - this.ᜌ);
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return false;
				default:
					if (false)
					{
					}
					num = 8;
					continue;
				}
				break;
			case 7:
				if (!this.ᜅ())
				{
					num = 4;
					continue;
				}
				goto IL_0117;
			case 8:
				goto IL_00BC;
			}
			if (this.ᜑ <= 0)
			{
				num = 2;
			}
			else
			{
				num = 3;
			}
		}
		return false;
		IL_00BC:
		goto IL_0117;
		IL_00E7:
		if (true)
		{
		}
		return true;
		IL_0117:
		return this.\u1713 < this.\u1712.Length;
	}

	// Token: 0x06005EB1 RID: 24241 RVA: 0x004B412C File Offset: 0x004B312C
	public bool ᜅ()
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
		return this.ᜍ != this.ᜏ.Length;
	}

	// Token: 0x06005EB2 RID: 24242 RVA: 0x004B417C File Offset: 0x004B317C
	public Encoding ᜐ()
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
		return spr\u2611.ᜅ[this.ᜄ()];
	}

	// Token: 0x06005EB3 RID: 24243 RVA: 0x004B41C4 File Offset: 0x004B31C4
	public void \u1712()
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
		this.ᜃ();
		this.ᜎ = 0;
		this.\u1712 = this.ᜐ().GetString(this.ᜏ, this.ᜌ, this.ᜍ - this.ᜌ);
	}

	// Token: 0x06005EB4 RID: 24244 RVA: 0x004B4238 File Offset: 0x004B3238
	public void ᜌ()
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
		this.ᜃ();
		this.ᜎ = -1;
		this.\u1712 = this.ᜐ().GetString(this.ᜏ, this.ᜌ, this.ᜍ - this.ᜌ);
	}

	// Token: 0x06005EB5 RID: 24245 RVA: 0x004B42AC File Offset: 0x004B32AC
	public bool ᜈ()
	{
		for (;;)
		{
			this.ᜃ();
			this.ᜎ++;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				return false;
			default:
			{
				if (false)
				{
				}
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (spr\u2611.ᜆ[this.ᜎ] == this.ᜋ)
						{
							num = 6;
							continue;
						}
						goto IL_0075;
					case 1:
						return false;
					case 2:
						if (this.ᜎ == spr\u2611.ᜆ.Length)
						{
							num = 1;
							continue;
						}
						goto IL_00F9;
					case 3:
						if (this.ᜎ == spr\u2611.ᜆ.Length)
						{
							num = 5;
							continue;
						}
						num = 0;
						continue;
					case 4:
						goto IL_0075;
					case 5:
						return false;
					case 6:
						this.ᜎ++;
						num = 4;
						continue;
					}
					break;
					IL_0075:
					if (true)
					{
					}
					num = 2;
				}
				break;
			}
			}
		}
		return false;
		IL_00F9:
		this.\u1712 = this.ᜐ().GetString(this.ᜏ, this.ᜌ, this.ᜍ - this.ᜌ);
		return true;
	}

	// Token: 0x06005EB6 RID: 24246 RVA: 0x004B43E0 File Offset: 0x004B33E0
	public void ᜉ()
	{
		if (true)
		{
		}
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				return;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return;
				default:
					if (false)
					{
					}
					this.ᜑ = 512;
					num = 1;
					continue;
				}
				break;
			}
			if (!this.ᜐ)
			{
				break;
			}
			num = 2;
		}
	}

	// Token: 0x06005EB7 RID: 24247 RVA: 0x004B4460 File Offset: 0x004B3460
	public bool ᜀ(string A_0)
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
		return this.\u1712.IndexOf(A_0, 0, Math.Min(this.\u1712.Length, 512)) != -1;
	}

	// Token: 0x06005EB8 RID: 24248 RVA: 0x004B44C4 File Offset: 0x004B34C4
	public void ᜏ()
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
		this.ᜐ = false;
	}

	// Token: 0x06005EB9 RID: 24249 RVA: 0x004B4508 File Offset: 0x004B3508
	public char ᜇ()
	{
		while (!this.ᜎ())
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
				return '\0';
			}
		}
		if (true)
		{
		}
		this.ᜑ--;
		return this.\u1712[this.\u1713++];
	}

	// Token: 0x06005EBA RID: 24250 RVA: 0x004B457C File Offset: 0x004B357C
	public void ᜍ()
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
		int u = this.\u1713;
		this.ᜑ++;
		this.\u1713--;
	}

	// Token: 0x06005EBB RID: 24251 RVA: 0x004B45DC File Offset: 0x004B35DC
	public void ᜋ()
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
		this.\u1713 = 0;
		this.ᜐ = true;
		this.ᜉ();
	}

	// Token: 0x06005EBC RID: 24252 RVA: 0x004B462C File Offset: 0x004B362C
	// Note: this type is marked as 'beforefieldinit'.
	static spr\u2611()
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
		spr\u2611.ᜄ = new byte[][]
		{
			sprὊ.ᜀ,
			spr\u1934.ᜏ,
			spr\u1934.ᜎ,
			spr\u1934.ᜑ,
			spr\u1934.ᜐ,
			spr\u1934.ᜌ,
			spr\u1934.ᜍ
		};
		spr\u2611.ᜅ = new Encoding[]
		{
			Encoding.GetEncoding(1252),
			Encoding.BigEndianUnicode,
			Encoding.Unicode,
			Encoding.GetEncoding(12001),
			Encoding.UTF32,
			Encoding.UTF7,
			Encoding.UTF8
		};
		spr\u2611.ᜆ = new int[] { 0, 2, 5, 1, 4, 3 };
		spr\u2611.ᜇ = spr\u2611.ᜅ.Length - 1;
		spr\u2611.ᜈ = spr\u2611.ᜇ - 1;
	}

	// Token: 0x040040D0 RID: 16592
	private const int ᜀ = -1;

	// Token: 0x040040D1 RID: 16593
	private const int ᜁ = 0;

	// Token: 0x040040D2 RID: 16594
	private const int ᜂ = 0;

	// Token: 0x040040D3 RID: 16595
	private const int ᜃ = 512;

	// Token: 0x040040D4 RID: 16596
	private static readonly byte[][] ᜄ;

	// Token: 0x040040D5 RID: 16597
	private static readonly Encoding[] ᜅ;

	// Token: 0x040040D6 RID: 16598
	private static readonly int[] ᜆ;

	// Token: 0x040040D7 RID: 16599
	private static readonly int ᜇ;

	// Token: 0x040040D8 RID: 16600
	private static readonly int ᜈ;

	// Token: 0x040040D9 RID: 16601
	private readonly Stream ᜉ;

	// Token: 0x040040DA RID: 16602
	private readonly long ᜊ;

	// Token: 0x040040DB RID: 16603
	private int ᜋ;

	// Token: 0x040040DC RID: 16604
	private int ᜌ;

	// Token: 0x040040DD RID: 16605
	private int ᜍ;

	// Token: 0x040040DE RID: 16606
	private int ᜎ = -1;

	// Token: 0x040040DF RID: 16607
	private byte[] ᜏ = sprὊ.ᜀ;

	// Token: 0x040040E0 RID: 16608
	private bool ᜐ = true;

	// Token: 0x040040E1 RID: 16609
	private int ᜑ;

	// Token: 0x040040E2 RID: 16610
	private string \u1712;

	// Token: 0x040040E3 RID: 16611
	private int \u1713;

	// Token: 0x040040E4 RID: 16612
	private int \u1714;
}
