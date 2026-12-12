using System;
using System.Configuration;
using System.Security.Permissions;
using System.Web.Compilation;

namespace System.Web.Configuration
{
	// Token: 0x020006E9 RID: 1769
	internal class HandlerFactoryCache
	{
		// Token: 0x0600550F RID: 21775 RVA: 0x00129428 File Offset: 0x00127628
		internal HandlerFactoryCache(string type)
		{
			object obj = this.Create(type);
			if (obj is IHttpHandler)
			{
				this._factory = new HandlerFactoryWrapper((IHttpHandler)obj, this.GetHandlerType(type));
			}
			else
			{
				if (!(obj is IHttpHandlerFactory))
				{
					throw new HttpException(SR.GetString("Type_not_factory_or_handler", new object[] { obj.GetType().FullName }));
				}
				this._factory = (IHttpHandlerFactory)obj;
			}
			TelemetryLogger.LogHttpHandler(obj.GetType());
		}

		// Token: 0x06005510 RID: 21776 RVA: 0x001294AC File Offset: 0x001276AC
		internal HandlerFactoryCache(HttpHandlerAction mapping)
		{
			object obj = mapping.Create();
			if (obj is IHttpHandler)
			{
				this._factory = new HandlerFactoryWrapper((IHttpHandler)obj, this.GetHandlerType(mapping));
			}
			else
			{
				if (!(obj is IHttpHandlerFactory))
				{
					throw new HttpException(SR.GetString("Type_not_factory_or_handler", new object[] { obj.GetType().FullName }));
				}
				this._factory = (IHttpHandlerFactory)obj;
			}
			TelemetryLogger.LogHttpHandler(obj.GetType());
		}

		// Token: 0x17001841 RID: 6209
		// (get) Token: 0x06005511 RID: 21777 RVA: 0x0012952D File Offset: 0x0012772D
		internal IHttpHandlerFactory Factory
		{
			get
			{
				return this._factory;
			}
		}

		// Token: 0x06005512 RID: 21778 RVA: 0x00129535 File Offset: 0x00127735
		[FileIOPermission(SecurityAction.Assert, AllFiles = FileIOPermissionAccess.Read | FileIOPermissionAccess.PathDiscovery)]
		private Type GetTypeWithAssert(string type)
		{
			return BuildManager.GetType(type, true, false);
		}

		// Token: 0x06005513 RID: 21779 RVA: 0x00129540 File Offset: 0x00127740
		internal Type GetHandlerType(HttpHandlerAction handlerAction)
		{
			Type typeWithAssert = this.GetTypeWithAssert(handlerAction.Type);
			if (!ConfigUtil.IsTypeHandlerOrFactory(typeWithAssert))
			{
				throw new ConfigurationErrorsException(SR.GetString("Type_not_factory_or_handler", new object[] { handlerAction.Type }), handlerAction.ElementInformation.Source, handlerAction.ElementInformation.LineNumber);
			}
			return typeWithAssert;
		}

		// Token: 0x06005514 RID: 21780 RVA: 0x00129598 File Offset: 0x00127798
		internal Type GetHandlerType(string type)
		{
			Type typeWithAssert = this.GetTypeWithAssert(type);
			HttpRuntime.FailIfNoAPTCABit(typeWithAssert, null, null);
			if (!ConfigUtil.IsTypeHandlerOrFactory(typeWithAssert))
			{
				throw new ConfigurationErrorsException(SR.GetString("Type_not_factory_or_handler", new object[] { type }));
			}
			return typeWithAssert;
		}

		// Token: 0x06005515 RID: 21781 RVA: 0x001295D8 File Offset: 0x001277D8
		internal object Create(string type)
		{
			return HttpRuntime.CreateNonPublicInstanceByWebObjectActivator(this.GetHandlerType(type));
		}

		// Token: 0x04002C90 RID: 11408
		private IHttpHandlerFactory _factory;
	}
}
