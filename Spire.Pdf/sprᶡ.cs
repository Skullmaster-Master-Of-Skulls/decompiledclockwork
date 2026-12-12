using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Net;
using System.Reflection;
using System.Security;
using System.Threading;
using Microsoft.Win32;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Base;
using Spire.Pdf.General.Paper.Drawing.Ps;

// Token: 0x02000BB4 RID: 2996
internal class spr\u1DA1
{
	// Token: 0x06005DEB RID: 24043 RVA: 0x004ACAC8 File Offset: 0x004ABAC8
	private spr\u1DA1()
	{
	}

	// Token: 0x06005DEC RID: 24044 RVA: 0x004ACADC File Offset: 0x004ABADC
	public static Stream ᜂ(string A_0)
	{
		int num = 2;
		Stream manifestResourceStream;
		for (;;)
		{
			Assembly callingAssembly = Assembly.GetCallingAssembly();
			manifestResourceStream = callingAssembly.GetManifestResourceStream(A_0);
			if (manifestResourceStream == null)
			{
				break;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_005E;
			}
		}
		if (true)
		{
		}
		throw new InvalidOperationException(string.Format(PdfNamedAction.b("썿\ue381\uea83\ue885\ue787ﺉ겋\ue88d憐ﲑ\uf093뚕\uea97ﾙ\uef9b\uf19d햟킡잣쎥袧趩\ud7ab麭춯閱骳", num), A_0));
		IL_005E:
		if (false)
		{
		}
		return manifestResourceStream;
	}

