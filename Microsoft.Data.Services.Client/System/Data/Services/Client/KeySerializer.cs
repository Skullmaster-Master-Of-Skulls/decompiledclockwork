using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace System.Data.Services.Client
{
	/// <summary>
	/// Component for serializing entity key values for building identities, edit links, etc.
	/// </summary>
	// Token: 0x02000012 RID: 18
	internal abstract class KeySerializer
	{
		/// <summary>
		/// Creates a new key serializer.
		/// </summary>
		/// <param name="urlConvention">The url convention to use.</param>
		/// <returns>
		/// A new key serializer.
		/// </returns>
		// Token: 0x06000067 RID: 103 RVA: 0x000037EC File Offset: 0x000019EC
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
		// Token: 0x06000068 RID: 104
		internal abstract void AppendKeyExpression<TProperty>(StringBuilder builder, ICollection<TProperty> keyProperties, Func<TProperty, string> getPropertyName, Func<TProperty, object> getPropertyValue);

		/// <summary>
		/// Gets the value of the key property and serializes it to a string.
		/// </summary>
		/// <typeparam name="TProperty">The type used to represent properties.</typeparam>
		/// <param name="getPropertyValue">The callback to get the value for a property.</param>
		/// <param name="property">The key property.</param>
		/// <param name="literalFormatter">The literal formatter to use.</param>
		/// <returns>The serialized key property value.</returns>
		// Token: 0x06000069 RID: 105 RVA: 0x00003804 File Offset: 0x00001A04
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
		// Token: 0x0600006A RID: 106 RVA: 0x00003824 File Offset: 0x00001A24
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
		// Token: 0x04000016 RID: 22
		private static readonly KeySerializer.DefaultKeySerializer DefaultInstance = new KeySerializer.DefaultKeySerializer();

		/// <summary>Singleton instance of the segment-based serializer.</summary>
		// Token: 0x04000017 RID: 23
		private static readonly KeySerializer.SegmentKeySerializer SegmentInstance = new KeySerializer.SegmentKeySerializer();

		/// <summary>
		/// Default implementation of the key serializer which uses parentheses (e.g. Customers(1)).
		/// </summary>
		// Token: 0x02000013 RID: 19
		private sealed class DefaultKeySerializer : KeySerializer
		{
			/// <summary>
			/// Appends the key expression for an entity to the given <see cref="T:System.Text.StringBuilder" />
			/// </summary>
			/// <param name="builder">The builder to append onto.</param>
			/// <typeparam name="TProperty">The type used to represent properties.</typeparam>
			/// <param name="keyProperties">The key properties.</param>
			/// <param name="getPropertyName">The callback to get each property's name.</param>
			/// <param name="getPropertyValue">The callback to get each property's value.</param>
			// Token: 0x0600006D RID: 109 RVA: 0x000038E6 File Offset: 0x00001AE6
			internal override void AppendKeyExpression<TProperty>(StringBuilder builder, ICollection<TProperty> keyProperties, Func<TProperty, string> getPropertyName, Func<TProperty, object> getPropertyValue)
			{
				KeySerializer.AppendKeyWithParentheses<TProperty>(builder, keyProperties, getPropertyName, getPropertyValue);
			}
		}

		/// <summary>
		/// Implementation of the key serializer which uses segments (e.g. Customers/1).
		/// </summary>
		// Token: 0x02000014 RID: 20
		private sealed class SegmentKeySerializer : KeySerializer
		{
			/// <summary>
			/// Creates a new instance of <see cref="T:System.Data.Services.Client.KeySerializer.SegmentKeySerializer" />.
			/// </summary>
			// Token: 0x0600006F RID: 111 RVA: 0x000038FA File Offset: 0x00001AFA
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
			// Token: 0x06000070 RID: 112 RVA: 0x00003902 File Offset: 0x00001B02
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
			// Token: 0x06000071 RID: 113 RVA: 0x00003921 File Offset: 0x00001B21
			private static void AppendKeyWithSegments<TProperty>(StringBuilder builder, ICollection<TProperty> keyProperties, Func<TProperty, object> getPropertyValue)
			{
				builder.Append('/');
				builder.Append(KeySerializer.GetKeyValueAsString<TProperty>(getPropertyValue, keyProperties.Single<TProperty>(), LiteralFormatter.ForKeys(true)));
			}
		}
	}
}
