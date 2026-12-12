using System;
using System.Collections;
using System.Globalization;
using System.Reflection;
using System.Text;
using log4net.Core;
using log4net.Util.TypeConverters;

namespace log4net.Util
{
	/// <summary>
	/// A convenience class to convert property values to specific types.
	/// </summary>
	/// <remarks>
	/// <para>
	/// Utility functions for converting types and parsing values.
	/// </para>
	/// </remarks>
	/// <author>Nicko Cadell</author>
	/// <author>Gert Driesen</author>
	// Token: 0x0200010C RID: 268
	public sealed class OptionConverter
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:log4net.Util.OptionConverter" /> class. 
		/// </summary>
		/// <remarks>
		/// <para>
		/// Uses a private access modifier to prevent instantiation of this class.
		/// </para>
		/// </remarks>
		// Token: 0x060007B9 RID: 1977 RVA: 0x00017DC5 File Offset: 0x00015FC5
		private OptionConverter()
		{
		}

		/// <summary>
		/// Converts a string to a <see cref="T:System.Boolean" /> value.
		/// </summary>
		/// <param name="argValue">String to convert.</param>
		/// <param name="defaultValue">The default value.</param>
		/// <returns>The <see cref="T:System.Boolean" /> value of <paramref name="argValue" />.</returns>
		/// <remarks>
		/// <para>
		/// If <paramref name="argValue" /> is "true", then <c>true</c> is returned. 
		/// If <paramref name="argValue" /> is "false", then <c>false</c> is returned. 
		/// Otherwise, <paramref name="defaultValue" /> is returned.
		/// </para>
		/// </remarks>
		// Token: 0x060007BA RID: 1978 RVA: 0x00017DD0 File Offset: 0x00015FD0
		public static bool ToBoolean(string argValue, bool defaultValue)
		{
			if (argValue != null && argValue.Length > 0)
			{
				try
				{
					return bool.Parse(argValue);
				}
				catch (Exception ex)
				{
					LogLog.Error(OptionConverter.declaringType, "[" + argValue + "] is not in proper bool form.", ex);
				}
				return defaultValue;
			}
			return defaultValue;
		}

		/// <summary>
		/// Parses a file size into a number.
		/// </summary>
		/// <param name="argValue">String to parse.</param>
		/// <param name="defaultValue">The default value.</param>
		/// <returns>The <see cref="T:System.Int64" /> value of <paramref name="argValue" />.</returns>
		/// <remarks>
		/// <para>
		/// Parses a file size of the form: number[KB|MB|GB] into a
		/// long value. It is scaled with the appropriate multiplier.
		/// </para>
		/// <para>
		/// <paramref name="defaultValue" /> is returned when <paramref name="argValue" />
		/// cannot be converted to a <see cref="T:System.Int64" /> value.
		/// </para>
		/// </remarks>
		// Token: 0x060007BB RID: 1979 RVA: 0x00017E24 File Offset: 0x00016024
		public static long ToFileSize(string argValue, long defaultValue)
		{
			if (argValue == null)
			{
				return defaultValue;
			}
			string text = argValue.Trim().ToUpper(CultureInfo.InvariantCulture);
			long num = 1L;
			int num2;
			if ((num2 = text.IndexOf("KB")) != -1)
			{
				num = 1024L;
				text = text.Substring(0, num2);
			}
			else if ((num2 = text.IndexOf("MB")) != -1)
			{
				num = 1048576L;
				text = text.Substring(0, num2);
			}
			else if ((num2 = text.IndexOf("GB")) != -1)
			{
				num = 1073741824L;
				text = text.Substring(0, num2);
			}
			if (text != null)
			{
				text = text.Trim();
				long num3;
				if (SystemInfo.TryParse(text, out num3))
				{
					return num3 * num;
				}
				LogLog.Error(OptionConverter.declaringType, "OptionConverter: [" + text + "] is not in the correct file size syntax.");
			}
			return defaultValue;
		}

