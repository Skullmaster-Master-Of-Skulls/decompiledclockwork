using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.Mvc.Properties;

namespace System.Web.Mvc
{
	/// <summary>Represents a class that is responsible for dynamically building a controller.</summary>
	// Token: 0x020001D5 RID: 469
	public class ControllerBuilder
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Mvc.ControllerBuilder" /> class.</summary>
		// Token: 0x06000DE6 RID: 3558 RVA: 0x00024C66 File Offset: 0x00022E66
		public ControllerBuilder()
			: this(null)
		{
		}

		// Token: 0x06000DE7 RID: 3559 RVA: 0x00024C80 File Offset: 0x00022E80
		internal ControllerBuilder(IResolver<IControllerFactory> serviceResolver)
		{
			IResolver<IControllerFactory> resolver = serviceResolver;
			if (serviceResolver == null)
			{
				resolver = new SingleServiceResolver<IControllerFactory>(() => this._factoryThunk(), new DefaultControllerFactory
				{
					ControllerBuilder = this
				}, "ControllerBuilder.GetControllerFactory");
			}
			this._serviceResolver = resolver;
		}

		/// <summary>Gets the current controller builder object.</summary>
		/// <returns>The current controller builder.</returns>
		// Token: 0x1700030E RID: 782
		// (get) Token: 0x06000DE8 RID: 3560 RVA: 0x00024CFC File Offset: 0x00022EFC
		public static ControllerBuilder Current
		{
			get
			{
				return ControllerBuilder._instance;
			}
		}

		/// <summary>Gets the default namespaces.</summary>
		/// <returns>The default namespaces.</returns>
		// Token: 0x1700030F RID: 783
		// (get) Token: 0x06000DE9 RID: 3561 RVA: 0x00024D03 File Offset: 0x00022F03
		public HashSet<string> DefaultNamespaces
		{
			get
			{
				return this._namespaces;
			}
		}

		/// <summary>Gets the associated controller factory.</summary>
		/// <returns>The controller factory.</returns>
		// Token: 0x06000DEA RID: 3562 RVA: 0x00024D0B File Offset: 0x00022F0B
		public IControllerFactory GetControllerFactory()
		{
			return this._serviceResolver.Current;
		}

		/// <summary>Sets the specified controller factory.</summary>
		/// <param name="controllerFactory">The controller factory.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="controllerFactory" /> parameter is null.</exception>
		// Token: 0x06000DEB RID: 3563 RVA: 0x00024D28 File Offset: 0x00022F28
		public void SetControllerFactory(IControllerFactory controllerFactory)
		{
			if (controllerFactory == null)
			{
				throw new ArgumentNullException("controllerFactory");
			}
			this._factoryThunk = () => controllerFactory;
		}

		/// <summary>Sets the controller factory by using the specified type.</summary>
		/// <param name="controllerFactoryType">The type of the controller factory.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="controllerFactoryType" /> parameter is null.</exception>
		/// <exception cref="T:System.ArgumentException">The controller factory cannot be assigned from the type in the <paramref name="controllerFactoryType" /> parameter.</exception>
		/// <exception cref="T:System.InvalidOperationException">An error occurred while the controller factory was being set.</exception>
		// Token: 0x06000DEC RID: 3564 RVA: 0x00024DCC File Offset: 0x00022FCC
		public void SetControllerFactory(Type controllerFactoryType)
		{
			if (controllerFactoryType == null)
			{
				throw new ArgumentNullException("controllerFactoryType");
			}
			if (!typeof(IControllerFactory).IsAssignableFrom(controllerFactoryType))
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, MvcResources.ControllerBuilder_MissingIControllerFactory, new object[] { controllerFactoryType }), "controllerFactoryType");
			}
			this._factoryThunk = delegate
			{
				IControllerFactory controllerFactory;
				try
				{
					controllerFactory = (IControllerFactory)Activator.CreateInstance(controllerFactoryType);
				}
				catch (Exception ex)
				{
					throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, MvcResources.ControllerBuilder_ErrorCreatingControllerFactory, new object[] { controllerFactoryType }), ex);
				}
				return controllerFactory;
			};
		}

		// Token: 0x040003A2 RID: 930
		private static ControllerBuilder _instance = new ControllerBuilder();

		// Token: 0x040003A3 RID: 931
		private Func<IControllerFactory> _factoryThunk = () => null;

		// Token: 0x040003A4 RID: 932
		private HashSet<string> _namespaces = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

		// Token: 0x040003A5 RID: 933
		private IResolver<IControllerFactory> _serviceResolver;
	}
}
