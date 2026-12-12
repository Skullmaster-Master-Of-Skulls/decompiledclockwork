using System;
using System.Collections;
using System.IO;
using Spire.Pdf.Actions;

// Token: 0x020006CC RID: 1740
internal class spr\u1A8A
{
	// Token: 0x06003360 RID: 13152 RVA: 0x002A5B08 File Offset: 0x002A4B08
	internal void ᜀ(short A_0)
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
		this.ᜀ.Add(A_0);
	}

	// Token: 0x06003361 RID: 13153 RVA: 0x002A5B58 File Offset: 0x002A4B58
	internal void ᜁ(long A_0)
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
		this.ᜁ.Add(A_0);
	}

	// Token: 0x06003362 RID: 13154 RVA: 0x002A5BA8 File Offset: 0x002A4BA8
	internal void ᜀ(int A_0)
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
		this.ᜂ.Add(A_0);
	}

	// Token: 0x06003363 RID: 13155 RVA: 0x002A5BF8 File Offset: 0x002A4BF8
	internal void ᜂ(short A_0)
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
		this.ᜃ.Add(A_0);
	}

	// Token: 0x06003364 RID: 13156 RVA: 0x002A5C48 File Offset: 0x002A4C48
	internal void ᜁ(short A_0)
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
		this.ᜀ.Clear();
		this.ᜀ.Add(A_0);
	}

	// Token: 0x06003365 RID: 13157 RVA: 0x002A5CA0 File Offset: 0x002A4CA0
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
		this.ᜁ.Clear();
		this.ᜁ.Add(A_0);
	}

	// Token: 0x06003366 RID: 13158 RVA: 0x002A5CF8 File Offset: 0x002A4CF8
	internal void ᜁ(int A_0)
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
		this.ᜂ.Clear();
		this.ᜂ.Add(A_0);
	}

	// Token: 0x06003367 RID: 13159 RVA: 0x002A5D50 File Offset: 0x002A4D50
	internal void ᜃ(short A_0)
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
		this.ᜃ.Clear();
		this.ᜃ.Add(A_0);
	}

	// Token: 0x06003368 RID: 13160 RVA: 0x002A5DA8 File Offset: 0x002A4DA8
	internal static bool ᜀ(spr\u1A8A A_0, BinaryReader A_1)
	{
		if (A_1.BaseStream.Position != A_1.BaseStream.Length)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				return false;
			}
			if (false)
			{
			}
			spr\u221C spr_u221C = new spr\u221C();
			spr_u221C.ᜉ(A_1);
			A_1.BaseStream.Position -= 8L;
			return A_0.ᜀ(spr_u221C);
		}
		if (true)
		{
		}
		return false;
	}

	// Token: 0x06003369 RID: 13161 RVA: 0x002A5E28 File Offset: 0x002A4E28
	internal bool ᜀ(spr\u221C A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				bool flag = this.ᜀ.Count == 0;
				IEnumerator enumerator = this.ᜀ.GetEnumerator();
				int num = 9;
				for (;;)
				{
					switch (num)
					{
					case 0:
						return false;
					case 1:
						try
						{
							num = 1;
							for (;;)
							{
								switch (num)
								{
								case 0:
									goto IL_015D;
								case 2:
								{
									IEnumerator enumerator2;
									if (!enumerator2.MoveNext())
									{
										num = 4;
										continue;
									}
									short num2 = (short)enumerator2.Current;
									flag |= num2 == A_0.ᜂ();
									num = 3;
									continue;
								}
								case 4:
									num = 0;
									continue;
								}
								IL_0111:
								num = 2;
								continue;
								goto IL_0111;
							}
							IL_015D:
							return flag;
						}
						finally
						{
							for (;;)
							{
								IEnumerator enumerator2;
								IDisposable disposable = enumerator2 as IDisposable;
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									break;
								default:
									if (false)
									{
									}
									num = 1;
									for (;;)
									{
										switch (num)
										{
										case 0:
											goto IL_01C4;
										case 1:
											if (disposable != null)
											{
												num = 2;
												continue;
											}
											goto IL_01C6;
										case 2:
											disposable.Dispose();
											num = 0;
											continue;
										}
										break;
									}
									break;
								}
							}
							IL_01C4:
							IL_01C6:;
						}
						goto IL_01C7;
					case 2:
					{
						if (!flag)
						{
							num = 0;
							continue;
						}
						flag = this.ᜁ.Count == 0;
						IEnumerator enumerator3 = this.ᜁ.GetEnumerator();
						num = 4;
						continue;
					}
					case 3:
					{
						if (!flag)
						{
							num = 6;
							continue;
						}
						flag = this.ᜂ.Count == 0;
						IEnumerator enumerator4 = this.ᜂ.GetEnumerator();
						num = 8;
						continue;
					}
					case 4:
						try
						{
							num = 4;
							for (;;)
							{
								switch (num)
								{
								case 1:
									goto IL_0288;
								case 2:
								{
									IEnumerator enumerator3;
									if (!enumerator3.MoveNext())
									{
										num = 3;
										continue;
									}
									long num3 = (long)enumerator3.Current;
									flag |= num3 == A_0.ᜁ();
									num = 0;
									continue;
								}
								case 3:
									num = 1;
									continue;
								}
								IL_0262:
								num = 2;
								continue;
								goto IL_0262;
							}
							IL_0288:
							goto IL_01C7;
						}
						finally
						{
							for (;;)
							{
								IEnumerator enumerator3;
								IDisposable disposable2 = enumerator3 as IDisposable;
								num = 1;
								for (;;)
								{
									switch (num)
									{
									case 0:
										disposable2.Dispose();
										num = 2;
										continue;
									case 1:
										if (disposable2 != null)
										{
											num = 0;
											continue;
										}
										goto IL_02D5;
									case 2:
										goto IL_02D3;
									}
									break;
								}
							}
							IL_02D3:
							IL_02D5:;
						}
						goto Block_5;
					case 5:
						return false;
					case 6:
						return false;
					case 7:
					{
						if (!flag)
						{
							num = 5;
							continue;
						}
						flag = this.ᜃ.Count == 0;
						IEnumerator enumerator2 = this.ᜃ.GetEnumerator();
						num = 1;
						continue;
					}
					case 8:
						try
						{
							num = 3;
							for (;;)
							{
								switch (num)
								{
								case 0:
									goto IL_0432;
								case 2:
								{
									IEnumerator enumerator4;
									if (!enumerator4.MoveNext())
									{
										num = 4;
										continue;
									}
									int num4 = (int)enumerator4.Current;
									flag |= num4 == A_0.ᜀ();
									num = 1;
									continue;
								}
								case 4:
									num = 0;
									continue;
								}
								IL_03E8:
								num = 2;
								continue;
								goto IL_03E8;
							}
							IL_0432:
							goto IL_00C9;
						}
						finally
						{
							for (;;)
							{
								IEnumerator enumerator4;
								IDisposable disposable3 = enumerator4 as IDisposable;
								num = 2;
								for (;;)
								{
									switch (num)
									{
									case 0:
										disposable3.Dispose();
										num = 1;
										continue;
									case 1:
										goto IL_047D;
									case 2:
										if (disposable3 != null)
										{
											num = 0;
											continue;
										}
										goto IL_047F;
									}
									break;
								}
							}
							IL_047D:
							IL_047F:;
						}
						return flag;
						IL_00C9:
						num = 7;
						continue;
					case 9:
						goto IL_02D6;
					}
					break;
					IL_01C7:
					num = 3;
					continue;
					Block_5:
					try
					{
						IL_02D6:
						num = 4;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_0348;
							case 1:
							{
								if (!enumerator.MoveNext())
								{
									num = 3;
									continue;
								}
								short num5 = (short)enumerator.Current;
								flag |= num5 == A_0.ᜃ();
								num = 2;
								continue;
							}
							case 3:
								num = 0;
								continue;
							}
							IL_0322:
							num = 1;
							continue;
							goto IL_0322;
						}
						IL_0348:;
					}
					finally
					{
						for (;;)
						{
							IDisposable disposable4 = enumerator as IDisposable;
							num = 2;
							for (;;)
							{
								switch (num)
								{
								case 0:
									goto IL_0390;
								case 1:
									disposable4.Dispose();
									num = 0;
									continue;
								case 2:
									if (disposable4 != null)
									{
										num = 1;
										continue;
									}
									goto IL_0392;
								}
								break;
							}
						}
						IL_0390:
						IL_0392:;
					}
					if (true)
					{
					}
					num = 2;
				}
			}
			return false;
		}
	}

	// Token: 0x0600336A RID: 13162 RVA: 0x002A62EC File Offset: 0x002A52EC
	internal spr\u221C ᜁ()
	{
		int num = 15;
		int num2 = 17;
		spr\u221C spr_u221C;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (this.ᜁ.Count != 0)
				{
					num2 = 13;
					continue;
				}
				goto IL_008F;
			case 1:
				spr_u221C.ᜁ((short)this.ᜃ[0]);
				num2 = 2;
				continue;
			case 2:
				goto IL_01CE;
			case 3:
				goto IL_008F;
			case 4:
				spr_u221C.ᜀ((int)this.ᜂ[0]);
				num2 = 8;
				continue;
			case 5:
				if (this.ᜁ.Count <= 1)
				{
					num2 = 10;
					continue;
				}
				goto IL_0278;
			case 6:
				if (this.ᜀ.Count != 0)
				{
					num2 = 7;
					continue;
				}
				goto IL_00B7;
			case 7:
				spr_u221C.ᜀ((short)this.ᜀ[0]);
				num2 = 16;
				continue;
			case 8:
				goto IL_010B;
			case 9:
				goto IL_0106;
			case 10:
				num2 = 11;
				continue;
			case 11:
				if (this.ᜂ.Count <= 1)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_019C;
					}
					if (false)
					{
					}
					num2 = 19;
					continue;
				}
				goto IL_0278;
			case 12:
				num2 = 5;
				continue;
			case 13:
				spr_u221C.ᜀ((long)this.ᜁ[0]);
				goto IL_019C;
			case 14:
				if (this.ᜃ.Count > 1)
				{
					num2 = 9;
					continue;
				}
				spr_u221C = new spr\u221C();
				num2 = 6;
				continue;
			case 15:
				if (this.ᜂ.Count != 0)
				{
					num2 = 4;
					continue;
				}
				goto IL_010B;
			case 16:
				goto IL_00B7;
			case 18:
				if (this.ᜃ.Count != 0)
				{
					num2 = 1;
					continue;
				}
				return spr_u221C;
			case 19:
				num2 = 14;
				continue;
			}
			if (true)
			{
			}
			if (this.ᜀ.Count <= 1)
			{
				num2 = 12;
				continue;
			}
			break;
			IL_008F:
			num2 = 15;
			continue;
			IL_00B7:
			num2 = 0;
			continue;
			IL_010B:
			num2 = 18;
			continue;
			IL_019C:
			num2 = 3;
		}
		IL_0106:
		goto IL_0278;
		IL_01CE:
		return spr_u221C;
		IL_0278:
		throw new ArgumentException(PdfNamedAction.b("\udd8c\uee8e\ue390\uf292\uf894\uf296\ued98ﺚ\uef9c\uec9e膠슢\ud7a4슦覨쪪사춮\ud8b0풲살\ud8b6첸좺", num));
	}

	// Token: 0x0600336B RID: 13163 RVA: 0x002A6588 File Offset: 0x002A5588
	internal static spr\u1A8A ᜀ()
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
		spr\u1A8A spr_u1A8A = new spr\u1A8A();
		spr_u1A8A.ᜁ(-1);
		spr_u1A8A.ᜀ(-1L);
		spr_u1A8A.ᜁ(-1);
		spr_u1A8A.ᜃ(-1);
		return spr_u1A8A;
	}

	// Token: 0x04002846 RID: 10310
	private ArrayList ᜀ = new ArrayList();

	// Token: 0x04002847 RID: 10311
	private ArrayList ᜁ = new ArrayList();

	// Token: 0x04002848 RID: 10312
	private ArrayList ᜂ = new ArrayList();

	// Token: 0x04002849 RID: 10313
	private ArrayList ᜃ = new ArrayList();
}
