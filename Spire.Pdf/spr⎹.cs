using System;
using System.Collections;
using System.IO;

// Token: 0x0200094A RID: 2378
internal class spr\u23B9 : sprᲾ
{
	// Token: 0x060048DC RID: 18652 RVA: 0x003A6BE4 File Offset: 0x003A5BE4
	public ArrayList ᜀ()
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

	// Token: 0x060048DD RID: 18653 RVA: 0x003A6C28 File Offset: 0x003A5C28
	public byte[] ᜁ()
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

	// Token: 0x060048DE RID: 18654 RVA: 0x003A6C6C File Offset: 0x003A5C6C
	public void ᜀ(byte[] A_0)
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

	// Token: 0x060048DF RID: 18655 RVA: 0x003A6CB0 File Offset: 0x003A5CB0
	public spr\u23B9(int A_0, int A_1)
	{
		this.ᜂ = A_1;
	}

	// Token: 0x060048E0 RID: 18656 RVA: 0x003A6CD8 File Offset: 0x003A5CD8
	public spr\u23B9()
	{
	}

	// Token: 0x060048E1 RID: 18657 RVA: 0x003A6CF8 File Offset: 0x003A5CF8
	protected override void ᜀ(BinaryReader A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				long position = A_0.BaseStream.Position;
				int num = 0;
				int num2 = 3;
				for (;;)
				{
					IEnumerator enumerator;
					switch (num2)
					{
					case 0:
					{
						if (true)
						{
						}
						if (num >= this.ᜂ)
						{
							num2 = 4;
							continue;
						}
						spr\u2331 spr_u = new spr\u2331();
						spr_u.ᜉ(A_0);
						this.ᜀ().Add(spr_u);
						num++;
						num2 = 2;
						continue;
					}
					case 1:
						try
						{
							num2 = 13;
							for (;;)
							{
								spr\u2331 spr_u2;
								switch (num2)
								{
								case 0:
									num2 = 6;
									continue;
								case 1:
									num2 = 8;
									continue;
								case 3:
									spr_u2.ᜀ().ᜀ(new spr\u2538((int)spr_u2.ᜁ()));
									num2 = 17;
									continue;
								case 4:
									goto IL_00CD;
								case 5:
									num2 = 19;
									continue;
								case 6:
									if (spr_u2.ᜁ() > 0L)
									{
										num2 = 15;
										continue;
									}
									break;
								case 7:
									goto IL_00CD;
								case 8:
								{
									spr\u1A67.Properties properties;
									if (properties != spr\u1A67.Properties.pGuides)
									{
										num2 = 16;
										continue;
									}
									spr_u2.ᜀ().ᜀ(new sprᴕ());
									num2 = 7;
									continue;
								}
								case 9:
									num2 = 11;
									continue;
								case 10:
									goto IL_00CD;
								case 11:
								{
									spr\u1A67.Properties properties;
									if (properties != spr\u1A67.Properties.pConnectionSites)
									{
										num2 = 1;
										continue;
									}
									spr_u2.ᜀ().ᜀ(new spr\u21C7());
									num2 = 10;
									continue;
								}
								case 12:
									if (!enumerator.MoveNext())
									{
										num2 = 5;
										continue;
									}
									spr_u2 = (spr\u2331)enumerator.Current;
									num2 = 14;
									continue;
								case 14:
									if (spr_u2.ᜀ().ᜂ())
									{
										num2 = 0;
										continue;
									}
									break;
								case 15:
								{
									spr\u1A67.Properties properties = spr_u2.ᜀ().ᜀ();
									num2 = 20;
									continue;
								}
								case 16:
									num2 = 3;
									continue;
								case 17:
									goto IL_00CD;
								case 18:
									goto IL_00CD;
								case 19:
									goto IL_02AA;
								case 20:
								{
									spr\u1A67.Properties properties;
									switch (properties)
									{
									case spr\u1A67.Properties.pVertices:
										spr_u2.ᜀ().ᜀ(new spr\u1737());
										num2 = 18;
										continue;
									case spr\u1A67.Properties.pSegmentInfo:
										spr_u2.ᜀ().ᜀ(new spr\u197D());
										num2 = 4;
										continue;
									default:
										num2 = 9;
										continue;
									}
									break;
								}
								}
								goto IL_00AD;
								IL_00CD:
								spr_u2.ᜀ().ᜁ().ᜉ(A_0);
								num2 = 2;
								continue;
								IL_0174:
								num2 = 12;
								continue;
								IL_00AD:
								goto IL_0174;
							}
							IL_02AA:
							return;
						}
						finally
						{
							for (;;)
							{
								IL_02E0:
								IDisposable disposable = enumerator as IDisposable;
								num2 = 1;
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
										switch (num2)
										{
										case 0:
											goto IL_0310;
										case 1:
											goto IL_02F1;
										case 2:
											disposable.Dispose();
											num2 = 0;
											continue;
										}
										goto IL_02E0;
									}
									IL_02F1:
									if (disposable == null)
									{
										goto IL_0312;
									}
									num2 = 2;
								}
							}
							IL_0310:
							IL_0312:;
						}
						goto IL_0313;
					case 2:
						goto IL_0366;
					case 3:
						goto IL_0366;
					case 4:
						goto IL_0313;
					}
					break;
					IL_0313:
					enumerator = this.ᜀ().GetEnumerator();
					num2 = 1;
					continue;
					IL_0366:
					num2 = 0;
				}
			}
			return;
		}
	}

	// Token: 0x060048E2 RID: 18658 RVA: 0x003A70B4 File Offset: 0x003A60B4
	protected override void ᜀ(BinaryWriter A_0)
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
			switch (0)
			{
			default:
			{
				IEnumerator enumerator = this.ᜀ().GetEnumerator();
				try
				{
					int num = 4;
					for (;;)
					{
						switch (num)
						{
						case 1:
						{
							if (!enumerator.MoveNext())
							{
								num = 3;
								continue;
							}
							spr\u2331 spr_u = (spr\u2331)enumerator.Current;
							spr_u.ᜉ(A_0);
							num = 0;
							continue;
						}
						case 2:
							goto IL_01ED;
						case 3:
							num = 2;
							continue;
						}
						IL_01AA:
						num = 1;
						continue;
						goto IL_01AA;
					}
					IL_01ED:
					break;
				}
				finally
				{
					for (;;)
					{
						IDisposable disposable = enumerator as IDisposable;
						int num = 1;
						for (;;)
						{
							switch (num)
							{
							case 0:
								disposable.Dispose();
								num = 2;
								continue;
							case 1:
								if (disposable != null)
								{
									num = 0;
									continue;
								}
								goto IL_0236;
							case 2:
								goto IL_0234;
							}
							break;
						}
					}
					IL_0234:
					IL_0236:;
				}
				return;
			}
			}
			break;
		}
		for (;;)
		{
			if (true)
			{
			}
			IEnumerator enumerator2 = this.ᜀ().GetEnumerator();
			try
			{
				int num = 7;
				for (;;)
				{
					switch (num)
					{
					case 1:
						goto IL_011A;
					case 2:
						num = 1;
						continue;
					case 3:
					{
						if (!enumerator2.MoveNext())
						{
							num = 2;
							continue;
						}
						spr\u2331 spr_u2 = (spr\u2331)enumerator2.Current;
						num = 4;
						continue;
					}
					case 4:
					{
						spr\u2331 spr_u2;
						if (spr_u2.ᜀ().ᜂ())
						{
							num = 8;
							continue;
						}
						break;
					}
					case 5:
					{
						spr\u2331 spr_u2;
						if (spr_u2.ᜀ().ᜁ() != null)
						{
							num = 6;
							continue;
						}
						break;
					}
					case 6:
					{
						spr\u2331 spr_u2;
						spr_u2.ᜀ().ᜁ().ᜉ(A_0);
						num = 0;
						continue;
					}
					case 8:
						num = 5;
						continue;
					}
					IL_0099:
					num = 3;
					continue;
					goto IL_0099;
				}
				IL_011A:
				break;
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable2 = enumerator2 as IDisposable;
					int num = 0;
					for (;;)
					{
						switch (num)
						{
						case 0:
							if (disposable2 != null)
							{
								num = 1;
								continue;
							}
							goto IL_0167;
						case 1:
							disposable2.Dispose();
							num = 2;
							continue;
						case 2:
							goto IL_0165;
						}
						break;
					}
				}
				IL_0165:
				IL_0167:;
			}
		}
	}

	// Token: 0x040034C5 RID: 13509
	private new ArrayList ᜀ = new ArrayList();

	// Token: 0x040034C6 RID: 13510
	private byte[] ᜁ;

	// Token: 0x040034C7 RID: 13511
	private int ᜂ;
}
