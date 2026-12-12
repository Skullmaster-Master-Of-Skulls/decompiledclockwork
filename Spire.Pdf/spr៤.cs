using System;
using System.IO;
using System.Threading;

// Token: 0x02000415 RID: 1045
internal class spr៤
{
	// Token: 0x06001A8B RID: 6795 RVA: 0x00150938 File Offset: 0x0014F938
	protected spr៤(spr\u20DA A_0)
	{
		this.ᜀ = true;
		this.ᜁ = A_0;
		this.ᜂ = new spr\u2579(null, A_0);
	}

	// Token: 0x06001A8C RID: 6796 RVA: 0x00150974 File Offset: 0x0014F974
	public spr៤(spr\u2579 A_0, uint A_1, uint A_2, uint A_3)
	{
		this.ᜀ = false;
		this.ᜂ = A_0;
		this.ᜁ = A_0.ᜁ();
		this.ᜃ = A_1;
		this.ᜄ = A_2;
		this.ᜅ = A_3;
	}

	// Token: 0x06001A8D RID: 6797 RVA: 0x001509C4 File Offset: 0x0014F9C4
	public spr\u20DA ᜣ()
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

	// Token: 0x06001A8E RID: 6798 RVA: 0x00150A08 File Offset: 0x0014FA08
	public spr\u2579 ᜥ()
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

	// Token: 0x06001A8F RID: 6799 RVA: 0x00150A4C File Offset: 0x0014FA4C
	protected bool ᜤ()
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

