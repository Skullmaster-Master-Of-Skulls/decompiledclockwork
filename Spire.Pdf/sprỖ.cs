using System;
using Spire.Pdf.General.Paper.Base.Zip;

// Token: 0x02000BC5 RID: 3013
internal class sprỖ : spr\u2378
{
	// Token: 0x06005E73 RID: 24179 RVA: 0x004B25AC File Offset: 0x004B15AC
	internal sprỖ(string A_0, bool A_1, int A_2, int A_3, spr\u19E3 A_4, string A_5)
		: base(A_0, A_1 ? ZipProgressEventType.Extracting_BeforeExtractEntry : ZipProgressEventType.Extracting_AfterExtractEntry)
	{
		base.ᜀ(A_2);
		base.ᜀ(A_4);
		this.ᜀ = A_3;
		this.ᜁ = A_5;
	}

	// Token: 0x06005E74 RID: 24180 RVA: 0x004B25EC File Offset: 0x004B15EC
	internal sprỖ(string A_0, ZipProgressEventType A_1)
		: base(A_0, A_1)
	{
	}

	// Token: 0x06005E75 RID: 24181 RVA: 0x004B2604 File Offset: 0x004B1604
	internal sprỖ()
	{
	}

	// Token: 0x06005E76 RID: 24182 RVA: 0x004B2618 File Offset: 0x004B1618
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

	// Token: 0x06005E77 RID: 24183 RVA: 0x004B265C File Offset: 0x004B165C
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

	// Token: 0x06005E78 RID: 24184 RVA: 0x004B26A0 File Offset: 0x004B16A0
	internal static sprỖ ᜂ(string A_0, spr\u19E3 A_1, string A_2)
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
		sprỖ sprỖ = new sprỖ(A_0, ZipProgressEventType.Extracting_BeforeExtractEntry);
		sprỖ.ᜀ(A_1);
		sprỖ.ᜁ = A_2;
		return sprỖ;
	}

	// Token: 0x06005E79 RID: 24185 RVA: 0x004B26F4 File Offset: 0x004B16F4
	internal static sprỖ ᜁ(string A_0, spr\u19E3 A_1, string A_2)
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
		sprỖ sprỖ = new sprỖ(A_0, ZipProgressEventType.Extracting_ExtractEntryWouldOverwrite);
		sprỖ.ᜀ(A_1);
		sprỖ.ᜁ = A_2;
		return sprỖ;
	}

	// Token: 0x06005E7A RID: 24186 RVA: 0x004B2748 File Offset: 0x004B1748
	internal static sprỖ ᜀ(string A_0, spr\u19E3 A_1, string A_2)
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
		sprỖ sprỖ = new sprỖ(A_0, ZipProgressEventType.Extracting_AfterExtractEntry);
		sprỖ.ᜀ(A_1);
		sprỖ.ᜁ = A_2;
		return sprỖ;
	}

	// Token: 0x06005E7B RID: 24187 RVA: 0x004B279C File Offset: 0x004B179C
	internal static sprỖ ᜁ(string A_0, string A_1)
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
		return new sprỖ(A_0, ZipProgressEventType.Extracting_BeforeExtractAll)
		{
			ᜁ = A_1
		};
	}

	// Token: 0x06005E7C RID: 24188 RVA: 0x004B27E8 File Offset: 0x004B17E8
	internal static sprỖ ᜀ(string A_0, string A_1)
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
		return new sprỖ(A_0, ZipProgressEventType.Extracting_AfterExtractAll)
		{
			ᜁ = A_1
		};
	}

	// Token: 0x06005E7D RID: 24189 RVA: 0x004B2834 File Offset: 0x004B1834
	internal static sprỖ ᜀ(string A_0, spr\u19E3 A_1, long A_2, long A_3)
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
		sprỖ sprỖ = new sprỖ(A_0, ZipProgressEventType.Extracting_EntryBytesWritten);
		sprỖ.ᜂ(A_0);
		sprỖ.ᜀ(A_1);
		sprỖ.ᜀ(A_2);
		sprỖ.ᜁ(A_3);
		return sprỖ;
	}

	// Token: 0x04004092 RID: 16530
	private readonly int ᜀ;

	// Token: 0x04004093 RID: 16531
	private string ᜁ;
}
