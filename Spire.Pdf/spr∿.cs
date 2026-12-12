using System;
using System.Collections;
using System.Text;
using Spire.Pdf.General.Paper.Drawing.Rendering.BasicLayout;

// Token: 0x02000C6B RID: 3179
internal class spr\u223F : spr\u2250
{
	// Token: 0x0600626B RID: 25195 RVA: 0x004E3248 File Offset: 0x004E2248
	protected override void ᜀ()
	{
		if (this.ᜀ <= this.ᜂ)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0010;
			}
			if (false)
			{
			}
			base.ᜀ();
			return;
		}
		IL_0010:
		if (true)
		{
		}
	}

	// Token: 0x0600626C RID: 25196 RVA: 0x004E329C File Offset: 0x004E229C
	protected override bool ᜁ()
	{
		sprᱟ sprᱟ;
		for (;;)
		{
			sprᱟ = (sprᱟ)this.ᜄ[this.ᜁ];
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0074;
				case 1:
					this.ᜁ(this.ᜂ);
					goto IL_006C;
				case 2:
					if (sprᱟ.ᜇ() == BasicLayoutSpanType.BreakLine)
					{
						if (true)
						{
						}
						num = 4;
						continue;
					}
					num = 3;
					continue;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_006C;
					default:
						if (false)
						{
						}
						if (sprᱟ.ᜁ() > this.ᜂ)
						{
							num = 1;
							continue;
						}
						goto IL_00D8;
					}
					break;
				case 4:
					goto IL_005E;
				}
				break;
				IL_006C:
				num = 0;
			}
		}
		IL_005E:
		this.ᜀ += sprᱟ.ᜁ();
		this.ᜁ++;
		return true;
		IL_0074:
		IL_00D8:
		sprᱟ sprᱟ2 = (sprᱟ)this.ᜄ[this.ᜁ];
		this.ᜀ += sprᱟ2.ᜁ();
		this.ᜁ++;
		return false;
	}

	// Token: 0x0600626D RID: 25197 RVA: 0x004E33BC File Offset: 0x004E23BC
	private new void ᜁ(double A_0)
	{
		switch (0)
		{
		default:
		{
			spr\u23CD spr_u23CD;
			spr\u23CD spr_u23CD3;
			for (;;)
			{
				sprᱟ sprᱟ = (sprᱟ)this.ᜄ[this.ᜁ];
				int num = 6;
				for (;;)
				{
					spr\u23CD spr_u23CD2;
					switch (num)
					{
					case 0:
						if (spr_u23CD.ᜄ().Count == 0)
						{
							num = 1;
							continue;
						}
						goto IL_02D2;
					case 1:
						return;
					case 2:
						return;
					case 3:
					{
						if (spr_u23CD2.ᜂ() <= this.ᜂ)
						{
							num = 2;
							continue;
						}
						if (true)
						{
						}
						spr_u23CD3 = new spr\u23CD();
						spr_u23CD = new spr\u23CD();
						double num2 = 0.0;
						bool flag = false;
						IEnumerator enumerator = spr_u23CD2.ᜄ().GetEnumerator();
						num = 4;
						continue;
					}
					case 4:
						goto IL_006C;
						try
						{
							for (;;)
							{
								IL_006C:
								num = 13;
								for (;;)
								{
									bool flag;
									switch (num)
									{
									case 0:
										goto IL_00EB;
									case 1:
									{
										sprỞ sprỞ;
										spr_u23CD.ᜀ(sprỞ);
										num = 6;
										continue;
									}
									case 2:
									{
										sprỞ sprỞ;
										spr_u23CD3.ᜀ(sprỞ);
										double num2;
										num2 += sprỞ.ᜄ();
										num = 3;
										continue;
									}
									case 4:
									{
										IEnumerator enumerator;
										if (!enumerator.MoveNext())
										{
											num = 11;
											continue;
										}
										sprỞ sprỞ = (sprỞ)enumerator.Current;
										num = 9;
										continue;
									}
									case 7:
										switch ((1 == 1) ? 1 : 0)
										{
										case 0:
										case 2:
											goto IL_006C;
										default:
										{
											if (false)
											{
											}
											sprỞ[] array;
											spr_u23CD.ᜀ(array[1]);
											num = 0;
											continue;
										}
										}
										break;
									case 8:
									{
										double num2;
										sprỞ sprỞ;
										if (num2 + sprỞ.ᜄ() <= A_0)
										{
											num = 2;
											continue;
										}
										sprỞ[] array = spr\u223F.ᜀ(sprỞ, A_0 - num2);
										spr_u23CD3.ᜀ(array[0]);
										num = 10;
										continue;
									}
									case 9:
										if (flag)
										{
											num = 1;
											continue;
										}
										num = 8;
										continue;
									case 10:
									{
										sprỞ[] array;
										if (array[1] != null)
										{
											num = 7;
											continue;
										}
										goto IL_00EB;
									}
									case 11:
										num = 12;
										continue;
									case 12:
										goto IL_01EE;
									}
									IL_00CB:
									num = 4;
									continue;
									goto IL_00CB;
									IL_00EB:
									flag = true;
									num = 5;
								}
							}
							IL_01EE:
							goto IL_026A;
						}
						finally
						{
							for (;;)
							{
								IEnumerator enumerator;
								IDisposable disposable = enumerator as IDisposable;
								num = 1;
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
										goto IL_0238;
									case 2:
										goto IL_0236;
									}
									break;
								}
							}
							IL_0236:
							IL_0238:;
						}
						goto IL_0239;
						IL_026A:
						num = 0;
						continue;
					case 5:
						return;
					case 6:
						if (sprᱟ.ᜇ() != BasicLayoutSpanType.Word)
						{
							num = 5;
							continue;
						}
						goto IL_0239;
					}
					break;
					IL_0239:
					spr_u23CD2 = (spr\u23CD)sprᱟ;
					num = 3;
				}
			}
			return;
			IL_02D2:
			this.ᜄ[this.ᜁ] = spr_u23CD3;
			this.ᜄ.Insert(this.ᜁ + 1, spr_u23CD);
			return;
		}
		}
	}

	// Token: 0x0600626E RID: 25198 RVA: 0x004E36E8 File Offset: 0x004E26E8
	private new static sprỞ[] ᜀ(sprỞ A_0, double A_1)
	{
		switch (0)
		{
		default:
		{
			int num = 2;
			StringBuilder stringBuilder;
			sprỞ[] array2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0069;
				case 1:
				{
					sprỞ[] array = new sprỞ[2];
					array[0] = A_0;
					num = 3;
					continue;
				}
				case 3:
				{
					sprỞ[] array;
					return array;
				}
				case 4:
				{
					StringBuilder stringBuilder2;
					try
					{
						num = 4;
						for (;;)
						{
							bool flag;
							switch (num)
							{
							case 0:
								num = 11;
								continue;
							case 2:
							{
								IEnumerator enumerator;
								if (enumerator.MoveNext())
								{
									int num2 = (int)enumerator.Current;
									num = 6;
									continue;
								}
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0271;
								default:
									if (false)
									{
									}
									num = 0;
									continue;
								}
								break;
							}
							case 3:
							{
								int num2;
								stringBuilder.Append(sprᝅ.ᜂ(num2));
								num = 13;
								continue;
							}
							case 5:
								goto IL_01A0;
							case 6:
							{
								if (flag)
								{
									num = 3;
									continue;
								}
								if (true)
								{
								}
								int num2;
								sprỞ sprỞ = spr\u223F.ᜀ(A_0, stringBuilder2 + sprᝅ.ᜂ(num2));
								double num3 = sprỞ.ᜄ();
								num = 7;
								continue;
							}
							case 7:
							{
								double num3;
								if (num3 <= A_1)
								{
									num = 10;
									continue;
								}
								num = 8;
								continue;
							}
							case 8:
							{
								if (stringBuilder2.Length == 0)
								{
									num = 14;
									continue;
								}
								int num2;
								stringBuilder.Append(sprᝅ.ᜂ(num2));
								goto IL_0271;
							}
							case 9:
								goto IL_01A0;
							case 10:
							{
								int num2;
								stringBuilder2.Append(sprᝅ.ᜂ(num2));
								num = 1;
								continue;
							}
							case 11:
								goto IL_028E;
							case 14:
							{
								int num2;
								stringBuilder2.Append(sprᝅ.ᜂ(num2));
								num = 9;
								continue;
							}
							}
							IL_0161:
							num = 2;
							continue;
							goto IL_0161;
							IL_01A0:
							flag = true;
							num = 12;
							continue;
							IL_0271:
							num = 5;
						}
						IL_028E:
						goto IL_0048;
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
										num = 2;
										continue;
									}
									goto IL_02DB;
								case 1:
									goto IL_02D9;
								case 2:
									disposable.Dispose();
									num = 1;
									continue;
								}
								break;
							}
						}
						IL_02D9:
						IL_02DB:;
					}
					goto IL_02DC;
					IL_0048:
					array2 = new sprỞ[2];
					array2[0] = spr\u223F.ᜀ(A_0, stringBuilder2.ToString());
					num = 0;
					continue;
				}
				}
				if (A_0.ᜉ() == TextTokenType.Space)
				{
					num = 1;
				}
				else
				{
					StringBuilder stringBuilder2 = new StringBuilder();
					stringBuilder = new StringBuilder();
					bool flag = false;
					IEnumerator enumerator = new spr\u2333(A_0.ToString()).ᜂ();
					num = 4;
				}
			}
			IL_0069:
			sprỞ[] array3 = array2;
			int num4 = 1;
			object obj = ((stringBuilder.Length == 0) ? null : spr\u223F.ᜀ(A_0, stringBuilder.ToString()));
			IL_02DC:
			array3[num4] = obj;
			return array2;
		}
		}
	}

	// Token: 0x0600626F RID: 25199 RVA: 0x004E39F0 File Offset: 0x004E29F0
	private new static sprỞ ᜀ(sprỞ A_0, string A_1)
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
		return new spr\u202A(A_0.ᜏ(), A_1, A_0.ᜉ());
	}

	// Token: 0x06006270 RID: 25200 RVA: 0x004E3A40 File Offset: 0x004E2A40
	protected override bool ᜀ(double A_0)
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
		return this.ᜀ + A_0 > this.ᜂ + 0.02;
	}
}
