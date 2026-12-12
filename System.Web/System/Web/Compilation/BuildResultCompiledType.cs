using System;
using System.Reflection;
using System.Web.Util;

namespace System.Web.Compilation
{
	// Token: 0x02000817 RID: 2071
	internal class BuildResultCompiledType : BuildResultCompiledAssemblyBase, ITypedWebObjectFactory, IWebObjectFactory
	{
		// Token: 0x06006335 RID: 25397 RVA: 0x0015B7A8 File Offset: 0x001599A8
		internal BuildResultCompiledType()
		{
		}

		// Token: 0x06006336 RID: 25398 RVA: 0x0015BA19 File Offset: 0x00159C19
		internal BuildResultCompiledType(Type t)
		{
			this._builtType = t;
		}

		// Token: 0x06006337 RID: 25399 RVA: 0x00118852 File Offset: 0x00116A52
		internal override BuildResultTypeCode GetCode()
		{
			return BuildResultTypeCode.BuildResultCompiledType;
		}

		// Token: 0x17001C16 RID: 7190
		// (get) Token: 0x06006338 RID: 25400 RVA: 0x0015BA28 File Offset: 0x00159C28
		// (set) Token: 0x06006339 RID: 25401 RVA: 0x00006164 File Offset: 0x00004364
		internal override Assembly ResultAssembly
		{
			get
			{
				return this._builtType.Assembly;
			}
			set
			{
			}
		}

		// Token: 0x17001C17 RID: 7191
		// (get) Token: 0x0600633A RID: 25402 RVA: 0x0015BA35 File Offset: 0x00159C35
		internal override bool HasResultAssembly
		{
			get
			{
				return this._builtType != null;
			}
		}

		// Token: 0x17001C18 RID: 7192
		// (get) Token: 0x0600633B RID: 25403 RVA: 0x0015BA43 File Offset: 0x00159C43
		protected override bool IsGacAssembly
		{
			get
			{
				return !this.IsDelayLoadType && base.IsGacAssembly;
			}
		}

		// Token: 0x17001C19 RID: 7193
		// (get) Token: 0x0600633C RID: 25404 RVA: 0x0015BA58 File Offset: 0x00159C58
		protected override string ShortAssemblyName
		{
			get
			{
				DelayLoadType delayLoadType = this.ResultType as DelayLoadType;
				if (delayLoadType != null)
				{
					return delayLoadType.AssemblyName;
				}
				return base.ShortAssemblyName;
			}
		}

		// Token: 0x17001C1A RID: 7194
		// (get) Token: 0x0600633D RID: 25405 RVA: 0x0015BA87 File Offset: 0x00159C87
		// (set) Token: 0x0600633E RID: 25406 RVA: 0x0015BA8F File Offset: 0x00159C8F
		internal Type ResultType
		{
			get
			{
				return this._builtType;
			}
			set
			{
				this._builtType = value;
			}
		}

		// Token: 0x17001C1B RID: 7195
		// (get) Token: 0x0600633F RID: 25407 RVA: 0x0015BA98 File Offset: 0x00159C98
		private string FullResultTypeName
		{
			get
			{
				DelayLoadType delayLoadType = this.ResultType as DelayLoadType;
				if (delayLoadType != null)
				{
					return delayLoadType.TypeName;
				}
				return this.ResultType.FullName;
			}
		}

		// Token: 0x17001C1C RID: 7196
		// (get) Token: 0x06006340 RID: 25408 RVA: 0x0015BACC File Offset: 0x00159CCC
		internal bool IsDelayLoadType
		{
			get
			{
				return this.ResultType is DelayLoadType;
			}
		}

		// Token: 0x06006341 RID: 25409 RVA: 0x0015BADC File Offset: 0x00159CDC
		internal static bool UsesDelayLoadType(BuildResult result)
		{
			BuildResultCompiledType buildResultCompiledType = result as BuildResultCompiledType;
			return buildResultCompiledType != null && buildResultCompiledType.IsDelayLoadType;
		}

		// Token: 0x06006342 RID: 25410 RVA: 0x0015BAFC File Offset: 0x00159CFC
		public object CreateInstance()
		{
			if (!this._triedToGetInstObj)
			{
				this._instObj = ObjectFactoryCodeDomTreeGenerator.GetFastObjectCreationDelegate(this.ResultType);
				this._triedToGetInstObj = true;
			}
			if (this._instObj == null)
			{
				return HttpRuntime.CreatePublicInstanceByWebObjectActivator(this.ResultType);
			}
			return this._instObj();
		}

		// Token: 0x17001C1D RID: 7197
		// (get) Token: 0x06006343 RID: 25411 RVA: 0x0015BB48 File Offset: 0x00159D48
		public virtual Type InstantiatedType
		{
			get
			{
				return this.ResultType;
			}
		}

		// Token: 0x06006344 RID: 25412 RVA: 0x0015BB50 File Offset: 0x00159D50
		protected override void ComputeHashCode(HashCodeCombiner hashCodeCombiner)
		{
			base.ComputeHashCode(hashCodeCombiner);
			if (base.VirtualPath != null)
			{
				VirtualPath parent = base.VirtualPath.Parent;
				Assembly localResourcesAssembly = BuildManager.GetLocalResourcesAssembly(parent);
				if (localResourcesAssembly != null)
				{
					hashCodeCombiner.AddFile(localResourcesAssembly.Location);
				}
			}
		}

		// Token: 0x06006345 RID: 25413 RVA: 0x0015BB9C File Offset: 0x00159D9C
		internal override void GetPreservedAttributes(PreservationFileReader pfr)
		{
			base.GetPreservedAttributes(pfr);
			Assembly preservedAssembly = BuildResultCompiledAssemblyBase.GetPreservedAssembly(pfr);
			string attribute = pfr.GetAttribute("type");
			this.ResultType = preservedAssembly.GetType(attribute, true);
		}

		// Token: 0x06006346 RID: 25414 RVA: 0x0015BBD1 File Offset: 0x00159DD1
		internal override void SetPreservedAttributes(PreservationFileWriter pfw)
		{
			base.SetPreservedAttributes(pfw);
			pfw.SetAttribute("type", this.FullResultTypeName);
		}

		// Token: 0x04003372 RID: 13170
		private InstantiateObject _instObj;

		// Token: 0x04003373 RID: 13171
		private bool _triedToGetInstObj;

		// Token: 0x04003374 RID: 13172
		private Type _builtType;
	}
}
