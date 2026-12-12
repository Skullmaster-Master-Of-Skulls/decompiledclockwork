using System;

namespace NLog.Internal
{
	// Token: 0x0200007D RID: 125
	internal static class EnumHelpers
	{
		/// <summary>
		/// Converts the string representation of the name or numeric value of one or more enumerated constants to an equivalent enumerated object. A parameter specifies whether the operation is case-sensitive. The return value indicates whether the conversion succeeded.
		/// </summary>
		/// <typeparam name="TEnum">The enumeration type to which to convert value.</typeparam>
		/// <param name="value">The string representation of the enumeration name or underlying value to convert.</param>
		/// <param name="result">When this method returns, result contains an object of type TEnum whose value is represented by value if the parse operation succeeds. If the parse operation fails, result contains the default value of the underlying type of TEnum. Note that this value need not be a member of the TEnum enumeration. This parameter is passed uninitialized.</param>
		/// <returns><c>true</c> if the value parameter was converted successfully; otherwise, <c>false</c>.</returns>
		/// <remarks>Wrapper because Enum.TryParse is not present in .net 3.5</remarks>
		// Token: 0x06000426 RID: 1062 RVA: 0x00009393 File Offset: 0x00007593
		public static bool TryParse<TEnum>(string value, out TEnum result) where TEnum : struct
		{
			return EnumHelpers.TryParse<TEnum>(value, false, out result);
		}

		/// <summary>
		/// Converts the string representation of the name or numeric value of one or more enumerated constants to an equivalent enumerated object. A parameter specifies whether the operation is case-sensitive. The return value indicates whether the conversion succeeded.
		/// </summary>
		/// <typeparam name="TEnum">The enumeration type to which to convert value.</typeparam>
		/// <param name="value">The string representation of the enumeration name or underlying value to convert.</param>
		/// <param name="ignoreCase"><c>true</c> to ignore case; <c>false</c> to consider case.</param>
		/// <param name="result">When this method returns, result contains an object of type TEnum whose value is represented by value if the parse operation succeeds. If the parse operation fails, result contains the default value of the underlying type of TEnum. Note that this value need not be a member of the TEnum enumeration. This parameter is passed uninitialized.</param>
		/// <returns><c>true</c> if the value parameter was converted successfully; otherwise, <c>false</c>.</returns>
		/// <remarks>Wrapper because Enum.TryParse is not present in .net 3.5</remarks>
		// Token: 0x06000427 RID: 1063 RVA: 0x0000939D File Offset: 0x0000759D
		public static bool TryParse<TEnum>(string value, bool ignoreCase, out TEnum result) where TEnum : struct
		{
			return Enum.TryParse<TEnum>(value, ignoreCase, out result);
		}

		/// <summary>
		/// Enum.TryParse implementation for .net 3.5 
		///
		/// </summary>
		/// <returns></returns>
		/// <remarks>Don't uses reflection</remarks>
		// Token: 0x06000428 RID: 1064 RVA: 0x000093A8 File Offset: 0x000075A8
		private static bool TryParseEnum_net3<TEnum>(string value, bool ignoreCase, out TEnum result) where TEnum : struct
		{
			Type typeFromHandle = typeof(TEnum);
			if (!typeFromHandle.IsEnum)
			{
				throw new ArgumentException(string.Format("Type '{0}' is not an enum", typeFromHandle.FullName));
			}
			if (StringHelpers.IsNullOrWhiteSpace(value))
			{
				result = default(TEnum);
				return false;
			}
			bool flag;
			try
			{
				result = (TEnum)((object)Enum.Parse(typeFromHandle, value, ignoreCase));
				flag = true;
			}
			catch (Exception)
			{
				result = default(TEnum);
				flag = false;
			}
			return flag;
		}
	}
}
