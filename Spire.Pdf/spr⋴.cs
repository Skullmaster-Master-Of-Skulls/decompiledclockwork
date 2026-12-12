using System;
using System.Collections;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Drawing.Fonts.TrueType;

// Token: 0x020006A0 RID: 1696
internal class spr\u22F4
{
	// Token: 0x0600318B RID: 12683 RVA: 0x0028D600 File Offset: 0x0028C600
	internal void ᜀ(NameString A_0, int A_1, string A_2)
	{
		Hashtable hashtable;
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0064:
			hashtable[A_1] = A_2;
			num = 3;
			break;
		default:
			if (false)
			{
			}
			num = 1;
			break;
		}
		for (;;)
		{
			if (true)
			{
			}
			switch (num)
			{
			case 0:
				goto IL_0096;
			case 2:
				if (hashtable != null)
				{
					num = 0;
					continue;
				}
				return;
			case 3:
				goto IL_0079;
			case 4:
				return;
			}
			if (!spr\u1CC6.ᜋ(A_2))
			{
				num = 4;
			}
			else
			{
				hashtable = this.ᜀ(A_0);
				num = 2;
			}
		}
		return;
		IL_0079:
		return;
		IL_0096:
		goto IL_0064;
	}

	// Token: 0x0600318C RID: 12684 RVA: 0x0028D6A8 File Offset: 0x0028C6A8
	internal string ᜁ(NameString A_0)
	{
		int num = 5;
		string text = this.ᜂ(A_0);
		if (text == null)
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
				throw new InvalidOperationException(PdfNamedAction.b("톂\ue084\uf686ﲈ\uee8aﺌﮎ\uf490\uf792떔\uf696릘\uf59aﲜ\uf29e쒠莢횤펦\udba8슪쎬좮醰잲\uddb4횶춸鮺풼첾\ue1c0귂\uaac4돆\ue9c8믊뿌\uaaceꋐ뛒믔ꏖ律닚돜\uffde闠询胤쟦迨蓪菬鯮\udff0", num));
			}
		}
		return text;
	}

	// Token: 0x0600318D RID: 12685 RVA: 0x0028D710 File Offset: 0x0028C710
	internal string ᜂ(NameString A_0)
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0073:
			num = 0;
			break;
		default:
			if (false)
			{
			}
			goto IL_0040;
		}
		string text;
		Hashtable hashtable;
		for (;;)
		{
			IL_001E:
			switch (num)
			{
			case 0:
				if (text == null)
				{
					num = 2;
					continue;
				}
				return text;
			case 1:
				goto IL_00D6;
			case 2:
				text = (string)spr\u22F4.ᜀ(hashtable);
				num = 5;
				continue;
			case 3:
				if (hashtable == null)
				{
					num = 4;
					continue;
				}
				if (true)
				{
				}
				num = 6;
				continue;
			case 4:
				goto IL_005B;
			case 5:
				goto IL_00AD;
			case 6:
				if (hashtable.Count <= 0)
				{
					num = 1;
					continue;
				}
				goto IL_005D;
			}
			goto IL_0040;
		}
		IL_005B:
		return null;
		IL_005D:
		text = (string)hashtable[1033];
		goto IL_0073;
		IL_00AD:
		return text;
		IL_00D6:
		return null;
		IL_0040:
		hashtable = this.ᜀ(A_0);
		num = 3;
		goto IL_001E;
	}

	// Token: 0x0600318E RID: 12686 RVA: 0x0028D7F8 File Offset: 0x0028C7F8
	internal string[] ᜃ(NameString A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				Hashtable hashtable = this.ᜀ(A_0);
				int num = 1;
				for (;;)
				{
					IEnumerator enumerator;
					string[] array;
					int num2;
					switch (num)
					{
					case 0:
						goto IL_004D;
					case 1:
						if (hashtable == null)
						{
							num = 0;
							continue;
						}
						goto IL_012A;
					case 2:
						if (true)
						{
						}
						try
						{
							num = 3;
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
										if (false)
										{
										}
										num = 4;
										continue;
									}
									break;
								case 1:
								{
									if (!enumerator.MoveNext())
									{
										num = 0;
										continue;
									}
									string text = (string)enumerator.Current;
									array[num2] = text;
									num2++;
									num = 2;
									continue;
								}
								case 4:
									goto IL_00DC;
								}
								IL_009A:
								num = 1;
								continue;
								goto IL_009A;
							}
							IL_00DC:
							return array;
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
											num = 2;
											continue;
										}
										goto IL_0129;
									case 1:
										goto IL_0127;
									case 2:
										disposable.Dispose();
										num = 1;
										continue;
									}
									break;
								}
							}
							IL_0127:
							IL_0129:;
						}
						goto IL_012A;
					}
					break;
					IL_012A:
					array = new string[hashtable.Count];
					num2 = 0;
					enumerator = hashtable.Values.GetEnumerator();
					num = 2;
				}
			}
			IL_004D:
			return new string[0];
		}
	}

	// Token: 0x0600318F RID: 12687 RVA: 0x0028D97C File Offset: 0x0028C97C
	private Hashtable ᜀ(NameString A_0)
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
			for (;;)
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0082;
					case 1:
						switch (A_0)
						{
						case NameString.FamilyName:
							goto IL_008B;
						case NameString.SubFamilyName:
							goto IL_006B;
						case NameString.FontId:
						case NameString.Version:
							goto IL_0092;
						case NameString.FullFontName:
							goto IL_0064;
						case NameString.PostSciptName:
							goto IL_0084;
						default:
							num = 2;
							continue;
						}
						break;
					case 2:
						num = 0;
						continue;
					}
					break;
				}
			}
			IL_0064:
			return this.ᜁ;
			IL_0082:
			goto IL_0092;
			IL_0084:
			return this.ᜂ;
			IL_008B:
			return this.ᜀ;
			IL_0092:
			return null;
		}
		IL_006B:
		if (true)
		{
		}
		return this.ᜃ;
	}

	// Token: 0x06003190 RID: 12688 RVA: 0x0028DA28 File Offset: 0x0028CA28
	private static object ᜀ(Hashtable A_0)
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			IEnumerator enumerator = A_0.Values.GetEnumerator();
			object obj2;
			try
			{
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_009C;
						}
						break;
					case 2:
						num = 3;
						continue;
					case 3:
						goto IL_00AD;
					case 4:
					{
						if (!enumerator.MoveNext())
						{
							num = 2;
							continue;
						}
						object obj = enumerator.Current;
						obj2 = obj;
						num = 1;
						continue;
					}
					}
					num = 4;
				}
				IL_009C:
				if (false)
				{
				}
				return obj2;
				IL_00AD:
				goto IL_002E;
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
							goto IL_00F4;
						case 1:
							if (disposable != null)
							{
								num = 2;
								continue;
							}
							goto IL_00F6;
						case 2:
							disposable.Dispose();
							num = 0;
							continue;
						}
						break;
					}
				}
				IL_00F4:
				IL_00F6:;
			}
			return obj2;
			IL_002E:
			return null;
		}
		}
	}

	// Token: 0x04002758 RID: 10072
	private readonly Hashtable ᜀ = new Hashtable();

	// Token: 0x04002759 RID: 10073
	private readonly Hashtable ᜁ = new Hashtable();

	// Token: 0x0400275A RID: 10074
	private readonly Hashtable ᜂ = new Hashtable();

	// Token: 0x0400275B RID: 10075
	private readonly Hashtable ᜃ = new Hashtable();
}
