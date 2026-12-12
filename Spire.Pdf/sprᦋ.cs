using System;
using System.Collections.Generic;
using System.IO;

// Token: 0x02000AC8 RID: 2760
internal class sprᦋ
{
	// Token: 0x0600563D RID: 22077 RVA: 0x004537BC File Offset: 0x004527BC
	public sprᦋ(byte A_0)
	{
		this.ᜁ = new MemoryStream();
		this.ᜃ = A_0;
	}

	// Token: 0x0600563E RID: 22078 RVA: 0x004537EC File Offset: 0x004527EC
	public void ᜀ(byte[] A_0)
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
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
					this.ᜀ.Add(0);
					num = 2;
					continue;
				}
				break;
			case 2:
				goto IL_006B;
			}
			if (true)
			{
			}
			if (this.ᜀ.Count != 0)
			{
				break;
			}
			num = 1;
		}
		IL_006B:
		this.ᜁ.Write(A_0, 0, A_0.Length);
		this.ᜂ += A_0.Length;
		this.ᜀ.Add(this.ᜂ);
	}

	// Token: 0x0600563F RID: 22079 RVA: 0x004538A4 File Offset: 0x004528A4
	public sprὨ ᜀ()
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
		sprὨ sprὨ = new sprὨ();
		this.ᜁ.Close();
		sprὨ.ᜀ(this.ᜁ.ToArray());
		sprὨ.ᜀ(this.ᜀ.Count - 1);
		sprὨ.ᜀ(this.ᜀ.ToArray());
		sprὨ.ᜀ(this.ᜃ);
		return sprὨ;
	}

	// Token: 0x04003D77 RID: 15735
	private List<int> ᜀ = new List<int>();

	// Token: 0x04003D78 RID: 15736
	private MemoryStream ᜁ;

	// Token: 0x04003D79 RID: 15737
	private int ᜂ;

	// Token: 0x04003D7A RID: 15738
	private byte ᜃ;

	// Token: 0x04003D7B RID: 15739
	private int ᜄ;
}
