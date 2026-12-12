using System;
using System.Threading;

// Token: 0x02000AE7 RID: 2791
internal abstract class spr\u23E5
{
	// Token: 0x0600576D RID: 22381 RVA: 0x0045E4FC File Offset: 0x0045D4FC
	public bool ᜁ()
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
		return this.ᜀ.IsAlive;
	}

	// Token: 0x0600576E RID: 22382 RVA: 0x0045E544 File Offset: 0x0045D544
	public void ᜀ()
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
		this.ᜀ = new Thread(new ThreadStart(this.ᜂ));
		this.ᜀ.Start();
	}

	// Token: 0x0600576F RID: 22383 RVA: 0x0045E5A4 File Offset: 0x0045D5A4
	public void ᜃ()
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_005F:
			if (true)
			{
			}
			num = 1;
			break;
		default:
			if (false)
			{
			}
			num = 2;
			break;
		}
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_0052;
			case 1:
				return;
			}
			if (this.ᜀ == null)
			{
				return;
			}
			num = 0;
		}
		IL_0052:
		this.ᜀ.Join();
		goto IL_005F;
	}

	// Token: 0x06005770 RID: 22384
	protected abstract void ᜂ();

	// Token: 0x04003DE7 RID: 15847
	private Thread ᜀ;
}
