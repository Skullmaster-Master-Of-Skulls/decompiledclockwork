using System;
using Org.BouncyCastle.Utilities.Date;

namespace Org.BouncyCastle.Utilities
{
	// Token: 0x0200064C RID: 1612
	internal abstract class Enums
	{
		// Token: 0x060032FA RID: 13050 RVA: 0x00117964 File Offset: 0x00116964
		internal static Enum GetEnumValue(Type enumType, string s)
		{
			if (!Enums.IsEnumType(enumType))
			{
				throw new ArgumentException("Not an enumeration type", "enumType");
			}
			if (s.Length > 0 && char.IsLetter(s[0]) && s.IndexOf(',') < 0)
			{
				s = s.Replace('-', '_');
				s = s.Replace('/', '_');
				return (Enum)Enum.Parse(enumType, s, false);
			}
			throw new ArgumentException();
		}

		// Token: 0x060032FB RID: 13051 RVA: 0x001179D8 File Offset: 0x001169D8
		internal static Array GetEnumValues(Type enumType)
		{
			if (!Enums.IsEnumType(enumType))
			{
				throw new ArgumentException("Not an enumeration type", "enumType");
			}
			return Enum.GetValues(enumType);
		}

		// Token: 0x060032FC RID: 13052 RVA: 0x00117A04 File Offset: 0x00116A04
		internal static Enum GetArbitraryValue(Type enumType)
		{
			Array enumValues = Enums.GetEnumValues(enumType);
			int num = (int)(DateTimeUtilities.CurrentUnixMs() & 2147483647L) % enumValues.Length;
			return (Enum)enumValues.GetValue(num);
		}

		// Token: 0x060032FD RID: 13053 RVA: 0x00117A3C File Offset: 0x00116A3C
		internal static bool IsEnumType(Type t)
		{
			return t.IsEnum;
		}
	}
}
