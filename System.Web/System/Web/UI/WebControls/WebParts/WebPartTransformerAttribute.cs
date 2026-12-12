using System;
using System.Collections;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Identifies the types of connection points that a transformer supports. </summary>
	// Token: 0x020005AE RID: 1454
	[AttributeUsage(AttributeTargets.Class)]
	public sealed class WebPartTransformerAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartTransformerAttribute" /> class. </summary>
		/// <param name="consumerType">The <see cref="T:System.Type" /> of the interface supported by the consumer connection point.</param>
		/// <param name="providerType">The <see cref="T:System.Type" /> of the interface supported by the provider connection point.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="consumerType" /> or <paramref name="providerType" /> is not specified.</exception>
		/// <exception cref="T:System.InvalidOperationException">
		///         <paramref name="consumerType" /> equals <paramref name="providerType" />.</exception>
		// Token: 0x06004995 RID: 18837 RVA: 0x000F486C File Offset: 0x000F2A6C
		public WebPartTransformerAttribute(Type consumerType, Type providerType)
		{
			if (consumerType == null)
			{
				throw new ArgumentNullException("consumerType");
			}
			if (providerType == null)
			{
				throw new ArgumentNullException("providerType");
			}
			this._consumerType = consumerType;
			this._providerType = providerType;
		}

		/// <summary>Gets the <see cref="T:System.Type" /> of the interface supported by the consumer connection point.</summary>
		/// <returns>The <see cref="T:System.Type" /> of the interface supported by the consumer connection point.</returns>
		// Token: 0x1700159C RID: 5532
		// (get) Token: 0x06004996 RID: 18838 RVA: 0x000F48AA File Offset: 0x000F2AAA
		public Type ConsumerType
		{
			get
			{
				return this._consumerType;
			}
		}

		/// <summary>Gets the <see cref="T:System.Type" /> of the interface supported by the provider connection point.</summary>
		/// <returns>The <see cref="T:System.Type" /> of the interface supported by the provider connection point.</returns>
		// Token: 0x1700159D RID: 5533
		// (get) Token: 0x06004997 RID: 18839 RVA: 0x000F48B2 File Offset: 0x000F2AB2
		public Type ProviderType
		{
			get
			{
				return this._providerType;
			}
		}

		/// <summary>Returns the consumer type a transformer can accept on a connection point.</summary>
		/// <param name="transformerType">The type of transformer.</param>
		/// <returns>The <see cref="T:System.Type" /> of the consumer connection point.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="transformerType" /> is not specified.</exception>
		/// <exception cref="T:System.InvalidOperationException">
		///         <paramref name="transformerType" /> is not an object derived from the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartTransformer" /> class.</exception>
		// Token: 0x06004998 RID: 18840 RVA: 0x000F48BA File Offset: 0x000F2ABA
		public static Type GetConsumerType(Type transformerType)
		{
			return WebPartTransformerAttribute.GetTransformerTypes(transformerType)[0];
		}

		/// <summary>Returns the provider type a transformer can accept on a connection point.</summary>
		/// <param name="transformerType">The type of transformer.</param>
		/// <returns>The <see cref="T:System.Type" /> of the provider connection point.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="transformerType" /> is not specified.</exception>
		/// <exception cref="T:System.InvalidOperationException">
		///         <paramref name="transformerType" /> is not an object derived from the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartTransformer" /> class.</exception>
		// Token: 0x06004999 RID: 18841 RVA: 0x000F48C4 File Offset: 0x000F2AC4
		public static Type GetProviderType(Type transformerType)
		{
			return WebPartTransformerAttribute.GetTransformerTypes(transformerType)[1];
		}

		// Token: 0x0600499A RID: 18842 RVA: 0x000F48D0 File Offset: 0x000F2AD0
		private static Type[] GetTransformerTypes(Type transformerType)
		{
			if (transformerType == null)
			{
				throw new ArgumentNullException("transformerType");
			}
			if (!transformerType.IsSubclassOf(typeof(WebPartTransformer)))
			{
				throw new InvalidOperationException(SR.GetString("WebPartTransformerAttribute_NotTransformer", new object[] { transformerType.FullName }));
			}
			Type[] array = (Type[])WebPartTransformerAttribute.transformerCache[transformerType];
			if (array == null)
			{
				array = WebPartTransformerAttribute.GetTransformerTypesFromAttribute(transformerType);
				WebPartTransformerAttribute.transformerCache[transformerType] = array;
			}
			return array;
		}

		// Token: 0x0600499B RID: 18843 RVA: 0x000F494C File Offset: 0x000F2B4C
		private static Type[] GetTransformerTypesFromAttribute(Type transformerType)
		{
			Type[] array = new Type[2];
			object[] customAttributes = transformerType.GetCustomAttributes(typeof(WebPartTransformerAttribute), true);
			if (customAttributes.Length != 1)
			{
				throw new InvalidOperationException(SR.GetString("WebPartTransformerAttribute_Missing", new object[] { transformerType.FullName }));
			}
			WebPartTransformerAttribute webPartTransformerAttribute = (WebPartTransformerAttribute)customAttributes[0];
			if (webPartTransformerAttribute.ConsumerType == webPartTransformerAttribute.ProviderType)
			{
				throw new InvalidOperationException(SR.GetString("WebPartTransformerAttribute_SameTypes"));
			}
			array[0] = webPartTransformerAttribute.ConsumerType;
			array[1] = webPartTransformerAttribute.ProviderType;
			return array;
		}

		// Token: 0x040027AD RID: 10157
		private static readonly Hashtable transformerCache = Hashtable.Synchronized(new Hashtable());

		// Token: 0x040027AE RID: 10158
		private Type _consumerType;

		// Token: 0x040027AF RID: 10159
		private Type _providerType;
	}
}
