using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.Services.Client.Metadata;
using System.Data.Services.Common;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Runtime.CompilerServices;
using Microsoft.Data.OData;

namespace System.Data.Services.Client
{
	/// <summary>web utility functions</summary>
	// Token: 0x02000131 RID: 305
	internal static class WebUtil
	{
		/// <summary>
		/// Returns true if DataServiceCollection&lt;&gt; type is available or false otherwise.
		/// </summary>
		// Token: 0x17000288 RID: 648
		// (get) Token: 0x06000AEC RID: 2796 RVA: 0x0002B40C File Offset: 0x0002960C
		private static bool DataServiceCollectionAvailable
		{
			get
			{
				if (WebUtil.dataServiceCollectionAvailable == null)
				{
					try
					{
						WebUtil.dataServiceCollectionAvailable = new bool?(WebUtil.GetDataServiceCollectionOfTType() != null);
					}
					catch (FileNotFoundException)
					{
						WebUtil.dataServiceCollectionAvailable = new bool?(false);
					}
				}
				return WebUtil.dataServiceCollectionAvailable.Value;
			}
		}

		/// <summary>copy from one stream to another</summary>
		/// <param name="input">input stream</param>
		/// <param name="output">output stream</param>
		/// <param name="refBuffer">reusable buffer</param>
		/// <returns>count of copied bytes</returns>
		// Token: 0x06000AED RID: 2797 RVA: 0x0002B464 File Offset: 0x00029664
		internal static long CopyStream(Stream input, Stream output, ref byte[] refBuffer)
		{
			long num = 0L;
			byte[] array = refBuffer;
			if (array == null)
			{
				refBuffer = (array = new byte[1000]);
			}
			int num2;
			while (input.CanRead && 0 < (num2 = input.Read(array, 0, array.Length)))
			{
				output.Write(array, 0, num2);
				num += (long)num2;
			}
			return num;
		}

		/// <summary>get response object from possible WebException</summary>
		/// <param name="exception">exception to probe</param>
		/// <param name="response">http web respose object from exception</param>
		/// <returns>an instance of InvalidOperationException.</returns>
		// Token: 0x06000AEE RID: 2798 RVA: 0x0002B4B4 File Offset: 0x000296B4
		internal static InvalidOperationException GetHttpWebResponse(InvalidOperationException exception, ref IODataResponseMessage response)
		{
			if (response == null)
			{
				DataServiceTransportException ex = exception as DataServiceTransportException;
				if (ex != null)
				{
					response = ex.Response;
					return (InvalidOperationException)ex.InnerException;
				}
			}
			return exception;
		}

		/// <summary>is this a success status code</summary>
		/// <param name="status">status code</param>
		/// <returns>true if status is between 200-299</returns>
		// Token: 0x06000AEF RID: 2799 RVA: 0x0002B4E4 File Offset: 0x000296E4
		internal static bool SuccessStatusCode(HttpStatusCode status)
		{
			return HttpStatusCode.OK <= status && status < HttpStatusCode.MultipleChoices;
		}

		/// <summary>
		/// Checks if the provided type is a collection type (i.e. it implements ICollection and the collection item type is not an entity).
		/// </summary>
		/// <param name="type">Type being checked.</param>
		/// <param name="model">The client model.</param>
		/// <returns>True if the CLR type is a collection compatible type. False otherwise.</returns>
		// Token: 0x06000AF0 RID: 2800 RVA: 0x0002B4F8 File Offset: 0x000296F8
		internal static bool IsCLRTypeCollection(Type type, ClientEdmModel model)
		{
			if (!PrimitiveType.IsKnownNullableType(type))
			{
				Type implementationType = ClientTypeUtil.GetImplementationType(type, typeof(ICollection<>));
				if (implementationType != null && !ClientTypeUtil.TypeIsEntity(implementationType.GetGenericArguments()[0], model))
				{
					if (model.MaxProtocolVersion <= DataServiceProtocolVersion.V2)
					{
						throw new InvalidOperationException(Strings.WebUtil_CollectionTypeNotSupportedInV2OrBelow(type.FullName));
					}
					return true;
				}
			}
			return false;
		}

		/// <summary>
		/// Checks if the provided type name is a name of a collection type.
		/// </summary>
		/// <param name="wireTypeName">Type name read from the payload.</param>
		/// <returns>true if <paramref name="wireTypeName" /> is a name of a collection type otherwise false.</returns>
		// Token: 0x06000AF1 RID: 2801 RVA: 0x0002B554 File Offset: 0x00029754
		internal static bool IsWireTypeCollection(string wireTypeName)
		{
			return CommonUtil.GetCollectionItemTypeName(wireTypeName, false) != null;
		}

