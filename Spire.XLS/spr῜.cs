using System;
using System.IO;
using Spire.Xls.Core.Spreadsheet.Collections;

// Token: 0x020003AB RID: 939
internal abstract class spr\u1FDC : Stream
{
	// Token: 0x060038E8 RID: 14568 RVA: 0x001FBAEC File Offset: 0x001FAAEC
	public spr\u1FDC(string A_0)
	{
		this.ᜀ = A_0;
	}

	// Token: 0x060038E9 RID: 14569 RVA: 0x001FBB08 File Offset: 0x001FAB08
	public virtual void ᜀ(spr\u1FDC A_0)
	{
		int num = 6;
		int num2 = 5;
		for (;;)
		{
			byte[] array;
			switch (num2)
			{
			case 0:
			{
				int num3;
				if ((num3 = this.Read(array, 0, 32768)) <= 0)
				{
					num2 = 4;
					continue;
				}
				A_0.Write(array, 0, num3);
				goto IL_004F;
			}
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_004F;
				default:
					if (false)
					{
					}
					goto IL_00AF;
				}
				break;
			case 2:
				goto IL_003C;
			case 3:
				goto IL_00AF;
			case 4:
				return;
			}
			if (A_0 == null)
			{
				num2 = 2;
				continue;
			}
			array = new byte[32768];
			long position = this.Position;
			num2 = 1;
			continue;
			IL_004F:
			num2 = 3;
			continue;
			IL_00AF:
			num2 = 0;
		}
		IL_003C:
		if (true)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("伻䨽㈿❁╃⭅", num));
	}

	// Token: 0x060038EA RID: 14570 RVA: 0x001FBBF4 File Offset: 0x001FABF4
	public string ᜋ()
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

	// Token: 0x060038EB RID: 14571 RVA: 0x001FBC38 File Offset: 0x001FAC38
	protected void ᜀ(string A_0)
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
		this.ᜀ = A_0;
	}

	// Token: 0x0400190A RID: 6410
	private string ᜀ;
}
