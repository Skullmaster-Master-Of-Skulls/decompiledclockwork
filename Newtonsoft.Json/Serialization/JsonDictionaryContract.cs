using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Reflection;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Serialization
{
	/// <summary>
	/// Contract details for a <see cref="T:System.Type" /> used by the <see cref="T:Newtonsoft.Json.JsonSerializer" />.
	/// </summary>
	// Token: 0x02000081 RID: 129
	public class JsonDictionaryContract : JsonContainerContract
	{
		/// <summary>
		/// Gets or sets the dictionary key resolver.
		/// </summary>
		/// <value>The dictionary key resolver.</value>
		// Token: 0x170000FC RID: 252
		// (get) Token: 0x06000698 RID: 1688 RVA: 0x0001C202 File Offset: 0x0001A402
		// (set) Token: 0x06000699 RID: 1689 RVA: 0x0001C20A File Offset: 0x0001A40A
		public Func<string, string> DictionaryKeyResolver { get; set; }

		/// <summary>
		/// Gets the <see cref="T:System.Type" /> of the dictionary keys.
		/// </summary>
		/// <value>The <see cref="T:System.Type" /> of the dictionary keys.</value>
		// Token: 0x170000FD RID: 253
		// (get) Token: 0x0600069A RID: 1690 RVA: 0x0001C213 File Offset: 0x0001A413
		public Type DictionaryKeyType { get; }

		/// <summary>
		/// Gets the <see cref="T:System.Type" /> of the dictionary values.
		/// </summary>
		/// <value>The <see cref="T:System.Type" /> of the dictionary values.</value>
		// Token: 0x170000FE RID: 254
		// (get) Token: 0x0600069B RID: 1691 RVA: 0x0001C21B File Offset: 0x0001A41B
		public Type DictionaryValueType { get; }

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x0600069C RID: 1692 RVA: 0x0001C223 File Offset: 0x0001A423
		// (set) Token: 0x0600069D RID: 1693 RVA: 0x0001C22B File Offset: 0x0001A42B
		internal JsonContract KeyContract { get; set; }

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x0600069E RID: 1694 RVA: 0x0001C234 File Offset: 0x0001A434
		internal bool ShouldCreateWrapper { get; }

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x0600069F RID: 1695 RVA: 0x0001C23C File Offset: 0x0001A43C
		internal ObjectConstructor<object> ParameterizedCreator
		{
			get
			{
				if (this._parameterizedCreator == null)
				{
					this._parameterizedCreator = JsonTypeReflector.ReflectionDelegateFactory.CreateParameterizedConstructor(this._parameterizedConstructor);
				}
				return this._parameterizedCreator;
			}
		}

		/// <summary>
		/// Gets or sets the function used to create the object. When set this function will override <see cref="P:Newtonsoft.Json.Serialization.JsonContract.DefaultCreator" />.
		/// </summary>
		/// <value>The function used to create the object.</value>
		// Token: 0x17000102 RID: 258
		// (get) Token: 0x060006A0 RID: 1696 RVA: 0x0001C262 File Offset: 0x0001A462
		// (set) Token: 0x060006A1 RID: 1697 RVA: 0x0001C26A File Offset: 0x0001A46A
		public ObjectConstructor<object> OverrideCreator
		{
			get
			{
				return this._overrideCreator;
			}
			set
			{
				this._overrideCreator = value;
			}
		}

		/// <summary>
		/// Gets a value indicating whether the creator has a parameter with the dictionary values.
		/// </summary>
		/// <value><c>true</c> if the creator has a parameter with the dictionary values; otherwise, <c>false</c>.</value>
		// Token: 0x17000103 RID: 259
		// (get) Token: 0x060006A2 RID: 1698 RVA: 0x0001C273 File Offset: 0x0001A473
		// (set) Token: 0x060006A3 RID: 1699 RVA: 0x0001C27B File Offset: 0x0001A47B
		public bool HasParameterizedCreator { get; set; }

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x060006A4 RID: 1700 RVA: 0x0001C284 File Offset: 0x0001A484
		internal bool HasParameterizedCreatorInternal
		{
			get
			{
				return this.HasParameterizedCreator || this._parameterizedCreator != null || this._parameterizedConstructor != null;
			}
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Newtonsoft.Json.Serialization.JsonDictionaryContract" /> class.
		/// </summary>
		/// <param name="underlyingType">The underlying type for the contract.</param>
		// Token: 0x060006A5 RID: 1701 RVA: 0x0001C2A4 File Offset: 0x0001A4A4
		public JsonDictionaryContract(Type underlyingType)
			: base(underlyingType)
		{
			this.ContractType = JsonContractType.Dictionary;
			Type type;
			Type type2;
			if (ReflectionUtils.ImplementsGenericDefinition(underlyingType, typeof(IDictionary<, >), out this._genericCollectionDefinitionType))
			{
				type = this._genericCollectionDefinitionType.GetGenericArguments()[0];
				type2 = this._genericCollectionDefinitionType.GetGenericArguments()[1];
				if (ReflectionUtils.IsGenericDefinition(base.UnderlyingType, typeof(IDictionary<, >)))
				{
					base.CreatedType = typeof(Dictionary<, >).MakeGenericType(new Type[] { type, type2 });
				}
				this.IsReadOnlyOrFixedSize = ReflectionUtils.InheritsGenericDefinition(underlyingType, typeof(ReadOnlyDictionary<, >));
			}
			else if (ReflectionUtils.ImplementsGenericDefinition(underlyingType, typeof(IReadOnlyDictionary<, >), out this._genericCollectionDefinitionType))
			{
				type = this._genericCollectionDefinitionType.GetGenericArguments()[0];
				type2 = this._genericCollectionDefinitionType.GetGenericArguments()[1];
				if (ReflectionUtils.IsGenericDefinition(base.UnderlyingType, typeof(IReadOnlyDictionary<, >)))
				{
					base.CreatedType = typeof(ReadOnlyDictionary<, >).MakeGenericType(new Type[] { type, type2 });
				}
				this.IsReadOnlyOrFixedSize = true;
			}
			else
			{
				ReflectionUtils.GetDictionaryKeyValueTypes(base.UnderlyingType, out type, out type2);
				if (base.UnderlyingType == typeof(IDictionary))
				{
					base.CreatedType = typeof(Dictionary<object, object>);
				}
			}
			if (type != null && type2 != null)
			{
				this._parameterizedConstructor = CollectionUtils.ResolveEnumerableCollectionConstructor(base.CreatedType, typeof(KeyValuePair<, >).MakeGenericType(new Type[] { type, type2 }), typeof(IDictionary<, >).MakeGenericType(new Type[] { type, type2 }));
				if (!this.HasParameterizedCreatorInternal && underlyingType.Name == "FSharpMap`2")
				{
					FSharpUtils.EnsureInitialized(underlyingType.Assembly());
					this._parameterizedCreator = FSharpUtils.CreateMap(type, type2);
				}
			}
			this.ShouldCreateWrapper = !typeof(IDictionary).IsAssignableFrom(base.CreatedType);
			this.DictionaryKeyType = type;
			this.DictionaryValueType = type2;
			Type type3;
			ObjectConstructor<object> objectConstructor;
			if (ImmutableCollectionsUtils.TryBuildImmutableForDictionaryContract(underlyingType, this.DictionaryKeyType, this.DictionaryValueType, out type3, out objectConstructor))
			{
				base.CreatedType = type3;
				this._parameterizedCreator = objectConstructor;
				this.IsReadOnlyOrFixedSize = true;
			}
		}

		// Token: 0x060006A6 RID: 1702 RVA: 0x0001C4E0 File Offset: 0x0001A6E0
		internal IWrappedDictionary CreateWrapper(object dictionary)
		{
			if (this._genericWrapperCreator == null)
			{
				this._genericWrapperType = typeof(DictionaryWrapper<, >).MakeGenericType(new Type[] { this.DictionaryKeyType, this.DictionaryValueType });
				ConstructorInfo constructor = this._genericWrapperType.GetConstructor(new Type[] { this._genericCollectionDefinitionType });
				this._genericWrapperCreator = JsonTypeReflector.ReflectionDelegateFactory.CreateParameterizedConstructor(constructor);
			}
			return (IWrappedDictionary)this._genericWrapperCreator(new object[] { dictionary });
		}

		// Token: 0x060006A7 RID: 1703 RVA: 0x0001C568 File Offset: 0x0001A768
		internal IDictionary CreateTemporaryDictionary()
		{
			if (this._genericTemporaryDictionaryCreator == null)
			{
				Type type = typeof(Dictionary<, >).MakeGenericType(new Type[]
				{
					this.DictionaryKeyType ?? typeof(object),
					this.DictionaryValueType ?? typeof(object)
				});
				this._genericTemporaryDictionaryCreator = JsonTypeReflector.ReflectionDelegateFactory.CreateDefaultConstructor<object>(type);
			}
			return (IDictionary)this._genericTemporaryDictionaryCreator();
		}

		// Token: 0x04000258 RID: 600
		private readonly Type _genericCollectionDefinitionType;

		// Token: 0x04000259 RID: 601
		private Type _genericWrapperType;

		// Token: 0x0400025A RID: 602
		private ObjectConstructor<object> _genericWrapperCreator;

		// Token: 0x0400025B RID: 603
		private Func<object> _genericTemporaryDictionaryCreator;

		// Token: 0x0400025D RID: 605
		private readonly ConstructorInfo _parameterizedConstructor;

		// Token: 0x0400025E RID: 606
		private ObjectConstructor<object> _overrideCreator;

		// Token: 0x0400025F RID: 607
		private ObjectConstructor<object> _parameterizedCreator;
	}
}
