using System;
using System.Collections;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x0200053D RID: 1341
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	internal sealed class DelegatingTypeDescriptionProvider : TypeDescriptionProvider
	{
		// Token: 0x06003280 RID: 12928 RVA: 0x000E1C2B File Offset: 0x000DFE2B
		internal DelegatingTypeDescriptionProvider(Type type)
		{
			this._type = type;
		}

		// Token: 0x17000C5A RID: 3162
		// (get) Token: 0x06003281 RID: 12929 RVA: 0x000E1C3A File Offset: 0x000DFE3A
		internal TypeDescriptionProvider Provider
		{
			get
			{
				return TypeDescriptor.GetProviderRecursive(this._type);
			}
		}

		// Token: 0x06003282 RID: 12930 RVA: 0x000E1C47 File Offset: 0x000DFE47
		public override object CreateInstance(IServiceProvider provider, Type objectType, Type[] argTypes, object[] args)
		{
			return this.Provider.CreateInstance(provider, objectType, argTypes, args);
		}

		// Token: 0x06003283 RID: 12931 RVA: 0x000E1C59 File Offset: 0x000DFE59
		public override IDictionary GetCache(object instance)
		{
			return this.Provider.GetCache(instance);
		}

		// Token: 0x06003284 RID: 12932 RVA: 0x000E1C67 File Offset: 0x000DFE67
		public override string GetFullComponentName(object component)
		{
			return this.Provider.GetFullComponentName(component);
		}

		// Token: 0x06003285 RID: 12933 RVA: 0x000E1C75 File Offset: 0x000DFE75
		public override ICustomTypeDescriptor GetExtendedTypeDescriptor(object instance)
		{
			return this.Provider.GetExtendedTypeDescriptor(instance);
		}

		// Token: 0x06003286 RID: 12934 RVA: 0x000E1C83 File Offset: 0x000DFE83
		protected internal override IExtenderProvider[] GetExtenderProviders(object instance)
		{
			return this.Provider.GetExtenderProviders(instance);
		}

		// Token: 0x06003287 RID: 12935 RVA: 0x000E1C91 File Offset: 0x000DFE91
		public override Type GetReflectionType(Type objectType, object instance)
		{
			return this.Provider.GetReflectionType(objectType, instance);
		}

		// Token: 0x06003288 RID: 12936 RVA: 0x000E1CA0 File Offset: 0x000DFEA0
		public override Type GetRuntimeType(Type objectType)
		{
			return this.Provider.GetRuntimeType(objectType);
		}

		// Token: 0x06003289 RID: 12937 RVA: 0x000E1CAE File Offset: 0x000DFEAE
		public override ICustomTypeDescriptor GetTypeDescriptor(Type objectType, object instance)
		{
			return this.Provider.GetTypeDescriptor(objectType, instance);
		}

		// Token: 0x0600328A RID: 12938 RVA: 0x000E1CBD File Offset: 0x000DFEBD
		public override bool IsSupportedType(Type type)
		{
			return this.Provider.IsSupportedType(type);
		}

		// Token: 0x04002966 RID: 10598
		private Type _type;
	}
}