		/// <summary>
		/// Converts a string to an object.
		/// </summary>
		/// <param name="target">The target type to convert to.</param>
		/// <param name="txt">The string to convert to an object.</param>
		/// <returns>
		/// The object converted from a string or <c>null</c> when the 
		/// conversion failed.
		/// </returns>
		/// <remarks>
		/// <para>
		/// Converts a string to an object. Uses the converter registry to try
		/// to convert the string value into the specified target type.
		/// </para>
		/// </remarks>
		// Token: 0x060007BC RID: 1980 RVA: 0x00017EE4 File Offset: 0x000160E4
		public static object ConvertStringTo(Type target, string txt)
		{
			if (target == null)
			{
				throw new ArgumentNullException("target");
			}
			if (typeof(string) == target || typeof(object) == target)
			{
				return txt;
			}
			IConvertFrom convertFrom = ConverterRegistry.GetConvertFrom(target);
			if (convertFrom != null && convertFrom.CanConvertFrom(typeof(string)))
			{
				return convertFrom.ConvertFrom(txt);
			}
			if (target.IsEnum)
			{
				return OptionConverter.ParseEnum(target, txt, true);
			}
			MethodInfo method = target.GetMethod("Parse", new Type[] { typeof(string) });
			if (method != null)
			{
				return method.Invoke(null, BindingFlags.InvokeMethod, null, new object[] { txt }, CultureInfo.InvariantCulture);
			}
			return null;
		}

		/// <summary>
		/// Checks if there is an appropriate type conversion from the source type to the target type.
		/// </summary>
		/// <param name="sourceType">The type to convert from.</param>
		/// <param name="targetType">The type to convert to.</param>
		/// <returns><c>true</c> if there is a conversion from the source type to the target type.</returns>
		/// <remarks>
		/// Checks if there is an appropriate type conversion from the source type to the target type.
		/// <para>
		/// </para>
		/// </remarks>
		// Token: 0x060007BD RID: 1981 RVA: 0x00017FAC File Offset: 0x000161AC
		public static bool CanConvertTypeTo(Type sourceType, Type targetType)
		{
			if (sourceType == null || targetType == null)
			{
				return false;
			}
			if (targetType.IsAssignableFrom(sourceType))
			{
				return true;
			}
			IConvertTo convertTo = ConverterRegistry.GetConvertTo(sourceType, targetType);
			if (convertTo != null && convertTo.CanConvertTo(targetType))
			{
				return true;
			}
			IConvertFrom convertFrom = ConverterRegistry.GetConvertFrom(targetType);
			return convertFrom != null && convertFrom.CanConvertFrom(sourceType);
		}

		/// <summary>
		/// Converts an object to the target type.
		/// </summary>
		/// <param name="sourceInstance">The object to convert to the target type.</param>
		/// <param name="targetType">The type to convert to.</param>
		/// <returns>The converted object.</returns>
		/// <remarks>
		/// <para>
		/// Converts an object to the target type.
		/// </para>
		/// </remarks>
		// Token: 0x060007BE RID: 1982 RVA: 0x00018004 File Offset: 0x00016204
		public static object ConvertTypeTo(object sourceInstance, Type targetType)
		{
			Type type = sourceInstance.GetType();
			if (targetType.IsAssignableFrom(type))
			{
				return sourceInstance;
			}
			IConvertTo convertTo = ConverterRegistry.GetConvertTo(type, targetType);
			if (convertTo != null && convertTo.CanConvertTo(targetType))
			{
				return convertTo.ConvertTo(sourceInstance, targetType);
			}
			IConvertFrom convertFrom = ConverterRegistry.GetConvertFrom(targetType);
			if (convertFrom != null && convertFrom.CanConvertFrom(type))
			{
				return convertFrom.ConvertFrom(sourceInstance);
			}
			throw new ArgumentException(string.Concat(new string[]
			{
				"Cannot convert source object [",
				sourceInstance.ToString(),
				"] to target type [",
				targetType.Name,
				"]"
			}), "sourceInstance");
		}

		/// <summary>
		/// Instantiates an object given a class name.
		/// </summary>
		/// <param name="className">The fully qualified class name of the object to instantiate.</param>
		/// <param name="superClass">The class to which the new object should belong.</param>
		/// <param name="defaultValue">The object to return in case of non-fulfillment.</param>
		/// <returns>
		/// An instance of the <paramref name="className" /> or <paramref name="defaultValue" />
		/// if the object could not be instantiated.
		/// </returns>
		/// <remarks>
		/// <para>
		/// Checks that the <paramref name="className" /> is a subclass of
		/// <paramref name="superClass" />. If that test fails or the object could
		/// not be instantiated, then <paramref name="defaultValue" /> is returned.
		/// </para>
		/// </remarks>
		// Token: 0x060007BF RID: 1983 RVA: 0x0001809C File Offset: 0x0001629C
		public static object InstantiateByClassName(string className, Type superClass, object defaultValue)
		{
			if (className != null)
			{
				try
				{
					Type typeFromString = SystemInfo.GetTypeFromString(className, true, true);
					if (!superClass.IsAssignableFrom(typeFromString))
					{
						LogLog.Error(OptionConverter.declaringType, string.Concat(new string[] { "OptionConverter: A [", className, "] object is not assignable to a [", superClass.FullName, "] variable." }));
						return defaultValue;
					}
					return Activator.CreateInstance(typeFromString);
				}
				catch (Exception ex)
				{
					LogLog.Error(OptionConverter.declaringType, "Could not instantiate class [" + className + "].", ex);
				}
				return defaultValue;
			}
			return defaultValue;
		}

