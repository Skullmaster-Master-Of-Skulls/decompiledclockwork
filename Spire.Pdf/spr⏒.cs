using System;
using System.Collections;
using System.IO;

// Token: 0x020004A1 RID: 1185
internal class spr\u23D2 : sprᝇ
{
	// Token: 0x06002010 RID: 8208 RVA: 0x00192F74 File Offset: 0x00191F74
	internal spr\u23D2(long A_0)
		: base(A_0)
	{
		base.ᜁ(8L);
	}

	// Token: 0x06002011 RID: 8209 RVA: 0x00192F90 File Offset: 0x00191F90
	internal spr\u23D2()
	{
	}

	// Token: 0x06002012 RID: 8210 RVA: 0x00192FA4 File Offset: 0x00191FA4
	internal new int ᜀ()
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
		return this.ᜁ().Count * 4 + this.ᜂ().Count * 8;
	}

	// Token: 0x06002013 RID: 8211 RVA: 0x00192FFC File Offset: 0x00191FFC
	internal new ArrayList ᜁ()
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

	// Token: 0x06002014 RID: 8212 RVA: 0x00193040 File Offset: 0x00192040
	internal new ArrayList ᜂ()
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
		return this.ᜂ;
	}

	// Token: 0x06002015 RID: 8213 RVA: 0x00193084 File Offset: 0x00192084
	protected override object ᜂ(BinaryReader A_0)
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
		return sprῖ.ᜂ(A_0);
	}

	// Token: 0x06002016 RID: 8214 RVA: 0x001930CC File Offset: 0x001920CC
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
		sprṕ sprṕ = new sprṕ();
		sprṕ.ᜉ(A_0);
		A_0.BaseStream.Position = position + base.ᜃ();
		return sprṕ;
	}

	// Token: 0x06002017 RID: 8215 RVA: 0x00193134 File Offset: 0x00192134
	protected override void ᜀ(BinaryWriter A_0, object A_1)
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
		sprῖ.ᜀ(A_0, (long)A_1);
	}

	// Token: 0x06002018 RID: 8216 RVA: 0x0019317C File Offset: 0x0019217C
	protected override void ᜁ(BinaryWriter A_0, object A_1)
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
		sprṕ sprṕ = (sprṕ)A_1;
		sprṕ.ᜉ(A_0);
	}
}
