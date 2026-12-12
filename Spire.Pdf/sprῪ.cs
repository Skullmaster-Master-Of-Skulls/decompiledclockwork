using System;
using System.IO;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Base.Zip;

// Token: 0x02000822 RID: 2082
internal class sprῪ : Stream, IDisposable
{
	// Token: 0x06003F5D RID: 16221 RVA: 0x0032F398 File Offset: 0x0032E398
	public sprῪ(Stream A_0, CompressionMode A_1)
		: this(A_0, A_1, CompressionLevel.Default, false)
	{
	}

	// Token: 0x06003F5E RID: 16222 RVA: 0x0032F3B0 File Offset: 0x0032E3B0
	public sprῪ(Stream A_0, CompressionMode A_1, CompressionLevel A_2)
		: this(A_0, A_1, A_2, false)
	{
	}

	// Token: 0x06003F5F RID: 16223 RVA: 0x0032F3C8 File Offset: 0x0032E3C8
	public sprῪ(Stream A_0, CompressionMode A_1, bool A_2)
		: this(A_0, A_1, CompressionLevel.Default, A_2)
	{
	}

	// Token: 0x06003F60 RID: 16224 RVA: 0x0032F3E0 File Offset: 0x0032E3E0
	public sprῪ(Stream A_0, CompressionMode A_1, CompressionLevel A_2, bool A_3)
	{
		this.ᜀ = new spr\u2203(A_0, A_1, A_2, ZlibStreamFlavor.DEFLATE, A_3);
	}

