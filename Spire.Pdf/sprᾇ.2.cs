using System;
using System.IO;

// Token: 0x02000A9A RID: 2714
internal class sprᾇ : sprᝇ
{
	// Token: 0x06005500 RID: 21760 RVA: 0x004488D8 File Offset: 0x004478D8
	public sprᾇ(long A_0)
		: base(A_0)
	{
		base.ᜁ(4L);
	}

	// Token: 0x06005501 RID: 21761 RVA: 0x004488F4 File Offset: 0x004478F4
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

	// Token: 0x06005502 RID: 21762 RVA: 0x0044893C File Offset: 0x0044793C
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
		spr\u259C spr_u259C = new spr\u259C();
		spr_u259C.ᜉ(A_0);
		A_0.BaseStream.Position = position + base.ᜃ();
		return spr_u259C;
	}

	// Token: 0x06005503 RID: 21763 RVA: 0x004489A4 File Offset: 0x004479A4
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

	// Token: 0x06005504 RID: 21764 RVA: 0x004489EC File Offset: 0x004479EC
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
		spr\u259C spr_u259C = (spr\u259C)A_1;
		spr_u259C.ᜉ(A_0);
	}
}
