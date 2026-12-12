using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Microsoft.Data.Edm;

namespace Microsoft.Data.OData.Query
{
	/// <summary>Use this class to perform late-bound operations on data service entity sets.</summary>
	/// <remarks>This class was copied from the product.</remarks>
	// Token: 0x0200000E RID: 14
	internal static class DataServiceProviderMethods
	{
		/// <summary>Gets a named value from the specified object.</summary>
		/// <param name="value">Object to get value from.</param>
		/// <param name="property"><see cref="T:Microsoft.Data.Edm.IEdmProperty" /> describing the property whose value needs to be fetched.</param>
		/// <returns>The requested value.</returns>
		// Token: 0x06000044 RID: 68 RVA: 0x00002B38 File Offset: 0x00000D38
		public static object GetValue(object value, IEdmProperty property)
		{
			throw new NotImplementedException();
		}

		/// <summary>Gets a named value from the specified object as a sequence.</summary>
		/// <param name="value">Object to get value from.</param>
		/// <param name="property"><see cref="T:Microsoft.Data.Edm.IEdmProperty" /> describing the property whose value needs to be fetched.</param>
		/// <typeparam name="T">expected result type</typeparam>
		/// <returns>The requested value as a sequence; null if not found.</returns>
		// Token: 0x06000045 RID: 69 RVA: 0x00002B3F File Offset: 0x00000D3F
		public static IEnumerable<T> GetSequenceValue<T>(object value, IEdmProperty property)
		{
			throw new NotImplementedException();
		}

		/// <summary>Performs an type cast on the specified value.</summary>
		/// <param name="value">Value.</param>
		/// <param name="typeReference">Type reference to check for.</param>
		/// <returns>Casted value.</returns>
		// Token: 0x06000046 RID: 70 RVA: 0x00002B46 File Offset: 0x00000D46
		public static object Convert(object value, IEdmTypeReference typeReference)
		{
			throw new NotImplementedException();
		}

		/// <summary>Performs an type check on the specified value.</summary>
		/// <param name="value">Value.</param>
		/// <param name="typeReference">Type reference type to check for.</param>
		/// <returns>True if value is-a type; false otherwise.</returns>
		// Token: 0x06000047 RID: 71 RVA: 0x00002B4D File Offset: 0x00000D4D
		public static bool TypeIs(object value, IEdmTypeReference typeReference)
		{
			throw new NotImplementedException();
		}

		/// <summary>
		/// Compares 2 strings by ordinal, used to obtain MethodInfo for comparison operator expression parameter
		/// </summary>
		/// <param name="left">Left Parameter</param>
		/// <param name="right">Right Parameter</param>
		/// <returns>0 for equality, -1 for left less than right, 1 for left greater than right</returns>
		/// <remarks>
		/// Do not change the name of this function because LINQ to SQL is sensitive about the 
		/// method name, so is EF probably.
		/// </remarks>
		// Token: 0x06000048 RID: 72 RVA: 0x00002B54 File Offset: 0x00000D54
		public static int Compare(string left, string right)
		{
			return Comparer<string>.Default.Compare(left, right);
		}

		/// <summary>
		/// Compares 2 booleans with true greater than false, used to obtain MethodInfo for comparison operator expression parameter
		/// </summary>
		/// <param name="left">Left Parameter</param>
		/// <param name="right">Right Parameter</param>
		/// <returns>0 for equality, -1 for left less than right, 1 for left greater than right</returns>
		/// <remarks>
		/// Do not change the name of this function because LINQ to SQL is sensitive about the 
		/// method name, so is EF probably.
		/// </remarks>
		// Token: 0x06000049 RID: 73 RVA: 0x00002B62 File Offset: 0x00000D62
		public static int Compare(bool left, bool right)
		{
			return Comparer<bool>.Default.Compare(left, right);
		}

		/// <summary>
		/// Compares 2 nullable booleans with true greater than false, used to obtain MethodInfo for comparison operator expression parameter
		/// </summary>
		/// <param name="left">Left Parameter</param>
		/// <param name="right">Right Parameter</param>
		/// <returns>0 for equality, -1 for left less than right, 1 for left greater than right</returns>
		/// <remarks>
		/// Do not change the name of this function because LINQ to SQL is sensitive about the 
		/// method name, so is EF probably.
		/// </remarks>
		// Token: 0x0600004A RID: 74 RVA: 0x00002B70 File Offset: 0x00000D70
		public static int Compare(bool? left, bool? right)
		{
			return Comparer<bool?>.Default.Compare(left, right);
		}

		/// <summary>
		/// Compares 2 guids by byte order, used to obtain MethodInfo for comparison operator expression parameter
		/// </summary>
		/// <param name="left">Left Parameter</param>
		/// <param name="right">Right Parameter</param>
		/// <returns>0 for equality, -1 for left less than right, 1 for left greater than right</returns>
		/// <remarks>
		/// Do not change the name of this function because LINQ to SQL is sensitive about the 
		/// method name, so is EF probably.
		/// </remarks>
		// Token: 0x0600004B RID: 75 RVA: 0x00002B7E File Offset: 0x00000D7E
		public static int Compare(Guid left, Guid right)
		{
			return Comparer<Guid>.Default.Compare(left, right);
		}

		/// <summary>
		/// Compares 2 nullable guids by byte order, used to obtain MethodInfo for comparison operator expression parameter
		/// </summary>
		/// <param name="left">Left Parameter</param>
		/// <param name="right">Right Parameter</param>
		/// <returns>0 for equality, -1 for left less than right, 1 for left greater than right</returns>
		/// <remarks>
		/// Do not change the name of this function because LINQ to SQL is sensitive about the 
		/// method name, so is EF probably.
		/// </remarks>
		// Token: 0x0600004C RID: 76 RVA: 0x00002B8C File Offset: 0x00000D8C
		public static int Compare(Guid? left, Guid? right)
		{
			return Comparer<Guid?>.Default.Compare(left, right);
		}

