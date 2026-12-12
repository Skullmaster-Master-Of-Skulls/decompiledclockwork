using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Microsoft.Data.OData.Evaluation
{
	/// <summary>
	/// Component for serializing entity key values for building identities, edit links, etc.
	/// </summary>
	// Token: 0x02000006 RID: 6
	internal abstract class KeySerializer
	{
		/// <summary>
		/// Creates a new key serializer.
		/// </summary>
		/// <param name="urlConvention">The url convention to use.</param>
		/// <returns>
		/// A new key serializer.
		/// </returns>
		// Token: 0x06000018 RID: 24 RVA: 0x000025AD File Offset: 0x000007AD
		internal static KeySerializer Create(UrlConvention urlConvention)
		{
			if (urlConvention.GenerateKeyAsSegment)
			{
				return KeySerializer.SegmentInstance;
			}
			return KeySerializer.DefaultInstance;
		}

		/// <summary>
		/// Appends the key expression for an entity to the given <see cref="T:System.Text.StringBuilder" />
		/// </summary>
		/// <typeparam name="TProperty">The type used to represent properties.</typeparam>
		/// <param name="builder">The builder to append onto.</param>
		/// <param name="keyProperties">The key properties.</param>
		/// <param name="getPropertyName">The callback to get each property's name.</param>
		/// <param name="getPropertyValue">The callback to get each property's value.</param>
		// Token: 0x06000019 RID: 25
		internal abstract void AppendKeyExpression<TProperty>(StringBuilder builder, ICollection<TProperty> keyProperties, Func<TProperty, string> getPropertyName, Func<TProperty, object> getPropertyValue);

		/// <summary>
		/// Gets the value of the key property and serializes it to a string.
		/// </summary>
		/// <typeparam name="TProperty">The type used to represent properties.</typeparam>
		/// <param name="getPropertyValue">The callback to get the value for a property.</param>
		/// <param name="property">The key property.</param>
		/// <param name="literalFormatter">The literal formatter to use.</param>
		/// <returns>The serialized key property value.</returns>
		// Token: 0x0600001A RID: 26 RVA: 0x000025C4 File Offset: 0x000007C4
		private static string GetKeyValueAsString<TProperty>(Func<TProperty, object> getPropertyValue, TProperty property, LiteralFormatter literalFormatter)
		{
			object obj = getPropertyValue(property);
			return literalFormatter.Format(obj);
		}

		/// <summary>
		/// Appends the key using the parentheses-based syntax (e.g. Customers(1)) onto the given <see cref="T:System.Text.StringBuilder" />.
		/// </summary>
		/// <param name="builder">The builder to append onto.</param>
		/// <typeparam name="TProperty">The type used to represent properties.</typeparam>
		/// <param name="keyProperties">The key properties.</param>
		/// <param name="getPropertyName">The callback to get each property's name.</param>
		/// <param name="getPropertyValue">The callback to get each property's value.</param>
		// Token: 0x0600001B RID: 27 RVA: 0x000025E4 File Offset: 0x000007E4
		private static void AppendKeyWithParentheses<TProperty>(StringBuilder builder, ICollection<TProperty> keyProperties, Func<TProperty, string> getPropertyName, Func<TProperty, object> getPropertyValue)
		{
			LiteralFormatter literalFormatter = LiteralFormatter.ForKeys(false);
			builder.Append('(');
			bool flag = true;
			foreach (TProperty tproperty in keyProperties)
			{
				if (flag)
				{
					flag = false;
				}
				else
				{
					builder.Append(',');
				}
				if (keyProperties.Count != 1)
				{
					builder.Append(getPropertyName(tproperty));
					builder.Append('=');
				}
				string keyValueAsString = KeySerializer.GetKeyValueAsString<TProperty>(getPropertyValue, tproperty, literalFormatter);
				builder.Append(keyValueAsString);
			}
			builder.Append(')');
		}

		/// <summary>Singleton instance of the default serializer.</summary>
		// Token: 0x04000006 RID: 6
		private static readonly KeySerializer.DefaultKeySerializer DefaultInstance = new KeySerializer.DefaultKeySerializer();

		/// <summary>Singleton instance of the segment-based serializer.</summary>
		// Token: 0x04000007 RID: 7
		private static readonly KeySerializer.SegmentKeySerializer SegmentInstance = new KeySerializer.SegmentKeySerializer();

		/// <summary>
		/// Default implementation of the key serializer which uses parentheses (e.g. Customers(1)).
		/// </summary>
		// Token: 0x02000007 RID: 7
		private sealed class DefaultKeySerializer : KeySerializer
		{
			/// <summary>
			/// Creates a new instance of <see cref="T:Microsoft.Data.OData.Evaluation.KeySerializer.DefaultKeySerializer" />.
			/// </summary>
			// Token: 0x0600001E RID: 30 RVA: 0x000026A6 File Offset: 0x000008A6
			internal DefaultKeySerializer()
			{
			}

			/// <summary>
			/// Appends the key expression for an entity to the given <see cref="T:System.Text.StringBuilder" />
			/// </summary>
			/// <param name="builder">The builder to append onto.</param>
			/// <typeparam name="TProperty">The type used to represent properties.</typeparam>
			/// <param name="keyProperties">The key properties.</param>
			/// <param name="getPropertyName">The callback to get each property's name.</param>
			/// <param name="getPropertyValue">The callback to get each property's value.</param>
			// Token: 0x0600001F RID: 31 RVA: 0x000026AE File Offset: 0x000008AE
			internal override void AppendKeyExpression<TProperty>(StringBuilder builder, ICollection<TProperty> keyProperties, Func<TProperty, string> getPropertyName, Func<TProperty, object> getPropertyValue)
			{
				KeySerializer.AppendKeyWithParentheses<TProperty>(builder, keyProperties, getPropertyName, getPropertyValue);
			}
		}

		/// <summary>
		/// Implementation of the key serializer which uses segments (e.g. Customers/1).
		/// </summary>
		// Token: 0x02000008 RID: 8
		private sealed class SegmentKeySerializer : KeySerializer
		{
			/// <summary>
			/// Creates a new instance of <see cref="T:Microsoft.Data.OData.Evaluation.KeySerializer.SegmentKeySerializer" />.
			/// </summary>
			// Token: 0x06000020 RID: 32 RVA: 0x000026BA File Offset: 0x000008BA
			internal SegmentKeySerializer()
			{
			}

			/// <summary>
			/// Appends the key expression for an entity to the given <see cref="T:System.Text.StringBuilder" />
			/// </summary>
			/// <param name="builder">The builder to append onto.</param>
			/// <typeparam name="TProperty">The type used to represent properties.</typeparam>
			/// <param name="keyProperties">The key properties.</param>
			/// <param name="getPropertyName">The callback to get each property's name.</param>
			/// <param name="getPropertyValue">The callback to get each property's value.</param>
			// Token: 0x06000021 RID: 33 RVA: 0x000026C2 File Offset: 0x000008C2
			internal override void AppendKeyExpression<TProperty>(StringBuilder builder, ICollection<TProperty> keyProperties, Func<TProperty, string> getPropertyName, Func<TProperty, object> getPropertyValue)
			{
				if (keyProperties.Count > 1)
				{
					KeySerializer.AppendKeyWithParentheses<TProperty>(builder, keyProperties, getPropertyName, getPropertyValue);
					return;
				}
				KeySerializer.SegmentKeySerializer.AppendKeyWithSegments<TProperty>(builder, keyProperties, getPropertyValue);
			}

			/// <summary>
			/// Appends the key for the current resource using segment-based syntax (e.g. Customers/1) onto the given <see cref="T:System.Text.StringBuilder" />.
			/// </summary>
			/// <param name="builder">The builder to append onto.</param>
			/// <typeparam name="TProperty">The type used to represent properties.</typeparam>
			/// <param name="keyProperties">The key properties.</param>
			/// <param name="getPropertyValue">The callback to get each property's value.</param>
			// Token: 0x06000022 RID: 34 RVA: 0x000026E1 File Offset: 0x000008E1
			private static void AppendKeyWithSegments<TProperty>(StringBuilder builder, ICollection<TProperty> keyProperties, Func<TProperty, object> getPropertyValue)
			{
				builder.Append('/');
				builder.Append(KeySerializer.GetKeyValueAsString<TProperty>(getPropertyValue, keyProperties.Single<TProperty>(), LiteralFormatter.ForKeys(true)));
			}
		}
	}
}