		/// <summary>
		/// Performs variable substitution in string <paramref name="value" /> from the 
		/// values of keys found in <paramref name="props" />.
		/// </summary>
		/// <param name="value">The string on which variable substitution is performed.</param>
		/// <param name="props">The dictionary to use to lookup variables.</param>
		/// <returns>The result of the substitutions.</returns>
		/// <remarks>
		/// <para>
		/// The variable substitution delimiters are <b>${</b> and <b>}</b>.
		/// </para>
		/// <para>
		/// For example, if props contains <c>key=value</c>, then the call
		/// </para>
		/// <para>
		/// <code lang="C#">
		/// string s = OptionConverter.SubstituteVariables("Value of key is ${key}.");
		/// </code>
		/// </para>
		/// <para>
		/// will set the variable <c>s</c> to "Value of key is value.".
		/// </para>
		/// <para>
		/// If no value could be found for the specified key, then substitution 
		/// defaults to an empty string.
		/// </para>
		/// <para>
		/// For example, if system properties contains no value for the key
		/// "nonExistentKey", then the call
		/// </para>
		/// <para>
		/// <code lang="C#">
		/// string s = OptionConverter.SubstituteVariables("Value of nonExistentKey is [${nonExistentKey}]");
		/// </code>
		/// </para>
		/// <para>
		/// will set <s>s</s> to "Value of nonExistentKey is []".	 
		/// </para>
		/// <para>
		/// An Exception is thrown if <paramref name="value" /> contains a start 
		/// delimiter "${" which is not balanced by a stop delimiter "}". 
		/// </para>
		/// </remarks>
		// Token: 0x060007C0 RID: 1984 RVA: 0x00018138 File Offset: 0x00016338
		public static string SubstituteVariables(string value, IDictionary props)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			int num2;
			for (;;)
			{
				num2 = value.IndexOf("${", num);
				if (num2 == -1)
				{
					break;
				}
				stringBuilder.Append(value.Substring(num, num2 - num));
				int num3 = value.IndexOf('}', num2);
				if (num3 == -1)
				{
					goto Block_3;
				}
				num2 += 2;
				string text = value.Substring(num2, num3 - num2);
				string text2 = props[text] as string;
				if (text2 != null)
				{
					stringBuilder.Append(text2);
				}
				num = num3 + 1;
			}
			if (num == 0)
			{
				return value;
			}
			stringBuilder.Append(value.Substring(num, value.Length - num));
			return stringBuilder.ToString();
			Block_3:
			throw new LogException(string.Concat(new object[] { "[", value, "] has no closing brace. Opening brace at position [", num2, "]" }));
		}

		/// <summary>
		/// Converts the string representation of the name or numeric value of one or 
		/// more enumerated constants to an equivalent enumerated object.
		/// </summary>
		/// <param name="enumType">The type to convert to.</param>
		/// <param name="value">The enum string value.</param>
		/// <param name="ignoreCase">If <c>true</c>, ignore case; otherwise, regard case.</param>
		/// <returns>An object of type <paramref name="enumType" /> whose value is represented by <paramref name="value" />.</returns>
		// Token: 0x060007C1 RID: 1985 RVA: 0x00018212 File Offset: 0x00016412
		private static object ParseEnum(Type enumType, string value, bool ignoreCase)
		{
			return Enum.Parse(enumType, value, ignoreCase);
		}

		// Token: 0x040002DD RID: 733
		private const string DELIM_START = "${";

		// Token: 0x040002DE RID: 734
		private const char DELIM_STOP = '}';

		// Token: 0x040002DF RID: 735
		private const int DELIM_START_LEN = 2;

		// Token: 0x040002E0 RID: 736
		private const int DELIM_STOP_LEN = 1;

		/// <summary>
		/// The fully qualified type of the OptionConverter class.
		/// </summary>
		/// <remarks>
		/// Used by the internal logger to record the Type of the
		/// log message.
		/// </remarks>
		// Token: 0x040002E1 RID: 737
		private static readonly Type declaringType = typeof(OptionConverter);
	}
}
