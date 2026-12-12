using System;
using System.IO;
using Spire.Pdf.General.Render.Decode.Jpeg.Classic;

// Token: 0x02000931 RID: 2353
internal class sprᬅ : sprᠠ
{
	// Token: 0x0600482E RID: 18478 RVA: 0x0039D6F4 File Offset: 0x0039C6F4
	public sprᬅ(spr\u207A A_0, Stream A_1)
	{
		this.ᜁ = A_0;
		this.ᜂ = A_1;
	}

	// Token: 0x0600482F RID: 18479 RVA: 0x0039D718 File Offset: 0x0039C718
	public override void ᜀ()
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
		this.ᜃ = new byte[4096];
		base.ᜀ(this.ᜃ, 0);
	}

	// Token: 0x06004830 RID: 18480 RVA: 0x0039D770 File Offset: 0x0039C770
	public override bool ᜂ()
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
		this.ᜀ(this.ᜃ.Length);
		base.ᜀ(this.ᜃ, 0);
		return true;
	}

	// Token: 0x06004831 RID: 18481 RVA: 0x0039D7C8 File Offset: 0x0039C7C8
	public override void ᜁ()
	{
		for (;;)
		{
			IL_001E:
			int num;
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0067:
				if (true)
				{
				}
				num = 1;
				break;
			default:
				if (false)
				{
				}
				num2 = this.ᜃ.Length - base.ᜃ();
				num = 2;
				break;
			}
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_005E;
				case 1:
					goto IL_0077;
				case 2:
					if (num2 > 0)
					{
						num = 0;
						continue;
					}
					goto IL_0079;
				}
				goto IL_001E;
			}
			IL_005E:
			this.ᜀ(num2);
			goto IL_0067;
		}
		IL_0077:
		IL_0079:
		this.ᜂ.Flush();
	}

	// Token: 0x06004832 RID: 18482 RVA: 0x0039D85C File Offset: 0x0039C85C
	private void ᜀ(int A_0)
	{
		try
		{
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			this.ᜂ.Write(this.ᜃ, 0, A_0);
		}
		catch (IOException ex)
		{
			this.ᜁ.ᜀ(0, J_MESSAGE_CODE.JERR_FILE_WRITE, new object[] { ex.Message });
			this.ᜁ.ᜀ(J_MESSAGE_CODE.JERR_FILE_WRITE);
		}
		catch (NotSupportedException ex2)
		{
			this.ᜁ.ᜀ(0, J_MESSAGE_CODE.JERR_FILE_WRITE, new object[] { ex2.Message });
			this.ᜁ.ᜀ(J_MESSAGE_CODE.JERR_FILE_WRITE);
		}
		catch (ObjectDisposedException ex3)
		{
			this.ᜁ.ᜀ(0, J_MESSAGE_CODE.JERR_FILE_WRITE, new object[] { ex3.Message });
			this.ᜁ.ᜀ(J_MESSAGE_CODE.JERR_FILE_WRITE);
		}
		if (true)
		{
		}
	}

	// Token: 0x0400347F RID: 13439
	private new const int ᜀ = 4096;

	// Token: 0x04003480 RID: 13440
	private new spr\u207A ᜁ;

	// Token: 0x04003481 RID: 13441
	private new Stream ᜂ;

	// Token: 0x04003482 RID: 13442
	private byte[] ᜃ;
}
