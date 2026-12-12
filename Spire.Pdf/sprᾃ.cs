using System;
using System.IO;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Base.Zip;

// Token: 0x02000A05 RID: 2565
internal class sprᾃ : Stream, IDisposable
{
	// Token: 0x06004F02 RID: 20226 RVA: 0x003FB978 File Offset: 0x003FA978
	public sprᾃ(Stream A_0, CompressionMode A_1)
		: this(A_0, A_1, CompressionLevel.Default, false)
	{
	}

	// Token: 0x06004F03 RID: 20227 RVA: 0x003FB990 File Offset: 0x003FA990
	public sprᾃ(Stream A_0, CompressionMode A_1, CompressionLevel A_2)
		: this(A_0, A_1, A_2, false)
	{
	}

	// Token: 0x06004F04 RID: 20228 RVA: 0x003FB9A8 File Offset: 0x003FA9A8
	public sprᾃ(Stream A_0, CompressionMode A_1, bool A_2)
		: this(A_0, A_1, CompressionLevel.Default, A_2)
	{
	}

	// Token: 0x06004F05 RID: 20229 RVA: 0x003FB9C0 File Offset: 0x003FA9C0
	public sprᾃ(Stream A_0, CompressionMode A_1, CompressionLevel A_2, bool A_3)
	{
		this.ᜀ = new spr\u2203(A_0, A_1, A_2, ZlibStreamFlavor.ZLIB, A_3);
	}

	// Token: 0x06004F06 RID: 20230 RVA: 0x003FB9E8 File Offset: 0x003FA9E8
	public virtual FlushType ᜈ()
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

