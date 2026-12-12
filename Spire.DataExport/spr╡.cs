using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Win32;
using Spire.DataExport.CollectionEditors;

// Token: 0x02000074 RID: 116
internal abstract class spr\u2561
{
	// Token: 0x0600039D RID: 925 RVA: 0x00021F10 File Offset: 0x00020F10
	public static bool ᜃ(string A_0)
	{
		int num = 13;
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			int num2 = -1;
			bool flag;
			try
			{
				int num3 = 6;
				for (;;)
				{
					string text;
					switch (num3)
					{
					case 0:
						if (num2 >= 0)
						{
							num3 = 8;
							continue;
						}
						goto IL_0136;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_009E;
						default:
							if (false)
							{
							}
							num3 = 0;
							continue;
						}
						break;
					case 2:
						goto IL_0142;
					case 3:
						flag = false;
						num3 = 7;
						continue;
					case 4:
						goto IL_00A7;
					case 5:
						if (text.Length > 0)
						{
							num3 = 1;
							continue;
						}
						goto IL_0136;
					case 7:
						goto IL_00B8;
					case 8:
					{
						string text2 = text.Substring(0, num2);
						string text3 = text.Substring(num2 + 3);
						flag = spr\u2561.ᜁ(text2, text3);
						goto IL_009E;
					}
					}
					if (A_0 == null)
					{
						num3 = 3;
						continue;
					}
					text = spr\u2561.ᜀ(A_0);
					num2 = text.IndexOf(HyperlinksCollectionEditor.b("尨弪䤬", num));
					num3 = 5;
					continue;
					IL_009E:
					num3 = 4;
					continue;
					IL_0136:
					num3 = 2;
				}
				IL_00A7:
				IL_00B8:
				return flag;
				IL_0142:
				return false;
			}
			catch (Exception)
			{
				flag = false;
			}
			return flag;
		}
		}
	}

	// Token: 0x0600039E RID: 926 RVA: 0x00022088 File Offset: 0x00021088
	public static void ᜃ(string A_0, string A_1)
	{
		int num = 14;
		try
		{
			int num2 = 3;
			for (;;)
			{
				RegistryKey registryKey;
				switch (num2)
				{
				case 0:
					num2 = 9;
					continue;
				case 1:
					num2 = 7;
					continue;
				case 2:
					goto IL_0133;
				case 4:
					if (registryKey != null)
					{
						num2 = 0;
						continue;
					}
					goto IL_0128;
				case 5:
					goto IL_0055;
				case 6:
					goto IL_0128;
				case 7:
					if (A_0.Length <= 0)
					{
						goto IL_0128;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0055;
					default:
						if (false)
						{
						}
						num2 = 8;
						continue;
					}
					break;
				case 8:
					if (true)
					{
					}
					registryKey.SetValue(HyperlinksCollectionEditor.b("昩䔫䴭唯就䜳匵", num), A_1);
					registryKey.SetValue(HyperlinksCollectionEditor.b("砩䤫䤭縯匱夳匵", num), A_0);
					num2 = 6;
					continue;
				case 9:
					if (A_1.Length > 0)
					{
						num2 = 1;
						continue;
					}
					goto IL_0128;
				}
				if (spr\u2561.ᜁ(A_0, A_1))
				{
					num2 = 5;
					continue;
				}
				goto IL_0128;
				IL_0055:
				registryKey = Registry.CurrentUser.CreateSubKey(HyperlinksCollectionEditor.b("礩䌫䠭䐯䔱唳䐵崷昹夻ጽ⤿⅁⅃⑅⑇㽉⥋ቍ\u034f≑㵓\u2455㵗瑙ᡛ㽝ᑟ\u0361Ⅳṥᡧթṫ\u1a6dⱯ䁱婳䙵䥷♹", num));
				num2 = 4;
				continue;
				IL_0128:
				num2 = 2;
			}
			IL_0133:;
		}
		catch (Exception)
		{
		}
	}

	// Token: 0x0600039F RID: 927 RVA: 0x000221F4 File Offset: 0x000211F4
	public static string ᜂ(string A_0)
	{
		int num = 1;
		switch (0)
		{
		default:
		{
			string text3;
			try
			{
				for (;;)
				{
					string text = spr\u2561.ᜀ(A_0);
					int num2 = text.IndexOf(HyperlinksCollectionEditor.b("栜欞䔠", num));
					int num3 = 1;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00CD;
							default:
								goto IL_00B5;
							}
							break;
						case 1:
							if (text.Length > 0)
							{
								num3 = 5;
								continue;
							}
							goto IL_00DB;
						case 2:
						{
							string text2 = text.Substring(0, num2);
							text3 = text2;
							num3 = 0;
							continue;
						}
						case 3:
							if (num2 >= 0)
							{
								goto IL_00CD;
							}
							goto IL_00DB;
						case 4:
							goto IL_00E7;
						case 5:
							num3 = 3;
							continue;
						}
						break;
						IL_00CD:
						num3 = 2;
						continue;
						IL_00DB:
						num3 = 4;
					}
				}
				IL_00B5:
				if (false)
				{
				}
				goto IL_00F5;
				IL_00E7:
				goto IL_0021;
			}
			catch (Exception)
			{
				text3 = string.Empty;
			}
			goto IL_00F5;
			IL_0021:
			return string.Empty;
			IL_00F5:
			if (true)
			{
			}
			return text3;
		}
		}
	}

	// Token: 0x060003A0 RID: 928 RVA: 0x00022310 File Offset: 0x00021310
	private static byte[] ᜂ(string A_0, string A_1)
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
		return null;
	}

	// Token: 0x060003A1 RID: 929 RVA: 0x0002234C File Offset: 0x0002134C
	public static string ᜀ(RegistryKey A_0, string A_1)
	{
		int num = 18;
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			string text3;
			try
			{
				for (;;)
				{
					RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(HyperlinksCollectionEditor.b("紭弯吱䀳䄵夷䠹夻戽┿潁ⵃ╅ⵇ⡉⁋㭍㕏๑ݓ♕ㅗ⡙㥛灝\u245f\u0361\u1063ݥⵧቩᱫŭɯٱ⡳䑵噷䩹䵻≽", num));
					int num2 = 0;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (registryKey != null)
							{
								num2 = 3;
								continue;
							}
							num2 = 2;
							continue;
						case 1:
							goto IL_0100;
						case 2:
							goto IL_010E;
						case 3:
						{
							string text = registryKey.GetValue(HyperlinksCollectionEditor.b("戭夯儱儳堵䬷弹", num)).ToString();
							string text2 = registryKey.GetValue(HyperlinksCollectionEditor.b("簭唯唱稳圵唷弹", num)).ToString();
							text3 = spr\u2561.ᜁ(text2 + HyperlinksCollectionEditor.b("嬭䐯嘱", num) + text);
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0100;
							default:
								if (false)
								{
								}
								num2 = 1;
								continue;
							}
							break;
						}
						}
						break;
					}
				}
				IL_0100:
				return text3;
				IL_010E:
				goto IL_0037;
			}
			catch (Exception)
			{
				goto IL_0037;
			}
			return text3;
			IL_0037:
			return string.Empty;
		}
		}
	}

	// Token: 0x060003A2 RID: 930 RVA: 0x00022484 File Offset: 0x00021484
	internal static string ᜀ(string A_0, string A_1, string A_2, string A_3, int A_4, string A_5, int A_6)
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
		byte[] bytes = Encoding.ASCII.GetBytes(A_5);
		byte[] bytes2 = Encoding.ASCII.GetBytes(A_2);
		byte[] array = Convert.FromBase64String(A_0);
		PasswordDeriveBytes passwordDeriveBytes = new PasswordDeriveBytes(A_1, bytes2, A_3, A_4);
		byte[] bytes3 = passwordDeriveBytes.GetBytes(A_6 / 8);
		ICryptoTransform cryptoTransform = new RijndaelManaged
		{
			Mode = CipherMode.CBC
		}.CreateDecryptor(bytes3, bytes);
		MemoryStream memoryStream = new MemoryStream(array);
		CryptoStream cryptoStream = new CryptoStream(memoryStream, cryptoTransform, CryptoStreamMode.Read);
		byte[] array2 = new byte[array.Length];
		int num = cryptoStream.Read(array2, 0, array2.Length);
		memoryStream.Close();
		cryptoStream.Close();
		return Encoding.UTF8.GetString(array2, 0, num);
	}

	// Token: 0x060003A3 RID: 931 RVA: 0x00022560 File Offset: 0x00021560
	internal static string ᜁ(string A_0)
	{
		string text;
		for (;;)
		{
			text = "";
			int num = 0;
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0034;
				case 1:
					if (true)
					{
					}
					if (num >= A_0.Length)
					{
						num2 = 3;
						continue;
					}
					text += A_0[num] + '\n' - '\u0002';
					num++;
					num2 = 2;
					continue;
				case 2:
					goto IL_0034;
				case 3:
					return text;
				}
				break;
				IL_0034:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					num2 = 1;
					break;
				}
			}
		}
		return text;
	}

	// Token: 0x060003A4 RID: 932 RVA: 0x0002260C File Offset: 0x0002160C
	internal static string ᜀ(string A_0)
	{
		string text;
		for (;;)
		{
			text = "";
			int num = 0;
			if (true)
			{
			}
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return text;
				case 1:
					goto IL_003C;
				case 2:
					if (num >= A_0.Length)
					{
						num2 = 0;
						continue;
					}
					text += A_0[num] - '\n' + '\u0002';
					num++;
					num2 = 1;
					continue;
				case 3:
					goto IL_003C;
				}
				break;
				IL_003C:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					num2 = 2;
					break;
				}
			}
		}
		return text;
	}

	// Token: 0x060003A5 RID: 933 RVA: 0x000226B8 File Offset: 0x000216B8
	internal static bool ᜁ(string A_0, string A_1)
	{
		int num = 0;
		switch (0)
		{
		default:
		{
			string text = HyperlinksCollectionEditor.b("氛氝䬟戡圣別䴧丩䜫䬭", num);
			string text2 = HyperlinksCollectionEditor.b("伛渝䤟倡䄣\u0825氧䬩堫伭甯䨱䐳夵䨷丹\u0d3b愽爿", num);
			string text3 = HyperlinksCollectionEditor.b("伛嘝感ጡ", num);
			int num2 = 2;
			string text4 = HyperlinksCollectionEditor.b("尛⼝戟အ䜣ᔥ洧ḩ丫ᬭ瘯б尳ĵ強夹", num);
			int num3 = 128;
			bool flag;
			try
			{
				int num4 = 8;
				for (;;)
				{
					string text5;
					int num5;
					switch (num4)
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
							if (text5 == A_0)
							{
								num4 = 10;
								continue;
							}
							num5++;
							num4 = 4;
							continue;
						}
						break;
					case 1:
						goto IL_00F3;
					case 2:
						if (num5 >= 100)
						{
							num4 = 5;
							continue;
						}
						num4 = 0;
						continue;
					case 3:
						goto IL_018E;
					case 4:
						goto IL_00F8;
					case 5:
						flag = false;
						num4 = 3;
						continue;
					case 6:
						goto IL_00E2;
					case 7:
						flag = false;
						num4 = 6;
						continue;
					case 9:
						goto IL_00F8;
					case 10:
						flag = true;
						num4 = 1;
						continue;
					}
					if (A_0.Trim().Length <= 0)
					{
						num4 = 7;
						continue;
					}
					text5 = spr\u2561.ᜀ(A_1, text, text2, text3, num2, text4, num3);
					num5 = 0;
					num4 = 9;
					continue;
					IL_00F8:
					num4 = 2;
				}
				IL_00E2:
				IL_00F3:
				IL_018E:;
			}
			catch (Exception)
			{
				return false;
			}
			if (true)
			{
			}
			return flag;
		}
		}
	}

	// Token: 0x060003A6 RID: 934 RVA: 0x00022884 File Offset: 0x00021884
	internal static string ᜀ(string A_0, string A_1)
	{
		int num = 0;
		string text = HyperlinksCollectionEditor.b("氛氝䬟戡圣別䴧丩䜫䬭", num);
		string text2 = HyperlinksCollectionEditor.b("伛渝䤟倡䄣\u0825氧䬩堫伭甯䨱䐳夵䨷丹", num);
		string text3 = HyperlinksCollectionEditor.b("伛嘝感ጡ", num);
		int num2 = 2;
		string text4 = HyperlinksCollectionEditor.b("尛⼝戟အ䜣ᔥ洧ḩ丫ᬭ瘯б尳ĵ強夹", num);
		int num3 = 128;
		if (A_0.Trim().Length > 0)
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
				return spr\u2561.ᜀ(A_0 + HyperlinksCollectionEditor.b("椛樝䐟", num) + A_1, text, text2, text3, num2, text4, num3);
			}
		}
		if (true)
		{
		}
		return string.Empty;
	}

	// Token: 0x060003A8 RID: 936 RVA: 0x00022960 File Offset: 0x00021960
	// Note: this type is marked as 'beforefieldinit'.
	static spr\u2561()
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
		spr\u2561.ᜀ = true;
		spr\u2561.ᜁ = string.Empty;
		spr\u2561.ᜂ = string.Empty;
	}

	// Token: 0x04000275 RID: 629
	internal static bool ᜀ;

	// Token: 0x04000276 RID: 630
	internal static string ᜁ;

	// Token: 0x04000277 RID: 631
	internal static string ᜂ;
}
