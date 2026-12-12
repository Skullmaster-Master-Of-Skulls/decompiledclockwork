using System;
using System.Security;
using System.Security.Permissions;

namespace System.ComponentModel.Design
{
	/// <summary>Manages a collection of <see cref="T:System.ComponentModel.Design.DesignSurface" /> objects.</summary>
	// Token: 0x020001C9 RID: 457
	[SecurityCritical]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	public class DesignSurfaceManager : IServiceProvider, IDisposable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.Design.DesignSurfaceManager" /> class.</summary>
		// Token: 0x060010F8 RID: 4344 RVA: 0x0005E727 File Offset: 0x0005C927
		public DesignSurfaceManager()
			: this(null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.Design.DesignSurfaceManager" /> class.</summary>
		/// <param name="parentProvider">A parent service provider. Service requests are forwarded to this provider if they cannot be resolved by the design surface manager.</param>
		// Token: 0x060010F9 RID: 4345 RVA: 0x0005E730 File Offset: 0x0005C930
		public DesignSurfaceManager(IServiceProvider parentProvider)
		{
			this._parentProvider = parentProvider;
			ServiceCreatorCallback serviceCreatorCallback = new ServiceCreatorCallback(this.OnCreateService);
			this.ServiceContainer.AddService(typeof(IDesignerEventService), serviceCreatorCallback);
		}

		/// <summary>Gets or sets the active designer.</summary>
		/// <returns>The active designer.</returns>
		// Token: 0x170003E7 RID: 999
		// (get) Token: 0x060010FA RID: 4346 RVA: 0x0005E770 File Offset: 0x0005C970
		// (set) Token: 0x060010FB RID: 4347 RVA: 0x0005E7A8 File Offset: 0x0005C9A8
		public virtual DesignSurface ActiveDesignSurface
		{
			get
			{
				IDesignerEventService eventService = this.EventService;
				if (eventService != null)
				{
					IDesignerHost activeDesigner = eventService.ActiveDesigner;
					if (activeDesigner != null)
					{
						return activeDesigner.GetService(typeof(DesignSurface)) as DesignSurface;
					}
				}
				return null;
			}
			set
			{
				DesignerEventService designerEventService = this.EventService as DesignerEventService;
				if (designerEventService != null)
				{
					designerEventService.OnActivateDesigner(value);
				}
			}
		}

		/// <summary>Gets a collection of design surfaces.</summary>
		/// <returns>A collection of design surfaces that are currently hosted by the design surface manager.</returns>
		// Token: 0x170003E8 RID: 1000
		// (get) Token: 0x060010FC RID: 4348 RVA: 0x0005E7CC File Offset: 0x0005C9CC
		public DesignSurfaceCollection DesignSurfaces
		{
			get
			{
				IDesignerEventService eventService = this.EventService;
				if (eventService != null)
				{
					return new DesignSurfaceCollection(eventService.Designers);
				}
				return new DesignSurfaceCollection(null);
			}
		}

		// Token: 0x170003E9 RID: 1001
		// (get) Token: 0x060010FD RID: 4349 RVA: 0x0005E7F5 File Offset: 0x0005C9F5
		private IDesignerEventService EventService
		{
			get
			{
				return this.GetService(typeof(IDesignerEventService)) as IDesignerEventService;
			}
		}

		/// <summary>Gets the design surface manager's <see cref="P:System.ComponentModel.Design.DesignSurfaceManager.ServiceContainer" />.</summary>
		/// <returns>The design surface manager's <see cref="P:System.ComponentModel.Design.DesignSurfaceManager.ServiceContainer" />.</returns>
		// Token: 0x170003EA RID: 1002
		// (get) Token: 0x060010FE RID: 4350 RVA: 0x0005E80C File Offset: 0x0005CA0C
		protected ServiceContainer ServiceContainer
		{
			get
			{
				if (this._serviceContainer == null)
				{
					this._serviceContainer = new ServiceContainer(this._parentProvider);
				}
				return this._serviceContainer;
			}
		}

		/// <summary>Occurs when the currently active designer changes.</summary>
		// Token: 0x14000037 RID: 55
		// (add) Token: 0x060010FF RID: 4351 RVA: 0x0005E830 File Offset: 0x0005CA30
		// (remove) Token: 0x06001100 RID: 4352 RVA: 0x0005E878 File Offset: 0x0005CA78
		public event ActiveDesignSurfaceChangedEventHandler ActiveDesignSurfaceChanged
		{
			add
			{
				if (this._activeDesignSurfaceChanged == null)
				{
					IDesignerEventService eventService = this.EventService;
					if (eventService != null)
					{
						eventService.ActiveDesignerChanged += this.OnActiveDesignerChanged;
					}
				}
				this._activeDesignSurfaceChanged = (ActiveDesignSurfaceChangedEventHandler)Delegate.Combine(this._activeDesignSurfaceChanged, value);
			}
			remove
			{
				this._activeDesignSurfaceChanged = (ActiveDesignSurfaceChangedEventHandler)Delegate.Remove(this._activeDesignSurfaceChanged, value);
				if (this._activeDesignSurfaceChanged == null)
				{
					IDesignerEventService eventService = this.EventService;
					if (eventService != null)
					{
						eventService.ActiveDesignerChanged -= this.OnActiveDesignerChanged;
					}
				}
			}
		}

		/// <summary>Occurs when a designer is created.</summary>
		// Token: 0x14000038 RID: 56
		// (add) Token: 0x06001101 RID: 4353 RVA: 0x0005E8C0 File Offset: 0x0005CAC0
		// (remove) Token: 0x06001102 RID: 4354 RVA: 0x0005E908 File Offset: 0x0005CB08
		public event DesignSurfaceEventHandler DesignSurfaceCreated
		{
			add
			{
				if (this._designSurfaceCreated == null)
				{
					IDesignerEventService eventService = this.EventService;
					if (eventService != null)
					{
						eventService.DesignerCreated += this.OnDesignerCreated;
					}
				}
				this._designSurfaceCreated = (DesignSurfaceEventHandler)Delegate.Combine(this._designSurfaceCreated, value);
			}
			remove
			{
				this._designSurfaceCreated = (DesignSurfaceEventHandler)Delegate.Remove(this._designSurfaceCreated, value);
				if (this._designSurfaceCreated == null)
				{
					IDesignerEventService eventService = this.EventService;
					if (eventService != null)
					{
						eventService.DesignerCreated -= this.OnDesignerCreated;
					}
				}
			}
		}

		/// <summary>Occurs when a designer is disposed.</summary>
		// Token: 0x14000039 RID: 57
		// (add) Token: 0x06001103 RID: 4355 RVA: 0x0005E950 File Offset: 0x0005CB50
		// (remove) Token: 0x06001104 RID: 4356 RVA: 0x0005E998 File Offset: 0x0005CB98
		public event DesignSurfaceEventHandler DesignSurfaceDisposed
		{
			add
			{
				if (this._designSurfaceDisposed == null)
				{
					IDesignerEventService eventService = this.EventService;
					if (eventService != null)
					{
						eventService.DesignerDisposed += this.OnDesignerDisposed;
					}
				}
				this._designSurfaceDisposed = (DesignSurfaceEventHandler)Delegate.Combine(this._designSurfaceDisposed, value);
			}
			remove
			{
				this._designSurfaceDisposed = (DesignSurfaceEventHandler)Delegate.Remove(this._designSurfaceDisposed, value);
				if (this._designSurfaceDisposed == null)
				{
					IDesignerEventService eventService = this.EventService;
					if (eventService != null)
					{
						eventService.DesignerDisposed -= this.OnDesignerDisposed;
					}
				}
			}
		}

		/// <summary>Occurs when the global selection changes.</summary>
		// Token: 0x1400003A RID: 58
		// (add) Token: 0x06001105 RID: 4357 RVA: 0x0005E9E0 File Offset: 0x0005CBE0
		// (remove) Token: 0x06001106 RID: 4358 RVA: 0x0005EA28 File Offset: 0x0005CC28
		public event EventHandler SelectionChanged
		{
			add
			{
				if (this._selectionChanged == null)
				{
					IDesignerEventService eventService = this.EventService;
					if (eventService != null)
					{
						eventService.SelectionChanged += this.OnSelectionChanged;
					}
				}
				this._selectionChanged = (EventHandler)Delegate.Combine(this._selectionChanged, value);
			}
			remove
			{
				this._selectionChanged = (EventHandler)Delegate.Remove(this._selectionChanged, value);
				if (this._selectionChanged == null)
				{
					IDesignerEventService eventService = this.EventService;
					if (eventService != null)
					{
						eventService.SelectionChanged -= this.OnSelectionChanged;
					}
				}
			}
		}

		/// <summary>Creates an instance of a design surface.</summary>
		/// <returns>A new design surface instance.</returns>
		// Token: 0x06001107 RID: 4359 RVA: 0x0005EA70 File Offset: 0x0005CC70
		public DesignSurface CreateDesignSurface()
		{
			DesignSurface designSurface = this.CreateDesignSurfaceCore(this);
			DesignerEventService designerEventService = this.GetService(typeof(IDesignerEventService)) as DesignerEventService;
			if (designerEventService != null)
			{
				designerEventService.OnCreateDesigner(designSurface);
			}
			return designSurface;
		}

		/// <summary>Creates an instance of a design surface.</summary>
		/// <param name="parentProvider">A parent service provider. A new merged service provider will be created that will first ask this provider for a service, and then delegate any failures to the design surface manager object. This merged provider will be passed into the <see cref="M:System.ComponentModel.Design.DesignSurfaceManager.CreateDesignSurfaceCore(System.IServiceProvider)" /> method.</param>
		/// <returns>A new design surface instance.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="parentProvider" /> is <see langword="null" />.</exception>
		// Token: 0x06001108 RID: 4360 RVA: 0x0005EAA8 File Offset: 0x0005CCA8
		public DesignSurface CreateDesignSurface(IServiceProvider parentProvider)
		{
			if (parentProvider == null)
			{
				throw new ArgumentNullException("parentProvider");
			}
			IServiceProvider serviceProvider = new DesignSurfaceManager.MergedServiceProvider(parentProvider, this);
			DesignSurface designSurface = this.CreateDesignSurfaceCore(serviceProvider);
			DesignerEventService designerEventService = this.GetService(typeof(IDesignerEventService)) as DesignerEventService;
			if (designerEventService != null)
			{
				designerEventService.OnCreateDesigner(designSurface);
			}
			return designSurface;
		}

		/// <summary>Implementation that creates the design surface.</summary>
		/// <param name="parentProvider">A service provider to pass to the design surface. This is either an instance of <see cref="T:System.ComponentModel.Design.DesignSurfaceManager" /> or an object that implements <see cref="T:System.IServiceProvider" />, and represents a merge between the service provider of the <see cref="T:System.ComponentModel.Design.DesignSurfaceManager" /> class and an externally passed provider.</param>
		/// <returns>A new design surface instance.</returns>
		// Token: 0x06001109 RID: 4361 RVA: 0x0005EAF4 File Offset: 0x0005CCF4
		protected virtual DesignSurface CreateDesignSurfaceCore(IServiceProvider parentProvider)
		{
			return new DesignSurface(parentProvider);
		}

		/// <summary>Releases the resources used by the <see cref="T:System.ComponentModel.Design.DesignSurfaceManager" />.</summary>
		// Token: 0x0600110A RID: 4362 RVA: 0x0005EAFC File Offset: 0x0005CCFC
		public void Dispose()
		{
			this.Dispose(true);
		}

		/// <summary>Releases the unmanaged resources used by the <see cref="T:System.ComponentModel.Design.DesignSurfaceManager" /> and optionally releases the managed resources.</summary>
		/// <param name="disposing">
		///   <see langword="true" /> to release both managed and unmanaged resources; <see langword="false" /> to release only unmanaged resources.</param>
		// Token: 0x0600110B RID: 4363 RVA: 0x0005EB05 File Offset: 0x0005CD05
		protected virtual void Dispose(bool disposing)
		{
			if (disposing && this._serviceContainer != null)
			{
				this._serviceContainer.Dispose();
				this._serviceContainer = null;
			}
		}

		/// <summary>Gets a service in the design surface manager's service container.</summary>
		/// <param name="serviceType">The service type to retrieve.</param>
		/// <returns>An object that implements, or is a derived class of, the given service type; otherwise, <see langword="null" /> if the service does not exist in the service container.</returns>
		// Token: 0x0600110C RID: 4364 RVA: 0x0005EB24 File Offset: 0x0005CD24
		public object GetService(Type serviceType)
		{
			if (this._serviceContainer != null)
			{
				return this._serviceContainer.GetService(serviceType);
			}
			return null;
		}

		// Token: 0x0600110D RID: 4365 RVA: 0x0005EB3C File Offset: 0x0005CD3C
		private object OnCreateService(IServiceContainer container, Type serviceType)
		{
			if (serviceType == typeof(IDesignerEventService))
			{
				return new DesignerEventService();
			}
			return null;
		}

		// Token: 0x0600110E RID: 4366 RVA: 0x0005EB58 File Offset: 0x0005CD58
		private void OnActiveDesignerChanged(object sender, ActiveDesignerEventArgs e)
		{
			if (this._activeDesignSurfaceChanged != null)
			{
				DesignSurface designSurface = null;
				DesignSurface designSurface2 = null;
				if (e.OldDesigner != null)
				{
					designSurface2 = e.OldDesigner.GetService(typeof(DesignSurface)) as DesignSurface;
				}
				if (e.NewDesigner != null)
				{
					designSurface = e.NewDesigner.GetService(typeof(DesignSurface)) as DesignSurface;
				}
				this._activeDesignSurfaceChanged(this, new ActiveDesignSurfaceChangedEventArgs(designSurface2, designSurface));
			}
		}

		// Token: 0x0600110F RID: 4367 RVA: 0x0005EBCC File Offset: 0x0005CDCC
		private void OnDesignerCreated(object sender, DesignerEventArgs e)
		{
			if (this._designSurfaceCreated != null)
			{
				DesignSurface designSurface = e.Designer.GetService(typeof(DesignSurface)) as DesignSurface;
				if (designSurface != null)
				{
					this._designSurfaceCreated(this, new DesignSurfaceEventArgs(designSurface));
				}
			}
		}

		// Token: 0x06001110 RID: 4368 RVA: 0x0005EC14 File Offset: 0x0005CE14
		private void OnDesignerDisposed(object sender, DesignerEventArgs e)
		{
			if (this._designSurfaceDisposed != null)
			{
				DesignSurface designSurface = e.Designer.GetService(typeof(DesignSurface)) as DesignSurface;
				if (designSurface != null)
				{
					this._designSurfaceDisposed(this, new DesignSurfaceEventArgs(designSurface));
				}
			}
		}

		// Token: 0x06001111 RID: 4369 RVA: 0x0005EC59 File Offset: 0x0005CE59
		private void OnSelectionChanged(object sender, EventArgs e)
		{
			if (this._selectionChanged != null)
			{
				this._selectionChanged(this, e);
			}
		}

		// Token: 0x040009A4 RID: 2468
		private IServiceProvider _parentProvider;

		// Token: 0x040009A5 RID: 2469
		private ServiceContainer _serviceContainer;

		// Token: 0x040009A6 RID: 2470
		private ActiveDesignSurfaceChangedEventHandler _activeDesignSurfaceChanged;

		// Token: 0x040009A7 RID: 2471
		private DesignSurfaceEventHandler _designSurfaceCreated;

		// Token: 0x040009A8 RID: 2472
		private DesignSurfaceEventHandler _designSurfaceDisposed;

		// Token: 0x040009A9 RID: 2473
		private EventHandler _selectionChanged;

		// Token: 0x0200049C RID: 1180
		private sealed class MergedServiceProvider : IServiceProvider
		{
			// Token: 0x06002B75 RID: 11125 RVA: 0x00103AB4 File Offset: 0x00101CB4
			internal MergedServiceProvider(IServiceProvider primaryProvider, IServiceProvider secondaryProvider)
			{
				this._primaryProvider = primaryProvider;
				this._secondaryProvider = secondaryProvider;
			}

			// Token: 0x06002B76 RID: 11126 RVA: 0x00103ACC File Offset: 0x00101CCC
			object IServiceProvider.GetService(Type serviceType)
			{
				if (serviceType == null)
				{
					throw new ArgumentNullException("serviceType");
				}
				object obj = this._primaryProvider.GetService(serviceType);
				if (obj == null)
				{
					obj = this._secondaryProvider.GetService(serviceType);
				}
				return obj;
			}

			// Token: 0x04001E27 RID: 7719
			private IServiceProvider _primaryProvider;

			// Token: 0x04001E28 RID: 7720
			private IServiceProvider _secondaryProvider;
		}
	}
}
