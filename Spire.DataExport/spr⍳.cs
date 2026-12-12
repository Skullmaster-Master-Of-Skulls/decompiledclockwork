using System;
using System.Collections;
using System.Text.RegularExpressions;
using Spire.DataExport.CollectionEditors;
using Spire.DataExport.XLS;
using Spire.DataExport.XLS.Formula;

// Token: 0x0200012F RID: 303
internal class spr\u2373 : sprὶ
{
	// Token: 0x06000762 RID: 1890 RVA: 0x0004AE7C File Offset: 0x00049E7C
	internal new ushort ᜂ()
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

	// Token: 0x06000763 RID: 1891 RVA: 0x0004AEC0 File Offset: 0x00049EC0
	public spr\u2373(WorkSheet A_0, FormulaTokenCode A_1)
		: base(A_1, 11)
	{
		this.ᜄ = A_0;
	}

	// Token: 0x06000764 RID: 1892 RVA: 0x0004AEE0 File Offset: 0x00049EE0
	public static bool ᜀ(byte A_0)
	{
		for (;;)
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_007A;
				case 1:
					if (A_0 == 91)
					{
						return true;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						num = 0;
						continue;
					}
					break;
				case 2:
					if (true)
					{
					}
					if (A_0 != 59)
					{
						num = 3;
						continue;
					}
					return true;
				case 3:
					num = 1;
					continue;
				}
				break;
			}
		}
		IL_007A:
		return A_0 == 123;
	}

	// Token: 0x06000765 RID: 1893 RVA: 0x0004AF6C File Offset: 0x00049F6C
	public override void ᜀ(object[] A_0)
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
		this.ᜁ(A_0[0] as string);
	}

	// Token: 0x06000766 RID: 1894 RVA: 0x0004AFB8 File Offset: 0x00049FB8
	public override void ᜀ(byte[] A_0, int A_1)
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
		this.ᜂ = BitConverter.ToUInt16(A_0, A_1);
		this.ᜂ = BitConverter.ToUInt16(A_0, A_1 + 2);
		this.ᜃ = BitConverter.ToUInt16(A_0, A_1 + 4);
		this.ᜄ = A_0[A_1 + 6];
		this.ᜆ = A_0[A_1 + 7];
		this.ᜅ = A_0[A_1 + 8];
		this.ᜇ = A_0[A_1 + 9];
	}

	// Token: 0x06000767 RID: 1895 RVA: 0x0004B04C File Offset: 0x0004A04C
	public override byte[] ᜁ()
	{
		byte[] array2;
		for (;;)
		{
			byte[] array = base.ᜁ();
			array2 = new byte[base.ᜄ()];
			array2[0] = array[0];
			Array.Copy(array, 1, array2, 3, 8);
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (this.ᜃ != null)
					{
						num = 2;
						continue;
					}
					goto IL_0098;
				case 1:
					goto IL_0096;
				case 2:
					for (;;)
					{
						this.ᜀ(this.ᜃ);
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_0073;
						}
					}
					IL_0073:
					if (true)
					{
					}
					if (false)
					{
					}
					num = 1;
					continue;
				}
				break;
			}
		}
		IL_0096:
		IL_0098:
		BitConverter.GetBytes(this.ᜂ).CopyTo(array2, 1);
		return array2;
	}

	// Token: 0x06000768 RID: 1896 RVA: 0x0004B104 File Offset: 0x0004A104
	public override string ᜀ()
	{
		int num = 18;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		return this.ᜃ + HyperlinksCollectionEditor.b("༭", num) + base.ᜀ();
	}

	// Token: 0x06000769 RID: 1897 RVA: 0x0004B168 File Offset: 0x0004A168
	private new void ᜁ(string A_0)
	{
		int num = 12;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		Match match = spr\u2373.ᜁ.Match(A_0);
		this.ᜃ = match.Groups[HyperlinksCollectionEditor.b("笧䈩䤫䬭䐯", num)].Value;
		string value = match.Groups[HyperlinksCollectionEditor.b("欧䔩䀫嬭崯就Գ", num)].Value;
		string value2 = match.Groups[HyperlinksCollectionEditor.b("稧䔩嬫Ἥ", num)].Value;
		string value3 = match.Groups[HyperlinksCollectionEditor.b("欧䔩䀫嬭崯就س", num)].Value;
		string value4 = match.Groups[HyperlinksCollectionEditor.b("稧䔩嬫\u1c2d", num)].Value;
		base.ᜀ(value2, value4, value, value3);
		this.ᜀ(this.ᜃ);
	}

	// Token: 0x0600076A RID: 1898 RVA: 0x0004B270 File Offset: 0x0004A270
	private void ᜀ(string A_0)
	{
		switch (0)
		{
		default:
		{
			int num = 2;
			for (;;)
			{
				int num2;
				IEnumerator enumerator;
				switch (num)
				{
				case 0:
					try
					{
						num = 4;
						for (;;)
						{
							switch (num)
							{
							case 0:
								this.ᜂ = (ushort)num2;
								this.ᜄ.ᜀ.ᜭ = true;
								num = 3;
								continue;
							case 1:
								goto IL_011D;
							case 2:
							{
								if (!enumerator.MoveNext())
								{
									num = 7;
									continue;
								}
								WorkSheet workSheet = (WorkSheet)enumerator.Current;
								num = 5;
								continue;
							}
							case 3:
								goto IL_010C;
							case 5:
							{
								WorkSheet workSheet;
								if (workSheet.SheetName.Equals(A_0))
								{
									num = 0;
									continue;
								}
								num2++;
								num = 6;
								continue;
							}
							case 7:
								num = 1;
								continue;
							}
							IL_0083:
							if (true)
							{
							}
							num = 2;
							continue;
							goto IL_0083;
						}
						IL_010C:
						IL_011D:
						return;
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
									for (;;)
									{
										disposable.Dispose();
										switch ((1 == 1) ? 1 : 0)
										{
										case 0:
										case 2:
											break;
										default:
											goto IL_0171;
										}
									}
									IL_0171:
									if (false)
									{
									}
									num = 1;
									continue;
								case 1:
									goto IL_0180;
								case 2:
									if (disposable != null)
									{
										num = 0;
										continue;
									}
									goto IL_0182;
								}
								break;
							}
						}
						IL_0180:
						IL_0182:;
					}
					goto IL_0183;
				case 1:
					goto IL_0183;
				}
				if (this.ᜄ != null)
				{
					num = 1;
					continue;
				}
				break;
				IL_0183:
				num2 = 0;
				enumerator = this.ᜄ.ᜀ.Sheets.GetEnumerator();
				num = 0;
			}
			return;
		}
		}
	}

	// Token: 0x0600076B RID: 1899 RVA: 0x0004B43C File Offset: 0x0004A43C
	// Note: this type is marked as 'beforefieldinit'.
	static spr\u2373()
	{
		int num = 6;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		spr\u2373.ᜀ = RegexOptions.Compiled;
		spr\u2373.ᜁ = new Regex(HyperlinksCollectionEditor.b("ਡᬣᨥ笧䈩䤫䬭䐯ఱ漳樵欷ᨹ愻ᔽ椿\u1941ᡃ杅ᕇ扉獋牍ፏ㵑㡓⍕㕗㑙浛恝㭟㹡䁣㭥坧ㅩ\u2d6b䍭⩯⽱彳彵偷䕹䁻ⱽ\uef7f\uf581떃뢅펇횉ꢋ펍꾏캑\uf093붕놗ꂙ뒛ꆝ鲟\ue1a1쮣쪥\udda7잩슫鲭躯\ue9b1\ue8b3銵\ue5b7薹\ue7bbﾽ\uedbf飁駃\uedc5\ue1c7\ue2c9\uf3cb\uf2cd苏뷑ꏓ\ue4d5\ue6d7臙胛\ufadd뷟\udde1룣若쏧쏩", num), spr\u2373.ᜀ);
	}

	// Token: 0x040005EB RID: 1515
	private new static RegexOptions ᜀ;

	// Token: 0x040005EC RID: 1516
	public new static readonly Regex ᜁ;

	// Token: 0x040005ED RID: 1517
	private new ushort ᜂ;

	// Token: 0x040005EE RID: 1518
	private new string ᜃ;

	// Token: 0x040005EF RID: 1519
	private new WorkSheet ᜄ;
}
