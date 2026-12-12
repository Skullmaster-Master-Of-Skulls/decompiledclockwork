using System;
using System.Globalization;
using System.Security.Permissions;

namespace System.ComponentModel
{
	/// <summary>Provides the base implementation for the <see cref="T:System.ComponentModel.INestedContainer" /> interface, which enables containers to have an owning component.</summary>
	// Token: 0x02000591 RID: 1425
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public class NestedContainer : Container, INestedContainer, IContainer, IDisposable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.NestedContainer" /> class.</summary>
		/// <param name="owner">The <see cref="T:System.ComponentModel.IComponent" /> that owns this nested container.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="owner" /> is <see langword="null" />.</exception>
		// Token: 0x060034EA RID: 13546 RVA: 0x000E6D3D File Offset: 0x000E4F3D
		public NestedContainer(IComponent owner)
		{
			if (owner == null)
			{
				throw new ArgumentNullException("owner");
			}
			this._owner = owner;
			this._owner.Disposed += this.OnOwnerDisposed;
		}

		/// <summary>Gets the owning component for this nested container.</summary>
		/// <returns>The <see cref="T:System.ComponentModel.IComponent" /> that owns this nested container.</returns>
		// Token: 0x17000CEE RID: 3310
		// (get) Token: 0x060034EB RID: 13547 RVA: 0x000E6D71 File Offset: 0x000E4F71
		public IComponent Owner
		{
			get
			{
				return this._owner;
			}
		}

		/// <summary>Gets the name of the owning component.</summary>
		/// <returns>The name of the owning component.</returns>
		// Token: 0x17000CEF RID: 3311
		// (get) Token: 0x060034EC RID: 13548 RVA: 0x000E6D7C File Offset: 0x000E4F7C
		protected virtual string OwnerName
		{
			get
			{
				string text = null;
				if (this._owner != null && this._owner.Site != null)
				{
					INestedSite nestedSite = this._owner.Site as INestedSite;
					if (nestedSite != null)
					{
						text = nestedSite.FullName;
					}
					else
					{
						text = this._owner.Site.Name;
					}
				}
				return text;
			}
		}

		/// <summary>Creates a site for the component within the container.</summary>
		/// <param name="component">The <see cref="T:System.ComponentModel.IComponent" /> to create a site for.</param>
		/// <param name="name">The name to assign to <paramref name="component" />, or <see langword="null" /> to skip the name assignment.</param>
		/// <returns>The newly created <see cref="T:System.ComponentModel.ISite" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="component" /> is <see langword="null" />.</exception>
		// Token: 0x060034ED RID: 13549 RVA: 0x000E6DCF File Offset: 0x000E4FCF
		protected override ISite CreateSite(IComponent component, string name)
		{
			if (component == null)
			{
				throw new ArgumentNullException("component");
			}
			return new NestedContainer.Site(component, this, name);
		}

		/// <summary>Releases the resources used by the nested container.</summary>
		/// <param name="disposing">
		///   <see langword="true" /> to release both managed and unmanaged resources; <see langword="false" /> to release only unmanaged resources.</param>
		// Token: 0x060034EE RID: 13550 RVA: 0x000E6DE7 File Offset: 0x000E4FE7
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				this._owner.Disposed -= this.OnOwnerDisposed;
			}
			base.Dispose(disposing);
		}

		/// <summary>Gets the service object of the specified type, if it is available.</summary>
		/// <param name="service">The <see cref="T:System.Type" /> of the service to retrieve.</param>
		/// <returns>An <see cref="T:System.Object" /> that implements the requested service, or <see langword="null" /> if the service cannot be resolved.</returns>
		// Token: 0x060034EF RID: 13551 RVA: 0x000E6E0A File Offset: 0x000E500A
		protected override object GetService(Type service)
		{
			if (service == typeof(INestedContainer))
			{
				return this;
			}
			return base.GetService(service);
		}

		// Token: 0x060034F0 RID: 13552 RVA: 0x000E6E27 File Offset: 0x000E5027
		private void OnOwnerDisposed(object sender, EventArgs e)
		{
			base.Dispose();
		}

		// Token: 0x04002A18 RID: 10776
		private IComponent _owner;

		// Token: 0x02000895 RID: 2197
		private class Site : INestedSite, ISite, IServiceProvider
		{
			// Token: 0x0600456F RID: 17775 RVA: 0x0012242E File Offset: 0x0012062E
			internal Site(IComponent component, NestedContainer container, string name)
			{
				this.component = component;
				this.container = container;
				this.name = name;
			}

			// Token: 0x17000FB5 RID: 4021
			// (get) Token: 0x06004570 RID: 17776 RVA: 0x0012244B File Offset: 0x0012064B
			public IComponent Component
			{
				get
				{
					return this.component;
				}
			}

			// Token: 0x17000FB6 RID: 4022
			// (get) Token: 0x06004571 RID: 17777 RVA: 0x00122453 File Offset: 0x00120653
			public IContainer Container
			{
				get
				{
					return this.container;
				}
			}

			// Token: 0x06004572 RID: 17778 RVA: 0x0012245B File Offset: 0x0012065B
			public object GetService(Type service)
			{
				if (!(service == typeof(ISite)))
				{
					return this.container.GetService(service);
				}
				return this;
			}

			// Token: 0x17000FB7 RID: 4023
			// (get) Token: 0x06004573 RID: 17779 RVA: 0x00122480 File Offset: 0x00120680
			public bool DesignMode
			{
				get
				{
					IComponent owner = this.container.Owner;
					return owner != null && owner.Site != null && owner.Site.DesignMode;
				}
			}

			// Token: 0x17000FB8 RID: 4024
			// (get) Token: 0x06004574 RID: 17780 RVA: 0x001224B4 File Offset: 0x001206B4
			public string FullName
			{
				get
				{
					if (this.name != null)
					{
						string ownerName = this.container.OwnerName;
						string text = this.name;
						if (ownerName != null)
						{
							text = string.Format(CultureInfo.InvariantCulture, "{0}.{1}", new object[] { ownerName, text });
						}
						return text;
					}
					return this.name;
				}
			}

			// Token: 0x17000FB9 RID: 4025
			// (get) Token: 0x06004575 RID: 17781 RVA: 0x00122505 File Offset: 0x00120705
			// (set) Token: 0x06004576 RID: 17782 RVA: 0x0012250D File Offset: 0x0012070D
			public string Name
			{
				get
				{
					return this.name;
				}
				set
				{
					if (value == null || this.name == null || !value.Equals(this.name))
					{
						this.container.ValidateName(this.component, value);
						this.name = value;
					}
				}
			}

			// Token: 0x040037BE RID: 14270
			private IComponent component;

			// Token: 0x040037BF RID: 14271
			private NestedContainer container;

			// Token: 0x040037C0 RID: 14272
			private string name;
		}
	}
}
