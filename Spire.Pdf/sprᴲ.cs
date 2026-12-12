using System;
using System.IO;

// Token: 0x02000B87 RID: 2951
internal class spr\u1D32 : sprᲾ
{
	// Token: 0x06005C5A RID: 23642 RVA: 0x0049E28C File Offset: 0x0049D28C
	internal bool ᜀ()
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

	// Token: 0x06005C5B RID: 23643 RVA: 0x0049E2D0 File Offset: 0x0049D2D0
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
		this.ᜀ = A_0;
	}

	// Token: 0x06005C5C RID: 23644 RVA: 0x0049E314 File Offset: 0x0049D314
	internal spr\u24E1 ᜁ()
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

	// Token: 0x06005C5D RID: 23645 RVA: 0x0049E358 File Offset: 0x0049D358
	internal void ᜀ(spr\u24E1 A_0)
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

	// Token: 0x06005C5E RID: 23646 RVA: 0x0049E39C File Offset: 0x0049D39C
	protected override void ᜀ(BinaryReader A_0)
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				return;
			case 1:
				if (spr\u1A8A.ᜀ(spr\u24E1.ᜀ(), A_0))
				{
					num = 3;
					continue;
				}
				return;
			case 3:
				this.ᜀ(new spr\u24E1());
				this.ᜁ().ᜉ(A_0);
				goto IL_006C;
			}
			goto IL_0020;
			IL_006C:
			num = 0;
			continue;
			IL_0020:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_006C;
			}
			if (false)
			{
			}
			this.ᜀ(A_0.ReadByte() == 1);
			if (true)
			{
			}
			num = 1;
		}
	}

	// Token: 0x06005C5F RID: 23647 RVA: 0x0049E454 File Offset: 0x0049D454
	protected override void ᜀ(BinaryWriter A_0)
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				return;
			case 1:
				if (this.ᜁ() != null)
				{
					num = 3;
					continue;
				}
				return;
			case 3:
				this.ᜁ().ᜉ(A_0);
				goto IL_0068;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0068:
				num = 0;
				continue;
			}
			if (true)
			{
			}
			if (false)
			{
			}
			A_0.Write(this.ᜀ() ? 1 : 0);
			num = 1;
		}
	}

	// Token: 0x04003FDE RID: 16350
	private new bool ᜀ;

	// Token: 0x04003FDF RID: 16351
	private spr\u24E1 ᜁ;
}
