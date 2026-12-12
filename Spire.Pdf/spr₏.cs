using System;
using System.Collections;
using System.IO;

// Token: 0x020009C0 RID: 2496
internal class spr\u208F : sprᲾ
{
	// Token: 0x06004CD8 RID: 19672 RVA: 0x003E86BC File Offset: 0x003E76BC
	internal ArrayList ᜀ()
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

	// Token: 0x06004CD9 RID: 19673 RVA: 0x003E8700 File Offset: 0x003E7700
	internal void ᜀ(ArrayList A_0)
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
		this.ᜁ = A_0;
	}

	// Token: 0x06004CDA RID: 19674 RVA: 0x003E8744 File Offset: 0x003E7744
	protected override void ᜀ(BinaryReader A_0)
	{
		for (;;)
		{
			this.ᜀ.ᜉ(A_0);
			int num = 3;
			for (;;)
			{
				int num2;
				switch (num)
				{
				case 0:
				{
					if (num2 >= this.ᜀ.ᜀ())
					{
						num = 4;
						continue;
					}
					sprᠤ sprᠤ = new sprᠤ();
					sprᠤ.ᜉ(A_0);
					this.ᜁ.Add(sprᠤ);
					num2++;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0034;
					default:
						if (false)
						{
						}
						num = 5;
						continue;
					}
					break;
				}
				case 1:
					goto IL_00AC;
				case 2:
					return;
				case 3:
					goto IL_0034;
				case 4:
					return;
				case 5:
					goto IL_00AC;
				}
				break;
				IL_0034:
				if (this.ᜀ.ᜀ() == 0)
				{
					num = 2;
					continue;
				}
				num2 = 0;
				num = 1;
				continue;
				IL_00AC:
				if (true)
				{
				}
				num = 0;
			}
		}
	}

	// Token: 0x06004CDB RID: 19675 RVA: 0x003E8830 File Offset: 0x003E7830
	internal void ᜁ(BinaryWriter A_0)
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			return;
		}
		if (false)
		{
		}
		IEnumerator enumerator = this.ᜀ().GetEnumerator();
		try
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0099;
				case 3:
				{
					if (!enumerator.MoveNext())
					{
						num = 4;
						continue;
					}
					sprᠤ sprᠤ = (sprᠤ)enumerator.Current;
					sprᠤ.ᜁ(A_0);
					num = 1;
					continue;
				}
				case 4:
					num = 0;
					continue;
				}
				IL_0077:
				num = 3;
				continue;
				goto IL_0077;
			}
			IL_0099:;
		}
		finally
		{
			for (;;)
			{
				IDisposable disposable = enumerator as IDisposable;
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (disposable != null)
						{
							num = 1;
							continue;
						}
						goto IL_00E3;
					case 1:
						if (true)
						{
						}
						disposable.Dispose();
						num = 2;
						continue;
					case 2:
						goto IL_00E1;
					}
					break;
				}
			}
			IL_00E1:
			IL_00E3:;
		}
	}

	// Token: 0x06004CDC RID: 19676 RVA: 0x003E8934 File Offset: 0x003E7934
	protected override void ᜀ(BinaryWriter A_0)
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			return;
		}
		if (true)
		{
		}
		if (false)
		{
		}
		this.ᜀ.ᜀ(this.ᜀ().Count);
		this.ᜀ.ᜉ(A_0);
		IEnumerator enumerator = this.ᜀ().GetEnumerator();
		try
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					num = 3;
					continue;
				case 1:
				{
					if (!enumerator.MoveNext())
					{
						num = 0;
						continue;
					}
					sprᠤ sprᠤ = (sprᠤ)enumerator.Current;
					sprᠤ.ᜉ(A_0);
					num = 4;
					continue;
				}
				case 3:
					goto IL_00C3;
				}
				IL_00A1:
				num = 1;
				continue;
				goto IL_00A1;
			}
			IL_00C3:;
		}
		finally
		{
			for (;;)
			{
				IDisposable disposable = enumerator as IDisposable;
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						disposable.Dispose();
						num = 1;
						continue;
					case 1:
						goto IL_0103;
					case 2:
						if (disposable != null)
						{
							num = 0;
							continue;
						}
						goto IL_0105;
					}
					break;
				}
			}
			IL_0103:
			IL_0105:;
		}
	}

	// Token: 0x0400371C RID: 14108
	private new readonly sprᡨ ᜀ = new sprᡨ();

	// Token: 0x0400371D RID: 14109
	private ArrayList ᜁ = new ArrayList();
}
