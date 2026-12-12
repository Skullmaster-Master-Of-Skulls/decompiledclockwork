using System;
using Spire.Pdf.General.Paper.Base.Zip;

// Token: 0x02000BC4 RID: 3012
internal class sprᣖ : spr\u2378
{
	// Token: 0x06005E6C RID: 24172 RVA: 0x004B2414 File Offset: 0x004B1414
	internal sprᣖ(string A_0, bool A_1, int A_2, int A_3, spr\u19E3 A_4)
		: base(A_0, A_1 ? ZipProgressEventType.Saving_BeforeWriteEntry : ZipProgressEventType.Saving_AfterWriteEntry)
	{
		base.ᜀ(A_2);
		base.ᜀ(A_4);
		this.ᜀ = A_3;
	}

	// Token: 0x06005E6D RID: 24173 RVA: 0x004B244C File Offset: 0x004B144C
	internal sprᣖ()
	{
	}

	// Token: 0x06005E6E RID: 24174 RVA: 0x004B2460 File Offset: 0x004B1460
	internal sprᣖ(string A_0, ZipProgressEventType A_1)
		: base(A_0, A_1)
	{
	}

	// Token: 0x06005E6F RID: 24175 RVA: 0x004B2478 File Offset: 0x004B1478
	public int ᜀ()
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

	// Token: 0x06005E70 RID: 24176 RVA: 0x004B24BC File Offset: 0x004B14BC
	internal static sprᣖ ᜀ(string A_0, spr\u19E3 A_1, long A_2, long A_3)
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
		sprᣖ sprᣖ = new sprᣖ(A_0, ZipProgressEventType.Saving_EntryBytesRead);
		sprᣖ.ᜂ(A_0);
		sprᣖ.ᜀ(A_1);
		sprᣖ.ᜀ(A_2);
		sprᣖ.ᜁ(A_3);
		return sprᣖ;
	}

	// Token: 0x06005E71 RID: 24177 RVA: 0x004B2520 File Offset: 0x004B1520
	internal static sprᣖ ᜁ(string A_0)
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
		return new sprᣖ(A_0, ZipProgressEventType.Saving_Started);
	}

	// Token: 0x06005E72 RID: 24178 RVA: 0x004B2564 File Offset: 0x004B1564
	internal static sprᣖ ᜀ(string A_0)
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
		return new sprᣖ(A_0, ZipProgressEventType.Saving_Completed);
	}

	// Token: 0x04004091 RID: 16529
	private readonly int ᜀ;
}
