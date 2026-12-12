using System;
using System.Collections.Generic;
using System.Globalization;

namespace System.Web.ModelBinding
{
	// Token: 0x02000632 RID: 1586
	internal static class CollectionModelBinderUtil
	{
		// Token: 0x06004EDF RID: 20191 RVA: 0x00112374 File Offset: 0x00110574
		public static void CreateOrReplaceCollection<TElement>(ModelBindingContext bindingContext, IEnumerable<TElement> incomingElements, Func<ICollection<TElement>> creator)
		{
			ICollection<TElement> collection = bindingContext.Model as ICollection<TElement>;
			if (collection == null || collection.IsReadOnly)
			{
				collection = creator();
				bindingContext.Model = collection;
			}
			collection.Clear();
			foreach (TElement telement in incomingElements)
			{
				collection.Add(telement);
			}
		}

		// Token: 0x06004EE0 RID: 20192 RVA: 0x001123E8 File Offset: 0x001105E8
		public static void CreateOrReplaceDictionary<TKey, TValue>(ModelBindingContext bindingContext, IEnumerable<KeyValuePair<TKey, TValue>> incomingElements, Func<IDictionary<TKey, TValue>> creator)
		{
			IDictionary<TKey, TValue> dictionary = bindingContext.Model as IDictionary<TKey, TValue>;
			if (dictionary == null || dictionary.IsReadOnly)
			{
				dictionary = creator();
				bindingContext.Model = dictionary;
			}
			dictionary.Clear();
			foreach (KeyValuePair<TKey, TValue> keyValuePair in incomingElements)
			{
				if (keyValuePair.Key != null)
				{
					dictionary[keyValuePair.Key] = keyValuePair.Value;
				}
			}
		}

		// Token: 0x06004EE1 RID: 20193 RVA: 0x00112478 File Offset: 0x00110678
		public static IModelBinder GetGenericBinder(Type supportedInterfaceType, Type newInstanceType, Type openBinderType, ModelMetadata modelMetadata)
		{
			Type[] typeArgumentsForUpdatableGenericCollection = CollectionModelBinderUtil.GetTypeArgumentsForUpdatableGenericCollection(supportedInterfaceType, newInstanceType, modelMetadata);
			if (typeArgumentsForUpdatableGenericCollection == null)
			{
				return null;
			}
			return (IModelBinder)Activator.CreateInstance(openBinderType.MakeGenericType(typeArgumentsForUpdatableGenericCollection));
		}

		// Token: 0x06004EE2 RID: 20194 RVA: 0x001124A4 File Offset: 0x001106A4
		public static IEnumerable<string> GetIndexNamesFromValueProviderResult(ValueProviderResult vpResultIndex)
		{
			IEnumerable<string> enumerable = null;
			if (vpResultIndex != null)
			{
				string[] array = (string[])vpResultIndex.ConvertTo(typeof(string[]));
				if (array != null && array.Length != 0)
				{
					enumerable = array;
				}
			}
			return enumerable;
		}

		// Token: 0x06004EE3 RID: 20195 RVA: 0x001124D6 File Offset: 0x001106D6
		public static IEnumerable<string> GetZeroBasedIndexes()
		{
			int i = 0;
			for (;;)
			{
				yield return i.ToString(CultureInfo.InvariantCulture);
				int num = i;
				i = num + 1;
			}
			yield break;
		}

		// Token: 0x06004EE4 RID: 20196 RVA: 0x001124E0 File Offset: 0x001106E0
		public static Type[] GetTypeArgumentsForUpdatableGenericCollection(Type supportedInterfaceType, Type newInstanceType, ModelMetadata modelMetadata)
		{
			if (!modelMetadata.ModelType.IsGenericType || modelMetadata.ModelType.IsGenericTypeDefinition)
			{
				return null;
			}
			Type[] genericArguments = modelMetadata.ModelType.GetGenericArguments();
			if (genericArguments.Length != supportedInterfaceType.GetGenericArguments().Length)
			{
				return null;
			}
			if (!modelMetadata.IsReadOnly)
			{
				Type type = newInstanceType.MakeGenericType(genericArguments);
				if (modelMetadata.ModelType.IsAssignableFrom(type))
				{
					return genericArguments;
				}
			}
			Type type2 = supportedInterfaceType.MakeGenericType(genericArguments);
			if (!type2.IsInstanceOfType(modelMetadata.Model))
			{
				return null;
			}
			Type type3 = TypeHelpers.ExtractGenericInterface(type2, typeof(ICollection<>));
			bool flag = (bool)type3.GetProperty("IsReadOnly").GetValue(modelMetadata.Model, null);
			if (flag)
			{
				return null;
			}
			return genericArguments;
		}
	}
}
