using System;
using System.Reflection;
using System.Text.RegularExpressions;
using Spire.License;
using Spire.License.V1_0;

// Token: 0x02000006 RID: 6
internal class d
{
	// Token: 0x06000025 RID: 37 RVA: 0x00002E9C File Offset: 0x0000109C
	private string a(Assembly A_0)
	{
		AssemblyProductAttribute assemblyProductAttribute = (AssemblyProductAttribute)Attribute.GetCustomAttribute(A_0, typeof(AssemblyProductAttribute));
		if (assemblyProductAttribute == null)
		{
			for (;;)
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
					goto IL_0039;
				}
			}
			IL_0039:
			if (false)
			{
			}
			AssemblyName name = A_0.GetName();
			return name.Name;
		}
		return assemblyProductAttribute.Product;
	}

	// Token: 0x06000026 RID: 38 RVA: 0x00002F08 File Offset: 0x00001108
	internal Spire.License.LicenseInfo a(Spire.License.LicenseInfo A_0, Type A_1, object A_2)
	{
		int num = 9;
		switch (0)
		{
		default:
		{
			int num2 = 12;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					PackageAttribute packageAttribute2;
					PackageAttribute packageAttribute = packageAttribute2;
					Spire.License.Product product2;
					Spire.License.Product product = product2;
					num2 = 60;
					continue;
				}
				case 1:
					goto IL_034D;
				case 2:
					return A_0;
				case 3:
					if (A_0.OriginalVersion.a(1, 3) < 0)
					{
						num2 = 30;
						continue;
					}
					goto IL_0786;
				case 4:
					num2 = 48;
					continue;
				case 5:
				{
					DateTime? releaseDate;
					A_0.IsUpdateRightExpired = A_0.ExpiredDate < releaseDate;
					num2 = 38;
					continue;
				}
				case 6:
					num2 = 46;
					continue;
				case 7:
					A_0.Type = LicenseType.Runtime;
					num2 = 1;
					continue;
				case 8:
					goto IL_05A8;
				case 9:
					if (A_0.OriginalVersion == null)
					{
						num2 = 4;
						continue;
					}
					goto IL_0273;
				case 10:
				{
					if (true)
					{
					}
					Match match;
					int num3 = Convert.ToInt32(match.Groups[1].Value);
					int num4 = Convert.ToInt32(match.Groups[2].Value);
					int num5 = 0;
					int num6 = 0;
					num2 = 27;
					continue;
				}
				case 11:
					goto IL_024E;
				case 13:
					goto IL_04B0;
				case 14:
				{
					Spire.License.Product product2;
					Spire.License.Product product = product2;
					num2 = 28;
					continue;
				}
				case 15:
					goto IL_068F;
				case 16:
					goto IL_0273;
				case 17:
				{
					DateTime? releaseDate;
					if (releaseDate != null)
					{
						num2 = 25;
						continue;
					}
					goto IL_045F;
				}
				case 18:
				{
					int num7;
					PackageAttribute[] array;
					if (num7 >= array.Length)
					{
						num2 = 35;
						continue;
					}
					PackageAttribute packageAttribute2 = array[num7];
					goto IL_065F;
				}
				case 19:
					goto IL_077F;
				case 20:
					return A_0;
				case 21:
					goto IL_06E8;
				case 22:
				{
					Spire.License.Product product;
					if (product == null)
					{
						num2 = 16;
						continue;
					}
					goto IL_0760;
				}
				case 23:
					goto IL_0786;
				case 24:
				{
					if (A_0.IsUpdateRightExpired)
					{
						num2 = 29;
						continue;
					}
					Assembly assembly;
					DateTime? releaseDate = ReleaseDateAttribute.GetReleaseDate(assembly);
					num2 = 17;
					continue;
				}
				case 25:
					num2 = 5;
					continue;
				case 26:
				{
					int num5;
					if (num5 == 1)
					{
						num2 = 51;
						continue;
					}
					goto IL_024E;
				}
				case 27:
				{
					PackageAttribute packageAttribute;
					if (packageAttribute != null)
					{
						num2 = 43;
						continue;
					}
					int num3;
					AssemblyName name;
					int num5 = name.Version.Major - num3;
					int num4;
					int num6 = name.Version.Minor - num4;
					num2 = 61;
					continue;
				}
				case 28:
					goto IL_0760;
				case 29:
					return A_0;
				case 30:
					goto IL_0437;
				case 31:
				{
					PackageAttribute packageAttribute2;
					string text;
					if (packageAttribute2.Name.Equals(text))
					{
						num2 = 0;
						continue;
					}
					int num7;
					num7++;
					num2 = 13;
					continue;
				}
				case 32:
				{
					Match match;
					if (match.Success)
					{
						num2 = 10;
						continue;
					}
					goto IL_024E;
				}
				case 33:
					goto IL_0377;
				case 34:
				{
					PackageAttribute[] package;
					PackageAttribute[] array = package;
					int num7 = 0;
					num2 = 59;
					continue;
				}
				case 35:
					goto IL_0584;
				case 36:
					goto IL_0760;
				case 37:
				{
					if (A_0.IsUpdateRightExpired)
					{
						num2 = 2;
						continue;
					}
					Spire.License.Product product;
					string version = product.Version;
					Match match = Regex.Match(version, Spire.License.V1_0.Product.b("膨\uf7aa즬蒮颰\ue8b2鮴\ueab6醸\ue7ba\ud9bc钾\ue8c0", num));
					num2 = 32;
					continue;
				}
				case 38:
					goto IL_045F;
				case 39:
				{
					int num5;
					if (num5 > 1)
					{
						num2 = 54;
						continue;
					}
					num2 = 26;
					continue;
				}
				case 40:
				{
					Spire.License.Product product;
					if (product == null)
					{
						num2 = 19;
						continue;
					}
					num2 = 42;
					continue;
				}
				case 41:
					if (A_0.Type == LicenseType.Temporary)
					{
						num2 = 7;
						continue;
					}
					return A_0;
				case 42:
					if (A_0.Type != LicenseType.Demo)
					{
						num2 = 52;
						continue;
					}
					goto IL_0377;
				case 43:
				{
					PackageAttribute packageAttribute;
					int num3;
					int num5 = packageAttribute.MajorVersion - num3;
					int num4;
					int num6 = packageAttribute.MinorVersion - num4;
					num2 = 8;
					continue;
				}
				case 44:
				{
					if (d.a.Next(2147483647) % 11 != (int)(A_0.Key[0] % '\v'))
					{
						num2 = 49;
						continue;
					}
					Assembly assembly = Assembly.GetAssembly(A_1);
					AssemblyName name = assembly.GetName();
					string text2 = this.a(assembly);
					text2 = text2.Replace(Spire.License.V1_0.Product.b("螨\ue4aa쮬즮\ud8b0킲킴馶", num), Spire.License.V1_0.Product.b("螨", num));
					PackageAttribute[] package = PackageAttribute.GetPackage(assembly);
					PackageAttribute packageAttribute = null;
					Spire.License.Product product = null;
					Spire.License.Product[] products = A_0.Products;
					int num8 = 0;
					num2 = 15;
					continue;
				}
				case 45:
				{
					string text;
					string text2;
					if (!text2.Equals(text))
					{
						int num8;
						num8++;
						num2 = 63;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_065F;
					default:
						if (false)
						{
						}
						num2 = 14;
						continue;
					}
					break;
				}
				case 46:
				{
					PackageAttribute[] package;
					if (package.Length > 0)
					{
						num2 = 34;
						continue;
					}
					goto IL_0273;
				}
				case 47:
					goto IL_024E;
				case 48:
					if (A_0.Version2.a(1, 3) >= 0)
					{
						num2 = 23;
						continue;
					}
					goto IL_0273;
				case 49:
					return A_0;
				case 50:
					goto IL_013E;
				case 51:
				{
					int num6;
					A_0.IsUpdateRightExpired = num6 >= 0;
					num2 = 47;
					continue;
				}
				case 52:
					num2 = 58;
					continue;
				case 53:
				{
					Spire.License.Product[] products;
					int num8;
					if (num8 >= products.Length)
					{
						num2 = 36;
						continue;
					}
					Spire.License.Product product2 = products[num8];
					string text = product2.Name.Replace(Spire.License.V1_0.Product.b("螨\ue4aa쮬즮\ud8b0킲킴馶", num), Spire.License.V1_0.Product.b("螨", num));
					num2 = 55;
					continue;
				}
				case 54:
					A_0.IsUpdateRightExpired = true;
					num2 = 11;
					continue;
				case 55:
					if (A_0.OriginalVersion != null)
					{
						num2 = 57;
						continue;
					}
					goto IL_0437;
				case 56:
				{
					PackageAttribute[] package;
					if (package != null)
					{
						num2 = 6;
						continue;
					}
					goto IL_0273;
				}
				case 57:
					num2 = 3;
					continue;
				case 58:
					if (A_0.Type == LicenseType.Temporary)
					{
						num2 = 33;
						continue;
					}
					goto IL_06E8;
				case 59:
					goto IL_04B0;
				case 60:
					goto IL_0584;
				case 61:
					goto IL_05A8;
				case 62:
					if (A_0.IsUpdateRightExpired)
					{
						num2 = 20;
						continue;
					}
					num2 = 41;
					continue;
				case 63:
					goto IL_068F;
				}
				if (A_0 == null)
				{
					num2 = 50;
					continue;
				}
				num2 = 44;
				continue;
				IL_024E:
				num2 = 62;
				continue;
				IL_0273:
				num2 = 45;
				continue;
				IL_0377:
				DateTime dateTime = DateTime.Now.ToUniversalTime();
				A_0.IsUpdateRightExpired = A_0.ExpiredDate < dateTime;
				num2 = 21;
				continue;
				IL_0437:
				num2 = 9;
				continue;
				IL_045F:
				num2 = 37;
				continue;
				IL_04B0:
				num2 = 18;
				continue;
				IL_0584:
				num2 = 22;
				continue;
				IL_05A8:
				num2 = 39;
				continue;
				IL_065F:
				num2 = 31;
				continue;
				IL_068F:
				num2 = 53;
				continue;
				IL_06E8:
				num2 = 24;
				continue;
				IL_0760:
				num2 = 40;
				continue;
				IL_0786:
				num2 = 56;
			}
			IL_013E:
			return null;
			IL_034D:
			return A_0;
			IL_077F:
			return null;
		}
		}
	}

	// Token: 0x06000028 RID: 40 RVA: 0x00003718 File Offset: 0x00001918
	// Note: this type is marked as 'beforefieldinit'.
	static d()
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
		d.a = new Random();
	}

	// Token: 0x0400000F RID: 15
	private static Random a;
}
