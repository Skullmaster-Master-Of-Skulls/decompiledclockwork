using System;
using System.Collections.Generic;
using System.IO;
using Spire.Xls.Core.Spreadsheet.Collections;

// Token: 0x02000523 RID: 1315
internal class spr\u2340
{
	// Token: 0x06005069 RID: 20585 RVA: 0x00327258 File Offset: 0x00326258
	public List<spr\u22B9> ᜀ()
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

	// Token: 0x0600506A RID: 20586 RVA: 0x0032729C File Offset: 0x0032629C
	public string ᜁ()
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

	// Token: 0x0600506B RID: 20587 RVA: 0x003272E0 File Offset: 0x003262E0
	public void ᜀ(string A_0)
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
		this.ᜁ = A_0;
	}

	// Token: 0x0600506C RID: 20588 RVA: 0x00327324 File Offset: 0x00326324
	public spr\u2340()
	{
	}

	// Token: 0x0600506D RID: 20589 RVA: 0x00327344 File Offset: 0x00326344
	public spr\u2340(Stream A_0)
	{
		byte[] array = new byte[4];
		sprṯ.ᜀ(A_0, array);
		int num = sprṯ.ᜀ(A_0, array);
		for (int i = 0; i < num; i++)
		{
			spr\u22B9 spr_u22B = new spr\u22B9(A_0);
			this.ᜀ.Add(spr_u22B);
		}
		this.ᜁ = sprṯ.ᜁ(A_0);
	}

	// Token: 0x0600506E RID: 20590 RVA: 0x003273A8 File Offset: 0x003263A8
	public void ᜀ(Stream A_0)
	{
		int num = 2;
		switch (0)
		{
		default:
		{
			int num2 = 2;
			long position;
			for (;;)
			{
				int num3;
				int count;
				switch (num2)
				{
				case 0:
					goto IL_00C9;
				case 1:
					goto IL_0057;
				case 3:
					goto IL_00C9;
				case 4:
					goto IL_010C;
				case 5:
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
						if (true)
						{
						}
						if (num3 >= count)
						{
							num2 = 4;
							continue;
						}
						spr\u22B9 spr_u22B = this.ᜀ[num3];
						spr_u22B.ᜀ(A_0);
						num3++;
						break;
					}
					}
					num2 = 0;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 1;
					continue;
				}
				position = A_0.Position;
				A_0.Position += 4L;
				count = this.ᜀ.Count;
				sprṯ.ᜀ(A_0, count);
				num3 = 0;
				num2 = 3;
				continue;
				IL_00C9:
				num2 = 5;
			}
			IL_0057:
			throw new ArgumentNullException(RecordTableEnumerator.b("䬷丹主嬽ℿ⽁", num));
			IL_010C:
			sprṯ.ᜁ(A_0, this.ᜁ);
			long position2 = A_0.Position;
			A_0.Position = position;
			sprṯ.ᜀ(A_0, (int)(position2 - position));
			A_0.Position = position2;
			return;
		}
		}
	}

	// Token: 0x04002411 RID: 9233
	private List<spr\u22B9> ᜀ = new List<spr\u22B9>();

	// Token: 0x04002412 RID: 9234
	private string ᜁ;
}
