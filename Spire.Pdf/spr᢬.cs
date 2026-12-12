using System;

// Token: 0x02000A75 RID: 2677
internal class spr\u18AC
{
	// Token: 0x06005377 RID: 21367 RVA: 0x00435054 File Offset: 0x00434054
	private spr\u18AC()
	{
	}

	// Token: 0x06005378 RID: 21368 RVA: 0x00435068 File Offset: 0x00434068
	public static void ᜁ()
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
	}

	// Token: 0x06005379 RID: 21369 RVA: 0x004350A4 File Offset: 0x004340A4
	public static DateTime ᜀ(int A_0, int A_1, int A_2, int A_3, int A_4, int A_5, int A_6)
	{
		DateTime dateTime;
		try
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
			dateTime = new DateTime(A_0, A_1, A_2, A_3, A_4, A_5, A_6);
		}
		catch (Exception)
		{
			dateTime = DateTime.MinValue;
		}
		return dateTime;
	}

	// Token: 0x0600537A RID: 21370 RVA: 0x0043510C File Offset: 0x0043410C
	public static DateTime ᜀ(long A_0, string A_1)
	{
		if (A_0 >= 0L)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
			{
				if (true)
				{
				}
				if (false)
				{
				}
				long num = A_0 + 504911232000000000L;
				return new DateTime(num, DateTimeKind.Utc);
			}
			}
		}
		throw new ArgumentOutOfRangeException(A_1);
	}

	// Token: 0x0600537B RID: 21371 RVA: 0x00435168 File Offset: 0x00434168
	public static long ᜀ(DateTime A_0, string A_1)
	{
		long num = A_0.Ticks - 504911232000000000L;
		if (num >= 0L)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (true)
				{
				}
				if (false)
				{
				}
				return num;
			}
		}
		throw new ArgumentOutOfRangeException(A_1);
	}

	// Token: 0x0600537C RID: 21372 RVA: 0x004351C4 File Offset: 0x004341C4
	public static DateTime ᜀ()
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
		return DateTime.Now;
	}

	// Token: 0x0600537D RID: 21373 RVA: 0x00435204 File Offset: 0x00434204
	public static DateTime ᜀ(DateTime A_0)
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
		return A_0.ToLocalTime();
	}

	// Token: 0x0600537E RID: 21374 RVA: 0x00435248 File Offset: 0x00434248
	// Note: this type is marked as 'beforefieldinit'.
	static spr\u18AC()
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
		spr\u18AC.ᜂ = new DateTime(2006, 1, 5, 19, 9, 1);
	}

	// Token: 0x04003BEC RID: 15340
	private const bool ᜀ = false;

	// Token: 0x04003BED RID: 15341
	private const long ᜁ = 504911232000000000L;

	// Token: 0x04003BEE RID: 15342
	private static readonly DateTime ᜂ;
}