	// Token: 0x06003F61 RID: 16225 RVA: 0x0032F408 File Offset: 0x0032E408
	public virtual FlushType ᜄ()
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
		return this.ᜀ.ᜂ;
	}

	// Token: 0x06003F62 RID: 16226 RVA: 0x0032F450 File Offset: 0x0032E450
	public virtual void ᜀ(FlushType A_0)
	{
		int num = 12;
		if (this.ᜁ)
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
				throw new ObjectDisposedException(PdfNamedAction.b("캉\ue98b\ue88dﲏ\uf391\ue093\uf395쮗\uee99\uee9bﮝ솟쾡", num));
			}
		}
		this.ᜀ.ᜂ = A_0;
	}

	// Token: 0x06003F63 RID: 16227 RVA: 0x0032F4C0 File Offset: 0x0032E4C0
	public int ᜋ()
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
		return this.ᜀ.ᜈ;
	}

	// Token: 0x06003F64 RID: 16228 RVA: 0x0032F508 File Offset: 0x0032E508
	public void ᜀ(int A_0)
	{
		int num = 12;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_005E;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00FB;
				default:
					if (false)
					{
					}
					if (true)
					{
					}
					if (this.ᜀ.ᜇ != null)
					{
						num2 = 4;
						continue;
					}
					num2 = 5;
					continue;
				}
				break;
			case 3:
				goto IL_0041;
			case 4:
				goto IL_00FB;
			case 5:
				if (A_0 < 128)
				{
					num2 = 0;
					continue;
				}
				goto IL_0100;
			}
			if (this.ᜁ)
			{
				num2 = 3;
			}
			else
			{
				num2 = 1;
			}
		}
		IL_0041:
		throw new ObjectDisposedException(PdfNamedAction.b("캉\ue98b\ue88dﲏ\uf391\ue093\uf395쮗\uee99\uee9bﮝ솟쾡", num));
		IL_005E:
		throw new spr\u2448(string.Format(PdfNamedAction.b("캉\ue38b\ue08d랏\ue691뒓\uf495ﶗ몙\uef9b\uf79d첟캡\udda3袥袧톩鲫펭邯킱춳습\uddb7즹莻膽\ue0bf韁럃ꏅ\ue8c7ꯉ\ueccb곍맏뗑돓돕\uaad7龎뻛ꯝ蛟蓡臣铥웧", num), A_0));
		IL_00FB:
		throw new spr\u2448(PdfNamedAction.b("\ude89\ue48b\ueb8d낏\ue591ﮓ\ue495\uf397\uf399\uf29b劣肟삡톣삥캧쾩\udeab躭\ud9af솱钳ힵ풷좹\ud9bb\udfbd꒿믁\ue4c3뗅귇뻉\ue2cb", num));
		IL_0100:
		this.ᜀ.ᜈ = A_0;
	}

	// Token: 0x06003F65 RID: 16229 RVA: 0x0032F624 File Offset: 0x0032E624
	public CompressionStrategy ᜀ()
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
		return this.ᜀ.ᜋ;
	}

	// Token: 0x06003F66 RID: 16230 RVA: 0x0032F66C File Offset: 0x0032E66C
	public void ᜀ(CompressionStrategy A_0)
	{
		int num = 17;
		if (this.ᜁ)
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
				throw new ObjectDisposedException(PdfNamedAction.b("쮎\uf490\uf592璉\uf696\ued98ﺚ캜\ueb9e펠욢쒤쪦", num));
			}
		}
		this.ᜀ.ᜋ = A_0;
	}

	// Token: 0x06003F67 RID: 16231 RVA: 0x0032F6DC File Offset: 0x0032E6DC
	public virtual long ᜌ()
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
		return this.ᜀ.ᜀ.ᜃ;
	}

	// Token: 0x06003F68 RID: 16232 RVA: 0x0032F728 File Offset: 0x0032E728
	public virtual long ᜃ()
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
		return this.ᜀ.ᜀ.ᜇ;
	}

	// Token: 0x06003F69 RID: 16233 RVA: 0x0032F774 File Offset: 0x0032E774
	public virtual bool ᜊ()
	{
		int num = 13;
		if (this.ᜁ)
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
				if (false)
				{
				}
				throw new ObjectDisposedException(PdfNamedAction.b("쾊\ue88c\ue98e\ufd90\uf292\ue194\uf296쪘\uef9a\uef9c爵삠캢", num));
			}
		}
		return this.ᜀ.ᜊ.CanRead;
	}

	// Token: 0x06003F6A RID: 16234 RVA: 0x0032F7E8 File Offset: 0x0032E7E8
	public virtual bool ᜁ()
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
		return false;
	}

	// Token: 0x06003F6B RID: 16235 RVA: 0x0032F824 File Offset: 0x0032E824
	public virtual bool ᜅ()
	{
		int num = 11;
		if (true)
		{
		}
		if (this.ᜁ)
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
				throw new ObjectDisposedException(PdfNamedAction.b("춈\uee8a\ueb8c\ue38e\uf090\ue792\uf094쒖\ued98\ue99a\uf89cﺞ철", num));
			}
		}
		return this.ᜀ.ᜊ.CanWrite;
	}

	// Token: 0x06003F6C RID: 16236 RVA: 0x0032F898 File Offset: 0x0032E898
	public virtual long ᜈ()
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
		throw new NotImplementedException();
	}

	// Token: 0x06003F6D RID: 16237 RVA: 0x0032F8D8 File Offset: 0x0032E8D8
	public virtual long ᜆ()
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				goto IL_003D;
			case 2:
				goto IL_006E;
			case 3:
				while (this.ᜀ.ᜁ != spr\u2203.StreamMode.Reader)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0097;
					}
				}
				num = 2;
				continue;
			}
			if (true)
			{
			}
			if (this.ᜀ.ᜁ == spr\u2203.StreamMode.Writer)
			{
				num = 1;
			}
			else
			{
				num = 3;
			}
		}
		IL_003D:
		return this.ᜀ.ᜀ.ᜇ;
		IL_006E:
		return this.ᜀ.ᜀ.ᜃ;
		IL_0097:
		if (false)
		{
		}
		return 0L;
	}

	// Token: 0x06003F6E RID: 16238 RVA: 0x0032F990 File Offset: 0x0032E990
	public virtual void ᜀ(long A_0)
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
		throw new NotImplementedException();
	}

	// Token: 0x06003F6F RID: 16239 RVA: 0x0032F9D0 File Offset: 0x0032E9D0
	public virtual void ᜂ()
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

	// Token: 0x06003F70 RID: 16240 RVA: 0x0032FA18 File Offset: 0x0032EA18
	protected virtual void ᜀ(bool A_0)
	{
		int num = 5;
		for (;;)
		{
			switch (num)
			{
			case 0:
				this.ᜀ.Close();
				num = 7;
				continue;
			case 1:
				if (A_0)
				{
					num = 4;
					continue;
				}
				goto IL_00B6;
			case 2:
				return;
			case 3:
				num = 1;
				continue;
			case 4:
				num = 6;
				continue;
			case 5:
				goto IL_0008;
			case 6:
				if (this.ᜀ == null)
				{
					goto IL_00B6;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0008;
				default:
					if (false)
					{
					}
					num = 0;
					continue;
				}
				break;
			case 7:
				goto IL_00B6;
			}
			IL_0038:
			if (!this.ᜁ)
			{
				num = 3;
				continue;
			}
			break;
			IL_0008:
			if (true)
			{
			}
			goto IL_0038;
			IL_00B6:
			this.ᜁ = true;
			num = 2;
		}
	}

	// Token: 0x06003F71 RID: 16241 RVA: 0x0032FAFC File Offset: 0x0032EAFC
	public virtual void ᜉ()
	{
		int num = 18;
		if (this.ᜁ)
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
				throw new ObjectDisposedException(PdfNamedAction.b("풏\uf791\uf293歹聯\uee99鍊춝풟킡솣장얧", num));
			}
		}
		this.ᜀ.Flush();
	}

	// Token: 0x06003F72 RID: 16242 RVA: 0x0032FB6C File Offset: 0x0032EB6C
	public virtual int ᜀ(byte[] A_0, int A_1, int A_2)
	{
		int num = 18;
		if (this.ᜁ)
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
				throw new ObjectDisposedException(PdfNamedAction.b("풏\uf791\uf293歹聯\uee99鍊춝풟킡솣장얧", num));
			}
		}
		return this.ᜀ.Read(A_0, A_1, A_2);
	}

	// Token: 0x06003F73 RID: 16243 RVA: 0x0032FBDC File Offset: 0x0032EBDC
	public virtual long ᜀ(long A_0, SeekOrigin A_1)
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
		throw new NotImplementedException();
	}

	// Token: 0x06003F74 RID: 16244 RVA: 0x0032FC1C File Offset: 0x0032EC1C
	public virtual void ᜁ(long A_0)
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
		throw new NotImplementedException();
	}

	// Token: 0x06003F75 RID: 16245 RVA: 0x0032FC5C File Offset: 0x0032EC5C
	public virtual void ᜁ(byte[] A_0, int A_1, int A_2)
	{
		int num = 13;
		if (this.ᜁ)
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
				throw new ObjectDisposedException(PdfNamedAction.b("쾊\ue88c\ue98e\ufd90\uf292\ue194\uf296쪘\uef9a\uef9c爵삠캢", num));
			}
		}
		this.ᜀ.Write(A_0, A_1, A_2);
	}

	// Token: 0x06003F76 RID: 16246 RVA: 0x0032FCCC File Offset: 0x0032ECCC
	void IDisposable.ᜇ()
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
		this.ᜀ(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06003F77 RID: 16247 RVA: 0x0032FD14 File Offset: 0x0032ED14
	public static byte[] ᜀ(string A_0)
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
		return spr\u2203.ᜀ(A_0, typeof(sprῪ));
	}

	// Token: 0x06003F78 RID: 16248 RVA: 0x0032FD60 File Offset: 0x0032ED60
	public static byte[] ᜂ(byte[] A_0)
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
		return spr\u2203.ᜁ(A_0, typeof(sprῪ));
	}

	// Token: 0x06003F79 RID: 16249 RVA: 0x0032FDAC File Offset: 0x0032EDAC
	public static string ᜁ(byte[] A_0)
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
		return spr\u2203.ᜂ(A_0, typeof(sprῪ));
	}

	// Token: 0x06003F7A RID: 16250 RVA: 0x0032FDF8 File Offset: 0x0032EDF8
	public static byte[] ᜀ(byte[] A_0)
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
		return spr\u2203.ᜀ(A_0, typeof(sprῪ));
	}

	// Token: 0x04002D7E RID: 11646
	internal spr\u2203 ᜀ;

	// Token: 0x04002D7F RID: 11647
	private bool ᜁ;
}