		/// <summary>Compares two byte arrays for equality.</summary>
		/// <param name="left">First byte array.</param>
		/// <param name="right">Second byte array.</param>
		/// <returns>true if the arrays are equal; false otherwise.</returns>
		// Token: 0x0600004D RID: 77 RVA: 0x00002B9C File Offset: 0x00000D9C
		public static bool AreByteArraysEqual(byte[] left, byte[] right)
		{
			if (left == right)
			{
				return true;
			}
			if (left == null || right == null)
			{
				return false;
			}
			if (left.Length != right.Length)
			{
				return false;
			}
			for (int i = 0; i < left.Length; i++)
			{
				if (left[i] != right[i])
				{
					return false;
				}
			}
			return true;
		}

		/// <summary>Compares two byte arrays for equality.</summary>
		/// <param name="left">First byte array.</param>
		/// <param name="right">Second byte array.</param>
		/// <returns>true if the arrays are not equal; false otherwise.</returns>
		// Token: 0x0600004E RID: 78 RVA: 0x00002BDA File Offset: 0x00000DDA
		public static bool AreByteArraysNotEqual(byte[] left, byte[] right)
		{
			return !DataServiceProviderMethods.AreByteArraysEqual(left, right);
		}

		/// <summary>MethodInfo for object DataServiceProviderMethods.GetValue(this object value, string propertyName).</summary>
		// Token: 0x04000019 RID: 25
		internal static readonly MethodInfo GetValueMethodInfo = typeof(DataServiceProviderMethods).GetMethod("GetValue", new Type[]
		{
			typeof(object),
			typeof(IEdmProperty)
		}, true, true);

		/// <summary>MethodInfo for IEnumerable&lt;T&gt; DataServiceProviderMethods.GetSequenceValue(this object value, string propertyName).</summary>
		// Token: 0x0400001A RID: 26
		internal static readonly MethodInfo GetSequenceValueMethodInfo = typeof(DataServiceProviderMethods).GetMethod("GetSequenceValue", new Type[]
		{
			typeof(object),
			typeof(IEdmProperty)
		}, true, true);

		/// <summary>MethodInfo for Convert.</summary>
		// Token: 0x0400001B RID: 27
		internal static readonly MethodInfo ConvertMethodInfo = typeof(DataServiceProviderMethods).GetMethod("Convert", BindingFlags.Static | BindingFlags.Public);

		/// <summary>MethodInfo for TypeIs.</summary>
		// Token: 0x0400001C RID: 28
		internal static readonly MethodInfo TypeIsMethodInfo = typeof(DataServiceProviderMethods).GetMethod("TypeIs", BindingFlags.Static | BindingFlags.Public);

		/// <summary>Method info for string comparison</summary>
		// Token: 0x0400001D RID: 29
		internal static readonly MethodInfo StringCompareMethodInfo = typeof(DataServiceProviderMethods).GetMethods(BindingFlags.Static | BindingFlags.Public).Single<MethodInfo>((MethodInfo m) => m.Name == "Compare" && m.GetParameters()[0].ParameterType == typeof(string));

		/// <summary>Method info for Bool comparison</summary>
		// Token: 0x0400001E RID: 30
		internal static readonly MethodInfo BoolCompareMethodInfo = typeof(DataServiceProviderMethods).GetMethods(BindingFlags.Static | BindingFlags.Public).Single<MethodInfo>((MethodInfo m) => m.Name == "Compare" && m.GetParameters()[0].ParameterType == typeof(bool));

		/// <summary>Method info for Bool? comparison</summary>
		// Token: 0x0400001F RID: 31
		internal static readonly MethodInfo BoolCompareMethodInfoNullable = typeof(DataServiceProviderMethods).GetMethods(BindingFlags.Static | BindingFlags.Public).Single<MethodInfo>((MethodInfo m) => m.Name == "Compare" && m.GetParameters()[0].ParameterType == typeof(bool?));

		/// <summary>Method info for Guid comparison</summary>
		// Token: 0x04000020 RID: 32
		internal static readonly MethodInfo GuidCompareMethodInfo = typeof(DataServiceProviderMethods).GetMethods(BindingFlags.Static | BindingFlags.Public).Single<MethodInfo>((MethodInfo m) => m.Name == "Compare" && m.GetParameters()[0].ParameterType == typeof(Guid));

		/// <summary>Method info for Guid? comparison</summary>
		// Token: 0x04000021 RID: 33
		internal static readonly MethodInfo GuidCompareMethodInfoNullable = typeof(DataServiceProviderMethods).GetMethods(BindingFlags.Static | BindingFlags.Public).Single<MethodInfo>((MethodInfo m) => m.Name == "Compare" && m.GetParameters()[0].ParameterType == typeof(Guid?));

		/// <summary>Method info for byte array comparison.</summary>
		// Token: 0x04000022 RID: 34
		internal static readonly MethodInfo AreByteArraysEqualMethodInfo = typeof(DataServiceProviderMethods).GetMethod("AreByteArraysEqual", BindingFlags.Static | BindingFlags.Public);

		/// <summary>Method info for byte array comparison.</summary>
		// Token: 0x04000023 RID: 35
		internal static readonly MethodInfo AreByteArraysNotEqualMethodInfo = typeof(DataServiceProviderMethods).GetMethod("AreByteArraysNotEqual", BindingFlags.Static | BindingFlags.Public);
	}
}
