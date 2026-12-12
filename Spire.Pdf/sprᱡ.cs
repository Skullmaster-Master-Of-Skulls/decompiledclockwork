using System;
using Spire.Pdf.General.Paper.Base.Zip;

// Token: 0x02000BC2 RID: 3010
internal class sprᱡ : spr\u2378
{
	// Token: 0x06005E60 RID: 24160 RVA: 0x004B215C File Offset: 0x004B115C
	internal sprᱡ()
	{
	}

	// Token: 0x06005E61 RID: 24161 RVA: 0x004B2170 File Offset: 0x004B1170
	private sprᱡ(string A_0, ZipProgressEventType A_1)
		: base(A_0, A_1)
	{
	}

	// Token: 0x06005E62 RID: 24162 RVA: 0x004B2188 File Offset: 0x004B1188
	internal static sprᱡ ᜀ(string A_0, int A_1)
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
		sprᱡ sprᱡ = new sprᱡ(A_0, ZipProgressEventType.Reading_BeforeReadEntry);
		sprᱡ.ᜀ(A_1);
		return sprᱡ;
	}

	// Token: 0x06005E63 RID: 24163 RVA: 0x004B21D4 File Offset: 0x004B11D4
	internal static sprᱡ ᜀ(string A_0, spr\u19E3 A_1, int A_2)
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
		sprᱡ sprᱡ = new sprᱡ(A_0, ZipProgressEventType.Reading_AfterReadEntry);
		sprᱡ.ᜀ(A_2);
		sprᱡ.ᜀ(A_1);
		return sprᱡ;
	}

	// Token: 0x06005E64 RID: 24164 RVA: 0x004B2228 File Offset: 0x004B1228
	internal static sprᱡ ᜁ(string A_0)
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
		return new sprᱡ(A_0, ZipProgressEventType.Reading_Started);
	}

	// Token: 0x06005E65 RID: 24165 RVA: 0x004B226C File Offset: 0x004B126C
	internal static sprᱡ ᜀ(string A_0, spr\u19E3 A_1, long A_2, long A_3)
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
		sprᱡ sprᱡ = new sprᱡ(A_0, ZipProgressEventType.Reading_ArchiveBytesRead);
		sprᱡ.ᜀ(A_1);
		sprᱡ.ᜀ(A_2);
		sprᱡ.ᜁ(A_3);
		return sprᱡ;
	}

	// Token: 0x06005E66 RID: 24166 RVA: 0x004B22C8 File Offset: 0x004B12C8
	internal static sprᱡ ᜀ(string A_0)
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
		return new sprᱡ(A_0, ZipProgressEventType.Reading_Completed);
	}
}