	// Token: 0x06005DED RID: 24045 RVA: 0x004ACB50 File Offset: 0x004ABB50
	public static Stream ᜁ(string A_0)
	{
		switch (0)
		{
		default:
		{
			int num = 0;
			MemoryStream memoryStream;
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
				{
					if (true)
					{
					}
					if (false)
					{
					}
					Stream responseStream;
					switch (num)
					{
					case 1:
						goto IL_00B7;
					case 2:
						try
						{
							spr\u1CC6.ᜀ(responseStream, memoryStream);
							goto IL_00E0;
						}
						finally
						{
							num = 2;
							for (;;)
							{
								switch (num)
								{
								case 0:
									goto IL_00B4;
								case 1:
									((IDisposable)responseStream).Dispose();
									num = 0;
									continue;
								}
								if (responseStream == null)
								{
									break;
								}
								num = 1;
							}
							IL_00B4:;
						}
						goto IL_00B7;
					}
					break;
					IL_00B7:
					WebRequest webRequest = WebRequest.Create(A_0);
					WebResponse response = webRequest.GetResponse();
					memoryStream = new MemoryStream();
					responseStream = response.GetResponseStream();
					num = 2;
					continue;
				}
				}
				if (!spr\u1A74.ᜎ(A_0))
				{
					goto IL_00EA;
				}
				num = 1;
			}
			IL_00E0:
			memoryStream.Position = 0L;
			return memoryStream;
			IL_00EA:
			return File.OpenRead(A_0);
		}
		}
	}

	// Token: 0x06005DEE RID: 24046 RVA: 0x004ACC60 File Offset: 0x004ABC60
	public static Platform ᜊ()
	{
		for (;;)
		{
			PlatformID platform = Environment.OSVersion.Platform;
			int num = 5;
			for (;;)
			{
				int platform2;
				bool flag;
				bool flag2;
				switch (num)
				{
				case 0:
					if (platform != PlatformID.Win32S)
					{
						num = 4;
						continue;
					}
					goto IL_0113;
				case 1:
					num = 0;
					continue;
				case 2:
					goto IL_00FA;
				case 3:
					num = 9;
					continue;
				case 4:
					num = 10;
					continue;
				case 5:
					if (platform != PlatformID.Win32NT)
					{
						num = 1;
						continue;
					}
					goto IL_0113;
				case 6:
					return Platform.MacOS;
				case 7:
					num = 14;
					continue;
				case 8:
					return Platform.Windows;
				case 9:
					if (platform2 != 128)
					{
						num = 6;
						continue;
					}
					return Platform.Unix;
				case 10:
					if (platform != PlatformID.Win32Windows)
					{
						num = 13;
						continue;
					}
					goto IL_0113;
				case 11:
					flag = platform == PlatformID.WinCE;
					goto IL_0132;
				case 12:
					if (!flag2)
					{
						platform2 = (int)Environment.OSVersion.Platform;
						num = 2;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00FA;
					default:
						if (false)
						{
						}
						num = 8;
						continue;
					}
					break;
				case 13:
					num = 11;
					continue;
				case 14:
					if (platform2 != 6)
					{
						num = 3;
						continue;
					}
					return Platform.Unix;
				case 15:
					flag = true;
					goto IL_0132;
				}
				break;
				IL_00FA:
				if (platform2 != 4)
				{
					num = 7;
					continue;
				}
				return Platform.Unix;
				IL_0113:
				num = 15;
				continue;
				IL_0132:
				flag2 = flag;
				if (true)
				{
				}
				num = 12;
			}
		}
		return Platform.MacOS;
	}

	// Token: 0x06005DEF RID: 24047 RVA: 0x004ACDF0 File Offset: 0x004ABDF0
	public static bool ᜉ()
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
		return spr\u1DA1.ᜊ() == Platform.Unix;
	}

	// Token: 0x06005DF0 RID: 24048 RVA: 0x004ACE34 File Offset: 0x004ABE34
	public static bool ᜈ()
	{
		Version version;
		for (;;)
		{
			OperatingSystem osversion = Environment.OSVersion;
			version = osversion.Version;
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_00C0;
				case 1:
					if (osversion.Platform == PlatformID.Win32NT)
					{
						num = 5;
						continue;
					}
					return false;
				case 2:
					return true;
				case 3:
					if (version.Major == 6)
					{
						num = 0;
						continue;
					}
					goto IL_0055;
				case 4:
					if (version.Major <= 6)
					{
						return false;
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
						num = 2;
						continue;
					}
					break;
				case 5:
					num = 3;
					continue;
				}
				break;
				IL_0055:
				num = 4;
			}
		}
		return true;
		IL_00C0:
		if (true)
		{
		}
		return version.Minor > 0;
	}

	// Token: 0x06005DF1 RID: 24049 RVA: 0x004ACF08 File Offset: 0x004ABF08
	public static void ᜀ(IDictionary A_0)
	{
		int num = 6;
		try
		{
			switch (0)
			{
			default:
				for (;;)
				{
					string text = spr\u1DA1.ᜇ();
					if (true)
					{
					}
					int num2 = 1;
					for (;;)
					{
						RegistryKey registryKey;
						switch (num2)
						{
						case 0:
							goto IL_0230;
						case 1:
							if (!spr\u1CC6.ᜋ(text))
							{
								num2 = 4;
								continue;
							}
							goto IL_01EB;
						case 2:
							goto IL_0222;
						case 3:
							try
							{
								num2 = 1;
								for (;;)
								{
									int num3;
									string[] array;
									string text3;
									switch (num2)
									{
									case 0:
										goto IL_00D0;
									case 2:
										goto IL_00D0;
									case 3:
										if (num3 >= array.Length)
										{
											num2 = 5;
											continue;
										}
										goto IL_0169;
									case 4:
										goto IL_018C;
									case 5:
										goto IL_0180;
									case 6:
										try
										{
											for (;;)
											{
												string text2 = (string)registryKey.GetValue(text3);
												num2 = 3;
												for (;;)
												{
													switch (num2)
													{
													case 0:
														goto IL_015E;
													case 1:
														goto IL_014B;
													case 2:
														text2 = Path.Combine(text, text2);
														num2 = 1;
														continue;
													case 3:
														if (!Path.IsPathRooted(text2))
														{
															num2 = 2;
															continue;
														}
														goto IL_014B;
													}
													break;
													IL_014B:
													A_0[text2] = text2;
													num2 = 0;
												}
											}
											IL_015E:
											goto IL_00BF;
										}
										catch (ArgumentException)
										{
											goto IL_00BF;
										}
										goto IL_0169;
										IL_00BF:
										num3++;
										num2 = 0;
										continue;
									case 7:
									{
										string[] valueNames = registryKey.GetValueNames();
										array = valueNames;
										num3 = 0;
										num2 = 2;
										continue;
									}
									}
									if (registryKey != null)
									{
										num2 = 7;
										continue;
									}
									goto IL_0180;
									IL_00D0:
									num2 = 3;
									continue;
									IL_0169:
									text3 = array[num3];
									num2 = 6;
									continue;
									IL_0180:
									num2 = 4;
								}
								IL_018C:
								goto IL_0224;
							}
							finally
							{
								num2 = 1;
								for (;;)
								{
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_01E8;
									default:
										if (false)
										{
										}
										switch (num2)
										{
										case 0:
											((IDisposable)registryKey).Dispose();
											num2 = 2;
											continue;
										case 2:
											goto IL_01E8;
										}
										if (registryKey == null)
										{
											goto IL_01EA;
										}
										num2 = 0;
										break;
									}
								}
								IL_01E8:
								IL_01EA:;
							}
							goto IL_01EB;
							IL_0224:
							num2 = 0;
							continue;
						case 4:
							num2 = 2;
							continue;
						}
						break;
						IL_01EB:
						registryKey = Registry.LocalMachine.OpenSubKey(PdfNamedAction.b("힃즅캇\ude89\udb8b쾍슏힑좓\udb95\uf197蓮\uee9b\uf19d펟춡슣튥\uf4a7ﶩ얫삭풯\uddb1쎳억颷\uf4b9\ue8bb\ue2bd莿럁뛃듅귇\ua4c9룋飍뗏ꃑꟓ뿕럗듙胛飝迟賡郣闥", num), false);
						num2 = 3;
					}
				}
				IL_0222:
				IL_0230:
				break;
			}
		}
		catch (Exception)
		{
		}
	}

	// Token: 0x06005DF2 RID: 24050 RVA: 0x004AD1A0 File Offset: 0x004AC1A0
	public static string ᜇ()
	{
		int num = 18;
		string text;
		try
		{
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			text = Path.Combine(Environment.GetEnvironmentVariable(PdfNamedAction.b("잏\udb91\uda93튕톗좙", num)), PdfNamedAction.b("횏\ufd91望\ue295\ueb97", num));
		}
		catch (SecurityException)
		{
			text = string.Empty;
		}
		if (true)
		{
		}
		return text;
	}

	// Token: 0x06005DF3 RID: 24051 RVA: 0x004AD228 File Offset: 0x004AC228
	public static string[] ᜆ()
	{
		int num = 1;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		return new string[]
		{
			spr\u1DA1.ᜅ(),
			PdfNamedAction.b("偾\uf480\uf082\uf784ꢆ愈\ue38a\uec8cﶎ\uf490벒\uf394\uf896\uf798\uef9a\uee9c", num),
			PdfNamedAction.b("偾\uf480\uf082\uf784ꢆ\ue588\ue48a\uee8c\uee8e\ufd90벒\ue694ﾖ\uf898\ue99a\uf89c낞잠첢쮤펦\udaa8", num),
			PdfNamedAction.b("偾\uf480\uf082\uf784ꢆ톈몊벌\udd8eꞐ벒璉ﺖﮘ뒚얜꺞邠貢쎤좦잨\udfaa\udeac", num)
		};
	}

	// Token: 0x06005DF4 RID: 24052 RVA: 0x004AD2B0 File Offset: 0x004AC2B0
	private static string ᜅ()
	{
		int num = 5;
		string environmentVariable;
		for (;;)
		{
			if (true)
			{
			}
			environmentVariable = Environment.GetEnvironmentVariable(PdfNamedAction.b("\uf682\uf684\ue286ﮈꖊ\ue58c\ue08eﲐ\uf692", num));
			if (!spr\u1CC6.ᜋ(environmentVariable))
			{
				break;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0055;
			}
		}
		return "";
		IL_0055:
		if (false)
		{
		}
		return Path.Combine(environmentVariable, PdfNamedAction.b("궂\ue384\ue886\ue788ﾊﺌ", num));
	}

	// Token: 0x06005DF5 RID: 24053 RVA: 0x004AD32C File Offset: 0x004AC32C
	public static int ᜄ()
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
		return Environment.TickCount;
	}

	// Token: 0x06005DF6 RID: 24054 RVA: 0x004AD36C File Offset: 0x004AC36C
	public static void ᜀ(string A_0)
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
		CultureInfo cultureInfo = new CultureInfo(A_0);
		Thread.CurrentThread.CurrentCulture = cultureInfo;
		Thread.CurrentThread.CurrentUICulture = cultureInfo;
	}

	// Token: 0x06005DF7 RID: 24055 RVA: 0x004AD3C4 File Offset: 0x004AC3C4
	public static void ᜀ(string A_0, PsCultureInfo A_1)
	{
		CultureInfo cultureInfo = new CultureInfo(A_0);
		switch (A_1)
		{
		case PsCultureInfo.CurrentCulture:
			if (true)
			{
			}
			Thread.CurrentThread.CurrentCulture = cultureInfo;
			return;
		case PsCultureInfo.CurrentUICulture:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				Thread.CurrentThread.CurrentUICulture = cultureInfo;
				return;
			}
			break;
		}
	}

	// Token: 0x06005DF8 RID: 24056 RVA: 0x004AD430 File Offset: 0x004AC430
	public static string ᜃ()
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
		return Thread.CurrentThread.CurrentUICulture.Name;
	}

	// Token: 0x06005DF9 RID: 24057 RVA: 0x004AD47C File Offset: 0x004AC47C
	public static string ᜂ()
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
		return Thread.CurrentThread.CurrentCulture.Name;
	}

	// Token: 0x06005DFA RID: 24058 RVA: 0x004AD4C8 File Offset: 0x004AC4C8
	public static void ᜁ()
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
		Thread.CurrentThread.CurrentCulture = spr\u1DA1.ᜁ;
		Thread.CurrentThread.CurrentUICulture = spr\u1DA1.ᜁ;
	}

	// Token: 0x06005DFB RID: 24059 RVA: 0x004AD524 File Offset: 0x004AC524
	public static void ᜀ()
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
		Thread.CurrentThread.CurrentCulture = spr\u1DA1.ᜀ;
		Thread.CurrentThread.CurrentUICulture = spr\u1DA1.ᜀ;
	}

	// Token: 0x06005DFC RID: 24060 RVA: 0x004AD580 File Offset: 0x004AC580
	// Note: this type is marked as 'beforefieldinit'.
	static spr\u1DA1()
	{
		int num = 13;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		spr\u1DA1.ᜀ = Thread.CurrentThread.CurrentCulture;
		spr\u1DA1.ᜁ = new CultureInfo(PdfNamedAction.b("\uee8a\ue38cꊎﾐ\ue992", num));
	}

	// Token: 0x0400405F RID: 16479
	private static readonly CultureInfo ᜀ;

	// Token: 0x04004060 RID: 16480
	private static readonly CultureInfo ᜁ;
}
