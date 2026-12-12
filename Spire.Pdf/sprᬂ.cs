using System;
using System.Collections;
using System.IO;
using Spire.Pdf.Actions;

// Token: 0x02000AF2 RID: 2802
internal class spr\u1B02 : SortedList
{
	// Token: 0x060057AF RID: 22447 RVA: 0x00460868 File Offset: 0x0045F868
	public spr\u1B02()
		: this(Guid.Empty)
	{
	}

	// Token: 0x060057B0 RID: 22448 RVA: 0x00460880 File Offset: 0x0045F880
	public spr\u1B02(Guid A_0)
		: base(new sprᜆ())
	{
		this.ᜀ = A_0;
	}

	// Token: 0x060057B1 RID: 22449 RVA: 0x004608AC File Offset: 0x0045F8AC
	public Guid ᜀ()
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

	// Token: 0x060057B2 RID: 22450 RVA: 0x004608F0 File Offset: 0x0045F8F0
	public void ᜀ(Guid A_0)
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
		this.ᜀ = A_0;
	}

	// Token: 0x060057B3 RID: 22451 RVA: 0x00460934 File Offset: 0x0045F934
	public void ᜀ(string A_0, MemoryStream A_1)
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
		base.Add(A_0, A_1);
	}

	// Token: 0x060057B4 RID: 22452 RVA: 0x00460978 File Offset: 0x0045F978
	public void ᜀ(string A_0, spr\u1B02 A_1)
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
		base.Add(A_0, A_1);
	}

	// Token: 0x060057B5 RID: 22453 RVA: 0x004609BC File Offset: 0x0045F9BC
	public MemoryStream ᜃ(string A_0)
	{
		MemoryStream memoryStream;
		for (;;)
		{
			IL_001E:
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_006C:
				num = 2;
				break;
			default:
				if (false)
				{
				}
				memoryStream = this[A_0] as MemoryStream;
				num = 0;
				break;
			}
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (memoryStream != null)
					{
						num = 1;
						continue;
					}
					return memoryStream;
				case 1:
					goto IL_005A;
				case 2:
					return memoryStream;
				}
				goto IL_001E;
			}
			IL_005A:
			if (true)
			{
			}
			memoryStream.Position = 0L;
			goto IL_006C;
		}
		return memoryStream;
	}

	// Token: 0x060057B6 RID: 22454 RVA: 0x00460A40 File Offset: 0x0045FA40
	public MemoryStream ᜂ(string A_0)
	{
		int num = 13;
		for (;;)
		{
			MemoryStream memoryStream = this.ᜃ(A_0);
			if (memoryStream != null)
			{
				return memoryStream;
			}
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0034;
			}
		}
		IL_0034:
		if (false)
		{
		}
		throw new InvalidOperationException(string.Format(PdfNamedAction.b("좊\uec8c\ue18eﾐﲒ\ue194랖ﾘ\uf29a\uf39cﮞ膠킢톤햦첨쪪사辮隰좲薴쪶麸鮺풼톾\ue1c0럂귄ꋆ\ue9c8룊만ꃎꏐ닒닔닖\uf7d8", num), A_0));
	}

	// Token: 0x060057B7 RID: 22455 RVA: 0x00460AAC File Offset: 0x0045FAAC
	public spr\u1B02 ᜀ(string A_0)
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
		return (spr\u1B02)this[A_0];
	}

	// Token: 0x060057B8 RID: 22456 RVA: 0x00460AF4 File Offset: 0x0045FAF4
	public spr\u1B02 ᜁ(string A_0)
	{
		int num = 9;
		for (;;)
		{
			spr\u1B02 spr_u1B = this.ᜀ(A_0);
			if (spr_u1B != null)
			{
				return spr_u1B;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_002C;
			}
		}
		IL_002C:
		if (true)
		{
		}
		if (false)
		{
		}
		throw new InvalidOperationException(string.Format(PdfNamedAction.b("쒆\ue888\ue58a\ue38c\ue08e\ue590뎒\uf394ﺖ\uf798ﾚ붜\uec9e햠첢\ud7a4욦캨캪趬袮쪰莲좴邶鞸", num), A_0));
	}

	// Token: 0x04003E01 RID: 15873
	private Guid ᜀ = Guid.Empty;
}
