using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Formatting;
using System.Web.Http.Controllers;
using System.Web.Http.Dependencies;
using System.Web.Http.Description;
using System.Web.Http.Dispatcher;
using System.Web.Http.ExceptionHandling;
using System.Web.Http.Filters;
using System.Web.Http.Hosting;
using System.Web.Http.Metadata;
using System.Web.Http.Metadata.Providers;
using System.Web.Http.ModelBinding;
using System.Web.Http.ModelBinding.Binders;
using System.Web.Http.Properties;
using System.Web.Http.Tracing;
using System.Web.Http.Validation;
using System.Web.Http.Validation.Providers;
using System.Web.Http.ValueProviders;
using System.Web.Http.ValueProviders.Providers;

namespace System.Web.Http.Services
{
	/// <summary>  Represents a container for service instances used by the <see cref="T:System.Web.Http.HttpConfiguration" />. Note that         this container only supports known types, and methods to get or set arbitrary service types will         throw <see cref="T:System.ArgumentException" /> when called. For creation of arbitrary types, please use         <see cref="T:System.Web.Http.Dependencies.IDependencyResolver" /> instead. The supported types for this container are:        <see cref="T:System.Web.Http.Controllers.IActionValueBinder" /><see cref="T:System.Web.Http.Description.IApiExplorer" /><see cref="T:System.Web.Http.Dispatcher.IAssembliesResolver" /><see cref="T:System.Web.Http.Validation.IBodyModelValidator" /><see cref="T:System.Net.Http.Formatting.IContentNegotiator" /><see cref="T:System.Web.Http.Description.IDocumentationProvider" /><see cref="T:System.Web.Http.Filters.IFilterProvider" /><see cref="T:System.Web.Http.Hosting.IHostBufferPolicySelector" /><see cref="T:System.Web.Http.Controllers.IHttpActionInvoker" /><see cref="T:System.Web.Http.Controllers.IHttpActionSelector" /><see cref="T:System.Web.Http.Dispatcher.IHttpControllerActivator" /><see cref="T:System.Web.Http.Dispatcher.IHttpControllerSelector" /><see cref="T:System.Web.Http.Dispatcher.IHttpControllerTypeResolver" /><see cref="T:System.Web.Http.Tracing.ITraceManager" /><see cref="T:System.Web.Http.Tracing.ITraceWriter" /><see cref="T:System.Web.Http.Query.IStructuredQueryBuilder" /><see cref="T:System.Web.Http.ModelBinding.ModelBinderProvider" /><see cref="T:System.Web.Http.Metadata.ModelMetadataProvider" /><see cref="T:System.Web.Http.Validation.ModelValidatorProvider" /><see cref="T:System.Web.Http.ValueProviders.ValueProviderFactory" />Passing any type which is not on this to any method on this interface will cause         an <see cref="T:System.ArgumentException" /> to be thrown. </summary>
	// Token: 0x0200012C RID: 300
	public class DefaultServices : ServicesContainer
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.Services.DefaultServices" /> class.</summary>
		// Token: 0x06000766 RID: 1894 RVA: 0x00018AB0 File Offset: 0x00016CB0
		protected DefaultServices()
		{
		}

		// Token: 0x06000767 RID: 1895 RVA: 0x00018AE4 File Offset: 0x00016CE4
		private void SetSingle<T>(T instance) where T : class
		{
			this._defaultServicesSingle[typeof(T)] = instance;
		}

