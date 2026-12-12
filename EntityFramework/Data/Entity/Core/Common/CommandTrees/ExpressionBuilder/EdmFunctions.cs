using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Common.EntitySql;
using System.Data.Entity.Core.Metadata.Edm;
using System.Data.Entity.Core.Metadata.Edm.Provider;
using System.Data.Entity.Resources;
using System.Data.Entity.Utilities;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder
{
	/// <summary>
	/// Provides an API to construct <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpression" />s that invoke canonical EDM functions, and allows that API to be accessed as extension methods on the expression type itself.
	/// </summary>
	// Token: 0x0200011D RID: 285
	public static class EdmFunctions
	{
		// Token: 0x06000820 RID: 2080 RVA: 0x0002ABB0 File Offset: 0x00028DB0
		private static EdmFunction ResolveCanonicalFunction(string functionName, TypeUsage[] argumentTypes)
		{
			List<EdmFunction> list = new List<EdmFunction>(from func in EdmProviderManifest.Instance.GetStoreFunctions()
				where string.Equals(func.Name, functionName, StringComparison.Ordinal)
				select func);
			EdmFunction edmFunction = null;
			bool flag = false;
			if (list.Count > 0)
			{
				edmFunction = FunctionOverloadResolver.ResolveFunctionOverloads(list, argumentTypes, false, out flag);
				if (flag)
				{
					throw new ArgumentException(Strings.Cqt_Function_CanonicalFunction_AmbiguousMatch(functionName));
				}
			}
			if (edmFunction == null)
			{
				throw new ArgumentException(Strings.Cqt_Function_CanonicalFunction_NotFound(functionName));
			}
			return edmFunction;
		}

		// Token: 0x06000821 RID: 2081 RVA: 0x0002AC2C File Offset: 0x00028E2C
		internal static DbFunctionExpression InvokeCanonicalFunction(string functionName, params DbExpression[] arguments)
		{
			TypeUsage[] array = new TypeUsage[arguments.Length];
			for (int i = 0; i < arguments.Length; i++)
			{
				array[i] = arguments[i].ResultType;
			}
			EdmFunction edmFunction = EdmFunctions.ResolveCanonicalFunction(functionName, array);
			return edmFunction.Invoke(arguments);
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'Avg' function over the specified collection. The result type of the expression is the same as the element type of the collection.
		/// </summary>
		/// <returns>A new DbFunctionExpression that produces the average value.</returns>
		/// <param name="collection">An expression that specifies the collection from which the average value should be computed.</param>
		// Token: 0x06000822 RID: 2082 RVA: 0x0002AC6C File Offset: 0x00028E6C
		public static DbFunctionExpression Average(this DbExpression collection)
		{
			Check.NotNull<DbExpression>(collection, "collection");
			return EdmFunctions.InvokeCanonicalFunction("Avg", new DbExpression[] { collection });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'Count' function over the specified collection. The result type of the expression is Edm.Int32.
		/// </summary>
		/// <returns>A new DbFunctionExpression that produces the count value.</returns>
		/// <param name="collection">An expression that specifies the collection over which the count value should be computed.</param>
		// Token: 0x06000823 RID: 2083 RVA: 0x0002AC9C File Offset: 0x00028E9C
		public static DbFunctionExpression Count(this DbExpression collection)
		{
			Check.NotNull<DbExpression>(collection, "collection");
			return EdmFunctions.InvokeCanonicalFunction("Count", new DbExpression[] { collection });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'BigCount' function over the specified collection. The result type of the expression is Edm.Int64.
		/// </summary>
		/// <returns>A new DbFunctionExpression that produces the count value.</returns>
		/// <param name="collection">An expression that specifies the collection over which the count value should be computed.</param>
		// Token: 0x06000824 RID: 2084 RVA: 0x0002ACCC File Offset: 0x00028ECC
		public static DbFunctionExpression LongCount(this DbExpression collection)
		{
			Check.NotNull<DbExpression>(collection, "collection");
			return EdmFunctions.InvokeCanonicalFunction("BigCount", new DbExpression[] { collection });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'Max' function over the specified collection. The result type of the expression is the same as the element type of the collection.
		/// </summary>
		/// <returns>A new DbFunctionExpression that produces the maximum value.</returns>
		/// <param name="collection">An expression that specifies the collection from which the maximum value should be retrieved</param>
		// Token: 0x06000825 RID: 2085 RVA: 0x0002ACFC File Offset: 0x00028EFC
		public static DbFunctionExpression Max(this DbExpression collection)
		{
			Check.NotNull<DbExpression>(collection, "collection");
			return EdmFunctions.InvokeCanonicalFunction("Max", new DbExpression[] { collection });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'Min' function over the specified collection. The result type of the expression is the same as the element type of the collection.
		/// </summary>
		/// <returns>A new DbFunctionExpression that produces the minimum value.</returns>
		/// <param name="collection">An expression that specifies the collection from which the minimum value should be retrieved.</param>
		// Token: 0x06000826 RID: 2086 RVA: 0x0002AD2C File Offset: 0x00028F2C
		public static DbFunctionExpression Min(this DbExpression collection)
		{
			Check.NotNull<DbExpression>(collection, "collection");
			return EdmFunctions.InvokeCanonicalFunction("Min", new DbExpression[] { collection });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'Sum' function over the specified collection. The result type of the expression is the same as the element type of the collection.
		/// </summary>
		/// <returns>A new DbFunctionExpression that produces the sum.</returns>
		/// <param name="collection">An expression that specifies the collection from which the sum should be computed.</param>
		// Token: 0x06000827 RID: 2087 RVA: 0x0002AD5C File Offset: 0x00028F5C
		public static DbFunctionExpression Sum(this DbExpression collection)
		{
			Check.NotNull<DbExpression>(collection, "collection");
			return EdmFunctions.InvokeCanonicalFunction("Sum", new DbExpression[] { collection });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'StDev' function over the non-null members of the specified collection. The result type of the expression is Edm.Double.
		/// </summary>
		/// <returns>A new DbFunctionExpression that produces the standard deviation value over non-null members of the collection.</returns>
		/// <param name="collection">An expression that specifies the collection for which the standard deviation should be computed.</param>
		// Token: 0x06000828 RID: 2088 RVA: 0x0002AD8C File Offset: 0x00028F8C
		[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "St")]
		public static DbFunctionExpression StDev(this DbExpression collection)
		{
			Check.NotNull<DbExpression>(collection, "collection");
			return EdmFunctions.InvokeCanonicalFunction("StDev", new DbExpression[] { collection });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'StDevP' function over the population of the specified collection. The result type of the expression is Edm.Double.
		/// </summary>
		/// <returns>A new DbFunctionExpression that produces the standard deviation value.</returns>
		/// <param name="collection">An expression that specifies the collection for which the standard deviation should be computed.</param>
		// Token: 0x06000829 RID: 2089 RVA: 0x0002ADBC File Offset: 0x00028FBC
		[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "St")]
		public static DbFunctionExpression StDevP(this DbExpression collection)
		{
			Check.NotNull<DbExpression>(collection, "collection");
			return EdmFunctions.InvokeCanonicalFunction("StDevP", new DbExpression[] { collection });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'Var' function over the non-null members of the specified collection. The result type of the expression is Edm.Double.
		/// </summary>
		/// <returns>A new DbFunctionExpression that produces the statistical variance value for the non-null members of the collection.</returns>
		/// <param name="collection">An expression that specifies the collection for which the statistical variance should be computed.</param>
		// Token: 0x0600082A RID: 2090 RVA: 0x0002ADEC File Offset: 0x00028FEC
		public static DbFunctionExpression Var(this DbExpression collection)
		{
			Check.NotNull<DbExpression>(collection, "collection");
			return EdmFunctions.InvokeCanonicalFunction("Var", new DbExpression[] { collection });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'VarP' function over the population of the specified collection. The result type of the expression Edm.Double.
		/// </summary>
		/// <returns>A new DbFunctionExpression that produces the statistical variance value.</returns>
		/// <param name="collection">An expression that specifies the collection for which the statistical variance should be computed.</param>
		// Token: 0x0600082B RID: 2091 RVA: 0x0002AE1C File Offset: 0x0002901C
		public static DbFunctionExpression VarP(this DbExpression collection)
		{
			Check.NotNull<DbExpression>(collection, "collection");
			return EdmFunctions.InvokeCanonicalFunction("VarP", new DbExpression[] { collection });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'Concat' function with the specified arguments, which must each have a string result type. The result type of the expression is string.
		/// </summary>
		/// <returns>A new DbFunctionExpression that produces the concatenated string.</returns>
		/// <param name="string1">An expression that specifies the string that should appear first in the concatenated result string.</param>
		/// <param name="string2">An expression that specifies the string that should appear second in the concatenated result string.</param>
		// Token: 0x0600082C RID: 2092 RVA: 0x0002AE4C File Offset: 0x0002904C
		public static DbFunctionExpression Concat(this DbExpression string1, DbExpression string2)
		{
			Check.NotNull<DbExpression>(string1, "string1");
			Check.NotNull<DbExpression>(string2, "string2");
			return EdmFunctions.InvokeCanonicalFunction("Concat", new DbExpression[] { string1, string2 });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'Contains' function with the specified arguments, which must each have a string result type. The result type of the expression is Boolean.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns a Boolean value indicating whether or not searchedForString occurs within searchedString.</returns>
		/// <param name="searchedString">An expression that specifies the string to search for any occurence of searchedForString.</param>
		/// <param name="searchedForString">An expression that specifies the string to search for in searchedString.</param>
		// Token: 0x0600082D RID: 2093 RVA: 0x0002AE8C File Offset: 0x0002908C
		public static DbExpression Contains(this DbExpression searchedString, DbExpression searchedForString)
		{
			Check.NotNull<DbExpression>(searchedString, "searchedString");
			Check.NotNull<DbExpression>(searchedForString, "searchedForString");
			return EdmFunctions.InvokeCanonicalFunction("Contains", new DbExpression[] { searchedString, searchedForString });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'EndsWith' function with the specified arguments, which must each have a string result type. The result type of the expression is Boolean.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns a Boolean value indicating whether or not stringArgument ends with suffix.</returns>
		/// <param name="stringArgument">An expression that specifies the string that is searched at the end for string suffix.</param>
		/// <param name="suffix">An expression that specifies the target string that is searched for at the end of stringArgument.</param>
		// Token: 0x0600082E RID: 2094 RVA: 0x0002AECC File Offset: 0x000290CC
		public static DbFunctionExpression EndsWith(this DbExpression stringArgument, DbExpression suffix)
		{
			Check.NotNull<DbExpression>(stringArgument, "stringArgument");
			Check.NotNull<DbExpression>(suffix, "suffix");
			return EdmFunctions.InvokeCanonicalFunction("EndsWith", new DbExpression[] { stringArgument, suffix });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'IndexOf' function with the specified arguments, which must each have a string result type. The result type of the expression is Edm.Int32.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns the first index of stringToFind in searchString.</returns>
		/// <param name="searchString">An expression that specifies the string to search for stringToFind.</param>
		/// <param name="stringToFind">An expression that specifies the string to locate within searchString should be checked.</param>
		// Token: 0x0600082F RID: 2095 RVA: 0x0002AF0C File Offset: 0x0002910C
		public static DbFunctionExpression IndexOf(this DbExpression searchString, DbExpression stringToFind)
		{
			Check.NotNull<DbExpression>(searchString, "searchString");
			Check.NotNull<DbExpression>(stringToFind, "stringToFind");
			return EdmFunctions.InvokeCanonicalFunction("IndexOf", new DbExpression[] { stringToFind, searchString });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'Left' function with the specified arguments, which must have a string and integer numeric result type. The result type of the expression is string.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns the the leftmost substring of length length from stringArgument.</returns>
		/// <param name="stringArgument">An expression that specifies the string from which to extract the leftmost substring.</param>
		/// <param name="length">An expression that specifies the length of the leftmost substring to extract from stringArgument.</param>
		// Token: 0x06000830 RID: 2096 RVA: 0x0002AF4C File Offset: 0x0002914C
		public static DbFunctionExpression Left(this DbExpression stringArgument, DbExpression length)
		{
			Check.NotNull<DbExpression>(stringArgument, "stringArgument");
			Check.NotNull<DbExpression>(length, "length");
			return EdmFunctions.InvokeCanonicalFunction("Left", new DbExpression[] { stringArgument, length });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'Length' function with the specified argument, which must have a string result type. The result type of the expression is Edm.Int32.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns the length of stringArgument.</returns>
		/// <param name="stringArgument">An expression that specifies the string for which the length should be computed.</param>
		// Token: 0x06000831 RID: 2097 RVA: 0x0002AF8C File Offset: 0x0002918C
		public static DbFunctionExpression Length(this DbExpression stringArgument)
		{
			Check.NotNull<DbExpression>(stringArgument, "stringArgument");
			return EdmFunctions.InvokeCanonicalFunction("Length", new DbExpression[] { stringArgument });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'Replace' function with the specified arguments, which must each have a string result type. The result type of the expression is also string.
		/// </summary>
		/// <returns>A new DbFunctionExpression than returns a new string based on stringArgument where every occurence of toReplace is replaced by replacement.</returns>
		/// <param name="stringArgument">An expression that specifies the string in which to perform the replacement operation.</param>
		/// <param name="toReplace">An expression that specifies the string that is replaced.</param>
		/// <param name="replacement">An expression that specifies the replacement string.</param>
		// Token: 0x06000832 RID: 2098 RVA: 0x0002AFBC File Offset: 0x000291BC
		public static DbFunctionExpression Replace(this DbExpression stringArgument, DbExpression toReplace, DbExpression replacement)
		{
			Check.NotNull<DbExpression>(stringArgument, "stringArgument");
			Check.NotNull<DbExpression>(toReplace, "toReplace");
			Check.NotNull<DbExpression>(replacement, "replacement");
			return EdmFunctions.InvokeCanonicalFunction("Replace", new DbExpression[] { stringArgument, toReplace, replacement });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'Reverse' function with the specified argument, which must have a string result type. The result type of the expression is also string.
		/// </summary>
		/// <returns>A new DbFunctionExpression that produces the reversed value of stringArgument.</returns>
		/// <param name="stringArgument">An expression that specifies the string to reverse.</param>
		// Token: 0x06000833 RID: 2099 RVA: 0x0002B00C File Offset: 0x0002920C
		public static DbFunctionExpression Reverse(this DbExpression stringArgument)
		{
			Check.NotNull<DbExpression>(stringArgument, "stringArgument");
			return EdmFunctions.InvokeCanonicalFunction("Reverse", new DbExpression[] { stringArgument });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'Right' function with the specified arguments, which must have a string and integer numeric result type. The result type of the expression is string.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns the the rightmost substring of length length from stringArgument.</returns>
		/// <param name="stringArgument">An expression that specifies the string from which to extract the rightmost substring.</param>
		/// <param name="length">An expression that specifies the length of the rightmost substring to extract from stringArgument.</param>
		// Token: 0x06000834 RID: 2100 RVA: 0x0002B03C File Offset: 0x0002923C
		public static DbFunctionExpression Right(this DbExpression stringArgument, DbExpression length)
		{
			Check.NotNull<DbExpression>(stringArgument, "stringArgument");
			Check.NotNull<DbExpression>(length, "length");
			return EdmFunctions.InvokeCanonicalFunction("Right", new DbExpression[] { stringArgument, length });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'StartsWith' function with the specified arguments, which must each have a string result type. The result type of the expression is Boolean.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns a Boolean value indicating whether or not stringArgument starts with prefix.</returns>
		/// <param name="stringArgument">An expression that specifies the string that is searched at the start for string prefix.</param>
		/// <param name="prefix">An expression that specifies the target string that is searched for at the start of stringArgument.</param>
		// Token: 0x06000835 RID: 2101 RVA: 0x0002B07C File Offset: 0x0002927C
		public static DbFunctionExpression StartsWith(this DbExpression stringArgument, DbExpression prefix)
		{
			Check.NotNull<DbExpression>(stringArgument, "stringArgument");
			Check.NotNull<DbExpression>(prefix, "prefix");
			return EdmFunctions.InvokeCanonicalFunction("StartsWith", new DbExpression[] { stringArgument, prefix });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'Substring' function with the specified arguments, which must have a string and integer numeric result types. The result type of the expression is string.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns the substring of length length from stringArgument starting at start.</returns>
		/// <param name="stringArgument">An expression that specifies the string from which to extract the substring.</param>
		/// <param name="start">An expression that specifies the starting index from which the substring should be taken.</param>
		/// <param name="length">An expression that specifies the length of the substring.</param>
		// Token: 0x06000836 RID: 2102 RVA: 0x0002B0BC File Offset: 0x000292BC
		public static DbFunctionExpression Substring(this DbExpression stringArgument, DbExpression start, DbExpression length)
		{
			Check.NotNull<DbExpression>(stringArgument, "stringArgument");
			Check.NotNull<DbExpression>(start, "start");
			Check.NotNull<DbExpression>(length, "length");
			return EdmFunctions.InvokeCanonicalFunction("Substring", new DbExpression[] { stringArgument, start, length });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'ToLower' function with the specified argument, which must have a string result type. The result type of the expression is also string.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns value of stringArgument converted to lower case.</returns>
		/// <param name="stringArgument">An expression that specifies the string that should be converted to lower case.</param>
		// Token: 0x06000837 RID: 2103 RVA: 0x0002B10C File Offset: 0x0002930C
		public static DbFunctionExpression ToLower(this DbExpression stringArgument)
		{
			Check.NotNull<DbExpression>(stringArgument, "stringArgument");
			return EdmFunctions.InvokeCanonicalFunction("ToLower", new DbExpression[] { stringArgument });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'ToUpper' function with the specified argument, which must have a string result type. The result type of the expression is also string.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns value of stringArgument converted to upper case.</returns>
		/// <param name="stringArgument">An expression that specifies the string that should be converted to upper case.</param>
		// Token: 0x06000838 RID: 2104 RVA: 0x0002B13C File Offset: 0x0002933C
		public static DbFunctionExpression ToUpper(this DbExpression stringArgument)
		{
			Check.NotNull<DbExpression>(stringArgument, "stringArgument");
			return EdmFunctions.InvokeCanonicalFunction("ToUpper", new DbExpression[] { stringArgument });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'Trim' function with the specified argument, which must have a string result type. The result type of the expression is also string.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns value of stringArgument with leading and trailing space removed.</returns>
		/// <param name="stringArgument">An expression that specifies the string from which leading and trailing space should be removed.</param>
		// Token: 0x06000839 RID: 2105 RVA: 0x0002B16C File Offset: 0x0002936C
		public static DbFunctionExpression Trim(this DbExpression stringArgument)
		{
			Check.NotNull<DbExpression>(stringArgument, "stringArgument");
			return EdmFunctions.InvokeCanonicalFunction("Trim", new DbExpression[] { stringArgument });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'RTrim' function with the specified argument, which must have a string result type. The result type of the expression is also string.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns value of stringArgument with trailing space removed.</returns>
		/// <param name="stringArgument">An expression that specifies the string from which trailing space should be removed.</param>
		// Token: 0x0600083A RID: 2106 RVA: 0x0002B19C File Offset: 0x0002939C
		public static DbFunctionExpression TrimEnd(this DbExpression stringArgument)
		{
			Check.NotNull<DbExpression>(stringArgument, "stringArgument");
			return EdmFunctions.InvokeCanonicalFunction("RTrim", new DbExpression[] { stringArgument });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'LTrim' function with the specified argument, which must have a string result type. The result type of the expression is also string.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns value of stringArgument with leading space removed.</returns>
		/// <param name="stringArgument">An expression that specifies the string from which leading space should be removed.</param>
		// Token: 0x0600083B RID: 2107 RVA: 0x0002B1CC File Offset: 0x000293CC
		public static DbFunctionExpression TrimStart(this DbExpression stringArgument)
		{
			Check.NotNull<DbExpression>(stringArgument, "stringArgument");
			return EdmFunctions.InvokeCanonicalFunction("LTrim", new DbExpression[] { stringArgument });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'Year' function with the specified argument, which must have a DateTime or DateTimeOffset result type. The result type of the expression is Edm.Int32.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns the integer year value from dateValue.</returns>
		/// <param name="dateValue">An expression that specifies the value from which the year should be retrieved.</param>
		// Token: 0x0600083C RID: 2108 RVA: 0x0002B1FC File Offset: 0x000293FC
		public static DbFunctionExpression Year(this DbExpression dateValue)
		{
			Check.NotNull<DbExpression>(dateValue, "dateValue");
			return EdmFunctions.InvokeCanonicalFunction("Year", new DbExpression[] { dateValue });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'Month' function with the specified argument, which must have a DateTime or DateTimeOffset result type. The result type of the expression is Edm.Int32.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns the integer month value from dateValue.</returns>
		/// <param name="dateValue">An expression that specifies the value from which the month should be retrieved.</param>
		// Token: 0x0600083D RID: 2109 RVA: 0x0002B22C File Offset: 0x0002942C
		public static DbFunctionExpression Month(this DbExpression dateValue)
		{
			Check.NotNull<DbExpression>(dateValue, "dateValue");
			return EdmFunctions.InvokeCanonicalFunction("Month", new DbExpression[] { dateValue });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'Day' function with the specified argument, which must have a DateTime or DateTimeOffset result type. The result type of the expression is Edm.Int32.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns the integer day value from dateValue.</returns>
		/// <param name="dateValue">An expression that specifies the value from which the day should be retrieved.</param>
		// Token: 0x0600083E RID: 2110 RVA: 0x0002B25C File Offset: 0x0002945C
		public static DbFunctionExpression Day(this DbExpression dateValue)
		{
			Check.NotNull<DbExpression>(dateValue, "dateValue");
			return EdmFunctions.InvokeCanonicalFunction("Day", new DbExpression[] { dateValue });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'DayOfYear' function with the specified argument, which must have a DateTime or DateTimeOffset result type. The result type of the expression is Edm.Int32.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns the integer day of year value from dateValue.</returns>
		/// <param name="dateValue">An expression that specifies the value from which the day within the year should be retrieved.</param>
		// Token: 0x0600083F RID: 2111 RVA: 0x0002B28C File Offset: 0x0002948C
		public static DbFunctionExpression DayOfYear(this DbExpression dateValue)
		{
			Check.NotNull<DbExpression>(dateValue, "dateValue");
			return EdmFunctions.InvokeCanonicalFunction("DayOfYear", new DbExpression[] { dateValue });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'Hour' function with the specified argument, which must have a DateTime, DateTimeOffset or Time result type. The result type of the expression is Edm.Int32.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns the integer hour value from timeValue.</returns>
		/// <param name="timeValue">An expression that specifies the value from which the hour should be retrieved.</param>
		// Token: 0x06000840 RID: 2112 RVA: 0x0002B2BC File Offset: 0x000294BC
		public static DbFunctionExpression Hour(this DbExpression timeValue)
		{
			Check.NotNull<DbExpression>(timeValue, "timeValue");
			return EdmFunctions.InvokeCanonicalFunction("Hour", new DbExpression[] { timeValue });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'Minute' function with the specified argument, which must have a DateTime, DateTimeOffset or Time result type. The result type of the expression is Edm.Int32.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns the integer minute value from timeValue.</returns>
		/// <param name="timeValue">An expression that specifies the value from which the minute should be retrieved.</param>
		// Token: 0x06000841 RID: 2113 RVA: 0x0002B2EC File Offset: 0x000294EC
		public static DbFunctionExpression Minute(this DbExpression timeValue)
		{
			Check.NotNull<DbExpression>(timeValue, "timeValue");
			return EdmFunctions.InvokeCanonicalFunction("Minute", new DbExpression[] { timeValue });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'Second' function with the specified argument, which must have a DateTime, DateTimeOffset or Time result type. The result type of the expression is Edm.Int32.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns the integer second value from timeValue.</returns>
		/// <param name="timeValue">An expression that specifies the value from which the second should be retrieved.</param>
		// Token: 0x06000842 RID: 2114 RVA: 0x0002B31C File Offset: 0x0002951C
		public static DbFunctionExpression Second(this DbExpression timeValue)
		{
			Check.NotNull<DbExpression>(timeValue, "timeValue");
			return EdmFunctions.InvokeCanonicalFunction("Second", new DbExpression[] { timeValue });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'Millisecond' function with the specified argument, which must have a DateTime, DateTimeOffset or Time result type. The result type of the expression is Edm.Int32.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns the integer millisecond value from timeValue.</returns>
		/// <param name="timeValue">An expression that specifies the value from which the millisecond should be retrieved.</param>
		// Token: 0x06000843 RID: 2115 RVA: 0x0002B34C File Offset: 0x0002954C
		public static DbFunctionExpression Millisecond(this DbExpression timeValue)
		{
			Check.NotNull<DbExpression>(timeValue, "timeValue");
			return EdmFunctions.InvokeCanonicalFunction("Millisecond", new DbExpression[] { timeValue });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'GetTotalOffsetMinutes' function with the specified argument, which must have a DateTimeOffset result type. The result type of the expression is Edm.Int32.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns the number of minutes dateTimeOffsetArgument is offset from GMT.</returns>
		/// <param name="dateTimeOffsetArgument">An expression that specifies the DateTimeOffset value from which the minute offset from GMT should be retrieved.</param>
		// Token: 0x06000844 RID: 2116 RVA: 0x0002B37C File Offset: 0x0002957C
		public static DbFunctionExpression GetTotalOffsetMinutes(this DbExpression dateTimeOffsetArgument)
		{
			Check.NotNull<DbExpression>(dateTimeOffsetArgument, "dateTimeOffsetArgument");
			return EdmFunctions.InvokeCanonicalFunction("GetTotalOffsetMinutes", new DbExpression[] { dateTimeOffsetArgument });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'CurrentDateTime' function.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns the current date and time as an Edm.DateTime instance.</returns>
		// Token: 0x06000845 RID: 2117 RVA: 0x0002B3AB File Offset: 0x000295AB
		public static DbFunctionExpression CurrentDateTime()
		{
			return EdmFunctions.InvokeCanonicalFunction("CurrentDateTime", new DbExpression[0]);
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'CurrentDateTimeOffset' function.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns the current date and time as an Edm.DateTimeOffset instance.</returns>
		// Token: 0x06000846 RID: 2118 RVA: 0x0002B3BD File Offset: 0x000295BD
		public static DbFunctionExpression CurrentDateTimeOffset()
		{
			return EdmFunctions.InvokeCanonicalFunction("CurrentDateTimeOffset", new DbExpression[0]);
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'CurrentUtcDateTime' function.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns the current UTC date and time as an Edm.DateTime instance.</returns>
		// Token: 0x06000847 RID: 2119 RVA: 0x0002B3CF File Offset: 0x000295CF
		public static DbFunctionExpression CurrentUtcDateTime()
		{
			return EdmFunctions.InvokeCanonicalFunction("CurrentUtcDateTime", new DbExpression[0]);
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'TruncateTime' function with the specified argument, which must have a DateTime or DateTimeOffset result type. The result type of the expression is the same as the result type of dateValue.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns the value of dateValue with time set to zero.</returns>
		/// <param name="dateValue">An expression that specifies the value for which the time portion should be truncated.</param>
		// Token: 0x06000848 RID: 2120 RVA: 0x0002B3E4 File Offset: 0x000295E4
		public static DbFunctionExpression TruncateTime(this DbExpression dateValue)
		{
			Check.NotNull<DbExpression>(dateValue, "dateValue");
			return EdmFunctions.InvokeCanonicalFunction("TruncateTime", new DbExpression[] { dateValue });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'CreateDateTime' function with the specified arguments. second must have a result type of Edm.Double, while all other arguments must have a result type of Edm.Int32. The result type of the expression is Edm.DateTime.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns a new DateTime based on the specified values.</returns>
		/// <param name="year">An expression that provides the year value for the new DateTime instance.</param>
		/// <param name="month">An expression that provides the month value for the new DateTime instance.</param>
		/// <param name="day">An expression that provides the day value for the new DateTime instance.</param>
		/// <param name="hour">An expression that provides the hour value for the new DateTime instance.</param>
		/// <param name="minute">An expression that provides the minute value for the new DateTime instance.</param>
		/// <param name="second">An expression that provides the second value for the new DateTime instance.</param>
		// Token: 0x06000849 RID: 2121 RVA: 0x0002B414 File Offset: 0x00029614
		public static DbFunctionExpression CreateDateTime(DbExpression year, DbExpression month, DbExpression day, DbExpression hour, DbExpression minute, DbExpression second)
		{
			Check.NotNull<DbExpression>(year, "year");
			Check.NotNull<DbExpression>(month, "month");
			Check.NotNull<DbExpression>(day, "day");
			Check.NotNull<DbExpression>(hour, "hour");
			Check.NotNull<DbExpression>(minute, "minute");
			Check.NotNull<DbExpression>(second, "second");
			return EdmFunctions.InvokeCanonicalFunction("CreateDateTime", new DbExpression[] { year, month, day, hour, minute, second });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'CreateDateTimeOffset' function with the specified arguments. second must have a result type of Edm.Double, while all other arguments must have a result type of Edm.Int32. The result type of the expression is Edm.DateTimeOffset.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns a new DateTimeOffset based on the specified values.</returns>
		/// <param name="year">An expression that provides the year value for the new DateTimeOffset instance.</param>
		/// <param name="month">An expression that provides the month value for the new DateTimeOffset instance.</param>
		/// <param name="day">An expression that provides the day value for the new DateTimeOffset instance.</param>
		/// <param name="hour">An expression that provides the hour value for the new DateTimeOffset instance.</param>
		/// <param name="minute">An expression that provides the minute value for the new DateTimeOffset instance.</param>
		/// <param name="second">An expression that provides the second value for the new DateTimeOffset instance.</param>
		/// <param name="timeZoneOffset">An expression that provides the number of minutes in the time zone offset value for the new DateTimeOffset instance.</param>
		// Token: 0x0600084A RID: 2122 RVA: 0x0002B498 File Offset: 0x00029698
		public static DbFunctionExpression CreateDateTimeOffset(DbExpression year, DbExpression month, DbExpression day, DbExpression hour, DbExpression minute, DbExpression second, DbExpression timeZoneOffset)
		{
			Check.NotNull<DbExpression>(year, "year");
			Check.NotNull<DbExpression>(month, "month");
			Check.NotNull<DbExpression>(day, "day");
			Check.NotNull<DbExpression>(hour, "hour");
			Check.NotNull<DbExpression>(minute, "minute");
			Check.NotNull<DbExpression>(second, "second");
			Check.NotNull<DbExpression>(timeZoneOffset, "timeZoneOffset");
			return EdmFunctions.InvokeCanonicalFunction("CreateDateTimeOffset", new DbExpression[] { year, month, day, hour, minute, second, timeZoneOffset });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'CreateTime' function with the specified arguments. second must have a result type of Edm.Double, while all other arguments must have a result type of Edm.Int32. The result type of the expression is Edm.Time.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns a new Time based on the specified values.</returns>
		/// <param name="hour">An expression that provides the hour value for the new DateTime instance.</param>
		/// <param name="minute">An expression that provides the minute value for the new DateTime instance.</param>
		/// <param name="second">An expression that provides the second value for the new DateTime instance.</param>
		// Token: 0x0600084B RID: 2123 RVA: 0x0002B530 File Offset: 0x00029730
		public static DbFunctionExpression CreateTime(DbExpression hour, DbExpression minute, DbExpression second)
		{
			Check.NotNull<DbExpression>(hour, "hour");
			Check.NotNull<DbExpression>(minute, "minute");
			Check.NotNull<DbExpression>(second, "second");
			return EdmFunctions.InvokeCanonicalFunction("CreateTime", new DbExpression[] { hour, minute, second });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'AddYears' function with the specified arguments, which must have DateTime or DateTimeOffset and integer result types. The result type of the expression is the same as the result type of dateValue.
		/// </summary>
		/// <returns>A new DbFunctionExpression that adds the number of years specified by addValue to the value specified by dateValue.</returns>
		/// <param name="dateValue">An expression that specifies the value to which addValueshould be added.</param>
		/// <param name="addValue">An expression that specifies the number of years to add to dateValue.</param>
		// Token: 0x0600084C RID: 2124 RVA: 0x0002B580 File Offset: 0x00029780
		public static DbFunctionExpression AddYears(this DbExpression dateValue, DbExpression addValue)
		{
			Check.NotNull<DbExpression>(dateValue, "dateValue");
			Check.NotNull<DbExpression>(addValue, "addValue");
			return EdmFunctions.InvokeCanonicalFunction("AddYears", new DbExpression[] { dateValue, addValue });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'AddMonths' function with the specified arguments, which must have DateTime or DateTimeOffset and integer result types. The result type of the expression is the same as the result type of dateValue.
		/// </summary>
		/// <returns>A new DbFunctionExpression that adds the number of months specified by addValue to the value specified by dateValue.</returns>
		/// <param name="dateValue">An expression that specifies the value to which addValueshould be added.</param>
		/// <param name="addValue">An expression that specifies the number of months to add to dateValue.</param>
		// Token: 0x0600084D RID: 2125 RVA: 0x0002B5C0 File Offset: 0x000297C0
		public static DbFunctionExpression AddMonths(this DbExpression dateValue, DbExpression addValue)
		{
			Check.NotNull<DbExpression>(dateValue, "dateValue");
			Check.NotNull<DbExpression>(addValue, "addValue");
			return EdmFunctions.InvokeCanonicalFunction("AddMonths", new DbExpression[] { dateValue, addValue });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'AddDays' function with the specified arguments, which must have DateTime or DateTimeOffset and integer result types. The result type of the expression is the same as the result type of dateValue.
		/// </summary>
		/// <returns>A new DbFunctionExpression that adds the number of days specified by addValue to the value specified by dateValue.</returns>
		/// <param name="dateValue">An expression that specifies the value to which addValueshould be added.</param>
		/// <param name="addValue">An expression that specifies the number of days to add to dateValue.</param>
		// Token: 0x0600084E RID: 2126 RVA: 0x0002B600 File Offset: 0x00029800
		public static DbFunctionExpression AddDays(this DbExpression dateValue, DbExpression addValue)
		{
			Check.NotNull<DbExpression>(dateValue, "dateValue");
			Check.NotNull<DbExpression>(addValue, "addValue");
			return EdmFunctions.InvokeCanonicalFunction("AddDays", new DbExpression[] { dateValue, addValue });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'AddHours' function with the specified arguments, which must have DateTime, DateTimeOffset or Time, and integer result types. The result type of the expression is the same as the result type of timeValue.
		/// </summary>
		/// <returns>A new DbFunctionExpression that adds the number of hours specified by addValue to the value specified by timeValue.</returns>
		/// <param name="timeValue">An expression that specifies the value to which addValueshould be added.</param>
		/// <param name="addValue">An expression that specifies the number of hours to add to timeValue.</param>
		// Token: 0x0600084F RID: 2127 RVA: 0x0002B640 File Offset: 0x00029840
		public static DbFunctionExpression AddHours(this DbExpression timeValue, DbExpression addValue)
		{
			Check.NotNull<DbExpression>(timeValue, "timeValue");
			Check.NotNull<DbExpression>(addValue, "addValue");
			return EdmFunctions.InvokeCanonicalFunction("AddHours", new DbExpression[] { timeValue, addValue });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'AddMinutes' function with the specified arguments, which must have DateTime, DateTimeOffset or Time, and integer result types. The result type of the expression is the same as the result type of timeValue.
		/// </summary>
		/// <returns>A new DbFunctionExpression that adds the number of minutes specified by addValue to the value specified by timeValue.</returns>
		/// <param name="timeValue">An expression that specifies the value to which addValueshould be added.</param>
		/// <param name="addValue">An expression that specifies the number of minutes to add to timeValue.</param>
		// Token: 0x06000850 RID: 2128 RVA: 0x0002B680 File Offset: 0x00029880
		public static DbFunctionExpression AddMinutes(this DbExpression timeValue, DbExpression addValue)
		{
			Check.NotNull<DbExpression>(timeValue, "timeValue");
			Check.NotNull<DbExpression>(addValue, "addValue");
			return EdmFunctions.InvokeCanonicalFunction("AddMinutes", new DbExpression[] { timeValue, addValue });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'AddSeconds' function with the specified arguments, which must have DateTime, DateTimeOffset or Time, and integer result types. The result type of the expression is the same as the result type of timeValue.
		/// </summary>
		/// <returns>A new DbFunctionExpression that adds the number of seconds specified by addValue to the value specified by timeValue.</returns>
		/// <param name="timeValue">An expression that specifies the value to which addValueshould be added.</param>
		/// <param name="addValue">An expression that specifies the number of seconds to add to timeValue.</param>
		// Token: 0x06000851 RID: 2129 RVA: 0x0002B6C0 File Offset: 0x000298C0
		public static DbFunctionExpression AddSeconds(this DbExpression timeValue, DbExpression addValue)
		{
			Check.NotNull<DbExpression>(timeValue, "timeValue");
			Check.NotNull<DbExpression>(addValue, "addValue");
			return EdmFunctions.InvokeCanonicalFunction("AddSeconds", new DbExpression[] { timeValue, addValue });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'AddMilliseconds' function with the specified arguments, which must have DateTime, DateTimeOffset or Time, and integer result types. The result type of the expression is the same as the result type of timeValue.
		/// </summary>
		/// <returns>A new DbFunctionExpression that adds the number of milliseconds specified by addValue to the value specified by timeValue.</returns>
		/// <param name="timeValue">An expression that specifies the value to which addValueshould be added.</param>
		/// <param name="addValue">An expression that specifies the number of milliseconds to add to timeValue.</param>
		// Token: 0x06000852 RID: 2130 RVA: 0x0002B700 File Offset: 0x00029900
		public static DbFunctionExpression AddMilliseconds(this DbExpression timeValue, DbExpression addValue)
		{
			Check.NotNull<DbExpression>(timeValue, "timeValue");
			Check.NotNull<DbExpression>(addValue, "addValue");
			return EdmFunctions.InvokeCanonicalFunction("AddMilliseconds", new DbExpression[] { timeValue, addValue });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'AddMicroseconds' function with the specified arguments, which must have DateTime, DateTimeOffset or Time, and integer result types. The result type of the expression is the same as the result type of timeValue.
		/// </summary>
		/// <returns>A new DbFunctionExpression that adds the number of microseconds specified by addValue to the value specified by timeValue.</returns>
		/// <param name="timeValue">An expression that specifies the value to which addValueshould be added.</param>
		/// <param name="addValue">An expression that specifies the number of microseconds to add to timeValue.</param>
		// Token: 0x06000853 RID: 2131 RVA: 0x0002B740 File Offset: 0x00029940
		public static DbFunctionExpression AddMicroseconds(this DbExpression timeValue, DbExpression addValue)
		{
			Check.NotNull<DbExpression>(timeValue, "timeValue");
			Check.NotNull<DbExpression>(addValue, "addValue");
			return EdmFunctions.InvokeCanonicalFunction("AddMicroseconds", new DbExpression[] { timeValue, addValue });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'AddNanoseconds' function with the specified arguments, which must have DateTime, DateTimeOffset or Time, and integer result types. The result type of the expression is the same as the result type of timeValue.
		/// </summary>
		/// <returns>A new DbFunctionExpression that adds the number of nanoseconds specified by addValue to the value specified by timeValue.</returns>
		/// <param name="timeValue">An expression that specifies the value to which addValueshould be added.</param>
		/// <param name="addValue">An expression that specifies the number of nanoseconds to add to timeValue.</param>
		// Token: 0x06000854 RID: 2132 RVA: 0x0002B780 File Offset: 0x00029980
		public static DbFunctionExpression AddNanoseconds(this DbExpression timeValue, DbExpression addValue)
		{
			Check.NotNull<DbExpression>(timeValue, "timeValue");
			Check.NotNull<DbExpression>(addValue, "addValue");
			return EdmFunctions.InvokeCanonicalFunction("AddNanoseconds", new DbExpression[] { timeValue, addValue });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'DiffYears' function with the specified arguments, which must each have DateTime or DateTimeOffset result type. The result type of the expression is Edm.Int32.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns the number of years that is the difference between dateValue1 and dateValue2.</returns>
		/// <param name="dateValue1">An expression that specifies the first date value argument.</param>
		/// <param name="dateValue2">An expression that specifies the second date value argument.</param>
		// Token: 0x06000855 RID: 2133 RVA: 0x0002B7C0 File Offset: 0x000299C0
		public static DbFunctionExpression DiffYears(this DbExpression dateValue1, DbExpression dateValue2)
		{
			Check.NotNull<DbExpression>(dateValue1, "dateValue1");
			Check.NotNull<DbExpression>(dateValue2, "dateValue2");
			return EdmFunctions.InvokeCanonicalFunction("DiffYears", new DbExpression[] { dateValue1, dateValue2 });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'DiffMonths' function with the specified arguments, which must each have DateTime or DateTimeOffset result type. The result type of the expression is Edm.Int32.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns the number of months that is the difference between dateValue1 and dateValue2.</returns>
		/// <param name="dateValue1">An expression that specifies the first date value argument.</param>
		/// <param name="dateValue2">An expression that specifies the second date value argument.</param>
		// Token: 0x06000856 RID: 2134 RVA: 0x0002B800 File Offset: 0x00029A00
		public static DbFunctionExpression DiffMonths(this DbExpression dateValue1, DbExpression dateValue2)
		{
			Check.NotNull<DbExpression>(dateValue1, "dateValue1");
			Check.NotNull<DbExpression>(dateValue2, "dateValue2");
			return EdmFunctions.InvokeCanonicalFunction("DiffMonths", new DbExpression[] { dateValue1, dateValue2 });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'DiffDays' function with the specified arguments, which must each have DateTime or DateTimeOffset result type. The result type of the expression is Edm.Int32.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns the number of days that is the difference between dateValue1 and dateValue2.</returns>
		/// <param name="dateValue1">An expression that specifies the first date value argument.</param>
		/// <param name="dateValue2">An expression that specifies the second date value argument.</param>
		// Token: 0x06000857 RID: 2135 RVA: 0x0002B840 File Offset: 0x00029A40
		public static DbFunctionExpression DiffDays(this DbExpression dateValue1, DbExpression dateValue2)
		{
			Check.NotNull<DbExpression>(dateValue1, "dateValue1");
			Check.NotNull<DbExpression>(dateValue2, "dateValue2");
			return EdmFunctions.InvokeCanonicalFunction("DiffDays", new DbExpression[] { dateValue1, dateValue2 });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'DiffHours' function with the specified arguments, which must each have DateTime, DateTimeOffset or Time result type. The result type of the expression is Edm.Int32.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns the number of hours that is the difference between timeValue1 and timeValue2.</returns>
		/// <param name="timeValue1">An expression that specifies the first time value argument.</param>
		/// <param name="timeValue2">An expression that specifies the second time value argument.</param>
		// Token: 0x06000858 RID: 2136 RVA: 0x0002B880 File Offset: 0x00029A80
		public static DbFunctionExpression DiffHours(this DbExpression timeValue1, DbExpression timeValue2)
		{
			Check.NotNull<DbExpression>(timeValue1, "timeValue1");
			Check.NotNull<DbExpression>(timeValue2, "timeValue2");
			return EdmFunctions.InvokeCanonicalFunction("DiffHours", new DbExpression[] { timeValue1, timeValue2 });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'DiffMinutes' function with the specified arguments, which must each have DateTime, DateTimeOffset or Time result type. The result type of the expression is Edm.Int32.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns the number of minutes that is the difference between timeValue1 and timeValue2.</returns>
		/// <param name="timeValue1">An expression that specifies the first time value argument.</param>
		/// <param name="timeValue2">An expression that specifies the second time value argument.</param>
		// Token: 0x06000859 RID: 2137 RVA: 0x0002B8C0 File Offset: 0x00029AC0
		public static DbFunctionExpression DiffMinutes(this DbExpression timeValue1, DbExpression timeValue2)
		{
			Check.NotNull<DbExpression>(timeValue1, "timeValue1");
			Check.NotNull<DbExpression>(timeValue2, "timeValue2");
			return EdmFunctions.InvokeCanonicalFunction("DiffMinutes", new DbExpression[] { timeValue1, timeValue2 });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'DiffSeconds' function with the specified arguments, which must each have DateTime, DateTimeOffset or Time result type. The result type of the expression is Edm.Int32.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns the number of seconds that is the difference between timeValue1 and timeValue2.</returns>
		/// <param name="timeValue1">An expression that specifies the first time value argument.</param>
		/// <param name="timeValue2">An expression that specifies the second time value argument.</param>
		// Token: 0x0600085A RID: 2138 RVA: 0x0002B900 File Offset: 0x00029B00
		public static DbFunctionExpression DiffSeconds(this DbExpression timeValue1, DbExpression timeValue2)
		{
			Check.NotNull<DbExpression>(timeValue1, "timeValue1");
			Check.NotNull<DbExpression>(timeValue2, "timeValue2");
			return EdmFunctions.InvokeCanonicalFunction("DiffSeconds", new DbExpression[] { timeValue1, timeValue2 });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'DiffMilliseconds' function with the specified arguments, which must each have DateTime, DateTimeOffset or Time result type. The result type of the expression is Edm.Int32.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns the number of milliseconds that is the difference between timeValue1 and timeValue2.</returns>
		/// <param name="timeValue1">An expression that specifies the first time value argument.</param>
		/// <param name="timeValue2">An expression that specifies the second time value argument.</param>
		// Token: 0x0600085B RID: 2139 RVA: 0x0002B940 File Offset: 0x00029B40
		public static DbFunctionExpression DiffMilliseconds(this DbExpression timeValue1, DbExpression timeValue2)
		{
			Check.NotNull<DbExpression>(timeValue1, "timeValue1");
			Check.NotNull<DbExpression>(timeValue2, "timeValue2");
			return EdmFunctions.InvokeCanonicalFunction("DiffMilliseconds", new DbExpression[] { timeValue1, timeValue2 });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'DiffMicroseconds' function with the specified arguments, which must each have DateTime, DateTimeOffset or Time result type. The result type of the expression is Edm.Int32.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns the number of microseconds that is the difference between timeValue1 and timeValue2.</returns>
		/// <param name="timeValue1">An expression that specifies the first time value argument.</param>
		/// <param name="timeValue2">An expression that specifies the second time value argument.</param>
		// Token: 0x0600085C RID: 2140 RVA: 0x0002B980 File Offset: 0x00029B80
		public static DbFunctionExpression DiffMicroseconds(this DbExpression timeValue1, DbExpression timeValue2)
		{
			Check.NotNull<DbExpression>(timeValue1, "timeValue1");
			Check.NotNull<DbExpression>(timeValue2, "timeValue2");
			return EdmFunctions.InvokeCanonicalFunction("DiffMicroseconds", new DbExpression[] { timeValue1, timeValue2 });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'DiffNanoseconds' function with the specified arguments, which must each have DateTime, DateTimeOffset or Time result type. The result type of the expression is Edm.Int32.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns the number of nanoseconds that is the difference between timeValue1 and timeValue2.</returns>
		/// <param name="timeValue1">An expression that specifies the first time value argument.</param>
		/// <param name="timeValue2">An expression that specifies the second time value argument.</param>
		// Token: 0x0600085D RID: 2141 RVA: 0x0002B9C0 File Offset: 0x00029BC0
		public static DbFunctionExpression DiffNanoseconds(this DbExpression timeValue1, DbExpression timeValue2)
		{
			Check.NotNull<DbExpression>(timeValue1, "timeValue1");
			Check.NotNull<DbExpression>(timeValue2, "timeValue2");
			return EdmFunctions.InvokeCanonicalFunction("DiffNanoseconds", new DbExpression[] { timeValue1, timeValue2 });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'Round' function with the specified argument, which must each have a single, double or decimal result type. The result type of the expression is the same as the result type of value.
		/// </summary>
		/// <returns>A new DbFunctionExpression that rounds the specified argument to the nearest integer value.</returns>
		/// <param name="value">An expression that specifies the numeric value to round.</param>
		// Token: 0x0600085E RID: 2142 RVA: 0x0002BA00 File Offset: 0x00029C00
		public static DbFunctionExpression Round(this DbExpression value)
		{
			Check.NotNull<DbExpression>(value, "value");
			return EdmFunctions.InvokeCanonicalFunction("Round", new DbExpression[] { value });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'Round' function with the specified arguments, which must have a single, double or decimal, and integer result types. The result type of the expression is the same as the result type of value.
		/// </summary>
		/// <returns>A new DbFunctionExpression that rounds the specified argument to the nearest integer value, with precision as specified by digits.</returns>
		/// <param name="value">An expression that specifies the numeric value to round.</param>
		/// <param name="digits">An expression that specifies the number of digits of precision to use when rounding.</param>
		// Token: 0x0600085F RID: 2143 RVA: 0x0002BA30 File Offset: 0x00029C30
		public static DbFunctionExpression Round(this DbExpression value, DbExpression digits)
		{
			Check.NotNull<DbExpression>(value, "value");
			Check.NotNull<DbExpression>(digits, "digits");
			return EdmFunctions.InvokeCanonicalFunction("Round", new DbExpression[] { value, digits });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'Floor' function with the specified argument, which must each have a single, double or decimal result type. The result type of the expression is the same as the result type of value.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns the largest integer value not greater than value.</returns>
		/// <param name="value">An expression that specifies the numeric value.</param>
		// Token: 0x06000860 RID: 2144 RVA: 0x0002BA70 File Offset: 0x00029C70
		public static DbFunctionExpression Floor(this DbExpression value)
		{
			Check.NotNull<DbExpression>(value, "value");
			return EdmFunctions.InvokeCanonicalFunction("Floor", new DbExpression[] { value });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'Ceiling' function with the specified argument, which must each have a single, double or decimal result type. The result type of the expression is the same as the result type of value.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns the smallest integer value not less than than value.</returns>
		/// <param name="value">An expression that specifies the numeric value.</param>
		// Token: 0x06000861 RID: 2145 RVA: 0x0002BAA0 File Offset: 0x00029CA0
		public static DbFunctionExpression Ceiling(this DbExpression value)
		{
			Check.NotNull<DbExpression>(value, "value");
			return EdmFunctions.InvokeCanonicalFunction("Ceiling", new DbExpression[] { value });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'Abs' function with the specified argument, which must each have a numeric result type. The result type of the expression is the same as the result type of value.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns the absolute value of value.</returns>
		/// <param name="value">An expression that specifies the numeric value.</param>
		// Token: 0x06000862 RID: 2146 RVA: 0x0002BAD0 File Offset: 0x00029CD0
		public static DbFunctionExpression Abs(this DbExpression value)
		{
			Check.NotNull<DbExpression>(value, "value");
			return EdmFunctions.InvokeCanonicalFunction("Abs", new DbExpression[] { value });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'Truncate' function with the specified arguments, which must have a single, double or decimal, and integer result types. The result type of the expression is the same as the result type of value.
		/// </summary>
		/// <returns>A new DbFunctionExpression that truncates the specified argument to the nearest integer value, with precision as specified by digits.</returns>
		/// <param name="value">An expression that specifies the numeric value to truncate.</param>
		/// <param name="digits">An expression that specifies the number of digits of precision to use when truncating.</param>
		// Token: 0x06000863 RID: 2147 RVA: 0x0002BB00 File Offset: 0x00029D00
		public static DbFunctionExpression Truncate(this DbExpression value, DbExpression digits)
		{
			Check.NotNull<DbExpression>(value, "value");
			Check.NotNull<DbExpression>(digits, "digits");
			return EdmFunctions.InvokeCanonicalFunction("Truncate", new DbExpression[] { value, digits });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'Power' function with the specified arguments, which must have numeric result types. The result type of the expression is the same as the result type of baseArgument.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns the value of baseArgument raised to the power specified by exponent.</returns>
		/// <param name="baseArgument">An expression that specifies the numeric value to raise to the given power.</param>
		/// <param name="exponent">An expression that specifies the power to which baseArgument should be raised.</param>
		// Token: 0x06000864 RID: 2148 RVA: 0x0002BB40 File Offset: 0x00029D40
		public static DbFunctionExpression Power(this DbExpression baseArgument, DbExpression exponent)
		{
			Check.NotNull<DbExpression>(baseArgument, "baseArgument");
			Check.NotNull<DbExpression>(exponent, "exponent");
			return EdmFunctions.InvokeCanonicalFunction("Power", new DbExpression[] { baseArgument, exponent });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'BitwiseAnd' function with the specified arguments, which must have the same integer numeric result type. The result type of the expression is the same as the type of the arguments.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns the value produced by performing the bitwise AND of value1 and value2.</returns>
		/// <param name="value1">An expression that specifies the first operand.</param>
		/// <param name="value2">An expression that specifies the second operand.</param>
		// Token: 0x06000865 RID: 2149 RVA: 0x0002BB80 File Offset: 0x00029D80
		public static DbFunctionExpression BitwiseAnd(this DbExpression value1, DbExpression value2)
		{
			Check.NotNull<DbExpression>(value1, "value1");
			Check.NotNull<DbExpression>(value2, "value2");
			return EdmFunctions.InvokeCanonicalFunction("BitwiseAnd", new DbExpression[] { value1, value2 });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'BitwiseOr' function with the specified arguments, which must have the same integer numeric result type. The result type of the expression is the same as the type of the arguments.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns the value produced by performing the bitwise OR of value1 and value2.</returns>
		/// <param name="value1">An expression that specifies the first operand.</param>
		/// <param name="value2">An expression that specifies the second operand.</param>
		// Token: 0x06000866 RID: 2150 RVA: 0x0002BBC0 File Offset: 0x00029DC0
		public static DbFunctionExpression BitwiseOr(this DbExpression value1, DbExpression value2)
		{
			Check.NotNull<DbExpression>(value1, "value1");
			Check.NotNull<DbExpression>(value2, "value2");
			return EdmFunctions.InvokeCanonicalFunction("BitwiseOr", new DbExpression[] { value1, value2 });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'BitwiseNot' function with the specified argument, which must have an integer numeric result type. The result type of the expression is the same as the type of the arguments.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns the value produced by performing the bitwise NOT of value.</returns>
		/// <param name="value">An expression that specifies the first operand.</param>
		// Token: 0x06000867 RID: 2151 RVA: 0x0002BC00 File Offset: 0x00029E00
		public static DbFunctionExpression BitwiseNot(this DbExpression value)
		{
			Check.NotNull<DbExpression>(value, "value");
			return EdmFunctions.InvokeCanonicalFunction("BitwiseNot", new DbExpression[] { value });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'BitwiseXor' function with the specified arguments, which must have the same integer numeric result type. The result type of the expression is the same as the type of the arguments.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns the value produced by performing the bitwise XOR (exclusive OR) of value1 and value2.</returns>
		/// <param name="value1">An expression that specifies the first operand.</param>
		/// <param name="value2">An expression that specifies the second operand.</param>
		// Token: 0x06000868 RID: 2152 RVA: 0x0002BC30 File Offset: 0x00029E30
		public static DbFunctionExpression BitwiseXor(this DbExpression value1, DbExpression value2)
		{
			Check.NotNull<DbExpression>(value1, "value1");
			Check.NotNull<DbExpression>(value2, "value2");
			return EdmFunctions.InvokeCanonicalFunction("BitwiseXor", new DbExpression[] { value1, value2 });
		}

		/// <summary>
		/// Creates a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbFunctionExpression" /> that invokes the canonical 'NewGuid' function.
		/// </summary>
		/// <returns>A new DbFunctionExpression that returns a new GUID value.</returns>
		// Token: 0x06000869 RID: 2153 RVA: 0x0002BC6F File Offset: 0x00029E6F
		public static DbFunctionExpression NewGuid()
		{
			return EdmFunctions.InvokeCanonicalFunction("NewGuid", new DbExpression[0]);
		}
	}
}
