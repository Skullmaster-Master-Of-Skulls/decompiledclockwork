using System;
using System.Collections;
using System.Drawing;

// Token: 0x0200057C RID: 1404
internal class sprᡸ
{
	// Token: 0x0600265B RID: 9819 RVA: 0x001D5818 File Offset: 0x001D4818
	public sprᡸ(string A_0)
	{
		this.ᜀ = A_0;
		this.ᜄ = new Hashtable();
	}

	// Token: 0x0600265C RID: 9820 RVA: 0x001D5840 File Offset: 0x001D4840
	public string ᜂ()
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

	// Token: 0x0600265D RID: 9821 RVA: 0x001D5884 File Offset: 0x001D4884
	public int ᜁ()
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
		return this.ᜄ.Count;
	}

	// Token: 0x0600265E RID: 9822 RVA: 0x001D58CC File Offset: 0x001D48CC
	public bool ᜀ()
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

	// Token: 0x0600265F RID: 9823 RVA: 0x001D5910 File Offset: 0x001D4910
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
		this.ᜁ = A_0;
	}

	// Token: 0x06002660 RID: 9824 RVA: 0x001D5954 File Offset: 0x001D4954
	public void ᜀ(object A_0)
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

	// Token: 0x06002661 RID: 9825 RVA: 0x001D5998 File Offset: 0x001D4998
	public void ᜀ(spr\u24A2 A_0)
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
		this.ᜄ[A_0.ᜟ()] = A_0;
	}

	// Token: 0x06002662 RID: 9826 RVA: 0x001D59EC File Offset: 0x001D49EC
	public void ᜀ(byte[] A_0)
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

	// Token: 0x06002663 RID: 9827 RVA: 0x001D5A30 File Offset: 0x001D4A30
	public void ᜀ(spr\u24A2 A_0, FontStyle A_1)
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
		this.ᜄ[A_1] = A_0;
	}

	// Token: 0x06002664 RID: 9828 RVA: 0x001D5A80 File Offset: 0x001D4A80
	public spr\u24A2 ᜀ(FontStyle A_0, bool A_1)
	{
		switch (0)
		{
		default:
		{
			spr\u24A2 spr_u24A;
			for (;;)
			{
				spr_u24A = (spr\u24A2)this.ᜄ[A_0];
				int num = 7;
				for (;;)
				{
					switch (num)
					{
					case 0:
						return spr_u24A;
					case 1:
					{
						if (spr_u24A != null)
						{
							num = 10;
							continue;
						}
						IEnumerator enumerator = this.ᜄ.Values.GetEnumerator();
						num = 12;
						continue;
					}
					case 2:
						return spr_u24A;
					case 3:
						return spr_u24A;
					case 4:
					{
						if (spr_u24A != null)
						{
							num = 8;
							continue;
						}
						FontStyle fontStyle = FontStyle.Regular;
						spr_u24A = (spr\u24A2)this.ᜄ[fontStyle];
						num = 1;
						continue;
					}
					case 5:
						goto IL_0239;
					case 6:
					{
						if (spr_u24A != null)
						{
							num = 2;
							continue;
						}
						FontStyle fontStyle = A_0 & ~FontStyle.Italic;
						spr_u24A = (spr\u24A2)this.ᜄ[fontStyle];
						num = 9;
						continue;
					}
					case 7:
						if (spr_u24A != null)
						{
							num = 3;
							continue;
						}
						goto IL_021B;
					case 8:
						return spr_u24A;
					case 9:
					{
						if (spr_u24A != null)
						{
							num = 13;
							continue;
						}
						FontStyle fontStyle = A_0 & ~FontStyle.Bold;
						spr_u24A = (spr\u24A2)this.ᜄ[fontStyle];
						num = 4;
						continue;
					}
					case 10:
						goto IL_00BE;
					case 11:
					{
						if (A_1)
						{
							num = 5;
							continue;
						}
						FontStyle fontStyle = A_0 & ~FontStyle.Underline;
						spr_u24A = (spr\u24A2)this.ᜄ[fontStyle];
						num = 14;
						continue;
					}
					case 12:
						goto IL_0146;
						try
						{
							spr\u24A2 spr_u24A2;
							for (;;)
							{
								IL_0146:
								num = 0;
								for (;;)
								{
									switch (num)
									{
									case 1:
										num = 3;
										continue;
									case 2:
										goto IL_01BF;
									case 3:
										goto IL_01CD;
									case 4:
										switch ((1 == 1) ? 1 : 0)
										{
										case 0:
										case 2:
											goto IL_0146;
										default:
										{
											if (false)
											{
											}
											IEnumerator enumerator;
											if (!enumerator.MoveNext())
											{
												num = 1;
												continue;
											}
											object obj = enumerator.Current;
											spr_u24A2 = (spr\u24A2)obj;
											num = 2;
											continue;
										}
										}
										break;
									}
									num = 4;
								}
							}
							IL_01BF:
							return spr_u24A2;
							IL_01CD:
							goto IL_02A1;
						}
						finally
						{
							for (;;)
							{
								IEnumerator enumerator;
								IDisposable disposable = enumerator as IDisposable;
								num = 0;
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
										goto IL_021A;
									case 1:
										disposable.Dispose();
										num = 2;
										continue;
									case 2:
										goto IL_0218;
									}
									break;
								}
							}
							IL_0218:
							IL_021A:;
						}
						goto IL_021B;
					case 13:
						return spr_u24A;
					case 14:
					{
						if (spr_u24A != null)
						{
							num = 0;
							continue;
						}
						FontStyle fontStyle = A_0 & ~FontStyle.Strikeout;
						spr_u24A = (spr\u24A2)this.ᜄ[fontStyle];
						num = 6;
						continue;
					}
					}
					break;
					IL_021B:
					num = 11;
				}
			}
			return spr_u24A;
			IL_00BE:
			if (true)
			{
			}
			return spr_u24A;
			IL_0239:
			return null;
			IL_02A1:
			return null;
		}
		}
	}

	// Token: 0x04001F3D RID: 7997
	private readonly string ᜀ;

	// Token: 0x04001F3E RID: 7998
	private bool ᜁ;

	// Token: 0x04001F3F RID: 7999
	internal object ᜂ;

	// Token: 0x04001F40 RID: 8000
	internal byte[] ᜃ;

	// Token: 0x04001F41 RID: 8001
	private readonly Hashtable ᜄ;
}
