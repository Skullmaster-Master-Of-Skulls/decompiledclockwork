using System;
using System.Drawing;
using System.IO;
using Spire.Pdf.Actions;

// Token: 0x020003E3 RID: 995
internal class sprẀ
{
	// Token: 0x060018AE RID: 6318 RVA: 0x0013B13C File Offset: 0x0013A13C
	public sprẀ(int A_0, int A_1)
	{
		this.ᜁ(A_0, A_1);
	}

	// Token: 0x060018AF RID: 6319 RVA: 0x0013B158 File Offset: 0x0013A158
	internal byte[] ᜁ()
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
		return this.ᜁ;
	}

	// Token: 0x060018B0 RID: 6320 RVA: 0x0013B19C File Offset: 0x0013A19C
	public Color ᜂ(int A_0, int A_1)
	{
		int num = 7;
		int num2 = 5;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0048;
			case 1:
				if (A_0 < this.ᜄ)
				{
					num2 = 3;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0048;
				default:
					if (false)
					{
					}
					num2 = 7;
					continue;
				}
				break;
			case 2:
				goto IL_006E;
			case 3:
				if (A_1 >= 0)
				{
					num2 = 6;
					continue;
				}
				goto IL_00CA;
			case 4:
				if (true)
				{
				}
				if (A_1 >= this.ᜂ)
				{
					num2 = 2;
					continue;
				}
				goto IL_00F2;
			case 6:
				num2 = 4;
				continue;
			case 7:
				goto IL_00BE;
			}
			if (A_0 >= 0)
			{
				num2 = 0;
				continue;
			}
			goto IL_00DE;
			IL_0048:
			num2 = 1;
		}
		IL_006E:
		goto IL_00CA;
		IL_00BE:
		goto IL_00DE;
		IL_00CA:
		throw new IndexOutOfRangeException(PdfNamedAction.b("힄\ue886ﺈꮊ\ue08c搜\ue290\ue792떔\uf596ﲘ뮚煮\ued9e쒠슢톤슦\udba8讪\ud9ac잮킰\uddb2閴螶馸\udaba펼\udbbe\ue1c0꿂ꃄ듆뫈\uebca만\ua7ce냐뷒\uf5d4ꏖ뇘뻚\ufddc韞蓠諢苤迦鷨", num));
		IL_00DE:
		throw new IndexOutOfRangeException(PdfNamedAction.b("욄\ue886\ue588ﺊ\ue08c\ue18e놐ﺒ\ue094\ue496\ued98뮚ﾜ爵膠쒢\ud7a4슦좨\udfaa좬\uddae醰잲\uddb4횶ힸ鮺趼龾ꃀ귂ꇄ\ue7c6ꗈ껊뻌볎\uf1d0\ua7d2뷔뛖럘ﯚ\ua9dc럞蓠쏢다軦跨鿪藬", num));
		IL_00F2:
		int num3 = this.ᜀ(A_0, A_1);
		return Color.FromArgb((int)this.ᜁ[num3 + 3], (int)this.ᜁ[num3], (int)this.ᜁ[num3 + 1], (int)this.ᜁ[num3 + 2]);
	}

	// Token: 0x060018B1 RID: 6321 RVA: 0x0013B2D0 File Offset: 0x0013A2D0
	internal int ᜀ(int A_0, int A_1)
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
		return this.ᜃ * A_1 + (A_0 << 2) + 6;
	}

	// Token: 0x060018B2 RID: 6322 RVA: 0x0013B31C File Offset: 0x0013A31C
	public MemoryStream ᜄ()
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_00B8;
		}
		if (false)
		{
		}
		MemoryStream memoryStream = new MemoryStream();
		Stream stream = new spr\u21A6(this.ᜁ(), null, this.ᜃ(), this.ᜂ(), 6);
		try
		{
			stream.Position = 0L;
			byte[] array = new byte[stream.Length];
			stream.Read(array, 0, array.Length);
			memoryStream.Write(array, 0, array.Length);
		}
		finally
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_00B5;
				case 1:
					if (true)
					{
					}
					((IDisposable)stream).Dispose();
					num = 0;
					continue;
				}
				if (stream == null)
				{
					break;
				}
				num = 1;
			}
			IL_00B5:;
		}
		IL_00B8:
		memoryStream.Position = 0L;
		return memoryStream;
	}

	// Token: 0x060018B3 RID: 6323 RVA: 0x0013B3FC File Offset: 0x0013A3FC
	public void ᜀ(int A_0, int A_1, Color A_2)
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
		this.ᜀ(A_0, A_1, A_2.R, A_2.G, A_2.B, A_2.A);
	}

	// Token: 0x060018B4 RID: 6324 RVA: 0x0013B45C File Offset: 0x0013A45C
	public void ᜀ(int A_0, int A_1, byte A_2, byte A_3, byte A_4, byte A_5)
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
		int num = this.ᜀ(A_0, A_1);
		this.ᜁ[num] = A_2;
		this.ᜁ[num + 1] = A_3;
		this.ᜁ[num + 2] = A_4;
		this.ᜁ[num + 3] = A_5;
	}

	// Token: 0x060018B5 RID: 6325 RVA: 0x0013B4D0 File Offset: 0x0013A4D0
	public void ᜁ(int A_0, int A_1)
	{
		for (;;)
		{
			this.ᜃ = (A_0 << 2) + this.ᜀ();
			this.ᜄ = Math.Max(0, A_0);
			this.ᜂ = Math.Max(0, A_1);
			this.ᜁ = new byte[this.ᜃ * A_1 + 4];
			int i = 0;
			int num = 1;
			for (;;)
			{
				IL_0002:
				switch (num)
				{
				case 0:
					goto IL_0063;
				case 1:
					goto IL_0063;
				case 2:
					while (i < this.ᜂ)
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
						{
							if (false)
							{
							}
							int num2 = i * this.ᜃ;
							this.ᜁ[num2] = 0;
							byte[] bytes = BitConverter.GetBytes((ushort)(this.ᜃ - 5));
							this.ᜁ[num2 + 1] = bytes[0];
							this.ᜁ[num2 + 2] = bytes[1];
							this.ᜁ[num2 + 3] = ~bytes[0];
							this.ᜁ[num2 + 4] = ~bytes[1];
							this.ᜁ[num2 + 5] = 0;
							i++;
							num = 0;
							goto IL_0002;
						}
						}
					}
					num = 3;
					continue;
				case 3:
					return;
				}
				break;
				IL_0063:
				num = 2;
			}
		}
	}

	// Token: 0x060018B6 RID: 6326 RVA: 0x0013B608 File Offset: 0x0013A608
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
		return this.ᜂ;
	}

	// Token: 0x060018B7 RID: 6327 RVA: 0x0013B64C File Offset: 0x0013A64C
	internal int ᜀ()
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
		return 6;
	}

	// Token: 0x060018B8 RID: 6328 RVA: 0x0013B688 File Offset: 0x0013A688
	public int ᜃ()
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
		return this.ᜄ;
	}

	// Token: 0x040017D5 RID: 6101
	internal const int ᜀ = 6;

	// Token: 0x040017D6 RID: 6102
	private byte[] ᜁ;

	// Token: 0x040017D7 RID: 6103
	private int ᜂ;

	// Token: 0x040017D8 RID: 6104
	private int ᜃ;

	// Token: 0x040017D9 RID: 6105
	private int ᜄ;
}
