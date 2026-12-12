using System;
using System.IO;

// Token: 0x02000B86 RID: 2950
internal class sprử : sprᝇ
{
	// Token: 0x06005C55 RID: 23637 RVA: 0x0049E12C File Offset: 0x0049D12C
	internal sprử(long A_0)
		: base(A_0)
	{
		base.ᜁ(4L);
	}

	// Token: 0x06005C56 RID: 23638 RVA: 0x0049E148 File Offset: 0x0049D148
	protected override object ᜂ(BinaryReader A_0)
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
		return sprῖ.ᜂ(A_0);
	}

	// Token: 0x06005C57 RID: 23639 RVA: 0x0049E190 File Offset: 0x0049D190
	protected override object ᜁ(BinaryReader A_0)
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
		long position = A_0.BaseStream.Position;
		sprᰒ sprᰒ = new sprᰒ();
		sprᰒ.ᜉ(A_0);
		A_0.BaseStream.Position = position + base.ᜃ();
		return sprᰒ;
	}

	// Token: 0x06005C58 RID: 23640 RVA: 0x0049E1F8 File Offset: 0x0049D1F8
	protected override void ᜀ(BinaryWriter A_0, object A_1)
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
		sprῖ.ᜀ(A_0, (long)A_1);
	}

	// Token: 0x06005C59 RID: 23641 RVA: 0x0049E240 File Offset: 0x0049D240
	protected override void ᜁ(BinaryWriter A_0, object A_1)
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
		sprᰒ sprᰒ = (sprᰒ)A_1;
		sprᰒ.ᜉ(A_0);
	}
}