	// Token: 0x06004F07 RID: 20231 RVA: 0x003FBA30 File Offset: 0x003FAA30
	public virtual void ᜀ(FlushType A_0)
	{
		int num = 7;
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
				throw new ObjectDisposedException(PdfNamedAction.b("\udf84\ueb86\ue088\ue98a\ude8cﮎ\ue390\uf692\uf494殺", num));
			}
		}
		this.ᜀ.ᜂ = A_0;
	}

	// Token: 0x06004F08 RID: 20232 RVA: 0x003FBAA0 File Offset: 0x003FAAA0
	public int ᜉ()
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

	// Token: 0x06004F09 RID: 20233 RVA: 0x003FBAE8 File Offset: 0x003FAAE8
	public void ᜀ(int A_0)
	{
		int num = 3;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				goto IL_0041;
			case 2:
				goto IL_005E;
			case 3:
				goto IL_00F1;
			case 4:
				if (A_0 < 128)
				{
					num2 = 2;
					continue;
				}
				goto IL_0100;
			case 5:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00A7;
				default:
					if (false)
					{
					}
					if (true)
					{
					}
					if (this.ᜀ.ᜇ != null)
					{
						num2 = 3;
						continue;
					}
					num2 = 4;
					continue;
				}
				break;
			}
			if (this.ᜁ)
			{
				num2 = 1;
				continue;
			}
			IL_00A7:
			num2 = 5;
		}
		IL_0041:
		throw new ObjectDisposedException(PdfNamedAction.b("\udb80\uef82\uec84\ue586\uda88ﾊﾌ\uea8e\uf090ﺒ", num));
		IL_005E:
		throw new spr\u2448(string.Format(PdfNamedAction.b("얀\uec82\ueb84ꂆﶈꮊ\uef8c\uea8e놐\ue092ﲔﮖ\uf598\ue29a뎜뾞\udaa0鎢\ud8a4螦쮨튪\ud9ac쪮슰貲誴鞶\uecb8좺\ud8bc龾ꃀ\ue3c2Ꞔ껆껈곊\ua8cc뷎\uf1d0뇒ꃔ뇖뿘뻚꿜\uf1de", num), A_0));
		IL_00F1:
		throw new spr\u2448(PdfNamedAction.b("햀\ueb82\ue084Ꞇﺈ\ue48aﾌ\ue48e\uf890ﶒ\uf294랖ﮘ\uee9aﮜ咽쒠톢薤캦\udaa8讪첬쎮쎰횲풴펶삸鮺캼\udabe뗀\uedc2", num));
		IL_0100:
		this.ᜀ.ᜈ = A_0;
	}

	// Token: 0x06004F0A RID: 20234 RVA: 0x003FBC04 File Offset: 0x003FAC04
	public virtual long ᜊ()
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

	// Token: 0x06004F0B RID: 20235 RVA: 0x003FBC50 File Offset: 0x003FAC50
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

	// Token: 0x06004F0C RID: 20236 RVA: 0x003FBC9C File Offset: 0x003FAC9C
	public virtual bool ᜄ()
	{
		int num = 19;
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
				break;
			}
			throw new ObjectDisposedException(PdfNamedAction.b("쮐ﾒﲔ\uf596쪘\uef9a\uef9c爵삠캢", num));
		}
		return this.ᜀ.ᜊ.CanRead;
	}

	// Token: 0x06004F0D RID: 20237 RVA: 0x003FBD10 File Offset: 0x003FAD10
	public virtual bool ᜂ()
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
		return false;
	}

	// Token: 0x06004F0E RID: 20238 RVA: 0x003FBD4C File Offset: 0x003FAD4C
	public virtual bool ᜁ()
	{
		int num = 17;
		if (this.ᜁ)
		{
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0041;
			}
			if (false)
			{
			}
			IL_0041:
			throw new ObjectDisposedException(PdfNamedAction.b("햎\ufd90朗\uf794쒖\ued98\ue99a\uf89cﺞ철", num));
		}
		return this.ᜀ.ᜊ.CanWrite;
	}

	// Token: 0x06004F0F RID: 20239 RVA: 0x003FBDC0 File Offset: 0x003FADC0
	public virtual long ᜇ()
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

	// Token: 0x06004F10 RID: 20240 RVA: 0x003FBE00 File Offset: 0x003FAE00
	public virtual long ᜅ()
	{
		int num = 0;
		for (;;)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0059;
			default:
				if (false)
				{
				}
				switch (num)
				{
				case 0:
					if (true)
					{
					}
					break;
				case 1:
					goto IL_0097;
				case 2:
					goto IL_0059;
				case 3:
					if (this.ᜀ.ᜁ == spr\u2203.StreamMode.Reader)
					{
						num = 1;
						continue;
					}
					goto IL_00AA;
				}
				if (this.ᜀ.ᜁ == spr\u2203.StreamMode.Writer)
				{
					num = 2;
				}
				else
				{
					num = 3;
				}
				break;
			}
		}
		IL_0059:
		return this.ᜀ.ᜀ.ᜇ;
		IL_0097:
		return this.ᜀ.ᜀ.ᜃ;
		IL_00AA:
		return 0L;
	}

	// Token: 0x06004F11 RID: 20241 RVA: 0x003FBEBC File Offset: 0x003FAEBC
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

	// Token: 0x06004F12 RID: 20242 RVA: 0x003FBEFC File Offset: 0x003FAEFC
	public virtual void ᜋ()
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

	// Token: 0x06004F13 RID: 20243 RVA: 0x003FBF44 File Offset: 0x003FAF44
	protected virtual void ᜀ(bool A_0)
	{
		int num = 4;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (A_0)
				{
					num = 1;
					continue;
				}
				goto IL_0094;
			case 1:
				num = 5;
				continue;
			case 2:
				goto IL_0094;
			case 3:
				num = 0;
				continue;
			case 5:
				if (this.ᜀ != null)
				{
					num = 7;
					continue;
				}
				goto IL_0094;
			case 6:
				return;
			case 7:
				this.ᜀ.Close();
				if (true)
				{
				}
				num = 2;
				continue;
			}
			goto IL_0030;
			IL_003B:
			num = 3;
			continue;
			IL_0030:
			if (!this.ᜁ)
			{
				goto IL_003B;
			}
			break;
			IL_0094:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_003B;
			default:
				if (false)
				{
				}
				this.ᜁ = true;
				num = 6;
				break;
			}
		}
	}

	// Token: 0x06004F14 RID: 20244 RVA: 0x003FC020 File Offset: 0x003FB020
	public virtual void ᜆ()
	{
		int num = 9;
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
				break;
			}
			throw new ObjectDisposedException(PdfNamedAction.b("\udd86\ue588\ue28a\uef8c\udc8e\ue590\ue192\uf094\uf696\uf498", num));
		}
		this.ᜀ.Flush();
	}

	// Token: 0x06004F15 RID: 20245 RVA: 0x003FC090 File Offset: 0x003FB090
	public virtual int ᜀ(byte[] A_0, int A_1, int A_2)
	{
		int num = 1;
		if (true)
		{
		}
		if (this.ᜁ)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0041;
			}
			if (false)
			{
			}
			IL_0041:
			throw new ObjectDisposedException(PdfNamedAction.b("╾\ued80\uea82\ue784풆ﶈ力\ue88c\uee8eﲐ", num));
		}
		return this.ᜀ.Read(A_0, A_1, A_2);
	}

	// Token: 0x06004F16 RID: 20246 RVA: 0x003FC100 File Offset: 0x003FB100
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

	// Token: 0x06004F17 RID: 20247 RVA: 0x003FC140 File Offset: 0x003FB140
	public virtual void ᜁ(long A_0)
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

	// Token: 0x06004F18 RID: 20248 RVA: 0x003FC180 File Offset: 0x003FB180
	public virtual void ᜁ(byte[] A_0, int A_1, int A_2)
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
				if (false)
				{
				}
				break;
			}
			throw new ObjectDisposedException(PdfNamedAction.b("킉\ue08b\ue78d\uf28f솑\ue093\ue495ﶗﮙ\uf19b", num));
		}
		if (true)
		{
		}
		this.ᜀ.Write(A_0, A_1, A_2);
	}

	// Token: 0x06004F19 RID: 20249 RVA: 0x003FC1F0 File Offset: 0x003FB1F0
	void IDisposable.ᜀ()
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
		this.ᜀ(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06004F1A RID: 20250 RVA: 0x003FC238 File Offset: 0x003FB238
	public static byte[] ᜀ(string A_0)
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
		return spr\u2203.ᜀ(A_0, typeof(sprᾃ));
	}

	// Token: 0x06004F1B RID: 20251 RVA: 0x003FC284 File Offset: 0x003FB284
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
		return spr\u2203.ᜁ(A_0, typeof(sprᾃ));
	}

	// Token: 0x06004F1C RID: 20252 RVA: 0x003FC2D0 File Offset: 0x003FB2D0
	public static string ᜁ(byte[] A_0)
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
		return spr\u2203.ᜂ(A_0, typeof(sprᾃ));
	}

	// Token: 0x06004F1D RID: 20253 RVA: 0x003FC31C File Offset: 0x003FB31C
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
		return spr\u2203.ᜀ(A_0, typeof(sprᾃ));
	}

	// Token: 0x0400394F RID: 14671
	internal spr\u2203 ᜀ;

	// Token: 0x04003950 RID: 14672
	private bool ᜁ;
}