	// Token: 0x06001A90 RID: 6800 RVA: 0x00150A90 File Offset: 0x0014FA90
	protected void ᜀ(bool A_0)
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
		this.ᜀ = A_0;
	}

	// Token: 0x06001A91 RID: 6801 RVA: 0x00150AD4 File Offset: 0x0014FAD4
	private uint ᜀ()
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

	// Token: 0x06001A92 RID: 6802 RVA: 0x00150B18 File Offset: 0x0014FB18
	public uint ᜨ()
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

	// Token: 0x06001A93 RID: 6803 RVA: 0x00150B5C File Offset: 0x0014FB5C
	protected uint ᜦ()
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
		return this.ᜅ;
	}

	// Token: 0x06001A94 RID: 6804 RVA: 0x00150BA0 File Offset: 0x0014FBA0
	protected void ᜧ()
	{
		int num = 1;
		for (;;)
		{
			object obj;
			switch (num)
			{
			case 0:
				try
				{
					num = 1;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_016A;
						case 2:
							try
							{
								num = 3;
								for (;;)
								{
									spr\u2545 spr_u;
									switch (num)
									{
									case 0:
										goto IL_010E;
									case 1:
										goto IL_013F;
									case 2:
										try
										{
											this.ᜁ(spr_u);
											goto IL_0134;
										}
										finally
										{
											num = 2;
											for (;;)
											{
												switch (num)
												{
												case 0:
													switch ((1 == 1) ? 1 : 0)
													{
													case 0:
													case 2:
														break;
													default:
														goto IL_0105;
													}
													break;
												case 1:
													((IDisposable)spr_u).Dispose();
													num = 0;
													continue;
												}
												IL_00D4:
												if (spr_u != null)
												{
													num = 1;
													continue;
												}
												goto IL_010D;
												goto IL_00D4;
											}
											IL_0105:
											if (false)
											{
											}
											IL_010D:;
										}
										goto IL_010E;
									case 4:
										goto IL_0134;
									}
									if (!this.ᜤ())
									{
										num = 0;
										continue;
									}
									this.ᜁ(null);
									num = 4;
									continue;
									IL_010E:
									spr_u = new spr\u2545(this.ᜥ().ᜀ().ᜁ());
									num = 2;
									continue;
									IL_0134:
									num = 1;
								}
								IL_013F:;
							}
							catch (EndOfStreamException)
							{
								if (spr\u23A2.ᜀ().ᜂ() != spr\u23A2.ParsingStrictness.Tolerant)
								{
									throw;
								}
							}
							finally
							{
								this.ᜇ = true;
							}
							goto IL_015F;
						}
						if (!this.ᜇ)
						{
							num = 2;
							continue;
						}
						IL_015F:
						num = 0;
					}
					IL_016A:
					return;
				}
				finally
				{
					if (true)
					{
					}
					Monitor.Exit(obj);
				}
				goto IL_017B;
			case 2:
				goto IL_017B;
			}
			if (!this.ᜇ)
			{
				num = 2;
				continue;
			}
			break;
			IL_017B:
			Monitor.Enter(obj = this.ᜆ);
			num = 0;
		}
	}

	// Token: 0x06001A95 RID: 6805 RVA: 0x00150DB4 File Offset: 0x0014FDB4
	protected virtual void ᜁ(spr\u2545 A_0)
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
	}

	// Token: 0x06001A96 RID: 6806 RVA: 0x00150DF0 File Offset: 0x0014FDF0
	internal virtual bool ᜑ()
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
		return true;
	}

	// Token: 0x06001A97 RID: 6807 RVA: 0x00150E2C File Offset: 0x0014FE2C
	internal virtual void ᜀ(spr\u2545 A_0)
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

	// Token: 0x06001A98 RID: 6808 RVA: 0x00150E68 File Offset: 0x0014FE68
	internal virtual void ᜀ(out byte[] A_0, out uint A_1, out uint A_2)
	{
		try
		{
			spr\u2545 spr_u = new spr\u2545(this.ᜥ().ᜀ().ᜁ());
			try
			{
				if (true)
				{
				}
				spr_u.ᜀ((long)((ulong)this.ᜨ()));
				A_0 = spr_u.ᜁ((int)this.ᜦ());
				A_1 = this.ᜦ();
				A_2 = this.ᜃ;
			}
			finally
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						((IDisposable)spr_u).Dispose();
						num = 2;
						continue;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_009A;
						}
						break;
					}
					IL_0069:
					if (spr_u != null)
					{
						num = 0;
						continue;
					}
					goto IL_00A2;
					goto IL_0069;
				}
				IL_009A:
				if (false)
				{
				}
				IL_00A2:;
			}
		}
		catch (EndOfStreamException)
		{
			if (spr\u23A2.ᜀ().ᜂ() != spr\u23A2.ParsingStrictness.Tolerant)
			{
				throw;
			}
			A_0 = new byte[0];
			A_1 = 0U;
			A_2 = this.ᜀ(A_0);
		}
	}

	// Token: 0x06001A99 RID: 6809 RVA: 0x00150F6C File Offset: 0x0014FF6C
	protected void ᜀ(spr\u21CE A_0, MemoryStream A_1, out byte[] A_2, out uint A_3, out uint A_4)
	{
		for (;;)
		{
			A_3 = (uint)A_0.ᜂ();
			int num = 1;
			for (;;)
			{
				if (true)
				{
				}
				switch (num)
				{
				case 0:
					goto IL_005A;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						goto IL_005A;
					}
					break;
				case 2:
					if (A_0.ᜂ() % 4L == 0L)
					{
						num = 3;
						continue;
					}
					A_0.ᜁ(0);
					num = 0;
					continue;
				case 3:
					goto IL_0077;
				}
				break;
				IL_005A:
				num = 2;
			}
		}
		IL_0077:
		A_1.Close();
		A_2 = A_1.ToArray();
		A_4 = this.ᜀ(A_2);
	}

	// Token: 0x06001A9A RID: 6810 RVA: 0x00151020 File Offset: 0x00150020
	protected uint ᜀ(byte[] A_0)
	{
		switch (0)
		{
		default:
		{
			int num2;
			int num3;
			int num4;
			int num5;
			for (;;)
			{
				IL_0043:
				int num = A_0.Length / 4;
				num2 = 0;
				num3 = 0;
				num4 = 0;
				num5 = 0;
				int num6 = 0;
				int num7 = 0;
				int num8 = 3;
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						switch (num8)
						{
						case 0:
							goto IL_006D;
						case 1:
							goto IL_0084;
						case 2:
							if (num7 >= num)
							{
								num8 = 1;
								continue;
							}
							if (true)
							{
							}
							num5 += (int)(A_0[num6++] & byte.MaxValue);
							num4 += (int)(A_0[num6++] & byte.MaxValue);
							num3 += (int)(A_0[num6++] & byte.MaxValue);
							num2 += (int)(A_0[num6++] & byte.MaxValue);
							num7++;
							goto IL_00DE;
						case 3:
							goto IL_006D;
						}
						goto IL_0043;
						IL_006D:
						num8 = 2;
						continue;
					}
					IL_00DE:
					num8 = 0;
				}
			}
			IL_0084:
			return (uint)(num2 + (num3 << 8) + (num4 << 16) + (num5 << 24));
		}
		}
	}

	// Token: 0x040018DF RID: 6367
	private bool ᜀ;

	// Token: 0x040018E0 RID: 6368
	private spr\u20DA ᜁ;

	// Token: 0x040018E1 RID: 6369
	private spr\u2579 ᜂ;

	// Token: 0x040018E2 RID: 6370
	private uint ᜃ;

	// Token: 0x040018E3 RID: 6371
	private uint ᜄ;

	// Token: 0x040018E4 RID: 6372
	private uint ᜅ;

	// Token: 0x040018E5 RID: 6373
	private object ᜆ = new object();

	// Token: 0x040018E6 RID: 6374
	private bool ᜇ;
}
