using System;
using System.Collections;
using System.Collections.Specialized;

namespace System.Data.Services.Client
{
	/// <summary>Encapsulates the arguments of a <see cref="E:System.Collections.Specialized.INotifyCollectionChanged.CollectionChanged" /> delegate.</summary>
	// Token: 0x020000F3 RID: 243
	public sealed class EntityCollectionChangedParams
	{
		/// <summary>
		/// Construct an EntityCollectionChangedParams object.
		/// </summary>
		/// <param name="context">The DataServiceContext associated with the BindingObserver.</param>
		/// <param name="sourceEntity">The source object that references the target object through a collection navigation property.</param>
		/// <param name="propertyName">The property of the source object that references the collection that has changed.</param>
		/// <param name="sourceEntitySet">The entity set of the source object.</param>
		/// <param name="collection">The collection that has changed.</param>
		/// <param name="targetEntity">The target entity object involved in the change.</param>
		/// <param name="targetEntitySet">The entity set name of the target object.</param>
		/// <param name="action">The action that indicates how the collection was changed. The value will be Add or Remove.</param>
		// Token: 0x06000813 RID: 2067 RVA: 0x000226EC File Offset: 0x000208EC
		internal EntityCollectionChangedParams(DataServiceContext context, object sourceEntity, string propertyName, string sourceEntitySet, ICollection collection, object targetEntity, string targetEntitySet, NotifyCollectionChangedAction action)
		{
			this.context = context;
			this.sourceEntity = sourceEntity;
			this.propertyName = propertyName;
			this.sourceEntitySet = sourceEntitySet;
			this.collection = collection;
			this.targetEntity = targetEntity;
			this.targetEntitySet = targetEntitySet;
			this.action = action;
		}

		/// <summary>The <see cref="T:System.Data.Services.Client.DataServiceContext" /> associated with the <see cref="T:System.Data.Services.Client.DataServiceCollection`1" /> that has changed.</summary>
		/// <returns>The context associated with the collection that has changed</returns>
		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x06000814 RID: 2068 RVA: 0x0002273C File Offset: 0x0002093C
		public DataServiceContext Context
		{
			get
			{
				return this.context;
			}
		}

		/// <summary>The source object that references the target object in the collection by using a navigation property. </summary>
		/// <returns>The source object.</returns>
		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x06000815 RID: 2069 RVA: 0x00022744 File Offset: 0x00020944
		public object SourceEntity
		{
			get
			{
				return this.sourceEntity;
			}
		}

		/// <summary>The navigation property on the source object that references the collection that has changed.</summary>
		/// <returns>The navigation property name.</returns>
		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x06000816 RID: 2070 RVA: 0x0002274C File Offset: 0x0002094C
		public string PropertyName
		{
			get
			{
				return this.propertyName;
			}
		}

		/// <summary>The entity set of the source object.</summary>
		/// <returns>An entity set name.</returns>
		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x06000817 RID: 2071 RVA: 0x00022754 File Offset: 0x00020954
		public string SourceEntitySet
		{
			get
			{
				return this.sourceEntitySet;
			}
		}

		/// <summary>The entity object in the collection that has changed.</summary>
		/// <returns>The changed entity object in the collection.</returns>
		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x06000818 RID: 2072 RVA: 0x0002275C File Offset: 0x0002095C
		public object TargetEntity
		{
			get
			{
				return this.targetEntity;
			}
		}

		/// <summary>The entity set name of the object in the collection.</summary>
		/// <returns>An entity set name.</returns>
		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x06000819 RID: 2073 RVA: 0x00022764 File Offset: 0x00020964
		public string TargetEntitySet
		{
			get
			{
				return this.targetEntitySet;
			}
		}

		/// <summary>The <see cref="T:System.Data.Services.Client.DataServiceCollection`1" /> that has changed.</summary>
		/// <returns>A reference to the collection that has changed.</returns>
		// Token: 0x170001DA RID: 474
		// (get) Token: 0x0600081A RID: 2074 RVA: 0x0002276C File Offset: 0x0002096C
		public ICollection Collection
		{
			get
			{
				return this.collection;
			}
		}

		/// <summary>A <see cref="T:System.Collections.Specialized.NotifyCollectionChangedAction" /> value that indicates how the collection was changed. </summary>
		/// <returns>A value that indicates how the collection was changed.</returns>
		// Token: 0x170001DB RID: 475
		// (get) Token: 0x0600081B RID: 2075 RVA: 0x00022774 File Offset: 0x00020974
		public NotifyCollectionChangedAction Action
		{
			get
			{
				return this.action;
			}
		}

		/// <summary>Context associated with the BindingObserver.</summary>
		// Token: 0x040004CE RID: 1230
		private readonly DataServiceContext context;

		/// <summary>
		/// The source object that references the target object through a collection navigation property.
		/// </summary>
		// Token: 0x040004CF RID: 1231
		private readonly object sourceEntity;

		/// <summary>The property of the source object that references the collection that has changed.</summary>
		// Token: 0x040004D0 RID: 1232
		private readonly string propertyName;

		/// <summary>The entity set of the source object.</summary>
		// Token: 0x040004D1 RID: 1233
		private readonly string sourceEntitySet;

		/// <summary>The collection that has changed.</summary>
		// Token: 0x040004D2 RID: 1234
		private readonly ICollection collection;

		/// <summary>The target entity object involved in the change.</summary>
		// Token: 0x040004D3 RID: 1235
		private readonly object targetEntity;

		/// <summary>The entity set name of the target object.</summary>
		// Token: 0x040004D4 RID: 1236
		private readonly string targetEntitySet;

		/// <summary>
		/// The action that indicates how the collection was changed. The value will be Add or Remove.
		/// </summary>
		// Token: 0x040004D5 RID: 1237
		private readonly NotifyCollectionChangedAction action;
	}
}
