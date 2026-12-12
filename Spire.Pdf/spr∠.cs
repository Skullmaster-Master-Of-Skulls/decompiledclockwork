using System;
using System.Collections;
using System.IO;
using System.Text;

// Token: 0x02000952 RID: 2386
internal class spr\u2220
{
	// Token: 0x0600491C RID: 18716 RVA: 0x003AEA44 File Offset: 0x003ADA44
	public ArrayList ᜄ()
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
		return this.ᜈ;
	}

	// Token: 0x0600491D RID: 18717 RVA: 0x003AEA88 File Offset: 0x003ADA88
	public string ᜃ()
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
		return (string)this.ᜊ.Clone();
	}

	// Token: 0x0600491E RID: 18718 RVA: 0x003AEAD4 File Offset: 0x003ADAD4
	public long ᜂ()
	{
		while (this.ᜁ.Count != 0)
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
				if (true)
				{
				}
				return (long)this.ᜁ[this.ᜁ.Count - 1];
			}
		}
		return 0L;
	}

	// Token: 0x0600491F RID: 18719 RVA: 0x003AEB40 File Offset: 0x003ADB40
	public spr\u2220()
	{
		this.ᜀ = new ArrayList();
		this.ᜁ = new ArrayList();
		this.ᜂ = new ArrayList();
		this.ᜃ = new ArrayList();
		this.ᜄ = new ArrayList();
		this.ᜅ = new ArrayList();
		this.ᜆ = new ArrayList();
		this.ᜇ = new ArrayList();
		this.ᜈ = new ArrayList();
	}

	// Token: 0x06004920 RID: 18720 RVA: 0x003AEBC0 File Offset: 0x003ADBC0
	private void ᜁ()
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
		this.ᜀ.Clear();
		this.ᜁ.Clear();
		this.ᜂ.Clear();
		this.ᜃ.Clear();
		this.ᜄ.Clear();
		this.ᜅ.Clear();
		this.ᜆ.Clear();
		this.ᜇ.Clear();
	}

	// Token: 0x06004921 RID: 18721 RVA: 0x003AEC54 File Offset: 0x003ADC54
	public void ᜀ(long A_0, string A_1, bool A_2)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				this.ᜊ = this.ᜊ.Insert((int)A_0, A_1);
				int num = this.ᜁ.BinarySearch(A_0);
				int num2 = 1;
				for (;;)
				{
					IEnumerator enumerator;
					switch (num2)
					{
					case 0:
						this.ᜇ.Insert(num, this.ᜇ[num]);
						num2 = 24;
						continue;
					case 1:
						if (num < 0)
						{
							num2 = 3;
							continue;
						}
						goto IL_0268;
					case 2:
						try
						{
							num2 = 4;
							for (;;)
							{
								switch (num2)
								{
								case 1:
								{
									if (!enumerator.MoveNext())
									{
										num2 = 3;
										continue;
									}
									spr\u2035 spr_u = (spr\u2035)enumerator.Current;
									this.ᜀ(spr_u.ᜀ(), A_0, (long)A_1.Length);
									num2 = 0;
									continue;
								}
								case 2:
									goto IL_0320;
								case 3:
									num2 = 2;
									continue;
								}
								IL_02FA:
								num2 = 1;
								continue;
								goto IL_02FA;
							}
							IL_0320:
							return;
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
										goto IL_036B;
									case 1:
										if (disposable != null)
										{
											num2 = 2;
											continue;
										}
										goto IL_036D;
									case 2:
										disposable.Dispose();
										num2 = 0;
										continue;
									}
									break;
								}
							}
							IL_036B:
							IL_036D:;
						}
						goto IL_036E;
					case 3:
						num = ~num - 1;
						num2 = 25;
						continue;
					case 4:
						goto IL_049B;
					case 5:
						if ((bool)this.ᜂ[num] == A_2)
						{
							num2 = 17;
							continue;
						}
						goto IL_036E;
					case 6:
						goto IL_0238;
					case 7:
					{
						int num3 = num + 1;
						goto IL_0257;
					}
					case 8:
						num2 = 21;
						continue;
					case 9:
						num2 = 6;
						continue;
					case 10:
					{
						this.ᜂ.Insert(num + 1, (bool)this.ᜂ[num] && A_2);
						int num4 = num + 2;
						num2 = 15;
						continue;
					}
					case 11:
						if (num + 1 < this.ᜁ.Count - 1)
						{
							num2 = 7;
							continue;
						}
						this.ᜁ[num + 1] = (long)this.ᜁ[num + 1] + (long)A_1.Length;
						num2 = 23;
						continue;
					case 12:
						goto IL_04FE;
					case 13:
						goto IL_00E6;
					case 14:
						if ((int)this.ᜇ[num] != -1)
						{
							num2 = 0;
							continue;
						}
						goto IL_0150;
					case 15:
						goto IL_049B;
					case 16:
						goto IL_0238;
					case 17:
						num2 = 11;
						continue;
					case 18:
					{
						int num3;
						if (num3 >= this.ᜁ.Count)
						{
							num2 = 19;
							continue;
						}
						this.ᜁ[num3] = (long)this.ᜁ[num3] + (long)A_1.Length;
						num3++;
						num2 = 13;
						continue;
					}
					case 19:
						num2 = 20;
						continue;
					case 20:
						goto IL_0238;
					case 21:
						if ((int)this.ᜅ[num] != -1)
						{
							num2 = 26;
							continue;
						}
						goto IL_04FE;
					case 22:
						if (num + 1 < this.ᜁ.Count - 1)
						{
							num2 = 8;
							continue;
						}
						this.ᜁ.Add((long)this.ᜁ[num + 1] + (long)A_1.Length);
						if (true)
						{
						}
						num2 = 16;
						continue;
					case 23:
						goto IL_0238;
					case 24:
						goto IL_0150;
					case 25:
						goto IL_0268;
					case 26:
						this.ᜅ.Insert(num, this.ᜅ[num]);
						num2 = 12;
						continue;
					case 27:
						goto IL_00E6;
					case 28:
					{
						int num4;
						if (num4 >= this.ᜁ.Count)
						{
							num2 = 9;
							continue;
						}
						this.ᜁ[num4] = (long)this.ᜁ[num4] + (long)A_1.Length;
						num4++;
						num2 = 4;
						continue;
					}
					}
					break;
					IL_00E6:
					num2 = 18;
					continue;
					IL_0150:
					this.ᜁ.Insert(num + 1, A_0);
					num2 = 10;
					continue;
					IL_0238:
					enumerator = this.ᜈ.GetEnumerator();
					num2 = 2;
					continue;
					IL_0257:
					num2 = 27;
					continue;
					IL_049B:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0257;
					default:
						if (false)
						{
						}
						num2 = 28;
						continue;
					}
					IL_0268:
					num2 = 5;
					continue;
					IL_036E:
					num2 = 22;
					continue;
					IL_04FE:
					num2 = 14;
				}
			}
			return;
		}
	}

	// Token: 0x06004922 RID: 18722 RVA: 0x003AF1A4 File Offset: 0x003AE1A4
	private void ᜀ(ArrayList A_0, long A_1, long A_2)
	{
		int num;
		for (;;)
		{
			num = A_0.BinarySearch(A_1);
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return;
				case 1:
					if (num >= 0)
					{
						goto IL_00B5;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00C0;
					default:
						if (false)
						{
						}
						if (true)
						{
						}
						num2 = 8;
						continue;
					}
					break;
				case 2:
					goto IL_0073;
				case 3:
					goto IL_00B5;
				case 4:
					goto IL_00C0;
				case 5:
				{
					int num3;
					if (num3 >= A_0.Count)
					{
						num2 = 0;
						continue;
					}
					A_0[num3] = (long)A_0[num3] + A_2;
					num3++;
					num2 = 2;
					continue;
				}
				case 6:
				{
					int num3 = num + 1;
					num2 = 7;
					continue;
				}
				case 7:
					goto IL_0073;
				case 8:
					num = ~num - 1;
					num2 = 3;
					continue;
				}
				break;
				IL_0073:
				num2 = 5;
				continue;
				IL_00B5:
				num2 = 4;
				continue;
				IL_00C0:
				if (num + 1 >= A_0.Count - 1)
				{
					goto IL_0112;
				}
				num2 = 6;
			}
		}
		return;
		IL_0112:
		A_0[num + 1] = (long)A_0[num + 1] + A_2;
	}

	// Token: 0x06004923 RID: 18723 RVA: 0x003AF2E4 File Offset: 0x003AE2E4
	internal void ᜀ(string A_0)
	{
		if (this.ᜉ)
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
				break;
			}
			this.ᜊ = A_0;
			this.ᜁ[this.ᜁ.Count - 1] = (long)A_0.Length;
			this.ᜉ = false;
			return;
		}
		this.ᜊ += A_0;
		this.ᜁ[this.ᜁ.Count - 1] = (long)this.ᜁ[this.ᜁ.Count - 1] + (long)A_0.Length;
	}

	// Token: 0x06004924 RID: 18724 RVA: 0x003AF3B0 File Offset: 0x003AE3B0
	private bool ᜀ()
	{
		for (;;)
		{
			IL_0046:
			byte[] bytes = Encoding.Unicode.GetBytes(this.ᜊ);
			int num = 0;
			int num2 = 1;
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
						return false;
					case 1:
						goto IL_00A7;
					case 2:
						goto IL_00B2;
					case 3:
						goto IL_00A7;
					case 4:
					{
						int num3;
						if (num3 > 255)
						{
							num2 = 0;
							continue;
						}
						num += 2;
						num2 = 3;
						continue;
					}
					case 5:
						return true;
					}
					goto IL_0046;
					IL_00A7:
					num2 = 2;
					continue;
				}
				IL_00B2:
				if (num >= bytes.Length)
				{
					num2 = 5;
				}
				else
				{
					int num3 = ((int)bytes[num + 1] << 8) | (int)bytes[num];
					if (true)
					{
					}
					num2 = 4;
				}
			}
		}
		return false;
	}

	// Token: 0x06004925 RID: 18725 RVA: 0x003AF484 File Offset: 0x003AE484
	public void ᜀ(spr\u220D A_0)
	{
		switch (0)
		{
		default:
		{
			int num = 7;
			spr\u2199 spr_u;
			for (;;)
			{
				int num2;
				sprᣈ sprᣈ;
				sprṕ sprṕ;
				IEnumerator enumerator;
				spr\u23D2 spr_u23D;
				switch (num)
				{
				case 0:
				{
					if ((bool)this.ᜂ[num2])
					{
						num = 15;
						continue;
					}
					string text;
					A_0.ᜅ().Write(Encoding.Unicode.GetBytes(text));
					num = 16;
					continue;
				}
				case 1:
				{
					int num3 = 0;
					num = 23;
					continue;
				}
				case 2:
					goto IL_0476;
				case 3:
					goto IL_0304;
				case 4:
					if ((int)this.ᜅ[num2] != -1)
					{
						num = 12;
						continue;
					}
					num = 14;
					continue;
				case 5:
				{
					int num3;
					if (num3 >= this.ᜂ.Count)
					{
						num = 11;
						continue;
					}
					this.ᜂ[num3] = false;
					num3++;
					num = 6;
					continue;
				}
				case 6:
					goto IL_01BD;
				case 8:
					goto IL_00A8;
				case 9:
					if (sprᣈ.ᜁ())
					{
						num = 24;
						continue;
					}
					goto IL_0304;
				case 10:
					sprṕ.ᜀ(true);
					sprṕ.ᜀ((sprẆ)this.ᜆ[(int)this.ᜇ[num2]]);
					num = 20;
					continue;
				case 11:
					goto IL_0119;
				case 12:
					sprṕ.ᜀ(true);
					sprṕ.ᜀ((spr\u2557)this.ᜄ[(int)this.ᜅ[num2]]);
					num = 17;
					continue;
				case 13:
				{
					int num4 = (int)(A_0.ᜅ().BaseStream.Position >> 9);
					short num5 = (short)((long)((long)(num4 + 1) << 9) - A_0.ᜅ().BaseStream.Position);
					A_0.ᜅ().Write(new byte[(int)num5]);
					if (true)
					{
					}
					num = 21;
					continue;
				}
				case 14:
					if ((int)this.ᜇ[num2] != -1)
					{
						num = 10;
						continue;
					}
					goto IL_01EB;
				case 15:
				{
					string text;
					A_0.ᜅ().Write(Encoding.GetEncoding(1252).GetBytes(text));
					num = 2;
					continue;
				}
				case 16:
					goto IL_0476;
				case 17:
					goto IL_01EB;
				case 18:
					goto IL_020E;
					try
					{
						for (;;)
						{
							IL_020E:
							num = 0;
							for (;;)
							{
								switch (num)
								{
								case 1:
									num = 4;
									continue;
								case 3:
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_020E;
									default:
									{
										if (false)
										{
										}
										if (!enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										sprᳰ sprᳰ = (sprᳰ)enumerator.Current;
										sprᝆ sprᝆ = new sprᝆ();
										sprᝆ.ᜀ(sprᳰ);
										spr_u.ᜀ.Add(sprᝆ);
										num = 2;
										continue;
									}
									}
									break;
								case 4:
									goto IL_02B6;
								}
								IL_0236:
								num = 3;
								continue;
								goto IL_0236;
							}
						}
						IL_02B6:
						goto IL_063D;
					}
					finally
					{
						for (;;)
						{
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
									goto IL_0303;
								case 1:
									disposable.Dispose();
									num = 2;
									continue;
								case 2:
									goto IL_0301;
								}
								break;
							}
						}
						IL_0301:
						IL_0303:;
					}
					goto IL_0304;
				case 19:
					goto IL_00A8;
				case 20:
					goto IL_01EB;
				case 21:
					goto IL_0407;
				case 22:
				{
					if (num2 >= this.ᜁ.Count - 1)
					{
						num = 26;
						continue;
					}
					spr_u23D.ᜁ().Add(this.ᜁ[num2]);
					this.ᜀ.Add(A_0.ᜅ().BaseStream.Position);
					long num6 = (long)this.ᜁ[num2];
					long num7 = (long)this.ᜁ[num2 + 1] - (long)this.ᜁ[num2];
					string text = this.ᜊ.Substring((int)num6, (int)num7);
					num = 0;
					continue;
				}
				case 23:
					goto IL_01BD;
				case 24:
				{
					sprᣈ sprᣈ2 = sprᣈ;
					sprᣈ2.ᜀ(sprᣈ2.ᜀ() * 2L);
					num = 3;
					continue;
				}
				case 25:
					if (A_0.ᜅ().BaseStream.Position % 512L != 0L)
					{
						num = 13;
						continue;
					}
					goto IL_0407;
				case 26:
					num = 25;
					continue;
				}
				if (!this.ᜀ())
				{
					num = 1;
					continue;
				}
				goto IL_0119;
				IL_00A8:
				num = 22;
				continue;
				IL_0119:
				spr_u23D = new spr\u23D2(0L);
				A_0.ᜅ().BaseStream.Position = (long)this.ᜀ[0];
				this.ᜀ.Clear();
				num2 = 0;
				num = 8;
				continue;
				IL_01BD:
				num = 5;
				continue;
				IL_01EB:
				spr_u23D.ᜂ().Add(sprṕ);
				num2++;
				num = 19;
				continue;
				IL_0304:
				sprṕ = new sprṕ();
				sprṕ.ᜀ(false);
				sprṕ.ᜀ(sprᣈ);
				num = 4;
				continue;
				IL_0407:
				spr_u23D.ᜁ().Add(this.ᜁ[this.ᜁ.Count - 1]);
				spr_u = new spr\u2199();
				spr\u25A5 spr_u25A = new spr\u25A5();
				spr_u25A.ᜀ(spr_u23D);
				spr_u25A.ᜀ((long)spr_u23D.ᜀ());
				spr_u.ᜁ = spr_u25A;
				enumerator = this.ᜃ.GetEnumerator();
				num = 18;
				continue;
				IL_0476:
				sprᣈ = new sprᣈ();
				sprᣈ.ᜀ((bool)this.ᜂ[num2]);
				sprᣈ.ᜀ((long)this.ᜀ[num2]);
				num = 9;
			}
			IL_063D:
			A_0.ᜀ(spr_u);
			A_0.ᜈ().ᜑ = this.ᜊ.Length;
			return;
		}
		}
	}

	// Token: 0x06004926 RID: 18726 RVA: 0x003AFAFC File Offset: 0x003AEAFC
	public long ᜁ(long A_0)
	{
		switch (0)
		{
		default:
		{
			long num;
			int num3;
			for (;;)
			{
				IL_0033:
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_011D:
					num /= 2L;
					num2 = 0;
					break;
				default:
					if (false)
					{
					}
					num3 = this.ᜀ.BinarySearch(A_0);
					num2 = 1;
					break;
				}
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0082;
					case 1:
						if (num3 < 0)
						{
							num2 = 4;
							continue;
						}
						goto IL_0133;
					case 2:
						if (!(bool)this.ᜂ[num3])
						{
							num2 = 5;
							continue;
						}
						goto IL_0082;
					case 3:
						if (num > (long)this.ᜁ[num3 + 1])
						{
							num2 = 6;
							continue;
						}
						goto IL_0107;
					case 4:
						num3 = ~num3 - 1;
						num = A_0 - (long)this.ᜀ[num3];
						num2 = 2;
						continue;
					case 5:
						goto IL_00FD;
					case 6:
						goto IL_00AD;
					}
					goto IL_0033;
					IL_0082:
					num2 = 3;
				}
				IL_00FD:
				if (true)
				{
				}
				goto IL_011D;
			}
			IL_00AD:
			throw new ArgumentException();
			IL_0107:
			return (long)this.ᜁ[num3] + num;
			IL_0133:
			return (long)this.ᜁ[num3];
		}
		}
	}

	// Token: 0x06004927 RID: 18727 RVA: 0x003AFC50 File Offset: 0x003AEC50
	public long ᜀ(long A_0)
	{
		int num;
		long num3;
		for (;;)
		{
			if (true)
			{
			}
			num = this.ᜁ.BinarySearch(A_0);
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (num >= 0)
					{
						num2 = 2;
						continue;
					}
					goto IL_00E5;
				case 1:
					num = ~num;
					num2 = 3;
					continue;
				case 2:
					num2 = 8;
					continue;
				case 3:
					goto IL_008A;
				case 4:
					if (!(bool)this.ᜂ[num])
					{
						num2 = 7;
						continue;
					}
					goto IL_00D1;
				case 5:
					goto IL_007A;
				case 6:
					goto IL_00E5;
				case 7:
					num3 *= 2L;
					num2 = 5;
					continue;
				case 8:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_008A;
					default:
						if (false)
						{
						}
						if (num == this.ᜀ.Count)
						{
							num2 = 6;
							continue;
						}
						goto IL_014A;
					}
					break;
				case 9:
					if (num < 0)
					{
						num2 = 1;
						continue;
					}
					goto IL_0104;
				}
				break;
				IL_00E5:
				num2 = 9;
				continue;
				IL_0104:
				num--;
				num3 = A_0 - (long)this.ᜁ[num];
				num2 = 4;
				continue;
				IL_008A:
				goto IL_0104;
			}
		}
		IL_007A:
		IL_00D1:
		return (long)this.ᜀ[num] + num3;
		IL_014A:
		return (long)this.ᜀ[num];
	}

	// Token: 0x06004928 RID: 18728 RVA: 0x003AFDB8 File Offset: 0x003AEDB8
	private int ᜀ(spr\u2557 A_0)
	{
		int num;
		for (;;)
		{
			num = 0;
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (num >= this.ᜄ.Count)
					{
						num2 = 4;
						continue;
					}
					num2 = 3;
					continue;
				case 1:
					goto IL_0090;
				case 2:
					goto IL_0090;
				case 3:
					if (this.ᜄ[num].Equals(A_0))
					{
						num2 = 5;
						continue;
					}
					num++;
					goto IL_003A;
				case 4:
					return -1;
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_003A;
					default:
						goto IL_0088;
					}
					break;
				}
				break;
				IL_003A:
				if (true)
				{
				}
				num2 = 1;
				continue;
				IL_0090:
				num2 = 0;
			}
		}
		IL_0088:
		if (false)
		{
		}
		return num;
	}

	// Token: 0x06004929 RID: 18729 RVA: 0x003AFE7C File Offset: 0x003AEE7C
	private int ᜀ(sprẆ A_0)
	{
		int num;
		for (;;)
		{
			num = 0;
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return -1;
				case 1:
					if (num >= this.ᜆ.Count)
					{
						num2 = 0;
						continue;
					}
					num2 = 5;
					continue;
				case 2:
					goto IL_0090;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0042;
					default:
						goto IL_0088;
					}
					break;
				case 4:
					goto IL_0090;
				case 5:
					if (this.ᜆ[num].Equals(A_0))
					{
						num2 = 3;
						continue;
					}
					if (true)
					{
					}
					num++;
					goto IL_0042;
				}
				break;
				IL_0042:
				num2 = 4;
				continue;
				IL_0090:
				num2 = 1;
			}
		}
		IL_0088:
		if (false)
		{
		}
		return num;
	}

	// Token: 0x0600492A RID: 18730 RVA: 0x003AFF40 File Offset: 0x003AEF40
	public void ᜁ(spr\u220D A_0)
	{
		switch (0)
		{
		default:
		{
			spr\u23D2 spr_u23D;
			for (;;)
			{
				this.ᜁ();
				A_0.ᜀ().BaseStream.Seek(A_0.ᜈ().\u175D, SeekOrigin.Begin);
				spr\u2199 spr_u = new spr\u2199();
				spr_u.ᜉ(A_0.ᜀ());
				IEnumerator enumerator = spr_u.ᜀ.GetEnumerator();
				int num = 6;
				for (;;)
				{
					sprṕ sprṕ;
					int num2;
					int num3;
					int num4;
					switch (num)
					{
					case 0:
						if (sprṕ.ᜀ().GetType().Equals(typeof(spr\u2557)))
						{
							goto IL_016C;
						}
						num2 = this.ᜀ((sprẆ)sprṕ.ᜀ());
						num = 16;
						continue;
					case 1:
						goto IL_0206;
					case 2:
						goto IL_02EE;
					case 3:
						goto IL_031E;
					case 4:
						if (A_0.ᜂ() == 0L)
						{
							num = 13;
							continue;
						}
						goto IL_0292;
					case 5:
						goto IL_0223;
					case 6:
						try
						{
							num = 1;
							for (;;)
							{
								switch (num)
								{
								case 0:
								{
									if (!enumerator.MoveNext())
									{
										num = 2;
										continue;
									}
									sprᝆ sprᝆ = (sprᝆ)enumerator.Current;
									this.ᜃ.Add(sprᝆ.ᜀ());
									num = 4;
									continue;
								}
								case 2:
									num = 3;
									continue;
								case 3:
									goto IL_03CC;
								}
								IL_03A6:
								num = 0;
								continue;
								goto IL_03A6;
							}
							IL_03CC:
							goto IL_01A4;
						}
						finally
						{
							for (;;)
							{
								IDisposable disposable = enumerator as IDisposable;
								num = 2;
								for (;;)
								{
									switch (num)
									{
									case 0:
										disposable.Dispose();
										num = 1;
										continue;
									case 1:
										goto IL_0417;
									case 2:
										if (disposable != null)
										{
											num = 0;
											continue;
										}
										goto IL_0419;
									}
									break;
								}
							}
							IL_0417:
							IL_0419:;
						}
						goto IL_041A;
						IL_01A4:
						spr_u23D = spr_u.ᜁ.ᜁ();
						num3 = 0;
						num = 14;
						continue;
					case 7:
						goto IL_0206;
					case 8:
						goto IL_05DF;
					case 9:
						if (num3 >= spr_u23D.ᜁ().Count - 1)
						{
							num = 24;
							continue;
						}
						goto IL_041A;
					case 10:
						goto IL_01C3;
					case 11:
						if (sprṕ.ᜀ() != null)
						{
							num = 22;
							continue;
						}
						this.ᜅ.Add(-1);
						this.ᜇ.Add(-1);
						num = 27;
						continue;
					case 12:
						num4 = this.ᜄ.Add(sprṕ.ᜀ());
						num = 3;
						continue;
					case 13:
						A_0.ᜀ(A_0.ᜇ().BaseStream.Position);
						num = 21;
						continue;
					case 14:
						goto IL_02EE;
					case 15:
						num4 = this.ᜀ((spr\u2557)sprṕ.ᜀ());
						num = 25;
						continue;
					case 16:
						if (num2 == -1)
						{
							num = 19;
							continue;
						}
						goto IL_0223;
					case 17:
						A_0.ᜀ(A_0.ᜇ().BaseStream.Position);
						num = 10;
						continue;
					case 18:
						if (A_0.ᜂ() == 0L)
						{
							num = 17;
							continue;
						}
						goto IL_01C3;
					case 19:
						num2 = this.ᜆ.Add(sprṕ.ᜀ());
						num = 5;
						continue;
					case 20:
						A_0.ᜇ().BaseStream.Position = sprṕ.ᜁ().ᜀ() / 2L;
						this.ᜀ.Add(A_0.ᜇ().BaseStream.Position);
						num = 18;
						continue;
					case 21:
						goto IL_0292;
					case 22:
						num = 0;
						continue;
					case 23:
						goto IL_05DF;
					case 24:
						goto IL_0319;
					case 25:
						if (num4 == -1)
						{
							num = 12;
							continue;
						}
						goto IL_031E;
					case 26:
						if (sprṕ.ᜁ().ᜁ())
						{
							num = 20;
							continue;
						}
						A_0.ᜇ().BaseStream.Position = sprṕ.ᜁ().ᜀ();
						this.ᜀ.Add(A_0.ᜇ().BaseStream.Position);
						num = 4;
						continue;
					case 27:
						goto IL_05DF;
					}
					break;
					IL_016C:
					num = 15;
					continue;
					IL_0292:
					long num5;
					byte[] array = A_0.ᜇ().ReadBytes((int)num5 * 2);
					this.ᜊ += Encoding.Unicode.GetString(array);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_016C;
					default:
						if (false)
						{
						}
						num = 1;
						continue;
					}
					IL_01C3:
					byte[] array2 = A_0.ᜇ().ReadBytes((int)num5);
					this.ᜊ += Encoding.GetEncoding(1252).GetString(array2);
					num = 7;
					continue;
					IL_0206:
					num3++;
					if (true)
					{
					}
					num = 2;
					continue;
					IL_0223:
					this.ᜇ.Add(num2);
					this.ᜅ.Add(-1);
					num = 8;
					continue;
					IL_02EE:
					num = 9;
					continue;
					IL_031E:
					this.ᜅ.Add(num4);
					this.ᜇ.Add(-1);
					num = 23;
					continue;
					IL_041A:
					this.ᜁ.Add(spr_u23D.ᜁ()[num3]);
					sprṕ = (sprṕ)spr_u23D.ᜂ()[num3];
					this.ᜂ.Add(sprṕ.ᜁ().ᜁ());
					num = 11;
					continue;
					IL_05DF:
					num5 = (long)spr_u23D.ᜁ()[num3 + 1] - (long)spr_u23D.ᜁ()[num3];
					num = 26;
				}
			}
			IL_0319:
			this.ᜁ.Add(spr_u23D.ᜁ()[spr_u23D.ᜁ().Count - 1]);
			return;
		}
		}
	}

	// Token: 0x040034DF RID: 13535
	private ArrayList ᜀ;

	// Token: 0x040034E0 RID: 13536
	internal ArrayList ᜁ;

	// Token: 0x040034E1 RID: 13537
	private ArrayList ᜂ;

	// Token: 0x040034E2 RID: 13538
	private ArrayList ᜃ;

	// Token: 0x040034E3 RID: 13539
	private ArrayList ᜄ;

	// Token: 0x040034E4 RID: 13540
	private ArrayList ᜅ;

	// Token: 0x040034E5 RID: 13541
	private ArrayList ᜆ;

	// Token: 0x040034E6 RID: 13542
	private ArrayList ᜇ;

	// Token: 0x040034E7 RID: 13543
	private ArrayList ᜈ;

	// Token: 0x040034E8 RID: 13544
	internal bool ᜉ = true;

	// Token: 0x040034E9 RID: 13545
	internal string ᜊ;
}
