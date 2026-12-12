using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Web.WebPages
{
	/// <summary>Provides utility methods for converting string values to other data types.</summary>
	// Token: 0x02000091 RID: 145
	public static class StringExtensions
	{
		/// <summary>Checks whether a string value is null or empty.</summary>
		/// <returns>true if <paramref name="value" /> is null or is a zero-length string (""); otherwise, false.</returns>
		/// <param name="value">The string value to test.</param>
		// Token: 0x0600048F RID: 1167 RVA: 0x0000E13E File Offset: 0x0000C33E
		public static bool IsEmpty(this string value)
		{
			return string.IsNullOrEmpty(value);
		}

		/// <summary>Converts a string to an integer.</summary>
		/// <returns>The converted value.</returns>
		/// <param name="value">The value to convert.</param>
		// Token: 0x06000490 RID: 1168 RVA: 0x0000E146 File Offset: 0x0000C346
		public static int AsInt(this string value)
		{
			return value.AsInt(0);
		}

		/// <summary>Converts a string to an integer and specifies a default value.</summary>
		/// <returns>The converted value.</returns>
		/// <param name="value">The value to convert.</param>
		/// <param name="defaultValue">The value to return if <paramref name="value" /> is null or is an invalid value.</param>
		// Token: 0x06000491 RID: 1169 RVA: 0x0000E150 File Offset: 0x0000C350
		public static int AsInt(this string value, int defaultValue)
		{
			int num;
			if (!int.TryParse(value, out num))
			{
				return defaultValue;
			}
			return num;
		}

		/// <summary>Converts a string to a <see cref="T:System.Decimal" /> number.</summary>
		/// <returns>The converted value.</returns>
		/// <param name="value">The value to convert.</param>
		// Token: 0x06000492 RID: 1170 RVA: 0x0000E16A File Offset: 0x0000C36A
		public static decimal AsDecimal(this string value)
		{
			return value.As<decimal>();
		}

		/// <summary>Converts a string to a <see cref="T:System.Decimal" /> number and specifies a default value.</summary>
		/// <returns>The converted value.</returns>
		/// <param name="value">The value to convert.</param>
		/// <param name="defaultValue">The value to return if <paramref name="value" /> is null or invalid.</param>
		// Token: 0x06000493 RID: 1171 RVA: 0x0000E172 File Offset: 0x0000C372
		public static decimal AsDecimal(this string value, decimal defaultValue)
		{
			return value.As(defaultValue);
		}

		/// <summary>Converts a string to a <see cref="T:System.Single" /> number.</summary>
		/// <returns>The converted value.</returns>
		/// <param name="value">The value to convert.</param>
		// Token: 0x06000494 RID: 1172 RVA: 0x0000E17B File Offset: 0x0000C37B
		public static float AsFloat(this string value)
		{
			return value.AsFloat(0f);
		}

		/// <summary>Converts a string to a <see cref="T:System.Single" /> number and specifies a default value.</summary>
		/// <returns>The converted value.</returns>
		/// <param name="value">The value to convert.</param>
		/// <param name="defaultValue">The value to return if <paramref name="value" /> is null.</param>
		// Token: 0x06000495 RID: 1173 RVA: 0x0000E188 File Offset: 0x0000C388
		public static float AsFloat(this string value, float defaultValue)
		{
			float num;
			if (!float.TryParse(value, out num))
			{
				return defaultValue;
			}
			return num;
		}

		/// <summary>Converts a string to a <see cref="T:System.DateTime" /> value.</summary>
		/// <returns>The converted value.</returns>
		/// <param name="value">The value to convert.</param>
		// Token: 0x06000496 RID: 1174 RVA: 0x0000E1A4 File Offset: 0x0000C3A4
		public static DateTime AsDateTime(this string value)
		{
			return value.AsDateTime(default(DateTime));
		}

		/// <summary>Converts a string to a <see cref="T:System.DateTime" /> value and specifies a default value.</summary>
		/// <returns>The converted value.</returns>
		/// <param name="value">The value to convert.</param>
		/// <param name="defaultValue">The value to return if <paramref name="value" /> is null or is an invalid value. The default is the minimum time value on the system.</param>
		// Token: 0x06000497 RID: 1175 RVA: 0x0000E1C0 File Offset: 0x0000C3C0
		public static DateTime AsDateTime(this string value, DateTime defaultValue)
		{
			DateTime dateTime;
			if (!DateTime.TryParse(value, out dateTime))
			{
				return defaultValue;
			}
			return dateTime;
		}

		/// <summary>Converts a string to a strongly typed value of the specified data type.</summary>
		/// <returns>The converted value.</returns>
		/// <param name="value">The value to convert.</param>
		/// <typeparam name="TValue">The data type to convert to.</typeparam>
		// Token: 0x06000498 RID: 1176 RVA: 0x0000E1DC File Offset: 0x0000C3DC
		public static TValue As<TValue>(this string value)
		{
			return value.As(default(TValue));
		}

		/// <summary>Converts a string to a Boolean (true/false) value.</summary>
		/// <returns>The converted value.</returns>
		/// <param name="value">The value to convert.</param>
		// Token: 0x06000499 RID: 1177 RVA: 0x0000E1F8 File Offset: 0x0000C3F8
		public static bool AsBool(this string value)
		{
			return value.AsBool(false);
		}

		/// <summary>Converts a string to a Boolean (true/false) value and specifies a default value.</summary>
		/// <returns>The converted value.</returns>
		/// <param name="value">The value to convert.</param>
		/// <param name="defaultValue">The value to return if <paramref name="value" /> is null or is an invalid value.</param>
		// Token: 0x0600049A RID: 1178 RVA: 0x0000E204 File Offset: 0x0000C404
		public static bool AsBool(this string value, bool defaultValue)
		{
			bool flag;
			if (!bool.TryParse(value, out flag))
			{
				return defaultValue;
			}
			return flag;
		}

		/// <summary>Converts a string to the specified data type and specifies a default value.</summary>
		/// <returns>The converted value.</returns>
		/// <param name="value">The value to convert.</param>
		/// <param name="defaultValue">The value to return if <paramref name="value" /> is null.</param>
		/// <typeparam name="TValue">The data type to convert to.</typeparam>
		// Token: 0x0600049B RID: 1179 RVA: 0x0000E220 File Offset: 0x0000C420
		public static TValue As<TValue>(this string value, TValue defaultValue)
		{
			try
			{
				TypeConverter typeConverter = TypeDescriptor.GetConverter(typeof(TValue));
				if (typeConverter.CanConvertFrom(typeof(string)))
				{
					return (TValue)((object)typeConverter.ConvertFrom(value));
				}
				typeConverter = TypeDescriptor.GetConverter(typeof(string));
				if (typeConverter.CanConvertTo(typeof(TValue)))
				{
					return (TValue)((object)typeConverter.ConvertTo(value, typeof(TValue)));
				}
			}
			catch
			{
			}
			return defaultValue;
		}

		/// <summary>Checks whether a string can be converted to the Boolean (true/false) type.</summary>
		/// <returns>true if <paramref name="value" /> can be converted to the specified type; otherwise, false.</returns>
		/// <param name="value">The string value to test.</param>
		// Token: 0x0600049C RID: 1180 RVA: 0x0000E2B4 File Offset: 0x0000C4B4
		public static bool IsBool(this string value)
		{
			bool flag;
			return bool.TryParse(value, out flag);
		}

		/// <summary>Checks whether a string can be converted to an integer.</summary>
		/// <returns>true if <paramref name="value" /> can be converted to the specified type; otherwise, false.</returns>
		/// <param name="value">The string value to test.</param>
		// Token: 0x0600049D RID: 1181 RVA: 0x0000E2CC File Offset: 0x0000C4CC
		public static bool IsInt(this string value)
		{
			int num;
			return int.TryParse(value, out num);
		}

		/// <summary>Checks whether a string can be converted to the <see cref="T:System.Decimal" /> type.</summary>
		/// <returns>true if <paramref name="value" /> can be converted to the specified type; otherwise, false.</returns>
		/// <param name="value">The string value to test.</param>
		// Token: 0x0600049E RID: 1182 RVA: 0x0000E2E1 File Offset: 0x0000C4E1
		public static bool IsDecimal(this string value)
		{
			return value.Is<decimal>();
		}

		/// <summary>Checks whether a string can be converted to the <see cref="T:System.Single" /> type.</summary>
		/// <returns>true if <paramref name="value" /> can be converted to the specified type; otherwise, false.</returns>
		/// <param name="value">The string value to test.</param>
		// Token: 0x0600049F RID: 1183 RVA: 0x0000E2EC File Offset: 0x0000C4EC
		public static bool IsFloat(this string value)
		{
			float num;
			return float.TryParse(value, out num);
		}

		/// <summary>Checks whether a string can be converted to the <see cref="T:System.DateTime" /> type.</summary>
		/// <returns>true if <paramref name="value" /> can be converted to the specified type; otherwise, false.</returns>
		/// <param name="value">The string value to test.</param>
		// Token: 0x060004A0 RID: 1184 RVA: 0x0000E304 File Offset: 0x0000C504
		public static bool IsDateTime(this string value)
		{
			DateTime dateTime;
			return DateTime.TryParse(value, out dateTime);
		}

		/// <summary>Checks whether a string can be converted to the specified data type.</summary>
		/// <returns>true if <paramref name="value" /> can be converted to the specified type; otherwise, false.</returns>
		/// <param name="value">The value to test.</param>
		/// <typeparam name="TValue">The data type to convert to.</typeparam>
		// Token: 0x060004A1 RID: 1185 RVA: 0x0000E31C File Offset: 0x0000C51C
		public static bool Is<TValue>(this string value)
		{
			TypeConverter converter = TypeDescriptor.GetConverter(typeof(TValue));
			if (converter != null)
			{
				try
				{
					if (value == null || converter.CanConvertFrom(null, value.GetType()))
					{
						converter.ConvertFrom(null, CultureInfo.CurrentCulture, value);
						return true;
					}
				}
				catch
				{
				}
				return false;
			}
			return false;
		}
	}
}
