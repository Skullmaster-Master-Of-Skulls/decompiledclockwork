using System;
using System.Collections;
using System.Runtime.InteropServices;
using System.Text;

// Token: 0x0200013F RID: 319
internal class spr\u19F3 : sprᠺ
{
	// Token: 0x060007D1 RID: 2001 RVA: 0x0004E688 File Offset: 0x0004D688
	public spr\u19F3(ushort A_0, ushort A_1)
		: base(A_0, A_1)
	{
	}

	// Token: 0x060007D2 RID: 2002 RVA: 0x0004E6A8 File Offset: 0x0004D6A8
	public unsafe override void ᜀ(sprḗ A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				uint num = 0U;
				StringBuilder stringBuilder = new StringBuilder();
				base.ᜂ((ushort)this.ᜀ.ᜁ());
				sprᮌ.ᜀ(61451, base.ᜆ(), base.ᜄ(), this.ᜀ() - sizeof(spr\u1CC5), A_0);
				IEnumerator enumerator = this.ᜀ.ᜂ();
				if (true)
				{
				}
				int num2 = 3;
				for (;;)
				{
					byte[] array;
					switch (num2)
					{
					case 0:
						if (stringBuilder.Length > 0)
						{
							num2 = 2;
							continue;
						}
						return;
					case 1:
						return;
					case 2:
						goto IL_0255;
					case 3:
						try
						{
							num2 = 8;
							for (;;)
							{
								spr\u17D3 spr_u17D;
								switch (num2)
								{
								case 0:
									num2 = 6;
									continue;
								case 2:
									goto IL_0159;
								case 3:
									stringBuilder.Append('\0');
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_00F9;
									default:
										if (false)
										{
										}
										num2 = 2;
										continue;
									}
									break;
								case 4:
									if ((spr_u17D.ᜁ() & 32768) != 0)
									{
										num2 = 0;
										continue;
									}
									break;
								case 5:
									num2 = 9;
									continue;
								case 6:
									if (stringBuilder.Length > 0)
									{
										num2 = 3;
										continue;
									}
									goto IL_0159;
								case 7:
									if (!enumerator.MoveNext())
									{
										num2 = 5;
										continue;
									}
									goto IL_00F9;
								case 9:
									goto IL_0207;
								}
								goto IL_00F4;
								IL_00F9:
								spr_u17D = (spr\u17D3)enumerator.Current;
								array = BitConverter.GetBytes(spr_u17D.ᜁ());
								A_0.ᜁ(array, array.Length);
								array = BitConverter.GetBytes(spr_u17D.ᜂ());
								A_0.ᜁ(array, array.Length);
								num2 = 4;
								continue;
								IL_0159:
								stringBuilder.Append(spr_u17D.ᜀ());
								num += spr_u17D.ᜂ();
								num2 = 1;
								continue;
								IL_017D:
								num2 = 7;
								continue;
								IL_00F4:
								goto IL_017D;
							}
							IL_0207:
							goto IL_0091;
						}
						finally
						{
							for (;;)
							{
								IDisposable disposable = enumerator as IDisposable;
								num2 = 1;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										goto IL_0252;
									case 1:
										if (disposable != null)
										{
											num2 = 2;
											continue;
										}
										goto IL_0254;
									case 2:
										disposable.Dispose();
										num2 = 0;
										continue;
									}
									break;
								}
							}
							IL_0252:
							IL_0254:;
						}
						goto IL_0255;
						IL_0091:
						num2 = 0;
						continue;
					}
					break;
					IL_0255:
					array = Encoding.Unicode.GetBytes(stringBuilder.ToString());
					A_0.ᜁ(array, (int)num);
					num2 = 1;
				}
			}
			return;
		}
	}

	// Token: 0x060007D3 RID: 2003 RVA: 0x0004E950 File Offset: 0x0004D950
	public unsafe override void ᜀ(byte[] A_0, ref int A_1)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int num = 0;
				StringBuilder stringBuilder = new StringBuilder();
				base.ᜂ((ushort)this.ᜀ.ᜁ());
				sprᮌ.ᜀ(61451, base.ᜆ(), base.ᜄ(), this.ᜀ() - sizeof(spr\u1CC5), A_0, ref A_1);
				IEnumerator enumerator = this.ᜀ.ᜂ();
				if (true)
				{
				}
				int num2 = 0;
				for (;;)
				{
					byte[] array;
					switch (num2)
					{
					case 0:
						try
						{
							num2 = 5;
							for (;;)
							{
								spr\u17D3 spr_u17D;
								switch (num2)
								{
								case 0:
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_0186;
									default:
										if (false)
										{
										}
										stringBuilder.Append(spr_u17D.ᜀ());
										num += (int)spr_u17D.ᜂ();
										num2 = 3;
										continue;
									}
									break;
								case 1:
									if ((spr_u17D.ᜁ() & 32768) != 0)
									{
										num2 = 0;
										continue;
									}
									break;
								case 2:
									num2 = 6;
									continue;
								case 4:
									goto IL_0186;
								case 6:
									goto IL_01D0;
								}
								goto IL_00E9;
								IL_0186:
								if (!enumerator.MoveNext())
								{
									num2 = 2;
									continue;
								}
								spr_u17D = (spr\u17D3)enumerator.Current;
								array = BitConverter.GetBytes(spr_u17D.ᜁ());
								Array.Copy(array, 0, A_0, A_1, array.Length);
								A_1 += 2;
								array = BitConverter.GetBytes(spr_u17D.ᜂ());
								Array.Copy(array, 0, A_0, A_1, array.Length);
								A_1 += 4;
								num2 = 1;
								continue;
								IL_017A:
								num2 = 4;
								continue;
								IL_00E9:
								goto IL_017A;
							}
							IL_01D0:
							goto IL_0092;
						}
						finally
						{
							for (;;)
							{
								IDisposable disposable = enumerator as IDisposable;
								num2 = 0;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										if (disposable != null)
										{
											num2 = 2;
											continue;
										}
										goto IL_021D;
									case 1:
										goto IL_021B;
									case 2:
										disposable.Dispose();
										num2 = 1;
										continue;
									}
									break;
								}
							}
							IL_021B:
							IL_021D:;
						}
						goto IL_021E;
						IL_0092:
						num2 = 3;
						continue;
					case 1:
						goto IL_021E;
					case 2:
						return;
					case 3:
						if (stringBuilder.Length > 0)
						{
							num2 = 1;
							continue;
						}
						return;
					}
					break;
					IL_021E:
					array = Encoding.Unicode.GetBytes(stringBuilder.ToString());
					Array.Copy(array, 0, A_0, A_1, num);
					A_1 += num;
					num2 = 2;
				}
			}
			return;
		}
	}

	// Token: 0x060007D4 RID: 2004 RVA: 0x0004EBC8 File Offset: 0x0004DBC8
	public unsafe override int ᜀ()
	{
		switch (0)
		{
		default:
		{
			int num = sizeof(spr\u1CC5);
			IEnumerator enumerator = this.ᜀ.ᜂ();
			try
			{
				int num2 = 5;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						if (!enumerator.MoveNext())
						{
							num2 = 1;
							continue;
						}
						spr\u17D3 spr_u17D = (spr\u17D3)enumerator.Current;
						num += sizeof(spr\u19F3.ᜀ);
						num2 = 4;
						continue;
					}
					case 1:
						num2 = 3;
						continue;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_00DF;
						}
						break;
					case 4:
					{
						spr\u17D3 spr_u17D;
						if ((spr_u17D.ᜁ() & 32768) != 0)
						{
							num2 = 6;
							continue;
						}
						break;
					}
					case 6:
					{
						spr\u17D3 spr_u17D;
						num += (int)spr_u17D.ᜂ();
						num2 = 2;
						continue;
					}
					}
					IL_008A:
					num2 = 0;
					continue;
					goto IL_008A;
				}
				IL_00DF:
				if (false)
				{
				}
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable = enumerator as IDisposable;
					int num2 = 2;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_0129;
						case 1:
							disposable.Dispose();
							num2 = 0;
							continue;
						case 2:
							if (disposable != null)
							{
								num2 = 1;
								continue;
							}
							goto IL_012B;
						}
						break;
					}
				}
				IL_0129:
				IL_012B:;
			}
			if (true)
			{
			}
			return num;
		}
		}
	}

	// Token: 0x060007D5 RID: 2005 RVA: 0x0004ED24 File Offset: 0x0004DD24
	public spr\u25E1 ᜁ()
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

	// Token: 0x04000622 RID: 1570
	private new spr\u25E1 ᜀ = new spr\u25E1();

	// Token: 0x02000140 RID: 320
	[StructLayout(LayoutKind.Sequential, Pack = 2)]
	private new struct ᜀ
	{
		// Token: 0x060007D6 RID: 2006 RVA: 0x0004ED68 File Offset: 0x0004DD68
		public ᜀ(ushort A_0, uint A_1)
		{
			this.ᜀ = A_0;
			this.ᜁ = A_1;
		}

		// Token: 0x04000623 RID: 1571
		public ushort ᜀ;

		// Token: 0x04000624 RID: 1572
		public uint ᜁ;
	}
}
