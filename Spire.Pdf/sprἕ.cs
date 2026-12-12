using System;
using Spire.Pdf.General.Paper.Base.Zip;

// Token: 0x02000BC3 RID: 3011
internal class sprἕ : spr\u2378
{
	// Token: 0x06005E67 RID: 24167 RVA: 0x004B230C File Offset: 0x004B130C
	internal sprἕ()
	{
	}

	// Token: 0x06005E68 RID: 24168 RVA: 0x004B2320 File Offset: 0x004B1320
	private sprἕ(string A_0, ZipProgressEventType A_1)
		: base(A_0, A_1)
	{
	}

	// Token: 0x06005E69 RID: 24169 RVA: 0x004B2338 File Offset: 0x004B1338
	internal static sprἕ ᜀ(string A_0, spr\u19E3 A_1, int A_2)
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
		sprἕ sprἕ = new sprἕ(A_0, ZipProgressEventType.Adding_AfterAddEntry);
		sprἕ.ᜀ(A_2);
		sprἕ.ᜀ(A_1);
		return sprἕ;
	}

	// Token: 0x06005E6A RID: 24170 RVA: 0x004B238C File Offset: 0x004B138C
	internal static sprἕ ᜁ(string A_0)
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
		return new sprἕ(A_0, ZipProgressEventType.Adding_Started);
	}

	// Token: 0x06005E6B RID: 24171 RVA: 0x004B23D0 File Offset: 0x004B13D0
	internal static sprἕ ᜀ(string A_0)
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
		return new sprἕ(A_0, ZipProgressEventType.Adding_Completed);
	}
}
