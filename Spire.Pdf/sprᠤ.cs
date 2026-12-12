using System;
using System.IO;

// Token: 0x02000943 RID: 2371
internal class sprᠤ : sprᲾ
{
	// Token: 0x060048AC RID: 18604 RVA: 0x003A5AF0 File Offset: 0x003A4AF0
	internal long ᜃ()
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

	// Token: 0x060048AD RID: 18605 RVA: 0x003A5B34 File Offset: 0x003A4B34
	internal void ᜀ(long A_0)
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
		this.ᜀ = A_0;
	}

	// Token: 0x060048AE RID: 18606 RVA: 0x003A5B78 File Offset: 0x003A4B78
	internal short ᜀ()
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
		return this.ᜁ;
	}

	// Token: 0x060048AF RID: 18607 RVA: 0x003A5BBC File Offset: 0x003A4BBC
	internal void ᜀ(short A_0)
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

	// Token: 0x060048B0 RID: 18608 RVA: 0x003A5C00 File Offset: 0x003A4C00
	internal bool ᜂ()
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
		return this.ᜂ;
	}

	// Token: 0x060048B1 RID: 18609 RVA: 0x003A5C44 File Offset: 0x003A4C44
	internal void ᜁ(bool A_0)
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
		this.ᜂ = A_0;
	}

	// Token: 0x060048B2 RID: 18610 RVA: 0x003A5C88 File Offset: 0x003A4C88
	internal bool ᜁ()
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
		return this.ᜃ;
	}

	// Token: 0x060048B3 RID: 18611 RVA: 0x003A5CCC File Offset: 0x003A4CCC
	internal void ᜀ(bool A_0)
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
		this.ᜃ = A_0;
	}

	// Token: 0x060048B4 RID: 18612 RVA: 0x003A5D10 File Offset: 0x003A4D10
	internal long ᜄ()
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
		return this.ᜄ;
	}

	// Token: 0x060048B5 RID: 18613 RVA: 0x003A5D54 File Offset: 0x003A4D54
	internal void ᜁ(long A_0)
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
		this.ᜄ = A_0;
	}

	// Token: 0x060048B6 RID: 18614 RVA: 0x003A5D98 File Offset: 0x003A4D98
	protected override void ᜀ(BinaryReader A_0)
	{
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		this.ᜀ(sprῖ.ᜂ(A_0));
		this.ᜀ(A_0.ReadInt16());
		short num = A_0.ReadInt16();
		this.ᜁ((num & 1) == 1);
		this.ᜀ((num & 2) == 2);
		this.ᜁ(sprῖ.ᜂ(A_0));
	}

	// Token: 0x060048B7 RID: 18615 RVA: 0x003A5E18 File Offset: 0x003A4E18
	protected override void ᜀ(BinaryWriter A_0)
	{
		for (;;)
		{
			IL_0018:
			sprῖ.ᜀ(A_0, this.ᜃ());
			sprῖ.ᜀ(A_0, (int)this.ᜀ());
			for (;;)
			{
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
						num = 1;
						continue;
					case 1:
						goto IL_0064;
					case 2:
						goto IL_006F;
					case 3:
						if (!this.ᜂ())
						{
							if (true)
							{
							}
							num = 0;
							continue;
						}
						num = 2;
						continue;
					}
					goto IL_0018;
				}
				IL_006F:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0085;
				}
			}
		}
		IL_0064:
		int num2 = 1;
		goto IL_008E;
		IL_0085:
		if (false)
		{
		}
		num2 = 0;
		IL_008E:
		short num3 = (short)(num2 | (this.ᜁ() ? 0 : 2));
		A_0.Write(num3);
		sprῖ.ᜀ(A_0, this.ᜄ());
	}

	// Token: 0x060048B8 RID: 18616 RVA: 0x003A5EDC File Offset: 0x003A4EDC
	internal void ᜁ(BinaryWriter A_0)
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_0073;
			case 2:
				IL_0034:
				this.ᜀ(A_0.BaseStream.Position);
				spr\u1CC6.ᜀ(this.ᜅ, A_0.BaseStream);
				this.ᜅ = null;
				num = 0;
				continue;
			}
			if (true)
			{
			}
			if (this.ᜅ != null)
			{
				num = 2;
				continue;
			}
			IL_0073:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0034;
			default:
				goto IL_0089;
			}
		}
		IL_0089:
		if (false)
		{
		}
	}

	// Token: 0x040034B6 RID: 13494
	private new long ᜀ;

	// Token: 0x040034B7 RID: 13495
	private short ᜁ;

	// Token: 0x040034B8 RID: 13496
	private bool ᜂ;

	// Token: 0x040034B9 RID: 13497
	private bool ᜃ;

	// Token: 0x040034BA RID: 13498
	private long ᜄ;

	// Token: 0x040034BB RID: 13499
	internal Stream ᜅ;
}
