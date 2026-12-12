using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x0200004A RID: 74
	internal static class EnumUtils
	{
		// Token: 0x060004D9 RID: 1241 RVA: 0x00014EFC File Offset: 0x000130FC
		private static BidirectionalDictionary<string, string> InitializeEnumType(Type type)
		{
			BidirectionalDictionary<string, string> bidirectionalDictionary = new BidirectionalDictionary<string, string>(StringComparer.Ordinal, StringComparer.Ordinal);
			foreach (FieldInfo fieldInfo in type.GetFields(BindingFlags.Static | BindingFlags.Public))
			{
				string name = fieldInfo.Name;
				string text = (from EnumMemberAttribute a in fieldInfo.GetCustomAttributes(typeof(EnumMemberAttribute), true)
					select a.Value).SingleOrDefault<string>() ?? fieldInfo.Name;
				string text2;
				if (bidirectionalDictionary.TryGetBySecond(text, out text2))
				{
					throw new InvalidOperationException("Enum name '{0}' already exists on enum '{1}'.".FormatWith(CultureInfo.InvariantCulture, text, type.Name));
				}
				bidirectionalDictionary.Set(name, text);
			}
			return bidirectionalDictionary;
		}

		// Token: 0x060004DA RID: 1242 RVA: 0x00014FC4 File Offset: 0x000131C4
		public static IList<T> GetFlagsValues<T>(T value) where T : struct
		{
			Type typeFromHandle = typeof(T);
			if (!typeFromHandle.IsDefined(typeof(FlagsAttribute), false))
			{
				throw new ArgumentException("Enum type {0} is not a set of flags.".FormatWith(CultureInfo.InvariantCulture, typeFromHandle));
			}
			Type underlyingType = Enum.GetUnderlyingType(value.GetType());
			ulong num = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			IList<EnumValue<ulong>> namesAndValues = EnumUtils.GetNamesAndValues<T>();
			IList<T> list = new List<T>();
			foreach (EnumValue<ulong> enumValue in namesAndValues)
			{
				if ((num & enumValue.Value) == enumValue.Value && enumValue.Value != 0UL)
				{
					list.Add((T)((object)Convert.ChangeType(enumValue.Value, underlyingType, CultureInfo.CurrentCulture)));
				}
			}
			if (list.Count == 0)
			{
				if (namesAndValues.SingleOrDefault<EnumValue<ulong>>((EnumValue<ulong> v) => v.Value == 0UL) != null)
				{
					list.Add(default(T));
				}
			}
			return list;
		}

		/// <summary>
		/// Gets a dictionary of the names and values of an <see cref="T:System.Enum" /> type.
		/// </summary>
		/// <returns></returns>
		// Token: 0x060004DB RID: 1243 RVA: 0x000150F4 File Offset: 0x000132F4
		public static IList<EnumValue<ulong>> GetNamesAndValues<T>() where T : struct
		{
			return EnumUtils.GetNamesAndValues<ulong>(typeof(T));
		}

		/// <summary>
		/// Gets a dictionary of the names and values of an Enum type.
		/// </summary>
		/// <param name="enumType">The enum type to get names and values for.</param>
		/// <returns></returns>
		// Token: 0x060004DC RID: 1244 RVA: 0x00015108 File Offset: 0x00013308
		public static IList<EnumValue<TUnderlyingType>> GetNamesAndValues<TUnderlyingType>(Type enumType) where TUnderlyingType : struct
		{
			if (enumType == null)
			{
				throw new ArgumentNullException("enumType");
			}
			if (!enumType.IsEnum())
			{
				throw new ArgumentException("Type {0} is not an enum.".FormatWith(CultureInfo.InvariantCulture, enumType.Name), "enumType");
			}
			IList<object> values = EnumUtils.GetValues(enumType);
			IList<string> names = EnumUtils.GetNames(enumType);
			IList<EnumValue<TUnderlyingType>> list = new List<EnumValue<TUnderlyingType>>();
			for (int i = 0; i < values.Count; i++)
			{
				try
				{
					list.Add(new EnumValue<TUnderlyingType>(names[i], (TUnderlyingType)((object)Convert.ChangeType(values[i], typeof(TUnderlyingType), CultureInfo.CurrentCulture))));
				}
				catch (OverflowException ex)
				{
					throw new InvalidOperationException("Value from enum with the underlying type of {0} cannot be added to dictionary with a value type of {1}. Value was too large: {2}".FormatWith(CultureInfo.InvariantCulture, Enum.GetUnderlyingType(enumType), typeof(TUnderlyingType), Convert.ToUInt64(values[i], CultureInfo.InvariantCulture)), ex);
				}
			}
			return list;
		}

		// Token: 0x060004DD RID: 1245 RVA: 0x00015200 File Offset: 0x00013400
		public static IList<object> GetValues(Type enumType)
		{
			if (!enumType.IsEnum())
			{
				throw new ArgumentException("Type {0} is not an enum.".FormatWith(CultureInfo.InvariantCulture, enumType.Name), "enumType");
			}
			List<object> list = new List<object>();
			FieldInfo[] fields = enumType.GetFields(BindingFlags.Static | BindingFlags.Public);
			for (int i = 0; i < fields.Length; i++)
			{
				object value = fields[i].GetValue(enumType);
				list.Add(value);
			}
			return list;
		}

		// Token: 0x060004DE RID: 1246 RVA: 0x00015264 File Offset: 0x00013464
		public static IList<string> GetNames(Type enumType)
		{
			if (!enumType.IsEnum())
			{
				throw new ArgumentException("Type {0} is not an enum.".FormatWith(CultureInfo.InvariantCulture, enumType.Name), "enumType");
			}
			List<string> list = new List<string>();
			foreach (FieldInfo fieldInfo in enumType.GetFields(BindingFlags.Static | BindingFlags.Public))
			{
				list.Add(fieldInfo.Name);
			}
			return list;
		}

		// Token: 0x060004DF RID: 1247 RVA: 0x000152C8 File Offset: 0x000134C8
		public static object ParseEnumName(string enumText, bool isNullable, bool disallowValue, Type t)
		{
			if (enumText == string.Empty && isNullable)
			{
				return null;
			}
			BidirectionalDictionary<string, string> bidirectionalDictionary = EnumUtils.EnumMemberNamesPerType.Get(t);
			string text;
			string text2;
			if (EnumUtils.TryResolvedEnumName(bidirectionalDictionary, enumText, out text))
			{
				text2 = text;
			}
			else if (enumText.IndexOf(',') != -1)
			{
				string[] array = enumText.Split(new char[] { ',' });
				for (int i = 0; i < array.Length; i++)
				{
					string text3 = array[i].Trim();
					array[i] = (EnumUtils.TryResolvedEnumName(bidirectionalDictionary, text3, out text) ? text : text3);
				}
				text2 = string.Join(", ", array);
			}
			else
			{
				text2 = enumText;
				int num;
				if (disallowValue && int.TryParse(text2, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out num))
				{
					throw new FormatException("Integer string '{0}' is not allowed.".FormatWith(CultureInfo.InvariantCulture, enumText));
				}
			}
			return Enum.Parse(t, text2, true);
		}

		// Token: 0x060004E0 RID: 1248 RVA: 0x00015394 File Offset: 0x00013594
		public static string ToEnumName(Type enumType, string enumText, bool camelCaseText)
		{
			BidirectionalDictionary<string, string> bidirectionalDictionary = EnumUtils.EnumMemberNamesPerType.Get(enumType);
			string[] array = enumText.Split(new char[] { ',' });
			for (int i = 0; i < array.Length; i++)
			{
				string text = array[i].Trim();
				string text2;
				bidirectionalDictionary.TryGetByFirst(text, out text2);
				text2 = text2 ?? text;
				if (camelCaseText)
				{
					text2 = StringUtils.ToCamelCase(text2);
				}
				array[i] = text2;
			}
			return string.Join(", ", array);
		}

		// Token: 0x060004E1 RID: 1249 RVA: 0x00015405 File Offset: 0x00013605
		private static bool TryResolvedEnumName(BidirectionalDictionary<string, string> map, string enumText, out string resolvedEnumName)
		{
			if (map.TryGetBySecond(enumText, out resolvedEnumName))
			{
				return true;
			}
			resolvedEnumName = null;
			return false;
		}

		// Token: 0x040001B3 RID: 435
		private static readonly ThreadSafeStore<Type, BidirectionalDictionary<string, string>> EnumMemberNamesPerType = new ThreadSafeStore<Type, BidirectionalDictionary<string, string>>(new Func<Type, BidirectionalDictionary<string, string>>(EnumUtils.InitializeEnumType));
	}
}
