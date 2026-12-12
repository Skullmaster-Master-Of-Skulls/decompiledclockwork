using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Threading;
using Spire.License.V1_0;

namespace Spire.License
{
	// Token: 0x0200000C RID: 12
	public class LicenseProvider : LicenseProvider
	{
		/// <summary>
		/// Provides a license by a license file path, which will be used for loading license.
		/// </summary>
		/// <param name="licenseFileFullPath">License file full path.</param>
		// Token: 0x06000036 RID: 54 RVA: 0x00004398 File Offset: 0x00002598
		public static void SetLicenseFileFullPath(string licenseFileFullPath)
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
				lock (LicenseProvider.h)
				{
					LicenseProvider.a = licenseFileFullPath;
				}
				break;
			}
		}

		/// <summary>
		/// Sets the license file name, which will be used for loading license.
		/// </summary>
		/// <param name="licenseFileName">License file name.</param>
		// Token: 0x06000037 RID: 55 RVA: 0x00004400 File Offset: 0x00002600
		public static void SetLicenseFileName(string licenseFileName)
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
				lock (LicenseProvider.h)
				{
					LicenseProvider.d = licenseFileName;
				}
				break;
			}
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00004468 File Offset: 0x00002668
		public static string GetLicenseFileName()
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
			return LicenseProvider.d;
		}

		/// <summary>
		/// Provides a license by a license file object, which will be used for loading license.
		/// </summary>
		/// <param name="licenseFile">License file object.</param>
		// Token: 0x06000039 RID: 57 RVA: 0x000044A8 File Offset: 0x000026A8
		public static void SetLicenseFile(FileInfo licenseFile)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
			{
				if (false)
				{
				}
				object obj;
				Monitor.Enter(obj = LicenseProvider.h);
				try
				{
					LicenseProvider.b = licenseFile;
				}
				finally
				{
					if (true)
					{
					}
					Monitor.Exit(obj);
				}
				break;
			}
			}
		}

		/// <summary>
		/// Provides a license by a license stream, which will be used for loading license.
		/// </summary>
		/// <param name="licenseFileStream">License data stream.</param>
		// Token: 0x0600003A RID: 58 RVA: 0x00004510 File Offset: 0x00002710
		public static void SetLicenseFileStream(Stream licenseFileStream)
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
				lock (LicenseProvider.h)
				{
					LicenseProvider.c = licenseFileStream;
				}
				break;
			}
		}

		/// <summary>
		/// Provides a license by a license key, which will be used for loading license.
		/// </summary>
		/// <param name="key">The value of the Key attribute of the element License of you license xml file.</param>
		// Token: 0x0600003B RID: 59 RVA: 0x00004578 File Offset: 0x00002778
		public static void SetLicenseKey(string key)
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
				lock (LicenseProvider.h)
				{
					LicenseProvider.f = key;
				}
				break;
			}
		}

		/// <summary>
		/// Clear all cached license.
		/// </summary>
		// Token: 0x0600003C RID: 60 RVA: 0x000045E0 File Offset: 0x000027E0
		public static void ClearLicense()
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
				lock (LicenseProvider.h)
				{
					int num = 2;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_008F;
						case 1:
							LicenseProvider.e.Clear();
							num = 3;
							continue;
						case 3:
							goto IL_0081;
						}
						if (true)
						{
						}
						if (LicenseProvider.e != null)
						{
							num = 1;
							continue;
						}
						IL_0081:
						LicenseProvider.e = null;
						num = 0;
					}
					IL_008F:;
				}
				break;
			}
		}

		/// <summary>
		/// Load the license provided by current setting to the license cache.
		/// </summary>
		// Token: 0x0600003D RID: 61 RVA: 0x00004698 File Offset: 0x00002898
		public static void LoadLicense()
		{
			try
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
					lock (LicenseProvider.h)
					{
						int num = 3;
						for (;;)
						{
							LicenseInfo licenseInfo;
							switch (num)
							{
							case 0:
								goto IL_00F8;
							case 1:
								goto IL_00ED;
							case 2:
								if (!LicenseProvider.e.ContainsKey(licenseInfo.Key))
								{
									num = 6;
									continue;
								}
								goto IL_00ED;
							case 4:
								num = 2;
								continue;
							case 5:
								LicenseProvider.e = new Dictionary<string, LicenseInfo>();
								num = 8;
								continue;
							case 6:
								LicenseProvider.e.Add(licenseInfo.Key, licenseInfo);
								num = 1;
								continue;
							case 7:
								if (licenseInfo != null)
								{
									num = 4;
									continue;
								}
								goto IL_00ED;
							case 8:
								goto IL_009E;
							}
							if (LicenseProvider.e == null)
							{
								num = 5;
								continue;
							}
							IL_009E:
							licenseInfo = LicenseProvider.a(null);
							licenseInfo.c();
							num = 7;
							continue;
							IL_00ED:
							num = 0;
						}
						IL_00F8:;
					}
					break;
				}
			}
			catch (Exception)
			{
			}
			if (true)
			{
			}
		}

		// Token: 0x0600003E RID: 62 RVA: 0x000047F4 File Offset: 0x000029F4
		private static void b(Type A_0)
		{
			if (true)
			{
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
				lock (LicenseProvider.h)
				{
					int num = 1;
					for (;;)
					{
						LicenseInfo licenseInfo;
						switch (num)
						{
						case 0:
							goto IL_00FF;
						case 2:
							LicenseProvider.e = new Dictionary<string, LicenseInfo>();
							num = 8;
							continue;
						case 3:
							if (!LicenseProvider.e.ContainsKey(licenseInfo.Key))
							{
								num = 4;
								continue;
							}
							goto IL_00FF;
						case 4:
							LicenseProvider.e.Add(licenseInfo.Key, licenseInfo);
							num = 0;
							continue;
						case 5:
							if (licenseInfo != null)
							{
								num = 7;
								continue;
							}
							goto IL_00FF;
						case 6:
							goto IL_010A;
						case 7:
							num = 3;
							continue;
						case 8:
							goto IL_00B0;
						}
						if (LicenseProvider.e == null)
						{
							num = 2;
							continue;
						}
						IL_00B0:
						licenseInfo = LicenseProvider.a(A_0);
						licenseInfo.c();
						num = 5;
						continue;
						IL_00FF:
						num = 6;
					}
					IL_010A:;
				}
				break;
			}
		}

		/// <param name="context"></param>
		/// <param name="type"></param>
		/// <param name="instance"></param>
		/// <param name="allowExceptions"></param>
		/// <returns></returns>
		// Token: 0x0600003F RID: 63 RVA: 0x00004924 File Offset: 0x00002B24
		public override License GetLicense(LicenseContext context, Type type, object instance, bool allowExceptions)
		{
			LicenseInfo licenseInfo;
			for (;;)
			{
				bool flag = false;
				licenseInfo = null;
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (LicenseProvider.e != null)
						{
							if (true)
							{
							}
							num = 3;
							continue;
						}
						goto IL_008E;
					case 1:
						if (LicenseProvider.e.Count == 0)
						{
							num = 2;
							continue;
						}
						goto IL_0047;
					case 2:
						goto IL_008E;
					case 3:
						IL_0045:
						goto IL_0070;
					}
					break;
					IL_0070:
					num = 1;
					continue;
					try
					{
						IL_0047:
						licenseInfo = this.a(type, instance);
						goto IL_009B;
					}
					catch (Exception)
					{
						if (!flag)
						{
							try
							{
								LicenseProvider.b(type);
								flag = true;
								licenseInfo = this.a(type, instance);
							}
							catch (Exception)
							{
							}
						}
						goto IL_009B;
					}
					goto IL_0070;
					IL_009B:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0045;
					default:
						goto IL_00B1;
					}
					try
					{
						IL_008E:
						LicenseProvider.b(type);
						flag = true;
						goto IL_0047;
					}
					catch (Exception)
					{
						goto IL_0047;
					}
					goto IL_009B;
				}
			}
			IL_00B1:
			if (false)
			{
			}
			return licenseInfo;
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00004A14 File Offset: 0x00002C14
		private LicenseInfo a(Type A_0, object A_1)
		{
			int num = 10;
			switch (0)
			{
			default:
			{
				int num2 = 5;
				for (;;)
				{
					IEnumerable<LicenseInfo> enumerable;
					IEnumerator<LicenseInfo> enumerator;
					switch (num2)
					{
					case 0:
					{
						try
						{
							enumerable = LicenseProvider.e.Values;
							goto IL_0167;
						}
						finally
						{
							object obj;
							Monitor.Exit(obj);
						}
						LicenseInfo licenseInfo;
						return licenseInfo;
					}
					case 1:
						num2 = 4;
						continue;
					case 2:
					{
						enumerable = null;
						object obj;
						Monitor.Enter(obj = LicenseProvider.h);
						num2 = 0;
						continue;
					}
					case 3:
						goto IL_0061;
						try
						{
							LicenseInfo licenseInfo;
							for (;;)
							{
								IL_0061:
								num2 = 4;
								for (;;)
								{
									switch (num2)
									{
									case 0:
									{
										if (!enumerator.MoveNext())
										{
											num2 = 6;
											continue;
										}
										LicenseInfo licenseInfo2 = enumerator.Current;
										licenseInfo2.b();
										num2 = 2;
										continue;
									}
									case 1:
									{
										LicenseInfo licenseInfo2;
										licenseInfo = LicenseProvider.g.a(licenseInfo2, A_0, A_1);
										num2 = 3;
										continue;
									}
									case 2:
									{
										LicenseInfo licenseInfo2;
										if (this.a(licenseInfo2, A_0, A_1) != null)
										{
											num2 = 1;
											continue;
										}
										break;
									}
									case 3:
										goto IL_0111;
									case 4:
										switch ((1 == 1) ? 1 : 0)
										{
										case 0:
										case 2:
											goto IL_0061;
										default:
											if (false)
											{
											}
											break;
										}
										break;
									case 5:
										goto IL_0122;
									case 6:
										num2 = 5;
										continue;
									}
									IL_00DA:
									num2 = 0;
									continue;
									goto IL_00DA;
								}
							}
							IL_0111:
							return licenseInfo;
							IL_0122:
							goto IL_01A6;
						}
						finally
						{
							num2 = 2;
							for (;;)
							{
								switch (num2)
								{
								case 0:
									goto IL_0164;
								case 1:
									enumerator.Dispose();
									num2 = 0;
									continue;
								}
								if (enumerator == null)
								{
									break;
								}
								num2 = 1;
							}
							IL_0164:;
						}
						goto IL_0167;
					case 4:
						if (LicenseProvider.e.Count > 0)
						{
							num2 = 2;
							continue;
						}
						goto IL_01A6;
					}
					if (LicenseProvider.e != null)
					{
						if (true)
						{
						}
						num2 = 1;
						continue;
					}
					break;
					IL_0167:
					enumerator = enumerable.GetEnumerator();
					num2 = 3;
				}
				IL_01A6:
				throw new FileNotFoundException(Product.b("용얫춭햯\udcb1잳펵隷\udfb9킻ힽꎿ\uecc1볃ꯅ\ua4c7", num));
			}
			}
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00004C38 File Offset: 0x00002E38
		private string a(Assembly A_0)
		{
			AssemblyProductAttribute assemblyProductAttribute;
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
				assemblyProductAttribute = (AssemblyProductAttribute)Attribute.GetCustomAttribute(A_0, typeof(AssemblyProductAttribute));
				if (assemblyProductAttribute == null)
				{
					AssemblyName name = A_0.GetName();
					return name.Name;
				}
				break;
			}
			return assemblyProductAttribute.Product;
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00004CA4 File Offset: 0x00002EA4
		private LicenseInfo a(LicenseInfo A_0, Type A_1, object A_2)
		{
			int num = 10;
			switch (0)
			{
			default:
			{
				int num2 = 31;
				for (;;)
				{
					string text;
					int num3;
					PackageAttribute packageAttribute;
					AssemblyName name;
					Product product;
					PackageAttribute[] package;
					Product[] products;
					Assembly assembly;
					switch (num2)
					{
					case 0:
						goto IL_0307;
					case 1:
					{
						string text2;
						if (text.Equals(text2))
						{
							num2 = 24;
							continue;
						}
						num3++;
						num2 = 59;
						continue;
					}
					case 2:
						if (A_0.Type != LicenseType.Demo)
						{
							num2 = 38;
							continue;
						}
						goto IL_0704;
					case 3:
						goto IL_0691;
					case 4:
						return A_0;
					case 5:
					{
						if (packageAttribute != null)
						{
							num2 = 43;
							continue;
						}
						int num5;
						int num4 = name.Version.Major - num5;
						int num7;
						int num6 = name.Version.Minor - num7;
						num2 = 23;
						continue;
					}
					case 6:
					{
						int num8;
						PackageAttribute[] array;
						if (num8 >= array.Length)
						{
							num2 = 58;
							continue;
						}
						PackageAttribute packageAttribute2 = array[num8];
						num2 = 10;
						continue;
					}
					case 7:
						if (A_0.Version2.a(1, 3) >= 0)
						{
							num2 = 46;
							continue;
						}
						goto IL_0237;
					case 8:
						goto IL_06D5;
					case 9:
						if (A_0.Type == LicenseType.Temporary)
						{
							num2 = 54;
							continue;
						}
						goto IL_0737;
					case 10:
					{
						string text2;
						PackageAttribute packageAttribute2;
						if (packageAttribute2.Name.Equals(text2))
						{
							num2 = 45;
							continue;
						}
						int num8;
						num8++;
						num2 = 28;
						continue;
					}
					case 11:
						if (A_0.Type == LicenseType.Temporary)
						{
							num2 = 33;
							continue;
						}
						return A_0;
					case 12:
						if (product == null)
						{
							num2 = 51;
							continue;
						}
						goto IL_0368;
					case 13:
					{
						int num6;
						A_0.IsUpdateRightExpired = num6 >= 0;
						goto IL_0794;
					}
					case 14:
						if (package != null)
						{
							num2 = 25;
							continue;
						}
						goto IL_0237;
					case 15:
						goto IL_0387;
					case 16:
					{
						PackageAttribute[] array = package;
						int num8 = 0;
						if (true)
						{
						}
						num2 = 40;
						continue;
					}
					case 17:
						goto IL_0460;
					case 18:
					{
						int num4;
						if (num4 > 1)
						{
							num2 = 61;
							continue;
						}
						num2 = 50;
						continue;
					}
					case 19:
						goto IL_0368;
					case 20:
						goto IL_0368;
					case 21:
						if (package.Length > 0)
						{
							num2 = 16;
							continue;
						}
						goto IL_0237;
					case 22:
						num2 = 57;
						continue;
					case 23:
						goto IL_0460;
					case 24:
					{
						Product product2;
						product = product2;
						num2 = 20;
						continue;
					}
					case 25:
						num2 = 21;
						continue;
					case 26:
						return A_0;
					case 27:
					{
						DateTime? releaseDate;
						A_0.IsUpdateRightExpired = A_0.ExpiredDate < releaseDate;
						num2 = 32;
						continue;
					}
					case 28:
						goto IL_01B6;
					case 29:
						num2 = 7;
						continue;
					case 30:
					{
						if (num3 >= products.Length)
						{
							num2 = 19;
							continue;
						}
						Product product2 = products[num3];
						string text2 = product2.Name.Replace(Product.b("蒩\ue3ab좭횯\udbb1ힳ펵隷", num), Product.b("蒩", num));
						num2 = 49;
						continue;
					}
					case 32:
						goto IL_018E;
					case 33:
						A_0.Type = LicenseType.Runtime;
						num2 = 0;
						continue;
					case 34:
					{
						Match match;
						if (match.Success)
						{
							num2 = 52;
							continue;
						}
						goto IL_06D5;
					}
					case 35:
						return A_0;
					case 36:
						if (product == null)
						{
							num2 = 15;
							continue;
						}
						num2 = 2;
						continue;
					case 37:
						goto IL_0438;
					case 38:
						num2 = 9;
						continue;
					case 39:
					{
						if (A_0.IsUpdateRightExpired)
						{
							num2 = 35;
							continue;
						}
						DateTime? releaseDate = ReleaseDateAttribute.GetReleaseDate(assembly);
						num2 = 42;
						continue;
					}
					case 40:
						goto IL_01B6;
					case 41:
						goto IL_0539;
					case 42:
					{
						DateTime? releaseDate;
						if (releaseDate != null)
						{
							num2 = 47;
							continue;
						}
						goto IL_018E;
					}
					case 43:
					{
						int num5;
						int num4 = packageAttribute.MajorVersion - num5;
						int num7;
						int num6 = packageAttribute.MinorVersion - num7;
						num2 = 17;
						continue;
					}
					case 44:
					{
						if (A_0.IsUpdateRightExpired)
						{
							num2 = 4;
							continue;
						}
						string version = product.Version;
						Match match = Regex.Match(version, Product.b("芩\uf0ab쪭鮯鮱\uefb3颵\ue5b7銹\ue0bb\udabd\uebbf\uebc1", num));
						num2 = 34;
						continue;
					}
					case 45:
					{
						PackageAttribute packageAttribute2;
						packageAttribute = packageAttribute2;
						Product product2;
						product = product2;
						num2 = 41;
						continue;
					}
					case 46:
						goto IL_02A3;
					case 47:
						num2 = 27;
						continue;
					case 48:
						if (A_0.IsUpdateRightExpired)
						{
							num2 = 26;
							continue;
						}
						num2 = 11;
						continue;
					case 49:
						if (A_0.OriginalVersion != null)
						{
							num2 = 22;
							continue;
						}
						goto IL_0438;
					case 50:
					{
						int num4;
						if (num4 == 1)
						{
							num2 = 13;
							continue;
						}
						goto IL_06D5;
					}
					case 51:
						goto IL_0237;
					case 52:
					{
						Match match;
						int num5 = Convert.ToInt32(match.Groups[1].Value);
						int num7 = Convert.ToInt32(match.Groups[2].Value);
						int num4 = 0;
						int num6 = 0;
						num2 = 5;
						continue;
					}
					case 53:
						goto IL_0136;
					case 54:
						goto IL_0704;
					case 55:
						goto IL_0737;
					case 56:
						if (A_0.OriginalVersion == null)
						{
							num2 = 29;
							continue;
						}
						goto IL_0237;
					case 57:
						if (A_0.OriginalVersion.a(1, 3) < 0)
						{
							num2 = 37;
							continue;
						}
						goto IL_02A3;
					case 58:
						goto IL_0539;
					case 59:
						goto IL_0691;
					case 60:
						goto IL_06D5;
					case 61:
						A_0.IsUpdateRightExpired = true;
						num2 = 60;
						continue;
					}
					if (A_0 == null)
					{
						num2 = 53;
						continue;
					}
					assembly = Assembly.GetAssembly(A_1);
					name = assembly.GetName();
					text = this.a(assembly);
					text = text.Replace(Product.b("蒩\ue3ab좭횯\udbb1ힳ펵隷", num), Product.b("蒩", num));
					package = PackageAttribute.GetPackage(assembly);
					packageAttribute = null;
					product = null;
					products = A_0.Products;
					num3 = 0;
					num2 = 3;
					continue;
					IL_018E:
					num2 = 44;
					continue;
					IL_01B6:
					num2 = 6;
					continue;
					IL_0237:
					num2 = 1;
					continue;
					IL_02A3:
					num2 = 14;
					continue;
					IL_0368:
					num2 = 36;
					continue;
					IL_0438:
					num2 = 56;
					continue;
					IL_0460:
					num2 = 18;
					continue;
					IL_0539:
					num2 = 12;
					continue;
					IL_0691:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_0794:
						num2 = 8;
						continue;
					default:
						if (false)
						{
						}
						num2 = 30;
						continue;
					}
					IL_06D5:
					num2 = 48;
					continue;
					IL_0704:
					DateTime dateTime = DateTime.Now.ToUniversalTime();
					A_0.IsUpdateRightExpired = A_0.ExpiredDate < dateTime;
					num2 = 55;
					continue;
					IL_0737:
					num2 = 39;
				}
				IL_0136:
				return null;
				IL_0307:
				return A_0;
				IL_0387:
				return null;
			}
			}
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00005458 File Offset: 0x00003658
		private static LicenseInfo a(Stream A_0)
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
			return global::c.a(A_0);
		}

		// Token: 0x06000044 RID: 68 RVA: 0x0000549C File Offset: 0x0000369C
		private static LicenseInfo a(string A_0)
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
			return global::c.b(A_0);
		}

		// Token: 0x06000045 RID: 69 RVA: 0x000054E0 File Offset: 0x000036E0
		private LicenseInfo a(LicenseContext A_0, Type A_1, object A_2, bool A_3)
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

		// Token: 0x06000046 RID: 70 RVA: 0x0000551C File Offset: 0x0000371C
		private static LicenseInfo a(Type A_0)
		{
			int num = 3;
			switch (0)
			{
			default:
			{
				int num2 = 10;
				for (;;)
				{
					List<Assembly> list;
					int num3;
					int num4;
					List<Assembly>.Enumerator enumerator;
					switch (num2)
					{
					case 0:
						goto IL_0745;
					case 1:
						if (LicenseProvider.c != null)
						{
							num2 = 7;
							continue;
						}
						num2 = 39;
						continue;
					case 2:
					{
						FileInfo fileInfo;
						FileStream fileStream = fileInfo.OpenRead();
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0432;
						default:
							if (false)
							{
							}
							num2 = 30;
							continue;
						}
						break;
					}
					case 3:
						goto IL_0426;
					case 4:
						goto IL_0365;
					case 5:
						goto IL_033D;
					case 6:
					{
						FileStream fileStream2 = LicenseProvider.b.OpenRead();
						num2 = 13;
						continue;
					}
					case 7:
						goto IL_0723;
					case 8:
						if (LicenseProvider.a != null)
						{
							num2 = 26;
							continue;
						}
						goto IL_0527;
					case 9:
						list.Add(Assembly.GetAssembly(A_0));
						num2 = 4;
						continue;
					case 11:
						goto IL_0725;
					case 12:
						goto IL_0877;
					case 13:
						goto IL_046A;
					case 14:
						num2 = 16;
						continue;
					case 15:
						goto IL_033D;
					case 16:
					{
						string text;
						if (text.Length >= LicenseProvider.d.Length)
						{
							num2 = 36;
							continue;
						}
						goto IL_04BA;
					}
					case 17:
						try
						{
							FileStream fileStream3;
							return LicenseProvider.a(fileStream3);
						}
						finally
						{
							num2 = 0;
							for (;;)
							{
								FileStream fileStream3;
								switch (num2)
								{
								case 1:
									((IDisposable)fileStream3).Dispose();
									num2 = 2;
									continue;
								case 2:
									goto IL_0423;
								}
								if (fileStream3 == null)
								{
									break;
								}
								num2 = 1;
							}
							IL_0423:;
						}
						goto IL_0426;
					case 18:
						goto IL_0725;
					case 19:
						try
						{
							Assembly[] assemblies;
							string[] array = assemblies[num3].GetManifestResourceNames();
							goto IL_010F;
						}
						catch (Exception)
						{
							goto IL_010F;
						}
						goto Block_25;
						IL_010F:
						num2 = 35;
						continue;
					case 20:
					{
						string[] array2;
						if (num4 >= array2.Length)
						{
							num2 = 40;
							continue;
						}
						string text = array2[num4];
						num2 = 21;
						continue;
					}
					case 21:
					{
						string text;
						if (text != null)
						{
							num2 = 14;
							continue;
						}
						goto IL_04BA;
					}
					case 22:
					{
						FileInfo fileInfo2;
						if (fileInfo2.Exists)
						{
							num2 = 24;
							continue;
						}
						int num5;
						num5++;
						num2 = 31;
						continue;
					}
					case 23:
						num2 = 37;
						continue;
					case 24:
					{
						FileInfo fileInfo2;
						FileStream fileStream3 = fileInfo2.OpenRead();
						num2 = 17;
						continue;
					}
					case 25:
						goto IL_06BD;
					case 26:
					{
						FileInfo fileInfo = new FileInfo(LicenseProvider.a);
						num2 = 43;
						continue;
					}
					case 27:
						list = new List<Assembly>();
						num2 = 42;
						continue;
					case 28:
					{
						string[] array3 = new string[]
						{
							AppDomain.CurrentDomain.SetupInformation.ApplicationBase,
							Path.Combine(AppDomain.CurrentDomain.SetupInformation.ApplicationBase, Product.b("\ue1a2첤즦", num))
						};
						int num5 = 0;
						num2 = 25;
						continue;
					}
					case 29:
					{
						try
						{
							num2 = 0;
							for (;;)
							{
								switch (num2)
								{
								case 1:
								{
									Assembly assembly;
									FileInfo fileInfo3 = new FileInfo(assembly.Location);
									num2 = 10;
									continue;
								}
								case 2:
									goto IL_02AF;
								case 3:
								{
									FileInfo fileInfo4;
									FileStream fileStream4 = fileInfo4.OpenRead();
									num2 = 7;
									continue;
								}
								case 4:
								{
									Assembly assembly;
									if (assembly != null)
									{
										num2 = 1;
										continue;
									}
									break;
								}
								case 5:
									num2 = 2;
									continue;
								case 6:
								{
									if (!enumerator.MoveNext())
									{
										num2 = 5;
										continue;
									}
									Assembly assembly = enumerator.Current;
									num2 = 4;
									continue;
								}
								case 7:
									try
									{
										FileStream fileStream4;
										return LicenseProvider.a(fileStream4);
									}
									finally
									{
										num2 = 2;
										for (;;)
										{
											FileStream fileStream4;
											switch (num2)
											{
											case 0:
												goto IL_01BE;
											case 1:
												((IDisposable)fileStream4).Dispose();
												num2 = 0;
												continue;
											}
											if (fileStream4 == null)
											{
												break;
											}
											num2 = 1;
										}
										IL_01BE:;
									}
									break;
								case 8:
								{
									FileInfo fileInfo3;
									string text2 = Path.Combine(fileInfo3.Directory.FullName, LicenseProvider.d);
									FileInfo fileInfo4 = new FileInfo(text2);
									num2 = 9;
									continue;
								}
								case 9:
								{
									FileInfo fileInfo4;
									if (fileInfo4.Exists)
									{
										num2 = 3;
										continue;
									}
									break;
								}
								case 10:
								{
									FileInfo fileInfo3;
									if (fileInfo3.Exists)
									{
										num2 = 8;
										continue;
									}
									break;
								}
								}
								IL_01C1:
								num2 = 6;
								continue;
								goto IL_01C1;
							}
							IL_02AF:
							goto IL_07FA;
						}
						finally
						{
							((IDisposable)enumerator).Dispose();
						}
						goto IL_02C2;
						IL_07FA:
						Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
						string text3 = Product.b("趢", num) + LicenseProvider.d;
						num3 = assemblies.Length - 1;
						num2 = 18;
						continue;
					}
					case 30:
						try
						{
							FileStream fileStream;
							return LicenseProvider.a(fileStream);
						}
						finally
						{
							num2 = 1;
							for (;;)
							{
								FileStream fileStream;
								switch (num2)
								{
								case 0:
									goto IL_04B7;
								case 2:
									((IDisposable)fileStream).Dispose();
									num2 = 0;
									continue;
								}
								if (fileStream == null)
								{
									break;
								}
								num2 = 2;
							}
							IL_04B7:;
						}
						goto IL_04BA;
					case 31:
						goto IL_06BD;
					case 32:
						goto IL_0432;
					case 33:
					{
						string text;
						if (!text.Equals(LicenseProvider.d))
						{
							num2 = 38;
							continue;
						}
						goto IL_0877;
					}
					case 34:
					{
						string[] array;
						if (array.Length > 0)
						{
							num2 = 41;
							continue;
						}
						goto IL_06E2;
					}
					case 35:
					{
						string[] array;
						if (array != null)
						{
							num2 = 49;
							continue;
						}
						goto IL_06E2;
					}
					case 36:
						num2 = 33;
						continue;
					case 37:
						if (LicenseProvider.b.Exists)
						{
							num2 = 6;
							continue;
						}
						goto IL_02C2;
					case 38:
						num2 = 47;
						continue;
					case 39:
						if (LicenseProvider.b != null)
						{
							num2 = 23;
							continue;
						}
						goto IL_02C2;
					case 40:
						goto IL_06E2;
					case 41:
					{
						string[] array;
						string[] array2 = array;
						num4 = 0;
						num2 = 15;
						continue;
					}
					case 42:
						if (A_0 != null)
						{
							num2 = 9;
							continue;
						}
						goto IL_0365;
					case 43:
					{
						FileInfo fileInfo;
						if (fileInfo.Exists)
						{
							num2 = 2;
							continue;
						}
						goto IL_0527;
					}
					case 44:
					{
						int num5;
						string[] array3;
						if (num5 >= array3.Length)
						{
							num2 = 27;
							continue;
						}
						string text4 = array3[num5];
						string text5 = Path.Combine(text4, LicenseProvider.d);
						FileInfo fileInfo2 = new FileInfo(text5);
						num2 = 22;
						continue;
					}
					case 45:
					{
						if (num3 < 0)
						{
							num2 = 0;
							continue;
						}
						string[] array = null;
						num2 = 19;
						continue;
					}
					case 46:
						goto IL_044E;
					case 47:
					{
						string text;
						string text3;
						if (text.EndsWith(text3))
						{
							num2 = 12;
							continue;
						}
						goto IL_04BA;
					}
					case 48:
						if (LicenseProvider.d != null)
						{
							num2 = 28;
							continue;
						}
						goto IL_03D6;
					case 49:
						num2 = 34;
						continue;
					}
					if (LicenseProvider.f != null)
					{
						num2 = 3;
						continue;
					}
					goto IL_0701;
					IL_02C2:
					num2 = 8;
					continue;
					IL_033D:
					num2 = 20;
					continue;
					IL_0365:
					list.Add(Assembly.GetCallingAssembly());
					list.Add(Assembly.GetEntryAssembly());
					list.Add(Assembly.GetExecutingAssembly());
					enumerator = list.GetEnumerator();
					num2 = 29;
					continue;
					IL_0426:
					num2 = 32;
					continue;
					IL_0432:
					if (LicenseProvider.f.Length > 0)
					{
						num2 = 46;
						continue;
					}
					goto IL_0701;
					IL_04BA:
					num4++;
					num2 = 5;
					continue;
					Block_25:
					LicenseInfo licenseInfo2;
					try
					{
						IL_0877:
						for (;;)
						{
							if (true)
							{
							}
							string text;
							Assembly[] assemblies;
							Stream manifestResourceStream = assemblies[num3].GetManifestResourceStream(text);
							num2 = 5;
							for (;;)
							{
								switch (num2)
								{
								case 0:
								{
									LicenseInfo licenseInfo;
									if (licenseInfo != null)
									{
										num2 = 3;
										continue;
									}
									goto IL_08F6;
								}
								case 1:
								{
									LicenseInfo licenseInfo = LicenseProvider.a(manifestResourceStream);
									num2 = 0;
									continue;
								}
								case 2:
									goto IL_0902;
								case 3:
								{
									LicenseInfo licenseInfo;
									licenseInfo2 = licenseInfo;
									num2 = 4;
									continue;
								}
								case 4:
									goto IL_08F4;
								case 5:
									if (manifestResourceStream != null)
									{
										num2 = 1;
										continue;
									}
									goto IL_08F6;
								}
								break;
								IL_08F6:
								num2 = 2;
							}
						}
						IL_08F4:
						return licenseInfo2;
						IL_0902:
						goto IL_04BA;
					}
					catch (Exception)
					{
						goto IL_04BA;
					}
					return licenseInfo2;
					IL_0527:
					num2 = 48;
					continue;
					IL_06BD:
					num2 = 44;
					continue;
					IL_06E2:
					num3--;
					num2 = 11;
					continue;
					IL_0701:
					num2 = 1;
					continue;
					IL_0725:
					num2 = 45;
				}
				IL_03D6:
				return null;
				IL_044E:
				goto IL_064D;
				IL_046A:
				try
				{
					FileStream fileStream2;
					return LicenseProvider.a(fileStream2);
				}
				finally
				{
					num2 = 2;
					for (;;)
					{
						FileStream fileStream2;
						switch (num2)
						{
						case 0:
							((IDisposable)fileStream2).Dispose();
							num2 = 1;
							continue;
						case 1:
							goto IL_064A;
						}
						if (fileStream2 == null)
						{
							break;
						}
						num2 = 0;
					}
					IL_064A:;
				}
				IL_064D:
				return LicenseProvider.a(LicenseProvider.f);
				IL_0723:
				return LicenseProvider.a(LicenseProvider.c);
				IL_0745:
				goto IL_03D6;
			}
			}
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00005F04 File Offset: 0x00004104
		// Note: this type is marked as 'beforefieldinit'.
		static LicenseProvider()
		{
			int num = 17;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			LicenseProvider.a = null;
			LicenseProvider.b = null;
			LicenseProvider.c = null;
			LicenseProvider.d = Product.b("\uddb0\udab2횴튶ힸ좺\ud8bc醾꓀꿂계꓆\ue7c8돊ꃌꏎ", num);
			LicenseProvider.e = null;
			LicenseProvider.f = null;
			LicenseProvider.g = new d();
			LicenseProvider.h = new object();
		}

		// Token: 0x04000018 RID: 24
		private int \u25D9\u009C\u00A6\u0081;

		// Token: 0x04000019 RID: 25
		private bool \u2460\u0086\u007F\u00A8;

		// Token: 0x0400001A RID: 26
		private byte[] \u2609\u009B\u00B0\u0085;

		// Token: 0x0400001B RID: 27
		private static string a;

		// Token: 0x0400001C RID: 28
		private float[] \u2460\u008D\u00AB\u0095;

		// Token: 0x0400001D RID: 29
		private long \u2609\u00AC\u00AE\u0083;

		// Token: 0x0400001E RID: 30
		private long[] \u25D9\u00A6\u00A1\u009A;

		// Token: 0x0400001F RID: 31
		private static FileInfo b;

		// Token: 0x04000020 RID: 32
		private static Stream c;

		// Token: 0x04000021 RID: 33
		private static string d;

		// Token: 0x04000022 RID: 34
		private static Dictionary<string, LicenseInfo> e;

		// Token: 0x04000023 RID: 35
		private static string f;

		// Token: 0x04000024 RID: 36
		private static d g;

		// Token: 0x04000025 RID: 37
		private static object h;
	}
}
