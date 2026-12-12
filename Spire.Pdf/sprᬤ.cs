using System;
using System.Collections;
using System.Text;

// Token: 0x020008CF RID: 2255
internal class sprᬤ
{
	// Token: 0x060045B2 RID: 17842 RVA: 0x0037C608 File Offset: 0x0037B608
	public float ᜂ()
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

	// Token: 0x060045B3 RID: 17843 RVA: 0x0037C64C File Offset: 0x0037B64C
	public void ᜀ(float A_0)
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

	// Token: 0x060045B4 RID: 17844 RVA: 0x0037C690 File Offset: 0x0037B690
	public void ᜀ(bool A_0)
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
		this.ᜂ = A_0;
	}

	// Token: 0x060045B5 RID: 17845 RVA: 0x0037C6D4 File Offset: 0x0037B6D4
	public ArrayList ᜁ()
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
		return this.ᜀ;
	}

	// Token: 0x060045B6 RID: 17846 RVA: 0x0037C718 File Offset: 0x0037B718
	public virtual string ᜀ()
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_0103;
		}
		if (false)
		{
		}
		StringBuilder stringBuilder;
		switch (0)
		{
		default:
		{
			stringBuilder = new StringBuilder();
			IEnumerator enumerator = this.ᜁ().GetEnumerator();
			try
			{
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_00BC;
					case 1:
					{
						if (!enumerator.MoveNext())
						{
							num = 4;
							continue;
						}
						object obj = enumerator.Current;
						stringBuilder.Append(obj.ToString());
						num = 2;
						continue;
					}
					case 2:
						goto IL_0097;
					case 4:
						num = 0;
						continue;
					}
					goto IL_006E;
					IL_0097:
					num = 1;
					continue;
					IL_006E:
					if (true)
					{
					}
					goto IL_0097;
				}
				IL_00BC:;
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
							goto IL_0100;
						case 1:
							disposable.Dispose();
							num = 0;
							continue;
						case 2:
							if (disposable != null)
							{
								num = 1;
								continue;
							}
							goto IL_0102;
						}
						break;
					}
				}
				IL_0100:
				IL_0102:;
			}
			break;
		}
		}
		IL_0103:
		return stringBuilder.ToString();
	}

	// Token: 0x04003269 RID: 12905
	private ArrayList ᜀ = new ArrayList();

	// Token: 0x0400326A RID: 12906
	private float ᜁ;

	// Token: 0x0400326B RID: 12907
	private bool ᜂ;
}
