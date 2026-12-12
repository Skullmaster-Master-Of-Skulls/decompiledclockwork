using System;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Evaluation;
using Microsoft.Data.OData.Metadata;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// The context object to answer basic questions regarding the type of the entry or feed.
	/// </summary>
	// Token: 0x02000117 RID: 279
	internal class ODataFeedAndEntryTypeContext : IODataFeedAndEntryTypeContext
	{
		/// <summary>
		/// Constructs an instance of <see cref="T:Microsoft.Data.OData.ODataFeedAndEntryTypeContext" />.
		/// </summary>
		/// <param name="throwIfMissingTypeInfo">If true, throw if any of the set or type name cannot be determined; if false, return null when any of the set or type name cannot determined.</param>
		// Token: 0x0600077B RID: 1915 RVA: 0x000198D8 File Offset: 0x00017AD8
		private ODataFeedAndEntryTypeContext(bool throwIfMissingTypeInfo)
		{
			this.throwIfMissingTypeInfo = throwIfMissingTypeInfo;
		}

		/// <summary>
		/// The entity set name of the feed or entry.
		/// </summary>
		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x0600077C RID: 1916 RVA: 0x000198E7 File Offset: 0x00017AE7
		public virtual string EntitySetName
		{
			get
			{
				return this.ValidateAndReturn<string>(null);
			}
		}

		/// <summary>
		/// The element type name of the entity set of the feed or entry.
		/// </summary>
		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x0600077D RID: 1917 RVA: 0x000198F0 File Offset: 0x00017AF0
		public virtual string EntitySetElementTypeName
		{
			get
			{
				return this.ValidateAndReturn<string>(null);
			}
		}

		/// <summary>
		/// The expected entity type name of the entry.
		/// For example, in the request URI 'http://example.com/Service.svc/People/Namespace.VIP_Person', the expected entity type is Namespace.VIP_Person.
		/// (The entity set element type name in this example may be Person, and the actual entity type of a particular entity might be a type more derived than VIP_Person)
		/// </summary>
		// Token: 0x170001DA RID: 474
		// (get) Token: 0x0600077E RID: 1918 RVA: 0x000198F9 File Offset: 0x00017AF9
		public virtual string ExpectedEntityTypeName
		{
			get
			{
				return null;
			}
		}

		/// <summary>
		/// true if the entry is an MLE, false otherwise.
		/// </summary>
		// Token: 0x170001DB RID: 475
		// (get) Token: 0x0600077F RID: 1919 RVA: 0x000198FC File Offset: 0x00017AFC
		public virtual bool IsMediaLinkEntry
		{
			get
			{
				return false;
			}
		}

		/// <summary>
		/// The Url convention to use for the entity set.
		/// </summary>
		// Token: 0x170001DC RID: 476
		// (get) Token: 0x06000780 RID: 1920 RVA: 0x000198FF File Offset: 0x00017AFF
		public virtual UrlConvention UrlConvention
		{
			get
			{
				return ODataFeedAndEntryTypeContext.DefaultUrlConvention;
			}
		}

		/// <summary>
		/// Creates an instance of <see cref="T:Microsoft.Data.OData.ODataFeedAndEntryTypeContext" />.
		/// </summary>
		/// <param name="serializationInfo">The serialization info from the feed or entry instance.</param>
		/// <param name="entitySet">The entity set of the feed or entry.</param>
		/// <param name="entitySetElementType">The element type of the entity set.</param>
		/// <param name="expectedEntityType">The expected entity type of the feed or entry.</param>
		/// <param name="model">The Edm model instance to use.</param>
		/// <param name="throwIfMissingTypeInfo">If true, throw if any of the set or type name cannot be determined; if false, return null when any of the set or type name cannot determined.</param>
		/// <returns>A new instance of <see cref="T:Microsoft.Data.OData.ODataFeedAndEntryTypeContext" />.</returns>
		// Token: 0x06000781 RID: 1921 RVA: 0x00019906 File Offset: 0x00017B06
		internal static ODataFeedAndEntryTypeContext Create(ODataFeedAndEntrySerializationInfo serializationInfo, IEdmEntitySet entitySet, IEdmEntityType entitySetElementType, IEdmEntityType expectedEntityType, IEdmModel model, bool throwIfMissingTypeInfo)
		{
			if (serializationInfo != null)
			{
				return new ODataFeedAndEntryTypeContext.ODataFeedAndEntryTypeContextWithoutModel(serializationInfo);
			}
			if (entitySet != null && model.IsUserModel())
			{
				return new ODataFeedAndEntryTypeContext.ODataFeedAndEntryTypeContextWithModel(entitySet, entitySetElementType, expectedEntityType, model);
			}
			return new ODataFeedAndEntryTypeContext(throwIfMissingTypeInfo);
		}

		/// <summary>
		/// Validate and return the given value.
		/// </summary>
		/// <typeparam name="T">The type of the value to validate.</typeparam>
		/// <param name="value">The value to validate.</param>
		/// <returns>The return value.</returns>
		// Token: 0x06000782 RID: 1922 RVA: 0x00019930 File Offset: 0x00017B30
		private T ValidateAndReturn<T>(T value) where T : class
		{
			if (this.throwIfMissingTypeInfo && value == null)
			{
				throw new ODataException(Strings.ODataFeedAndEntryTypeContext_MetadataOrSerializationInfoMissing);
			}
			return value;
		}

		/// <summary>
		/// Default Url convention.
		/// </summary>
		// Token: 0x040002CE RID: 718
		private static readonly UrlConvention DefaultUrlConvention = UrlConvention.CreateWithExplicitValue(false);

		/// <summary>
		/// If true, throw if any of the set or type name cannot be determined; if false, return null when any of the set or type name cannot determined.
		/// </summary>
		// Token: 0x040002CF RID: 719
		private readonly bool throwIfMissingTypeInfo;

		/// <summary>
		/// The context object to answer basic questions regarding the type of the entry or feed based on the serialization info.
		/// </summary>
		// Token: 0x02000118 RID: 280
		private sealed class ODataFeedAndEntryTypeContextWithoutModel : ODataFeedAndEntryTypeContext
		{
			/// <summary>
			/// Constructs an instance of <see cref="T:Microsoft.Data.OData.ODataFeedAndEntryTypeContext" />.
			/// </summary>
			/// <param name="serializationInfo">The serialization info from the feed or entry instance.</param>
			// Token: 0x06000784 RID: 1924 RVA: 0x0001995B File Offset: 0x00017B5B
			internal ODataFeedAndEntryTypeContextWithoutModel(ODataFeedAndEntrySerializationInfo serializationInfo)
				: base(false)
			{
				this.serializationInfo = serializationInfo;
			}

			/// <summary>
			/// The entity set name of the feed or entry.
			/// </summary>
			// Token: 0x170001DD RID: 477
			// (get) Token: 0x06000785 RID: 1925 RVA: 0x0001996B File Offset: 0x00017B6B
			public override string EntitySetName
			{
				get
				{
					return this.serializationInfo.EntitySetName;
				}
			}

			/// <summary>
			/// The element type name of the entity set of the feed or entry.
			/// </summary>
			// Token: 0x170001DE RID: 478
			// (get) Token: 0x06000786 RID: 1926 RVA: 0x00019978 File Offset: 0x00017B78
			public override string EntitySetElementTypeName
			{
				get
				{
					return this.serializationInfo.EntitySetElementTypeName;
				}
			}

			/// <summary>
			/// The expected entity type name of the entry.
			/// For example, in the request URI 'http://example.com/Service.svc/People/Namespace.VIP_Person', the expected entity type is Namespace.VIP_Person.
			/// (The entity set element type name in this example may be Person, and the actual entity type of a particular entity might be a type more derived than VIP_Person)
			/// </summary>
			// Token: 0x170001DF RID: 479
			// (get) Token: 0x06000787 RID: 1927 RVA: 0x00019985 File Offset: 0x00017B85
			public override string ExpectedEntityTypeName
			{
				get
				{
					return this.serializationInfo.ExpectedTypeName;
				}
			}

			/// <summary>
			/// true if the entry is an MLE, false otherwise.
			/// </summary>
			// Token: 0x170001E0 RID: 480
			// (get) Token: 0x06000788 RID: 1928 RVA: 0x00019992 File Offset: 0x00017B92
			public override bool IsMediaLinkEntry
			{
				get
				{
					return false;
				}
			}

			/// <summary>
			/// The Url convention to use for the entity set.
			/// </summary>
			// Token: 0x170001E1 RID: 481
			// (get) Token: 0x06000789 RID: 1929 RVA: 0x00019995 File Offset: 0x00017B95
			public override UrlConvention UrlConvention
			{
				get
				{
					return ODataFeedAndEntryTypeContext.DefaultUrlConvention;
				}
			}

			/// <summary>
			/// The serialization info of the entry for writing without model.
			/// </summary>
			// Token: 0x040002D0 RID: 720
			private readonly ODataFeedAndEntrySerializationInfo serializationInfo;
		}

		/// <summary>
		/// The context object to answer basic questions regarding the type of the entry or feed based on the metadata.
		/// </summary>
		// Token: 0x02000119 RID: 281
		private sealed class ODataFeedAndEntryTypeContextWithModel : ODataFeedAndEntryTypeContext
		{
			/// <summary>
			/// Constructs an instance of <see cref="T:Microsoft.Data.OData.ODataFeedAndEntryTypeContext" />.
			/// </summary>
			/// <param name="entitySet">The entity set of the feed or entry.</param>
			/// <param name="entitySetElementType">The element type of the entity set.</param>
			/// <param name="expectedEntityType">The expected entity type of the feed or entry.</param>
			/// <param name="model">The Edm model instance to use.</param>
			// Token: 0x0600078A RID: 1930 RVA: 0x00019A20 File Offset: 0x00017C20
			internal ODataFeedAndEntryTypeContextWithModel(IEdmEntitySet entitySet, IEdmEntityType entitySetElementType, IEdmEntityType expectedEntityType, IEdmModel model)
				: base(false)
			{
				this.entitySet = entitySet;
				this.entitySetElementType = entitySetElementType;
				this.expectedEntityType = expectedEntityType;
				this.model = model;
				this.lazyEntitySetName = new SimpleLazy<string>(delegate
				{
					if (!this.model.IsDefaultEntityContainer(this.entitySet.Container))
					{
						return this.entitySet.Container.FullName() + "." + this.entitySet.Name;
					}
					return this.entitySet.Name;
				});
				this.lazyIsMediaLinkEntry = new SimpleLazy<bool>(() => this.model.HasDefaultStream(this.expectedEntityType));
				this.lazyUrlConvention = new SimpleLazy<UrlConvention>(() => UrlConvention.ForEntityContainer(this.model, this.entitySet.Container));
			}

			/// <summary>
			/// The entity set name of the feed or entry.
			/// </summary>
			// Token: 0x170001E2 RID: 482
			// (get) Token: 0x0600078B RID: 1931 RVA: 0x00019AAB File Offset: 0x00017CAB
			public override string EntitySetName
			{
				get
				{
					return this.lazyEntitySetName.Value;
				}
			}

			/// <summary>
			/// The element type name of the entity set of the feed or entry.
			/// </summary>
			// Token: 0x170001E3 RID: 483
			// (get) Token: 0x0600078C RID: 1932 RVA: 0x00019AB8 File Offset: 0x00017CB8
			public override string EntitySetElementTypeName
			{
				get
				{
					return this.entitySetElementType.FullName();
				}
			}

			/// <summary>
			/// The expected entity type name of the entry.
			/// For example, in the request URI 'http://example.com/Service.svc/People/Namespace.VIP_Person', the expected entity type is Namespace.VIP_Person.
			/// (The entity set element type name in this example may be Person, and the actual entity type of a particular entity might be a type more derived than VIP_Person)
			/// </summary>
			// Token: 0x170001E4 RID: 484
			// (get) Token: 0x0600078D RID: 1933 RVA: 0x00019AC5 File Offset: 0x00017CC5
			public override string ExpectedEntityTypeName
			{
				get
				{
					return this.expectedEntityType.FullName();
				}
			}

			/// <summary>
			/// true if the entry is an MLE, false otherwise.
			/// </summary>
			// Token: 0x170001E5 RID: 485
			// (get) Token: 0x0600078E RID: 1934 RVA: 0x00019AD2 File Offset: 0x00017CD2
			public override bool IsMediaLinkEntry
			{
				get
				{
					return this.lazyIsMediaLinkEntry.Value;
				}
			}

			/// <summary>
			/// The Url convention to use for the entity set.
			/// </summary>
			// Token: 0x170001E6 RID: 486
			// (get) Token: 0x0600078F RID: 1935 RVA: 0x00019ADF File Offset: 0x00017CDF
			public override UrlConvention UrlConvention
			{
				get
				{
					return this.lazyUrlConvention.Value;
				}
			}

			/// <summary>
			/// The Edm model instance to use.
			/// </summary>
			// Token: 0x040002D1 RID: 721
			private readonly IEdmModel model;

			/// <summary>
			/// The entity set of the feed or entry.
			/// </summary>
			// Token: 0x040002D2 RID: 722
			private readonly IEdmEntitySet entitySet;

			/// <summary>
			/// The element type of the entity set of the feed or entry.
			/// </summary>
			// Token: 0x040002D3 RID: 723
			private readonly IEdmEntityType entitySetElementType;

			/// <summary>
			/// The expected entity type of the feed or entry.
			/// For example, in the request URI 'http://example.com/Service.svc/People/Namespace.VIP_Person', the expected entity type is Namespace.VIP_Person.
			/// (The entity set element type name in this example may be Person, and the actual entity type of a particular entity might be a type more derived than VIP_Person)
			/// </summary>
			// Token: 0x040002D4 RID: 724
			private readonly IEdmEntityType expectedEntityType;

			/// <summary>
			/// The entity set name of the feed or entry.
			/// </summary>
			// Token: 0x040002D5 RID: 725
			private readonly SimpleLazy<string> lazyEntitySetName;

			/// <summary>
			/// true if the entry is an media link entry or if the feed contains media link entries, false otherwise.
			/// </summary>
			// Token: 0x040002D6 RID: 726
			private readonly SimpleLazy<bool> lazyIsMediaLinkEntry;

			/// <summary>
			/// The url convention to use for the entity set.
			/// </summary>
			// Token: 0x040002D7 RID: 727
			private readonly SimpleLazy<UrlConvention> lazyUrlConvention;
		}
	}
}
