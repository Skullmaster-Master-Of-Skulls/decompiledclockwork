using System;
using System.Collections.Generic;
using System.Data.Services.Common;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading;
using Microsoft.Data.OData;

namespace System.Data.Services.Client
{
	/// <summary>
	/// Common defintions and functions for ALL product assemblies
	/// </summary>
	/// <summary>
	/// Common defintions and functions for the server and client lib
	/// </summary>
	// Token: 0x02000008 RID: 8
	internal static class CommonUtil
	{
		/// <summary>
		/// Determines whether the specified exception can be caught and 
		/// handled, or whether it should be allowed to continue unwinding.
		/// </summary>
		/// <param name="e"><see cref="T:System.Exception" /> to test.</param>
		/// <returns>
		/// true if the specified exception can be caught and handled; 
		/// false otherwise.
		/// </returns>
		// Token: 0x06000025 RID: 37 RVA: 0x0000278C File Offset: 0x0000098C
		internal static bool IsCatchableExceptionType(Exception e)
		{
			if (e == null)
			{
				return true;
			}
			Type type = e.GetType();
			return type != CommonUtil.ThreadAbortType && type != CommonUtil.StackOverflowType && type != CommonUtil.OutOfMemoryType;
		}

		/// <summary>
		/// Test whether a type is unsupported by the client lib
		/// </summary>
		/// <param name="type">The type to test</param>
		/// <returns>Returns true if the type is not supported</returns>
		// Token: 0x06000026 RID: 38 RVA: 0x000027E4 File Offset: 0x000009E4
		internal static bool IsUnsupportedType(Type type)
		{
			if (type.IsGenericType())
			{
				type = type.GetGenericTypeDefinition();
			}
			return CommonUtil.unsupportedTypes.Any<Type>((Type t) => t.IsAssignableFrom(type));
		}

		/// <summary>
		/// Returns collection item type name or null if the provided type name is not a collection.
		/// </summary>
		/// <param name="typeName">Collection type name read from payload.</param>
		/// <param name="isNested">Whether it is a nested (recursive) call.</param>
		/// <returns>Collection element type name or null if not a collection.</returns>
		/// <remarks>
		/// The following rules are used for collection type names:
		/// - it has to start with "Collection(" and end with ")" - trailing and leading whitespaces make the type not to be recognized as collection. 
		/// - there is to be no characters (including whitespaces) between "Collection" and "(" - otherwise it won't be recognized as collection
		/// - collection item type name has to be a non-empty string - i.e. "Collection()" won't be recognized as collection
		/// - nested collection - e.g. "Collection(Collection(Edm.Int32))" - are not supported - we will throw
		/// Note the following are examples of valid type names which are not collection:
		/// - "Collection()"
		/// - " Collection(Edm.Int32)"
		/// - "Collection (Edm.Int32)"
		/// - "Collection("
		/// If the type name is not recognized as a collection it will be eventually passed to type resolver if it is not a known primitive type.
		/// </remarks>
		// Token: 0x06000027 RID: 39 RVA: 0x00002838 File Offset: 0x00000A38
		internal static string GetCollectionItemTypeName(string typeName, bool isNested)
		{
			if (typeName == null || !typeName.StartsWith("Collection(", StringComparison.Ordinal) || typeName[typeName.Length - 1] != ')' || typeName.Length == "Collection()".Length)
			{
				return null;
			}
			if (isNested)
			{
				throw Error.InvalidOperation(Strings.ClientType_CollectionOfCollectionNotSupported);
			}
			string text = typeName.Substring("Collection(".Length, typeName.Length - "Collection()".Length);
			CommonUtil.GetCollectionItemTypeName(text, true);
			return text;
		}

		/// <summary>
		/// Convert the DataServiceProtocolVersion to ODataVersion.
		/// </summary>
		/// <param name="maxProtocolVersion">DataServiceProtocolVersion value to convert.</param>
		/// <returns>an ODataVersion value for the given DataServiceProtocolVersion value.</returns>
		// Token: 0x06000028 RID: 40 RVA: 0x000028B8 File Offset: 0x00000AB8
		internal static ODataVersion ConvertToODataVersion(DataServiceProtocolVersion maxProtocolVersion)
		{
			switch (maxProtocolVersion)
			{
			case DataServiceProtocolVersion.V1:
				return ODataVersion.V1;
			case DataServiceProtocolVersion.V2:
				return ODataVersion.V2;
			case DataServiceProtocolVersion.V3:
				return ODataVersion.V3;
			default:
				return (ODataVersion)(-1);
			}
		}

		/// <summary>
		/// Converts the given version instance to ODataVersion enum.
		/// </summary>
		/// <param name="version">Version instance containing the response payload.</param>
		/// <returns>ODataVersion enum value for the given version.</returns>
		// Token: 0x06000029 RID: 41 RVA: 0x000028E2 File Offset: 0x00000AE2
		internal static ODataVersion ConvertToODataVersion(Version version)
		{
			if (version.Major == 1 && version.Minor == 0)
			{
				return ODataVersion.V1;
			}
			if (version.Major == 2 && version.Minor == 0)
			{
				return ODataVersion.V2;
			}
			return ODataVersion.V3;
		}

