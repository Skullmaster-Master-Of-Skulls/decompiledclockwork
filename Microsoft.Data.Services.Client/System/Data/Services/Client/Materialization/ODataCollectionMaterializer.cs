using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.Services.Client.Metadata;
using Microsoft.Data.Edm;
using Microsoft.Data.OData;

namespace System.Data.Services.Client.Materialization
{
	/// <summary>
	/// Used to materialize a collection of primitive or complex values from an <see cref="T:System.Data.Services.Client.Materialization.ODataCollectionMaterializer" />.
	/// </summary>
	// Token: 0x0200006B RID: 107
	internal sealed class ODataCollectionMaterializer : ODataMessageReaderMaterializer
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:System.Data.Services.Client.Materialization.ODataCollectionMaterializer" /> class.
		/// </summary>
		/// <param name="reader">The reader.</param>
		/// <param name="materializerContext">The materializer context.</param>
		/// <param name="expectedType">The expected type.</param>
		/// <param name="singleResult">The single result.</param>
		// Token: 0x060003A3 RID: 931 RVA: 0x0000FF10 File Offset: 0x0000E110
		public ODataCollectionMaterializer(ODataMessageReader reader, IODataMaterializerContext materializerContext, Type expectedType, bool? singleResult)
			: base(reader, materializerContext, expectedType, singleResult)
		{
		}

		/// <summary>
		/// Current value being materialized; possibly null.
		/// </summary>
		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x060003A4 RID: 932 RVA: 0x0000FF1D File Offset: 0x0000E11D
		internal override object CurrentValue
		{
			get
			{
				return this.currentValue;
			}
		}

		/// <summary>
		/// Reads a value from the message reader.
		/// </summary>
		/// <param name="expectedClientType">The expected client type being materialized into.</param>
		/// <param name="expectedReaderType">The expected type for the underlying reader.</param>
		// Token: 0x060003A5 RID: 933 RVA: 0x0000FF28 File Offset: 0x0000E128
		protected override void ReadWithExpectedType(IEdmTypeReference expectedClientType, IEdmTypeReference expectedReaderType)
		{
			if (!expectedClientType.IsCollection())
			{
				throw new DataServiceClientException(Strings.AtomMaterializer_TypeShouldBeCollectionError(expectedClientType.FullName()));
			}
			Type type = Nullable.GetUnderlyingType(base.ExpectedType) ?? base.ExpectedType;
			WebUtil.IsCLRTypeCollection(type, base.MaterializerContext.Model);
			Type type2 = type;
			Type type3 = ClientTypeUtil.GetImplementationType(type, typeof(ICollection<>));
			if (type3 != null)
			{
				type2 = type3.GetGenericArguments()[0];
			}
			else
			{
				type3 = typeof(ICollection<>).MakeGenericType(new Type[] { type2 });
			}
			Type backingTypeForCollectionProperty = WebUtil.GetBackingTypeForCollectionProperty(type3, type2);
			object obj = base.CollectionValueMaterializationPolicy.CreateCollectionInstance((IEdmCollectionTypeReference)expectedClientType, backingTypeForCollectionProperty);
			ODataCollectionReader odataCollectionReader = this.messageReader.CreateODataCollectionReader();
			ODataCollectionMaterializer.NonEntityItemsEnumerable nonEntityItemsEnumerable = new ODataCollectionMaterializer.NonEntityItemsEnumerable(odataCollectionReader);
			base.CollectionValueMaterializationPolicy.ApplyCollectionDataValues(nonEntityItemsEnumerable, null, obj, type2, ClientTypeUtil.GetAddToCollectionDelegate(type3));
			this.currentValue = obj;
		}

		/// <summary>Current value being materialized; possibly null.</summary>
		// Token: 0x040002AE RID: 686
		private object currentValue;

		/// <summary>
		/// Class that wraps the collection reader to get values from the collection reader
		/// </summary>
		// Token: 0x0200006C RID: 108
		private class NonEntityItemsEnumerable : IEnumerable, IEnumerator
		{
			/// <summary>
			/// Initializes a new instance of the <see cref="T:System.Data.Services.Client.Materialization.ODataCollectionMaterializer.NonEntityItemsEnumerable" /> class.
			/// </summary>
			/// <param name="collectionReader">The collection reader.</param>
			// Token: 0x060003A6 RID: 934 RVA: 0x0001000D File Offset: 0x0000E20D
			internal NonEntityItemsEnumerable(ODataCollectionReader collectionReader)
			{
				this.collectionReader = collectionReader;
			}

			/// <summary>
			/// Gets the current element in the collection.
			/// </summary>
			/// <returns>The current element in the collection.</returns>
			/// <exception cref="T:System.InvalidOperationException">The enumerator is positioned before the first element of the collection or after the last element.-or- The collection was modified after the enumerator was created.</exception>
			// Token: 0x170000F1 RID: 241
			// (get) Token: 0x060003A7 RID: 935 RVA: 0x0001001C File Offset: 0x0000E21C
			public object Current
			{
				get
				{
					return this.collectionReader.Item;
				}
			}

			/// <summary>
			/// Returns an enumerator that iterates through a collection.
			/// </summary>
			/// <returns>
			/// An <see cref="T:System.Collections.IEnumerator" /> object that can be used to iterate through the collection.
			/// </returns>
			// Token: 0x060003A8 RID: 936 RVA: 0x00010029 File Offset: 0x0000E229
			public IEnumerator GetEnumerator()
			{
				return this;
			}

			/// <summary>
			/// Advances the enumerator to the next element of the collection.
			/// </summary>
			/// <returns>
			/// true if the enumerator was successfully advanced to the next element; false if the enumerator has passed the end of the collection.
			/// </returns>
			/// <exception cref="T:System.InvalidOperationException">The collection was modified after the enumerator was created. </exception>
			// Token: 0x060003A9 RID: 937 RVA: 0x0001002C File Offset: 0x0000E22C
			public bool MoveNext()
			{
				bool flag;
				for (flag = this.collectionReader.Read(); flag && this.collectionReader.State != ODataCollectionReaderState.Value; flag = this.collectionReader.Read())
				{
				}
				return flag;
			}

			/// <summary>
			/// Sets the enumerator to its initial position, which is before the first element in the collection.
			/// </summary>
			/// <exception cref="T:System.InvalidOperationException">The collection was modified after the enumerator was created. </exception>
			// Token: 0x060003AA RID: 938 RVA: 0x00010065 File Offset: 0x0000E265
			public void Reset()
			{
				throw new InvalidOperationException(Strings.AtomMaterializer_ResetAfterEnumeratorCreationError);
			}

			/// <summary>
			/// Collection Reader
			/// </summary>
			// Token: 0x040002AF RID: 687
			private readonly ODataCollectionReader collectionReader;
		}
	}
}
