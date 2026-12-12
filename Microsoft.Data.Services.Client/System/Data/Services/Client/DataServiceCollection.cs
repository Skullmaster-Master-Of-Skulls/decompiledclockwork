using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data.Services.Client.Materialization;
using System.Linq;
using System.Threading;

namespace System.Data.Services.Client
{
	/// <summary>Represents a dynamic entity collection that provides notifications when items get added, removed, or when the list is refreshed.</summary>
	/// <typeparam name="T">An entity type.</typeparam>
	// Token: 0x020000F5 RID: 245
	public class DataServiceCollection<T> : ObservableCollection<T>
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Data.Services.Client.DataServiceCollection`1" /> class.</summary>
		/// <remarks>Creates a default data service collection, with auto-change tracking enabled as soon as data is loaded into it.</remarks>
		// Token: 0x0600081C RID: 2076 RVA: 0x0002277C File Offset: 0x0002097C
		public DataServiceCollection()
			: this(null, null, TrackingMode.AutoChangeTracking, null, null, null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.Services.Client.DataServiceCollection`1" /> class based on query execution.</summary>
		/// <param name="items">A <see cref="T:System.Data.Services.Client.DataServiceQuery`1" /> or LINQ query that  returns an <see cref="T:System.Collections.Generic.IEnumerable`1" /> collection of objects that are used to initialize the collection.</param>
		// Token: 0x0600081D RID: 2077 RVA: 0x0002278A File Offset: 0x0002098A
		public DataServiceCollection(IEnumerable<T> items)
			: this(null, items, TrackingMode.AutoChangeTracking, null, null, null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.Services.Client.DataServiceCollection`1" /> class based on query execution and with the specified tracking mode.</summary>
		/// <param name="items">A <see cref="T:System.Data.Services.Client.DataServiceQuery`1" /> or LINQ query that returns an <see cref="T:System.Collections.Generic.IEnumerable`1" /> collection of objects that are used to initialize the collection.</param>
		/// <param name="trackingMode">A <see cref="T:System.Data.Services.Client.TrackingMode" /> value that indicated whether or not changes made to items in the collection are automatically tracked.</param>
		// Token: 0x0600081E RID: 2078 RVA: 0x00022798 File Offset: 0x00020998
		public DataServiceCollection(IEnumerable<T> items, TrackingMode trackingMode)
			: this(null, items, trackingMode, null, null, null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.Services.Client.DataServiceCollection`1" /> class that uses the specified <see cref="T:System.Data.Services.Client.DataServiceContext" />.</summary>
		/// <param name="context">The <see cref="T:System.Data.Services.Client.DataServiceContext" /> used to track changes to objects in the collection.</param>
		// Token: 0x0600081F RID: 2079 RVA: 0x000227A6 File Offset: 0x000209A6
		public DataServiceCollection(DataServiceContext context)
			: this(context, null, TrackingMode.AutoChangeTracking, null, null, null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.Services.Client.DataServiceCollection`1" /> class with the supplied change method delegates and that uses the specified <see cref="T:System.Data.Services.Client.DataServiceContext" />.</summary>
		/// <param name="context">The <see cref="T:System.Data.Services.Client.DataServiceContext" /> used to track items in the collection.</param>
		/// <param name="entitySetName">The entity set of the objects in the collection.</param>
		/// <param name="entityChangedCallback">A delegate that encapsulates a method that is called when an entity changes.</param>
		/// <param name="collectionChangedCallback">A delegate that encapsulates a method that is called when the collection of entities changes.</param>
		// Token: 0x06000820 RID: 2080 RVA: 0x000227B4 File Offset: 0x000209B4
		public DataServiceCollection(DataServiceContext context, string entitySetName, Func<EntityChangedParams, bool> entityChangedCallback, Func<EntityCollectionChangedParams, bool> collectionChangedCallback)
			: this(context, null, TrackingMode.AutoChangeTracking, entitySetName, entityChangedCallback, collectionChangedCallback)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.Services.Client.DataServiceCollection`1" /> class based on query execution and with the supplied change method delegates.</summary>
		/// <param name="items">A <see cref="T:System.Data.Services.Client.DataServiceQuery`1" /> or LINQ query that returns an <see cref="T:System.Collections.Generic.IEnumerable`1" /> collection of objects that are used to initialize the collection.</param>
		/// <param name="trackingMode">A <see cref="T:System.Data.Services.Client.TrackingMode" /> value that indicated whether or not changes made to items in the collection are automatically tracked.</param>
		/// <param name="entitySetName">The entity set of the objects in the collection.</param>
		/// <param name="entityChangedCallback">A delegate that encapsulates a method that is called when an entity changes.</param>
		/// <param name="collectionChangedCallback">A delegate that encapsulates a method that is called when the collection of entities changes.</param>
		// Token: 0x06000821 RID: 2081 RVA: 0x000227C3 File Offset: 0x000209C3
		public DataServiceCollection(IEnumerable<T> items, TrackingMode trackingMode, string entitySetName, Func<EntityChangedParams, bool> entityChangedCallback, Func<EntityCollectionChangedParams, bool> collectionChangedCallback)
			: this(null, items, trackingMode, entitySetName, entityChangedCallback, collectionChangedCallback)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.Services.Client.DataServiceCollection`1" /> class based on query execution, with the supplied change method delegates, and that uses the supplied <see cref="T:System.Data.Services.Client.DataServiceContext" />.</summary>
		/// <param name="context">The <see cref="T:System.Data.Services.Client.DataServiceContext" /> used to track items in the collection.</param>
		/// <param name="items">A <see cref="T:System.Data.Services.Client.DataServiceQuery`1" /> or LINQ query that returns an <see cref="T:System.Collections.Generic.IEnumerable`1" /> collection of objects that are used to initialize the collection.</param>
		/// <param name="trackingMode">A <see cref="T:System.Data.Services.Client.TrackingMode" /> value that indicated whether or not changes made to items in the collection are automatically tracked.</param>
		/// <param name="entitySetName">The entity set of the objects in the collection.</param>
		/// <param name="entityChangedCallback">A delegate that encapsulates a method that is called when an entity changes.</param>
		/// <param name="collectionChangedCallback">A delegate that encapsulates a method that is called when the collection of entities changes.</param>
		// Token: 0x06000822 RID: 2082 RVA: 0x000227D4 File Offset: 0x000209D4
		public DataServiceCollection(DataServiceContext context, IEnumerable<T> items, TrackingMode trackingMode, string entitySetName, Func<EntityChangedParams, bool> entityChangedCallback, Func<EntityCollectionChangedParams, bool> collectionChangedCallback)
		{
			if (trackingMode == TrackingMode.AutoChangeTracking)
			{
				if (context == null)
				{
					if (items == null)
					{
						this.trackingOnLoad = true;
						this.entitySetName = entitySetName;
						this.entityChangedCallback = entityChangedCallback;
						this.collectionChangedCallback = collectionChangedCallback;
					}
					else
					{
						context = DataServiceCollection<T>.GetContextFromItems(items);
					}
				}
				if (!this.trackingOnLoad)
				{
					if (items != null)
					{
						DataServiceCollection<T>.ValidateIteratorParameter(items);
					}
					this.StartTracking(context, items, entitySetName, entityChangedCallback, collectionChangedCallback);
					return;
				}
			}
			else if (items != null)
			{
				this.Load(items);
			}
		}

		/// <summary>Creates new DataServiceCollection.</summary>
		/// <param name="entityMaterializer">The materializer</param>
		/// <param name="context"><see cref="T:System.Data.Services.Client.DataServiceContext" /> associated with the new collection.</param>
		/// <param name="items">Enumeration of items to initialize the new DataServiceCollection with.</param>
		/// <param name="trackingMode">The tracking mode for the new collection.</param>
		/// <param name="entitySetName">The name of the entity set the elements in the collection belong to.</param>
		/// <param name="entityChangedCallback">Delegate that gets called when an entity changes.</param>
		/// <param name="collectionChangedCallback">Delegate that gets called when an entity collection changes.</param>
		/// <remarks>This is the internal constructor called from materializer and used inside our projection queries.</remarks>
		// Token: 0x06000823 RID: 2083 RVA: 0x00022854 File Offset: 0x00020A54
		internal DataServiceCollection(object entityMaterializer, DataServiceContext context, IEnumerable<T> items, TrackingMode trackingMode, string entitySetName, Func<EntityChangedParams, bool> entityChangedCallback, Func<EntityCollectionChangedParams, bool> collectionChangedCallback)
			: this((context != null) ? context : ((ODataEntityMaterializer)entityMaterializer).EntityTrackingAdapter.Context, items, trackingMode, entitySetName, entityChangedCallback, collectionChangedCallback)
		{
			if (items != null)
			{
				((ODataEntityMaterializer)entityMaterializer).PropagateContinuation<T>(items, this);
			}
		}

		/// <summary>A completion event for the <see cref="M:System.Data.Services.Client.DataServiceCollection`1.LoadAsync(System.Linq.IQueryable{`0})" />, <see cref="M:System.Data.Services.Client.DataServiceCollection`1.LoadAsync" />
		/// and <see cref="M:System.Data.Services.Client.DataServiceCollection`1.LoadNextPartialSetAsync" /> method.</summary>
		/// <remarks>This event is raised exactly once for each call to the <see cref="M:System.Data.Services.Client.DataServiceCollection`1.LoadAsync(System.Linq.IQueryable{`0})" />,
		/// <see cref="M:System.Data.Services.Client.DataServiceCollection`1.LoadAsync" /> or <see cref="M:System.Data.Services.Client.DataServiceCollection`1.LoadNextPartialSetAsync" /> method. It is called both when the operation
		/// succeeded and/or when it failed.</remarks>
		// Token: 0x14000003 RID: 3
		// (add) Token: 0x06000824 RID: 2084 RVA: 0x0002288C File Offset: 0x00020A8C
		// (remove) Token: 0x06000825 RID: 2085 RVA: 0x000228C4 File Offset: 0x00020AC4
		public event EventHandler<LoadCompletedEventArgs> LoadCompleted;

		/// <summary>Gets a continuation object that is used to return the next set of paged results.</summary>
		/// <returns>A <see cref="T:System.Data.Services.Client.DataServiceQueryContinuation`1" /> object that contains the URI to return the next set of paged results.</returns>
		// Token: 0x170001DC RID: 476
		// (get) Token: 0x06000826 RID: 2086 RVA: 0x000228F9 File Offset: 0x00020AF9
		// (set) Token: 0x06000827 RID: 2087 RVA: 0x00022901 File Offset: 0x00020B01
		public DataServiceQueryContinuation<T> Continuation
		{
			get
			{
				return this.continuation;
			}
			set
			{
				this.continuation = value;
			}
		}

		/// <summary>Observer for the collection.</summary>
		/// <remarks>The setter would get called only for child collections in the graph.</remarks>
		// Token: 0x170001DD RID: 477
		// (get) Token: 0x06000828 RID: 2088 RVA: 0x0002290A File Offset: 0x00020B0A
		// (set) Token: 0x06000829 RID: 2089 RVA: 0x00022912 File Offset: 0x00020B12
		internal BindingObserver Observer
		{
			get
			{
				return this.observer;
			}
			set
			{
				this.observer = value;
			}
		}

		/// <summary>
		/// Whether this collection is actively tracking
		/// </summary>
		// Token: 0x170001DE RID: 478
		// (get) Token: 0x0600082A RID: 2090 RVA: 0x0002291B File Offset: 0x00020B1B
		internal bool IsTracking
		{
			get
			{
				return this.observer != null;
			}
		}

		/// <summary>Loads a collection of entity objects into the collection.Not supported by the WCF Data Services 5.0 client for Silverlight.</summary>
		/// <param name="items">Collection of entity objects to be added to the <see cref="T:System.Data.Services.Client.DataServiceCollection`1" />.</param>
		/// <remarks>
		/// When tracking is enabled, the behavior of Load would be to attach all those entities that are not already tracked by the context
		/// associated with the collection. The operation will go deep into the input entities so that all related
		/// entities are attached to the context if not already present. All entities in <paramref name="items" />
		/// will be tracked after Load is done.
		/// Load method checks for duplication. The collection will ignore any duplicated items been loaded.
		/// For large amount of items, consider DataServiceContext.LoadProperty instead.
		/// </remarks>
		// Token: 0x0600082B RID: 2091 RVA: 0x0002292C File Offset: 0x00020B2C
		public void Load(IEnumerable<T> items)
		{
			DataServiceCollection<T>.ValidateIteratorParameter(items);
			if (this.trackingOnLoad)
			{
				DataServiceContext contextFromItems = DataServiceCollection<T>.GetContextFromItems(items);
				this.trackingOnLoad = false;
				this.StartTracking(contextFromItems, items, this.entitySetName, this.entityChangedCallback, this.collectionChangedCallback);
				return;
			}
			this.StartLoading();
			try
			{
				this.InternalLoadCollection(items);
			}
			finally
			{
				this.FinishLoading();
			}
		}

		/// <summary>Asynchronously loads the collection by executing a <see cref="T:System.Data.Services.Client.DataServiceQuery`1" />.Supported only by the WCF Data Services 5.0 client for Silverlight.</summary>
		/// <param name="query">The <see cref="T:System.Data.Services.Client.DataServiceQuery`1" /> that, when executed, returns the entities to load into the collection.</param>
		/// <exception cref="T:System.ArgumentException">When query is null or not a <see cref="T:System.Data.Services.Client.DataServiceQuery`1" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">When a previous call to <see cref="M:System.Data.Services.Client.DataServiceCollection`1.LoadAsync" /> is not yet complete.</exception>
		/// <remarks>This method uses the event-based async pattern.
		/// The method returns immediately without waiting for the query to complete. Then it calls the handler of the
		/// <see cref="E:System.Data.Services.Client.DataServiceCollection`1.LoadCompleted" /> event exactly once on the UI thread. The event will be raised regradless
		/// if the query succeeded or not.
		/// This class only support one asynchronous operation in flight.</remarks>
		// Token: 0x0600082C RID: 2092 RVA: 0x000229DC File Offset: 0x00020BDC
		public void LoadAsync(IQueryable<T> query)
		{
			Util.CheckArgumentNull<IQueryable<T>>(query, "query");
			DataServiceQuery<T> dsq = query as DataServiceQuery<T>;
			if (dsq == null)
			{
				throw new ArgumentException(Strings.DataServiceCollection_LoadAsyncRequiresDataServiceQuery, "query");
			}
			if (this.ongoingAsyncOperation != null)
			{
				throw new InvalidOperationException(Strings.DataServiceCollection_MultipleLoadAsyncOperationsAtTheSameTime);
			}
			if (this.trackingOnLoad)
			{
				this.StartTracking(((DataServiceQueryProvider)dsq.Provider).Context, null, this.entitySetName, this.entityChangedCallback, this.collectionChangedCallback);
				this.trackingOnLoad = false;
			}
			this.BeginLoadAsyncOperation((AsyncCallback asyncCallback) => dsq.BeginExecute(asyncCallback, null), delegate(IAsyncResult asyncResult)
			{
				QueryOperationResponse<T> queryOperationResponse = (QueryOperationResponse<T>)dsq.EndExecute(asyncResult);
				this.Load(queryOperationResponse);
				return queryOperationResponse;
			});
		}

		/// <summary>Loads the collection asynchronously by loading the results from the request Uri.</summary>
		/// <param name="requestUri">The request uri to download results from.</param>
		/// <remarks>This method uses the event-based async pattern.
		/// The method returns immediately without waiting for the query to complete. Then it calls the handler of the
		/// <see cref="E:System.Data.Services.Client.DataServiceCollection`1.LoadCompleted" /> event exactly once on the UI thread. The event will be raised regradless
		/// if the query succeeded or not.
		/// This class only support one asynchronous operation in flight.</remarks>
		// Token: 0x0600082D RID: 2093 RVA: 0x00022AE0 File Offset: 0x00020CE0
		public void LoadAsync(Uri requestUri)
		{
			Util.CheckArgumentNull<Uri>(requestUri, "requestUri");
			if (!this.IsTracking)
			{
				throw new InvalidOperationException(Strings.DataServiceCollection_OperationForTrackedOnly);
			}
			if (this.ongoingAsyncOperation != null)
			{
				throw new InvalidOperationException(Strings.DataServiceCollection_MultipleLoadAsyncOperationsAtTheSameTime);
			}
			DataServiceContext context = this.observer.Context;
			requestUri = UriUtil.CreateUri(context.BaseUri, requestUri);
			this.BeginLoadAsyncOperation((AsyncCallback asyncCallback) => context.BeginExecute<T>(requestUri, asyncCallback, null), delegate(IAsyncResult asyncResult)
			{
				QueryOperationResponse<T> queryOperationResponse = (QueryOperationResponse<T>)context.EndExecute<T>(asyncResult);
				this.Load(queryOperationResponse);
				return queryOperationResponse;
			});
		}

		/// <summary>Asynchronously loads items into the collection, when it represents the navigation property of an entity.Supported only by the WCF Data Services 5.0 client for Silverlight.</summary>
		/// <exception cref="T:System.InvalidOperationException">When the collection does not belong to a parent entity.-or-When the parent entity is not tracked by the <see cref="T:System.Data.Services.Client.DataServiceContext" />.-or-When a previous call to <see cref="M:System.Data.Services.Client.DataServiceCollection`1.LoadAsync" /> is not yet complete.</exception>
		/// <remarks>This method loads the content of a property represented by this DataServiceCollection.
		/// If this instance is not associated with any property and entity the method will fail.
		/// This method uses the event-based async pattern.
		/// The method returns immediately without waiting for the query to complete. Then it calls the handler of the
		/// <see cref="E:System.Data.Services.Client.DataServiceCollection`1.LoadCompleted" /> event exactly once on the UI thread. The event will be raised regradless
		/// if the query succeeded or not.
		/// This class only support one asynchronous operation in flight.</remarks>
		// Token: 0x0600082E RID: 2094 RVA: 0x00022BC4 File Offset: 0x00020DC4
		public void LoadAsync()
		{
			if (!this.IsTracking)
			{
				throw new InvalidOperationException(Strings.DataServiceCollection_OperationForTrackedOnly);
			}
			object parent;
			string property;
			if (!this.observer.LookupParent<T>(this, out parent, out property))
			{
				throw new InvalidOperationException(Strings.DataServiceCollection_LoadAsyncNoParamsWithoutParentEntity);
			}
			if (this.ongoingAsyncOperation != null)
			{
				throw new InvalidOperationException(Strings.DataServiceCollection_MultipleLoadAsyncOperationsAtTheSameTime);
			}
			this.BeginLoadAsyncOperation((AsyncCallback asyncCallback) => this.observer.Context.BeginLoadProperty(parent, property, asyncCallback, null), (IAsyncResult asyncResult) => this.observer.Context.EndLoadProperty(asyncResult));
		}

		/// <summary>Loads the next page of data into the collection.Supported only by the WCF Data Services 5.0 client for Silverlight.</summary>
		/// <returns>A <see cref="T:System.Boolean" /> value that is true when the <see cref="T:System.Data.Services.Client.DataServiceCollection`1" /> has a continuation token; otherwise false.</returns>
		/// <remarks>This method is the same as <see cref="M:System.Data.Services.Client.DataServiceCollection`1.LoadAsync(System.Linq.IQueryable{`0})" /> except that it runs the query as defined
		/// by the continuation token of this collection.
		/// The method returns immediately without waiting for the query to complete. Then it calls the handler of the
		/// <see cref="E:System.Data.Services.Client.DataServiceCollection`1.LoadCompleted" /> event exactly once on the UI thread. The event will be raised regradless
		/// if the query succeeded or not. Even if the method returns false, the event will be raised (immeditaly)
		/// This class only support one asynchronous operation in flight.
		/// If this collection doesn't have a continuation token (this.Continuation == null) then this method
		/// returns false and does not issue any request.
		/// If there is a continuation token the method will return true and will start a request to load
		/// the next partial set based on that continuation token.</remarks>
		// Token: 0x0600082F RID: 2095 RVA: 0x00022C90 File Offset: 0x00020E90
		public bool LoadNextPartialSetAsync()
		{
			if (!this.IsTracking)
			{
				throw new InvalidOperationException(Strings.DataServiceCollection_OperationForTrackedOnly);
			}
			if (this.ongoingAsyncOperation != null)
			{
				throw new InvalidOperationException(Strings.DataServiceCollection_MultipleLoadAsyncOperationsAtTheSameTime);
			}
			if (this.Continuation == null)
			{
				if (this.LoadCompleted != null)
				{
					this.LoadCompleted(this, new LoadCompletedEventArgs(null, null));
				}
				return false;
			}
			this.BeginLoadAsyncOperation((AsyncCallback asyncCallback) => this.observer.Context.BeginExecute<T>(this.Continuation, asyncCallback, null), delegate(IAsyncResult asyncResult)
			{
				QueryOperationResponse<T> queryOperationResponse = (QueryOperationResponse<T>)this.observer.Context.EndExecute<T>(asyncResult);
				this.Load(queryOperationResponse);
				return queryOperationResponse;
			});
			return true;
		}

		/// <summary>Cancels any running LoadAsync operations and calls the LoadCompleted event handler after cancellation.</summary>
		// Token: 0x06000830 RID: 2096 RVA: 0x00022D07 File Offset: 0x00020F07
		public void CancelAsyncLoad()
		{
			if (this.ongoingAsyncOperation != null)
			{
				this.observer.Context.CancelRequest(this.ongoingAsyncOperation);
			}
		}

		/// <summary>Loads a single entity object into the collection.Not supported by the WCF Data Services 5.0 client for Silverlight.</summary>
		/// <param name="item">Entity object to be added.</param>
		/// <remarks>
		/// When tracking is enabled, the behavior of Load would be to attach the entity if it is not already tracked by the context
		/// associated with the collection. The operation will go deep into the input entity so that all related
		/// entities are attached to the context if not already present. The <paramref name="item" /> will be
		/// tracked after Load is done.
		/// Load method checks for duplication. The collection will ignore any duplicated items been loaded.
		/// </remarks>
		// Token: 0x06000831 RID: 2097 RVA: 0x00022D28 File Offset: 0x00020F28
		public void Load(T item)
		{
			if (item == null)
			{
				throw Error.ArgumentNull("item");
			}
			this.StartLoading();
			try
			{
				if (!this.hashedItems.Contains(item))
				{
					base.Add(item);
				}
			}
			finally
			{
				this.FinishLoading();
			}
		}

		/// <summary>Indicates whether all the items from the collection are removed.</summary>
		/// <param name="stopTracking">true if all the items from the collection are removed; otherwise, false.</param>
		// Token: 0x06000832 RID: 2098 RVA: 0x00022D7C File Offset: 0x00020F7C
		public void Clear(bool stopTracking)
		{
			if (!this.IsTracking)
			{
				throw new InvalidOperationException(Strings.DataServiceCollection_OperationForTrackedOnly);
			}
			if (!stopTracking)
			{
				base.Clear();
				return;
			}
			try
			{
				this.observer.DetachBehavior = true;
				base.Clear();
			}
			finally
			{
				this.observer.DetachBehavior = false;
			}
		}

		/// <summary>Disables the <see cref="T:System.Data.Services.Client.DataServiceContext" /> tracking of all items in the collection.</summary>
		/// <remarks>
		/// All the entitities in the root collection and all it's related objects will be untracked at the
		/// end of this operation.
		/// </remarks>
		// Token: 0x06000833 RID: 2099 RVA: 0x00022DD8 File Offset: 0x00020FD8
		public void Detach()
		{
			if (!this.IsTracking)
			{
				throw new InvalidOperationException(Strings.DataServiceCollection_OperationForTrackedOnly);
			}
			if (!this.rootCollection)
			{
				throw new InvalidOperationException(Strings.DataServiceCollection_CannotStopTrackingChildCollection);
			}
			this.observer.StopTracking();
			this.observer = null;
			this.rootCollection = false;
		}

		/// <summary>Adds a specified item to the collection at the specified index.</summary>
		/// <param name="index">Index at which to add the item.</param>
		/// <param name="item">The item to add.</param>
		/// <remarks>
		/// Override to prevent additions to the collection in "deferred tracking" mode, and to verify that the item implements INotifyPropertyChanged.
		/// Overridding this method will cover items that are added to the collection via Add and Insert.
		/// </remarks>
		// Token: 0x06000834 RID: 2100 RVA: 0x00022E24 File Offset: 0x00021024
		protected override void InsertItem(int index, T item)
		{
			if (this.trackingOnLoad)
			{
				throw new InvalidOperationException(Strings.DataServiceCollection_InsertIntoTrackedButNotLoadedCollection);
			}
			if (this.IsTracking && item != null && !(item is INotifyPropertyChanged))
			{
				throw new InvalidOperationException(Strings.DataBinding_NotifyPropertyChangedNotImpl(item.GetType()));
			}
			base.InsertItem(index, item);
			this.hashedItems.Add(item);
		}

		/// <summary>
		/// Called from the ObservableCollection when the DataServiceCollection is cleared. Used to sync hasedItems with the  ObservableCollection.
		/// </summary>
		// Token: 0x06000835 RID: 2101 RVA: 0x00022E90 File Offset: 0x00021090
		protected override void ClearItems()
		{
			this.hashedItems.Clear();
			base.ClearItems();
		}

		/// <summary>
		/// Called from the ObservableCollection when an item is removed from the DataServiceCollection. Used to sync hasedItems with the  ObservableCollection.
		/// </summary>
		/// <param name="index">The index of the item to be removed.</param>
		// Token: 0x06000836 RID: 2102 RVA: 0x00022EA3 File Offset: 0x000210A3
		protected override void RemoveItem(int index)
		{
			if (index < base.Count)
			{
				this.hashedItems.Remove(base[index]);
			}
			base.RemoveItem(index);
		}

		/// <summary>
		/// Called from the ObservableCollection when an item at a given index is replaced with another. Used to sync hasedItems with the  ObservableCollection.
		/// </summary>
		/// <param name="index">Index at which to remove the old item and add the new item.</param>
		/// <param name="item">The item to be added</param>
		// Token: 0x06000837 RID: 2103 RVA: 0x00022EC8 File Offset: 0x000210C8
		protected override void SetItem(int index, T item)
		{
			if (index < base.Count)
			{
				this.hashedItems.Remove(base[index]);
			}
			base.SetItem(index, item);
			this.hashedItems.Add(item);
		}

		/// <summary>
		/// Verifies that input iterator parameter is not null and in case
		/// of Silverlight, it is not of DataServiceQuery type.
		/// </summary>
		/// <param name="items">Input iterator parameter.</param>
		// Token: 0x06000838 RID: 2104 RVA: 0x00022EFB File Offset: 0x000210FB
		private static void ValidateIteratorParameter(IEnumerable<T> items)
		{
			Util.CheckArgumentNull<IEnumerable<T>>(items, "items");
		}

		/// <summary>
		/// Obtain the DataServiceContext from the incoming enumerable
		/// </summary>
		/// <param name="items">An IEnumerable that may be a DataServiceQuery or QueryOperationResponse object</param>
		/// <returns>DataServiceContext instance associated with the input</returns>
		// Token: 0x06000839 RID: 2105 RVA: 0x00022F0C File Offset: 0x0002110C
		private static DataServiceContext GetContextFromItems(IEnumerable<T> items)
		{
			DataServiceQuery<T> dataServiceQuery = items as DataServiceQuery<T>;
			if (dataServiceQuery != null)
			{
				DataServiceQueryProvider dataServiceQueryProvider = dataServiceQuery.Provider as DataServiceQueryProvider;
				return dataServiceQueryProvider.Context;
			}
			QueryOperationResponse queryOperationResponse = items as QueryOperationResponse;
			if (queryOperationResponse != null)
			{
				return queryOperationResponse.Results.Context;
			}
			throw new ArgumentException(Strings.DataServiceCollection_CannotDetermineContextFromItems);
		}

		/// <summary>
		/// Populate this collection with another collection of items
		/// </summary>
		/// <param name="items">The items to populate this collection with</param>
		// Token: 0x0600083A RID: 2106 RVA: 0x00022F5C File Offset: 0x0002115C
		private void InternalLoadCollection(IEnumerable<T> items)
		{
			DataServiceQuery<T> dataServiceQuery = items as DataServiceQuery<T>;
			if (dataServiceQuery != null)
			{
				items = dataServiceQuery.Execute() as QueryOperationResponse<T>;
			}
			if (this.IsTracking)
			{
				this.observer.PauseTracking(this);
			}
			int count = base.Count;
			foreach (T t in items)
			{
				if (!this.hashedItems.Contains(t))
				{
					base.Add(t);
				}
			}
			if (this.IsTracking)
			{
				if (base.Count > count && this.observer.AttachBehavior)
				{
					this.observer.OnDataServiceCollectionBulkAdded(this, base.Items.Skip<T>(count));
				}
				this.observer.ResumeTracking(this);
			}
			QueryOperationResponse<T> queryOperationResponse = items as QueryOperationResponse<T>;
			if (queryOperationResponse != null)
			{
				this.continuation = queryOperationResponse.GetContinuation();
				return;
			}
			this.continuation = null;
		}

		/// <summary>
		/// Prepare the collection for loading. For tracked collections, we enter the attaching state
		/// </summary>
		// Token: 0x0600083B RID: 2107 RVA: 0x0002304C File Offset: 0x0002124C
		private void StartLoading()
		{
			if (this.IsTracking)
			{
				if (this.observer.Context == null)
				{
					throw new InvalidOperationException(Strings.DataServiceCollection_LoadRequiresTargetCollectionObserved);
				}
				this.observer.AttachBehavior = true;
			}
		}

		/// <summary>
		/// Reset the collection after loading. For tracked collections, we exit the attaching state.
		/// </summary>
		// Token: 0x0600083C RID: 2108 RVA: 0x0002307A File Offset: 0x0002127A
		private void FinishLoading()
		{
			if (this.IsTracking)
			{
				this.observer.AttachBehavior = false;
			}
		}

		/// <summary>Initialize and start tracking an DataServiceCollection</summary>
		/// <param name="context">The context</param>
		/// <param name="items">Collection to initialize with</param>
		/// <param name="entitySet">The entity set of the elements in the collection.</param>
		/// <param name="entityChanged">delegate that needs to be called when an entity changes.</param>
		/// <param name="collectionChanged">delegate that needs to be called when an entity collection is changed.</param>
		// Token: 0x0600083D RID: 2109 RVA: 0x00023090 File Offset: 0x00021290
		private void StartTracking(DataServiceContext context, IEnumerable<T> items, string entitySet, Func<EntityChangedParams, bool> entityChanged, Func<EntityCollectionChangedParams, bool> collectionChanged)
		{
			if (!BindingEntityInfo.IsEntityType(typeof(T), context.Model))
			{
				throw new ArgumentException(Strings.DataBinding_DataServiceCollectionArgumentMustHaveEntityType(typeof(T)));
			}
			this.observer = new BindingObserver(context, entityChanged, collectionChanged);
			if (items != null)
			{
				try
				{
					this.InternalLoadCollection(items);
				}
				catch
				{
					this.observer = null;
					throw;
				}
			}
			this.observer.StartTracking<T>(this, entitySet);
			this.rootCollection = true;
		}

		/// <summary>Helper method to start a LoadAsync operation.</summary>
		/// <param name="beginCall">Function which calls the Begin method for the load. It should take <see cref="T:System.AsyncCallback" />
		/// parameter which should be used as the callback for the Begin call. It should return <see cref="T:System.IAsyncResult" />
		/// of the started asynchronous operation (or throw).</param>
		/// <param name="endCall">Function which calls the End method for the load. It should take <see cref="T:System.IAsyncResult" />
		/// which represents the asynchronous operation in flight. It should return <see cref="T:System.Data.Services.Client.QueryOperationResponse" />
		/// with the result of the operation (or throw).</param>
		/// <remarks>The method takes care of error handling as well as maintaining the <see cref="F:System.Data.Services.Client.DataServiceCollection`1.ongoingAsyncOperation" />.
		/// Note that it does not check the <see cref="F:System.Data.Services.Client.DataServiceCollection`1.ongoingAsyncOperation" /> to disallow multiple operations in flight.
		/// The method makes sure that the <paramref name="endCall" /> will be called from the UI thread. It makes no assumptions
		/// about the calling thread of this method.
		/// The method does not process the results of the <paramref name="endCall" />, it just raises the <see cref="E:System.Data.Services.Client.DataServiceCollection`1.LoadCompleted" />
		/// event as appropriate. If there's some processing to be done for the results it should all be done by the
		/// <paramref name="endCall" /> method before it returns.</remarks>
		// Token: 0x0600083E RID: 2110 RVA: 0x000231AC File Offset: 0x000213AC
		private void BeginLoadAsyncOperation(Func<AsyncCallback, IAsyncResult> beginCall, Func<IAsyncResult, QueryOperationResponse> endCall)
		{
			DataServiceCollection<T>.<>c__DisplayClass12 CS$<>8__locals1 = new DataServiceCollection<T>.<>c__DisplayClass12();
			CS$<>8__locals1.endCall = endCall;
			CS$<>8__locals1.<>4__this = this;
			this.ongoingAsyncOperation = null;
			try
			{
				SynchronizationContext syncContext = SynchronizationContext.Current;
				AsyncCallback asyncCallback;
				if (syncContext == null)
				{
					asyncCallback = delegate(IAsyncResult ar)
					{
						CS$<>8__locals1.<>4__this.EndLoadAsyncOperation(CS$<>8__locals1.endCall, ar);
					};
				}
				else
				{
					asyncCallback = delegate(IAsyncResult ar)
					{
						DataServiceCollection<T>.<>c__DisplayClass12 CS$<>8__locals13 = CS$<>8__locals1;
						IAsyncResult ar = ar;
						syncContext.Post(delegate(object unused)
						{
							CS$<>8__locals13.<>4__this.EndLoadAsyncOperation(CS$<>8__locals13.endCall, ar);
						}, null);
					};
				}
				this.ongoingAsyncOperation = beginCall(asyncCallback);
			}
			catch (Exception)
			{
				this.ongoingAsyncOperation = null;
				throw;
			}
		}

		/// <summary>
		/// Calls the end method for the LoadAsync operation and fires the LoadCompleted event.
		/// </summary>
		/// <param name="endCall">End method to complete the asynchronous query execution.</param>
		/// <param name="asyncResult">IAsyncResult to be passed to <paramref name="endCall" />.</param>
		// Token: 0x0600083F RID: 2111 RVA: 0x0002324C File Offset: 0x0002144C
		private void EndLoadAsyncOperation(Func<IAsyncResult, QueryOperationResponse> endCall, IAsyncResult asyncResult)
		{
			try
			{
				QueryOperationResponse queryOperationResponse = endCall(asyncResult);
				this.ongoingAsyncOperation = null;
				if (this.LoadCompleted != null)
				{
					this.LoadCompleted(this, new LoadCompletedEventArgs(queryOperationResponse, null));
				}
			}
			catch (Exception ex)
			{
				if (!CommonUtil.IsCatchableExceptionType(ex))
				{
					throw;
				}
				this.ongoingAsyncOperation = null;
				if (this.LoadCompleted != null)
				{
					this.LoadCompleted(this, new LoadCompletedEventArgs(null, ex));
				}
			}
		}

		/// <summary>The BindingObserver associated with the DataServiceCollection</summary>
		// Token: 0x040004D9 RID: 1241
		private BindingObserver observer;

		/// <summary>Is this a root collection</summary>
		// Token: 0x040004DA RID: 1242
		private bool rootCollection;

		/// <summary>The continuation for partial collections.</summary>
		// Token: 0x040004DB RID: 1243
		private DataServiceQueryContinuation<T> continuation;

		/// <summary>True if tracking setup was deferred to first Load() call.</summary>
		// Token: 0x040004DC RID: 1244
		private bool trackingOnLoad;

		/// <summary>Callback tracked until tracking is enabled.</summary>
		// Token: 0x040004DD RID: 1245
		private Func<EntityChangedParams, bool> entityChangedCallback;

		/// <summary>Callback tracked until tracking is enabled.</summary>
		// Token: 0x040004DE RID: 1246
		private Func<EntityCollectionChangedParams, bool> collectionChangedCallback;

		/// <summary>Entity set name tracked until tracking is enabled.</summary>
		// Token: 0x040004DF RID: 1247
		private string entitySetName;

		/// <summary>
		/// The async handle for the current LoadAsync Operation
		/// </summary>
		// Token: 0x040004E0 RID: 1248
		private IAsyncResult ongoingAsyncOperation;

		/// <summary>
		/// A hashed set of the entities in this DataServiceCollection. Optimization - used for faster detection of item prescense in the collection.
		/// </summary>
		// Token: 0x040004E1 RID: 1249
		private HashSet<T> hashedItems = new HashSet<T>(EqualityComparer<T>.Default);
	}
}