		/// <summary>
		/// Returns collection item type name or null if the provided type name is not a collection.
		/// </summary>
		/// <param name="wireTypeName">Collection type name read from payload.</param>
		/// <returns>Collection item type name or null if not a collection.</returns>
		// Token: 0x06000AF2 RID: 2802 RVA: 0x0002B563 File Offset: 0x00029763
		internal static string GetCollectionItemWireTypeName(string wireTypeName)
		{
			return CommonUtil.GetCollectionItemTypeName(wireTypeName, false);
		}

		/// <summary>
		/// Resolves and creates if necessary a backing type for the <paramref name="collectionPropertyType" />.
		/// </summary>
		/// <param name="collectionPropertyType">Type of a collection property as defined by the user - can be just an interface or generic type.</param>
		/// <param name="collectionItemType">Type of items stored in the collection.</param>
		/// <returns>Resolved concrete type that can be instantiated and will back the collection property. Can be the <paramref name="collectionPropertyType" /> type.</returns>
		// Token: 0x06000AF3 RID: 2803 RVA: 0x0002B56C File Offset: 0x0002976C
		internal static Type GetBackingTypeForCollectionProperty(Type collectionPropertyType, Type collectionItemType)
		{
			Type type;
			if (collectionPropertyType.IsInterface())
			{
				type = typeof(ObservableCollection<>).MakeGenericType(new Type[] { collectionItemType });
			}
			else
			{
				type = collectionPropertyType;
			}
			return type;
		}

		/// <summary>
		/// Checks the argument value for null and throw ArgumentNullException if it is null
		/// </summary>
		/// <typeparam name="T">type of the argument</typeparam>
		/// <param name="value">argument whose value needs to be checked</param>
		/// <param name="parameterName">name of the argument</param>
		/// <returns>returns the argument back</returns>
		// Token: 0x06000AF4 RID: 2804 RVA: 0x0002B5A4 File Offset: 0x000297A4
		internal static T CheckArgumentNull<T>([WebUtil.ValidatedNotNullAttribute] T value, string parameterName) where T : class
		{
			if (value == null)
			{
				throw Error.ArgumentNull(parameterName);
			}
			return value;
		}

		/// <summary>
		/// Checks if the collection is valid. Throws if the collection is not valid.
		/// </summary>
		/// <param name="collectionItemType">The type of the collection item. Can not be null.</param>
		/// <param name="propertyValue">Collection instance to be validated.</param>
		/// <param name="propertyName">The name of the property being serialized (for exception messages). Can be null if the type is not a property.</param>
		// Token: 0x06000AF5 RID: 2805 RVA: 0x0002B5C8 File Offset: 0x000297C8
		internal static void ValidateCollection(Type collectionItemType, object propertyValue, string propertyName)
		{
			if (!PrimitiveType.IsKnownNullableType(collectionItemType))
			{
				if (collectionItemType.GetInterfaces().SingleOrDefault<Type>((Type t) => t == typeof(IEnumerable)) != null)
				{
					throw Error.InvalidOperation(Strings.ClientType_CollectionOfCollectionNotSupported);
				}
			}
			if (propertyValue != null)
			{
				return;
			}
			if (propertyName != null)
			{
				throw Error.InvalidOperation(Strings.Collection_NullCollectionNotSupported(propertyName));
			}
			throw Error.InvalidOperation(Strings.Collection_NullNonPropertyCollectionNotSupported(collectionItemType));
		}

		/// <summary>
		/// Checks if the value of a collection item is valid. Throws if it finds the value invalid.
		/// </summary>
		/// <param name="itemValue">The value of the collection item.</param>
		/// <remarks>This method should be called first to validate all items in a collection regardless of their type.</remarks>
		// Token: 0x06000AF6 RID: 2806 RVA: 0x0002B636 File Offset: 0x00029836
		internal static void ValidateCollectionItem(object itemValue)
		{
			if (itemValue == null)
			{
				throw Error.InvalidOperation(Strings.Collection_NullCollectionItemsNotSupported);
			}
		}

		/// <summary>
		/// Checks if the value of a primitive collection item is valid. Throws if it finds the value invalid.
		/// </summary>
		/// <param name="itemValue">The value of the collection item.</param>
		/// <param name="propertyName">The name of the collection property being serialized. Can be null.</param>
		/// <param name="collectionItemType">The type of the collection item as declared by the collection.</param>
		// Token: 0x06000AF7 RID: 2807 RVA: 0x0002B648 File Offset: 0x00029848
		internal static void ValidatePrimitiveCollectionItem(object itemValue, string propertyName, Type collectionItemType)
		{
			Type type = itemValue.GetType();
			if (!PrimitiveType.IsKnownNullableType(type))
			{
				throw Error.InvalidOperation(Strings.Collection_ComplexTypesInCollectionOfPrimitiveTypesNotAllowed);
			}
			if (collectionItemType.IsAssignableFrom(type))
			{
				return;
			}
			if (propertyName != null)
			{
				throw Error.InvalidOperation(Strings.WebUtil_TypeMismatchInCollection(propertyName));
			}
			throw Error.InvalidOperation(Strings.WebUtil_TypeMismatchInNonPropertyCollection(collectionItemType));
		}

