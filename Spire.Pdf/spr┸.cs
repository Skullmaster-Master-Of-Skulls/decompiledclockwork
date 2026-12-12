using System;
using System.IO;

// Token: 0x0200040C RID: 1036
internal class spr\u2538 : sprᲾ
{
	// Token: 0x06001A45 RID: 6725 RVA: 0x0014EDFC File Offset: 0x0014DDFC
	internal spr\u2538(int A_0)
	{
		this.ᜁ = A_0;
	}

	// Token: 0x06001A46 RID: 6726 RVA: 0x0014EE18 File Offset: 0x0014DE18
	public byte[] ᜀ()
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

	// Token: 0x06001A47 RID: 6727 RVA: 0x0014EE5C File Offset: 0x0014DE5C
	public void ᜀ(byte[] A_0)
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

	// Token: 0x06001A48 RID: 6728 RVA: 0x0014EEA0 File Offset: 0x0014DEA0
	protected override void ᜀ(BinaryReader A_0)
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
		this.ᜀ(A_0.ReadBytes(this.ᜁ));
	}

	// Token: 0x06001A49 RID: 6729 RVA: 0x0014EEF0 File Offset: 0x0014DEF0
	protected override void ᜀ(BinaryWriter A_0)
	{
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
					break;
				default:
					if (false)
					{
					}
					A_0.Write(this.ᜀ());
					if (true)
					{
					}
					num = 1;
					continue;
				}
				break;
			}
			if (this.ᜀ() == null)
			{
				break;
			}
			num = 2;
		}
	}

	// Token: 0x040018B7 RID: 6327
	private new byte[] ᜀ;

	// Token: 0x040018B8 RID: 6328
	private readonly int ᜁ;
}