		// Token: 0x06000768 RID: 1896 RVA: 0x00018B04 File Offset: 0x00016D04
		private void SetMultiple<T>(params T[] instances) where T : class
		{
			IEnumerable<object> enumerable = (IEnumerable<object>)instances;
			this._defaultServicesMulti[typeof(T)] = new List<object>(enumerable);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.Services.DefaultServices" /> class with a specified <see cref="T:System.Web.Http.HttpConfiguration" /> object.</summary>
		/// <param name="configuration">The <see cref="T:System.Web.Http.HttpConfiguration" /> object.</param>
		// Token: 0x06000769 RID: 1897 RVA: 0x00018B3C File Offset: 0x00016D3C
		public DefaultServices(HttpConfiguration configuration)
		{
			if (configuration == null)
			{
				throw Error.ArgumentNull("configuration");
			}
			this._configuration = configuration;
			this.SetSingle<IActionValueBinder>(new DefaultActionValueBinder());
			this.SetSingle<IApiExplorer>(new ApiExplorer(configuration));
			this.SetSingle<IAssembliesResolver>(new DefaultAssembliesResolver());
			this.SetSingle<IBodyModelValidator>(new DefaultBodyModelValidator());
			this.SetSingle<IContentNegotiator>(new DefaultContentNegotiator());
			this.SetSingle<IDocumentationProvider>(null);
			this.SetMultiple<IFilterProvider>(new IFilterProvider[]
			{
				new ConfigurationFilterProvider(),
				new ActionDescriptorFilterProvider()
			});
			this.SetSingle<IHostBufferPolicySelector>(null);
			this.SetSingle<IHttpActionInvoker>(new ApiControllerActionInvoker());
			this.SetSingle<IHttpActionSelector>(new ApiControllerActionSelector());
			this.SetSingle<IHttpControllerActivator>(new DefaultHttpControllerActivator());
			this.SetSingle<IHttpControllerSelector>(new DefaultHttpControllerSelector(configuration));
			this.SetSingle<IHttpControllerTypeResolver>(new DefaultHttpControllerTypeResolver());
			this.SetSingle<ITraceManager>(new TraceManager());
			this.SetSingle<ITraceWriter>(null);
			this.SetMultiple<ModelBinderProvider>(new ModelBinderProvider[]
			{
				new TypeConverterModelBinderProvider(),
				new TypeMatchModelBinderProvider(),
				new KeyValuePairModelBinderProvider(),
				new ComplexModelDtoModelBinderProvider(),
				new ArrayModelBinderProvider(),
				new DictionaryModelBinderProvider(),
				new CollectionModelBinderProvider(),
				new MutableObjectModelBinderProvider()
			});
			this.SetSingle<ModelMetadataProvider>(new DataAnnotationsModelMetadataProvider());
			this.SetMultiple<ModelValidatorProvider>(new ModelValidatorProvider[]
			{
				new DataAnnotationsModelValidatorProvider(),
				new DataMemberModelValidatorProvider()
			});
			this.SetMultiple<ValueProviderFactory>(new ValueProviderFactory[]
			{
				new QueryStringValueProviderFactory(),
				new RouteDataValueProviderFactory()
			});
			ModelValidatorCache modelValidatorCache = new ModelValidatorCache(new Lazy<IEnumerable<ModelValidatorProvider>>(() => this.GetModelValidatorProviders()));
			this.SetSingle<IModelValidatorCache>(modelValidatorCache);
			this.SetSingle<IExceptionHandler>(new DefaultExceptionHandler());
			this.SetMultiple<IExceptionLogger>(new IExceptionLogger[0]);
			this._serviceTypesSingle = new HashSet<Type>(this._defaultServicesSingle.Keys);
			this._serviceTypesMulti = new HashSet<Type>(this._defaultServicesMulti.Keys);
			this.ResetCache();
		}

		/// <summary>Queries whether a service type is single-instance.</summary>
		/// <returns>true if the service type has at most one instance, or false if the service type supports multiple instances.</returns>
		/// <param name="serviceType">The service type.</param>
		// Token: 0x0600076A RID: 1898 RVA: 0x00018D49 File Offset: 0x00016F49
		public override bool IsSingleService(Type serviceType)
		{
			if (serviceType == null)
			{
				throw Error.ArgumentNull("serviceType");
			}
			return this._serviceTypesSingle.Contains(serviceType);
		}

		/// <summary>Gets a service of the specified type.</summary>
		/// <returns>The first instance of the service, or null if the service is not found.</returns>
		/// <param name="serviceType">The type of service.</param>
		// Token: 0x0600076B RID: 1899 RVA: 0x00018D6C File Offset: 0x00016F6C
		public override object GetService(Type serviceType)
		{
			if (serviceType == null)
			{
				throw Error.ArgumentNull("serviceType");
			}
			if (this._lastKnownDependencyResolver != this._configuration.DependencyResolver)
			{
				this.ResetCache();
			}
			object obj;
			if (this._cacheSingle.TryGetValue(serviceType, out obj))
			{
				return obj;
			}
			if (!this._serviceTypesSingle.Contains(serviceType))
			{
				throw Error.Argument("serviceType", SRResources.DefaultServices_InvalidServiceType, new object[] { serviceType.Name });
			}
			object service = this._lastKnownDependencyResolver.GetService(serviceType);
			if (!this._cacheSingle.TryGetValue(serviceType, out obj))
			{
				obj = service ?? this._defaultServicesSingle[serviceType];
				this._cacheSingle.TryAdd(serviceType, obj);
			}
			return obj;
		}

		/// <summary>Gets the list of service objects for a given service type.</summary>
		/// <returns>The list of service objects of the specified type, or an empty list if the service is not found.</returns>
		/// <param name="serviceType">The type of service.</param>
		// Token: 0x0600076C RID: 1900 RVA: 0x00018E30 File Offset: 0x00017030
		public override IEnumerable<object> GetServices(Type serviceType)
		{
			if (serviceType == null)
			{
				throw Error.ArgumentNull("serviceType");
			}
			if (this._lastKnownDependencyResolver != this._configuration.DependencyResolver)
			{
				this.ResetCache();
			}
			object[] array;
			if (this._cacheMulti.TryGetValue(serviceType, out array))
			{
				return array;
			}
			if (!this._serviceTypesMulti.Contains(serviceType))
			{
				throw Error.Argument("serviceType", SRResources.DefaultServices_InvalidServiceType, new object[] { serviceType.Name });
			}
			IEnumerable<object> services = this._lastKnownDependencyResolver.GetServices(serviceType);
			if (!this._cacheMulti.TryGetValue(serviceType, out array))
			{
				array = services.Where<object>((object s) => s != null).Concat<object>(this._defaultServicesMulti[serviceType]).ToArray<object>();
				this._cacheMulti.TryAdd(serviceType, array);
			}
			return array;
		}

		/// <summary>Gets the list of service objects for a given service type, and validates the service type.</summary>
		/// <returns>The list of service objects of the specified type.</returns>
		/// <param name="serviceType">The service type.</param>
		// Token: 0x0600076D RID: 1901 RVA: 0x00018F14 File Offset: 0x00017114
		protected override List<object> GetServiceInstances(Type serviceType)
		{
			List<object> list;
			if (!this._defaultServicesMulti.TryGetValue(serviceType, out list))
			{
				throw Error.Argument("serviceType", SRResources.DefaultServices_InvalidServiceType, new object[] { serviceType.Name });
			}
			return list;
		}

		/// <summary>Removes a single-instance service from the default services.</summary>
		/// <param name="serviceType">The type of the service.</param>
		// Token: 0x0600076E RID: 1902 RVA: 0x00018F53 File Offset: 0x00017153
		protected override void ClearSingle(Type serviceType)
		{
			this._defaultServicesSingle[serviceType] = null;
		}

		/// <summary>Replaces a single-instance service object.</summary>
		/// <param name="serviceType">The service type.</param>
		/// <param name="service">The service object that replaces the previous instance.</param>
		// Token: 0x0600076F RID: 1903 RVA: 0x00018F62 File Offset: 0x00017162
		protected override void ReplaceSingle(Type serviceType, object service)
		{
			if (serviceType == null)
			{
				throw Error.ArgumentNull("serviceType");
			}
			this._defaultServicesSingle[serviceType] = service;
		}

		// Token: 0x06000770 RID: 1904 RVA: 0x00018F85 File Offset: 0x00017185
		private void ResetCache()
		{
			this._cacheSingle = new ConcurrentDictionary<Type, object>();
			this._cacheMulti = new ConcurrentDictionary<Type, object[]>();
			this._lastKnownDependencyResolver = this._configuration.DependencyResolver;
		}

		/// <summary>Removes the cached values for a single service type.</summary>
		/// <param name="serviceType">The service type.</param>
		// Token: 0x06000771 RID: 1905 RVA: 0x00018FB0 File Offset: 0x000171B0
		protected override void ResetCache(Type serviceType)
		{
			object obj;
			this._cacheSingle.TryRemove(serviceType, out obj);
			object[] array;
			this._cacheMulti.TryRemove(serviceType, out array);
		}

		// Token: 0x0400021E RID: 542
		private ConcurrentDictionary<Type, object[]> _cacheMulti = new ConcurrentDictionary<Type, object[]>();

		// Token: 0x0400021F RID: 543
		private ConcurrentDictionary<Type, object> _cacheSingle = new ConcurrentDictionary<Type, object>();

		// Token: 0x04000220 RID: 544
		private readonly HttpConfiguration _configuration;

		// Token: 0x04000221 RID: 545
		private readonly Dictionary<Type, object> _defaultServicesSingle = new Dictionary<Type, object>();

		// Token: 0x04000222 RID: 546
		private readonly Dictionary<Type, List<object>> _defaultServicesMulti = new Dictionary<Type, List<object>>();

		// Token: 0x04000223 RID: 547
		private IDependencyResolver _lastKnownDependencyResolver;

		// Token: 0x04000224 RID: 548
		private readonly HashSet<Type> _serviceTypesSingle;

		// Token: 0x04000225 RID: 549
		private readonly HashSet<Type> _serviceTypesMulti;
	}
}