		/// <summary>
		/// Checks if the value of a complex collection item is valid. Throws if it finds the value invalid.
		/// </summary>
		/// <param name="itemValue">The value of the collection item.</param>
		/// <param name="propertyName">The name of the collection property being serialized. Can be null if the type is not a property.</param>
		/// <param name="collectionItemType">The type of the collection item as declared by the collection.</param>
		// Token: 0x06000AF8 RID: 2808 RVA: 0x0002B694 File Offset: 0x00029894
		internal static void ValidateComplexCollectionItem(object itemValue, string propertyName, Type collectionItemType)
		{
			Type type = itemValue.GetType();
			if (PrimitiveType.IsKnownNullableType(type))
			{
				throw Error.InvalidOperation(Strings.Collection_PrimitiveTypesInCollectionOfComplexTypesNotAllowed);
			}
			if (!(type != collectionItemType))
			{
				return;
			}
			if (propertyName != null)
			{
				throw Error.InvalidOperation(Strings.WebUtil_TypeMismatchInCollection(propertyName));
			}
			throw Error.InvalidOperation(Strings.WebUtil_TypeMismatchInNonPropertyCollection(collectionItemType));
		}

		/// <summary>
		/// Validates the value of the identity, the atom:id or DataServiceId
		/// </summary>
		/// <param name="identity">The value to validate</param>
		// Token: 0x06000AF9 RID: 2809 RVA: 0x0002B6E0 File Offset: 0x000298E0
		internal static void ValidateIdentityValue(string identity)
		{
			Uri uri = UriUtil.CreateUri(identity, UriKind.RelativeOrAbsolute);
			if (!uri.IsAbsoluteUri)
			{
				throw Error.InvalidOperation(Strings.Context_TrackingExpectsAbsoluteUri);
			}
		}

		/// <summary>
		/// Validates the value of the 'Location' response header.
		/// </summary>
		/// <param name="location">the value as seen on the wire.</param>
		/// <returns>an absolute uri or </returns>
		// Token: 0x06000AFA RID: 2810 RVA: 0x0002B708 File Offset: 0x00029908
		internal static Uri ValidateLocationHeader(string location)
		{
			Uri uri = UriUtil.CreateUri(location, UriKind.RelativeOrAbsolute);
			if (!uri.IsAbsoluteUri)
			{
				throw Error.InvalidOperation(Strings.Context_LocationHeaderExpectsAbsoluteUri);
			}
			return uri;
		}

		/// <summary>
		/// Determines the value of the Prefer header based on the response preference settings. Also modifies the request version as necessary.
		/// </summary>
		/// <param name="responsePreference">The response preference setting for the request.</param>
		/// <param name="requestVersion">The request version so far, this might be modified (raised) if necessary due to response preference being applied.</param>
		/// <returns>The value of the Prefer header to apply to the request.</returns>
		// Token: 0x06000AFB RID: 2811 RVA: 0x0002B734 File Offset: 0x00029934
		internal static string GetPreferHeaderAndRequestVersion(DataServiceResponsePreference responsePreference, ref Version requestVersion)
		{
			string text = null;
			if (responsePreference != DataServiceResponsePreference.None)
			{
				if (responsePreference == DataServiceResponsePreference.IncludeContent)
				{
					text = "return-content";
				}
				else
				{
					text = "return-no-content";
				}
				WebUtil.RaiseVersion(ref requestVersion, Util.DataServiceVersion3);
			}
			return text;
		}

		/// <summary>
		/// Raises the version specified to the new minimal version (if it's lower than the current one)
		/// </summary>
		/// <param name="version">The version to be raised.</param>
		/// <param name="minimalVersion">The minimal version needed.</param>
		// Token: 0x06000AFC RID: 2812 RVA: 0x0002B764 File Offset: 0x00029964
		internal static void RaiseVersion(ref Version version, Version minimalVersion)
		{
			if (version == null || version < minimalVersion)
			{
				version = minimalVersion;
			}
		}