		/// <summary>
		/// Gets the type name (without namespace) of the specified <paramref name="type" />,
		/// appropriate as an externally-visible type name.
		/// </summary>
		/// <param name="type">Type to get name for.</param>
		/// <returns>The type name for <paramref name="type" />.</returns>
		// Token: 0x0600002A RID: 42 RVA: 0x0000290C File Offset: 0x00000B0C
		internal static string GetModelTypeName(Type type)
		{
			if (type.IsGenericType())
			{
				Type[] genericArguments = type.GetGenericArguments();
				StringBuilder stringBuilder = new StringBuilder(type.Name.Length * 2 * (1 + genericArguments.Length));
				if (type.IsNested)
				{
					stringBuilder.Append(CommonUtil.GetModelTypeName(type.DeclaringType));
					stringBuilder.Append('_');
				}
				stringBuilder.Append(type.Name);
				stringBuilder.Append('[');
				for (int i = 0; i < genericArguments.Length; i++)
				{
					if (i > 0)
					{
						stringBuilder.Append(' ');
					}
					if (genericArguments[i].IsGenericParameter)
					{
						stringBuilder.Append(genericArguments[i].Name);
					}
					else
					{
						string modelTypeNamespace = CommonUtil.GetModelTypeNamespace(genericArguments[i]);
						if (!string.IsNullOrEmpty(modelTypeNamespace))
						{
							stringBuilder.Append(modelTypeNamespace);
							stringBuilder.Append('.');
						}
						stringBuilder.Append(CommonUtil.GetModelTypeName(genericArguments[i]));
					}
				}
				stringBuilder.Append(']');
				return stringBuilder.ToString();
			}
			if (type.IsNested)
			{
				return CommonUtil.GetModelTypeName(type.DeclaringType) + "_" + type.Name;
			}
			return type.Name;
		}

		/// <summary>
		/// Gets the type namespace of the specified <paramref name="type" />,
		/// appropriate as an externally-visible type name.
		/// </summary>
		/// <param name="type">Type to get namespace for.</param>
		/// <returns>The namespace for <paramref name="type" />.</returns>
		// Token: 0x0600002B RID: 43 RVA: 0x00002A1E File Offset: 0x00000C1E
		internal static string GetModelTypeNamespace(Type type)
		{
			return type.Namespace ?? string.Empty;
		}

		/// <summary>Tries to read a WCF Data Service version string.</summary>
		/// <param name="text">Text to read.</param>
		/// <param name="result">Parsed version and trailing text.</param>
		/// <returns>true if the version was read successfully; false otherwise.</returns>
		// Token: 0x0600002C RID: 44 RVA: 0x00002A30 File Offset: 0x00000C30
		internal static bool TryReadVersion(string text, out KeyValuePair<Version, string> result)
		{
			int num = text.IndexOf(';');
			string text2;
			string text3;
			if (num >= 0)
			{
				text2 = text.Substring(0, num);
				text3 = text.Substring(num + 1).Trim();
			}
			else
			{
				text2 = text;
				text3 = null;
			}
			result = default(KeyValuePair<Version, string>);
			text2 = text2.Trim();
			bool flag = false;
			for (int i = 0; i < text2.Length; i++)
			{
				if (text2[i] == '.')
				{
					if (flag)
					{
						return false;
					}
					flag = true;
				}
				else if (text2[i] < '0' || text2[i] > '9')
				{
					return false;
				}
			}
			bool flag2;
			try
			{
				result = new KeyValuePair<Version, string>(new Version(text2), text3);
				flag2 = true;
			}
			catch (Exception ex)
			{
				if (!CommonUtil.IsCatchableExceptionType(ex) || (!(ex is FormatException) && !(ex is OverflowException) && !(ex is ArgumentException)))
				{
					throw;
				}
				flag2 = false;
			}
			return flag2;
		}

		/// <summary>
		/// Set the message quota limits for WCF Data services server.
		/// </summary>
		/// <param name="messageQuotas">Instance of ODataMessageQuotas.</param>
		// Token: 0x0600002D RID: 45 RVA: 0x00002B14 File Offset: 0x00000D14
		internal static void SetDefaultMessageQuotas(ODataMessageQuotas messageQuotas)
		{
			messageQuotas.MaxReceivedMessageSize = long.MaxValue;
			messageQuotas.MaxPartsPerBatch = int.MaxValue;
			messageQuotas.MaxOperationsPerChangeset = int.MaxValue;
			messageQuotas.MaxNestingDepth = int.MaxValue;
			messageQuotas.MaxEntityPropertyMappingsPerType = int.MaxValue;
		}

		/// <summary>Type of OutOfMemoryException.</summary>
		// Token: 0x04000005 RID: 5
		private static readonly Type OutOfMemoryType = typeof(OutOfMemoryException);

		/// <summary>Type of StackOverflowException.</summary>
		// Token: 0x04000006 RID: 6
		private static readonly Type StackOverflowType = typeof(StackOverflowException);

		/// <summary>Type of ThreadAbortException.</summary>
		// Token: 0x04000007 RID: 7
		private static readonly Type ThreadAbortType = typeof(ThreadAbortException);

		/// <summary>
		/// List of types unsupported by the client
		/// </summary>
		// Token: 0x04000008 RID: 8
		private static readonly Type[] unsupportedTypes = new Type[]
		{
			typeof(IDynamicMetaObjectProvider),
			typeof(Tuple<>),
			typeof(Tuple<, >),
			typeof(Tuple<, , >),
			typeof(Tuple<, , , >),
			typeof(Tuple<, , , , >),
			typeof(Tuple<, , , , , >),
			typeof(Tuple<, , , , , , >),
			typeof(Tuple<, , , , , , , >)
		};
	}
}
