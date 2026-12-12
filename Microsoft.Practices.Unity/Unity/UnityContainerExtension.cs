using System;
using System.Diagnostics.CodeAnalysis;

namespace Microsoft.Practices.Unity
{
	/// <summary>
	/// Base class for all <see cref="T:Microsoft.Practices.Unity.UnityContainer" /> extension objects.
	/// </summary>
	// Token: 0x02000077 RID: 119
	public abstract class UnityContainerExtension : IUnityContainerExtensionConfigurator
	{
		/// <summary>
		/// The container calls this method when the extension is added.
		/// </summary>
		/// <param name="context">A <see cref="T:Microsoft.Practices.Unity.ExtensionContext" /> instance that gives the
		/// extension access to the internals of the container.</param>
		// Token: 0x060001F8 RID: 504 RVA: 0x000073AC File Offset: 0x000055AC
		[SuppressMessage("Microsoft.Maintainability", "CA1500:VariableNamesShouldNotMatchFieldNames", MessageId = "context", Justification = "Names are the same deliberately, as the property gets set from the parameter")]
		public void InitializeExtension(ExtensionContext context)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			this.container = context.Container;
			this.context = context;
			this.Initialize();
		}

		/// <summary>
		/// The container this extension has been added to.
		/// </summary>
		/// <value>The <see cref="T:Microsoft.Practices.Unity.UnityContainer" /> that this extension has been added to.</value>
		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060001F9 RID: 505 RVA: 0x000073D5 File Offset: 0x000055D5
		public IUnityContainer Container
		{
			get
			{
				return this.container;
			}
		}

		/// <summary>
		/// The <see cref="T:Microsoft.Practices.Unity.ExtensionContext" /> object used to manipulate
		/// the inner state of the container.
		/// </summary>
		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060001FA RID: 506 RVA: 0x000073DD File Offset: 0x000055DD
		protected ExtensionContext Context
		{
			get
			{
				return this.context;
			}
		}

		/// <summary>
		/// Initial the container with this extension's functionality.
		/// </summary>
		/// <remarks>
		/// When overridden in a derived class, this method will modify the given
		/// <see cref="T:Microsoft.Practices.Unity.ExtensionContext" /> by adding strategies, policies, etc. to
		/// install it's functions into the container.</remarks>
		// Token: 0x060001FB RID: 507
		protected abstract void Initialize();

		/// <summary>
		/// Removes the extension's functions from the container.
		/// </summary>
		/// <remarks>
		/// <para>
		/// This method is called when extensions are being removed from the container. It can be
		/// used to do things like disconnect event handlers or clean up member state. You do not
		/// need to remove strategies or policies here; the container will do that automatically.
		/// </para>
		/// <para>
		/// The default implementation of this method does nothing.</para>
		/// </remarks>
		// Token: 0x060001FC RID: 508 RVA: 0x000073E5 File Offset: 0x000055E5
		public virtual void Remove()
		{
		}

		// Token: 0x04000073 RID: 115
		private IUnityContainer container;

		// Token: 0x04000074 RID: 116
		private ExtensionContext context;
	}
}