		/// <summary>
		/// Checks if the given type is DataServiceCollection&lt;&gt; type.
		/// </summary>
		/// <param name="t">Type to be checked.</param>
		/// <returns>true if the provided type is DataServiceCollection&lt;&gt; or false otherwise.</returns>
		// Token: 0x06000AFD RID: 2813 RVA: 0x0002B77D File Offset: 0x0002997D
		internal static bool IsDataServiceCollectionType(Type t)
		{
			return WebUtil.DataServiceCollectionAvailable && t == WebUtil.GetDataServiceCollectionOfTType();
		}

		/// <summary>
		/// Creates an instance of DataServiceCollection&lt;&gt; class using provided types.
		/// </summary>
		/// <param name="typeArguments">Types to be used for creating DataServiceCollection&lt;&gt; object.</param>
		/// <returns>
		/// Instance of DataServiceCollection&lt;&gt; class created using provided types or null if DataServiceCollection&lt;&gt;
		/// type is not avaiable.
		/// </returns>
		// Token: 0x06000AFE RID: 2814 RVA: 0x0002B793 File Offset: 0x00029993
		internal static Type GetDataServiceCollectionOfT(params Type[] typeArguments)
		{
			if (WebUtil.DataServiceCollectionAvailable)
			{
				return WebUtil.GetDataServiceCollectionOfTType().MakeGenericType(typeArguments);
			}
			return null;
		}

		/// <summary>
		/// Returns the default value for the given type
		/// </summary>
		/// <param name="type">type to get the default value</param>
		/// <returns>returns the default value for <paramref name="type" />.</returns>
		// Token: 0x06000AFF RID: 2815 RVA: 0x0002B7AC File Offset: 0x000299AC
		internal static object GetDefaultValue(Type type)
		{
			return WebUtil.getDefaultValueMethodInfo.MakeGenericMethod(new Type[] { type }).Invoke(null, null);
		}

		/// <summary>
		/// Returns the default value for the given type
		/// </summary>
		/// <typeparam name="T">type to get the default value</typeparam>
		/// <returns>returns the default value for <typeparamref name="T" />.</returns>
		// Token: 0x06000B00 RID: 2816 RVA: 0x0002B7D8 File Offset: 0x000299D8
		internal static T GetDefaultValue<T>()
		{
			return default(T);
		}

		/// <summary>
		/// Dispose the message if it implements IDisposable.
		/// </summary>
		/// <param name="responseMessage">IODataResponseMessage to dispose.</param>
		// Token: 0x06000B01 RID: 2817 RVA: 0x0002B7F0 File Offset: 0x000299F0
		internal static void DisposeMessage(IODataResponseMessage responseMessage)
		{
			IDisposable disposable = responseMessage as IDisposable;
			if (disposable != null)
			{
				disposable.Dispose();
			}
		}

		/// <summary>
		/// Forces loading WindowsBase assembly. If WindowsBase assembly is not present JITter will throw an exception. 
		/// This method MUST NOT be inlined otherwise we won't be able to catch the exception by JITter in the caller.
		/// </summary>
		/// <returns>typeof(DataServiceCollection&lt;&gt;)</returns>
		// Token: 0x06000B02 RID: 2818 RVA: 0x0002B80D File Offset: 0x00029A0D
		[MethodImpl(MethodImplOptions.NoInlining)]
		private static Type GetDataServiceCollectionOfTType()
		{
			return typeof(DataServiceCollection<>);
		}

		/// <summary>
		/// Default buffer size used for stream copy.
		/// </summary>
		// Token: 0x040005EF RID: 1519
		internal const int DefaultBufferSizeForStreamCopy = 65536;

		/// <summary>
		/// Whether DataServiceCollection&lt;&gt; type is available. 
		/// </summary>
		// Token: 0x040005F0 RID: 1520
		private static bool? dataServiceCollectionAvailable = null;

		/// <summary>Method info for GetDefaultValue&lt;T&gt;.</summary>
		// Token: 0x040005F1 RID: 1521
		private static MethodInfo getDefaultValueMethodInfo = (MethodInfo)typeof(WebUtil).GetMember("GetDefaultValue", BindingFlags.Static | BindingFlags.NonPublic).Single<MemberInfo>((MemberInfo m) => ((MethodInfo)m).GetGenericArguments().Count<Type>() == 1);

		/// <summary>
		/// A workaround to a problem with FxCop which does not recognize the CheckArgumentNotNull method
		/// as the one which validates the argument is not null.
		/// </summary>
		/// <remarks>This has been suggested as a workaround in msdn forums by the VS team. Note that even though this is production code
		/// the attribute has no effect on anything else.</remarks>
		// Token: 0x02000132 RID: 306
		private sealed class ValidatedNotNullAttribute : Attribute
		{
		}
	}
}
