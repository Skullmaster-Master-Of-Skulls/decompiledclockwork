using System;
using System.Reflection;
using System.Web.Hosting;

namespace System.Web.Compilation
{
	// Token: 0x02000147 RID: 327
	internal class BuildResultMainCodeAssembly : BuildResultCompiledAssembly
	{
		// Token: 0x06000F46 RID: 3910 RVA: 0x00044C24 File Offset: 0x00043C24
		internal BuildResultMainCodeAssembly()
		{
		}

		// Token: 0x06000F47 RID: 3911 RVA: 0x00044C2C File Offset: 0x00043C2C
		internal BuildResultMainCodeAssembly(Assembly a)
			: base(a)
		{
			this.FindAppInitializeMethod();
		}

		// Token: 0x06000F48 RID: 3912 RVA: 0x00044C3B File Offset: 0x00043C3B
		internal override BuildResultTypeCode GetCode()
		{
			return BuildResultTypeCode.BuildResultMainCodeAssembly;
		}

		// Token: 0x06000F49 RID: 3913 RVA: 0x00044C40 File Offset: 0x00043C40
		internal override void GetPreservedAttributes(PreservationFileReader pfr)
		{
			base.GetPreservedAttributes(pfr);
			string attribute = pfr.GetAttribute("appInitializeClass");
			if (attribute != null)
			{
				Type type = this.ResultAssembly.GetType(attribute);
				this._appInitializeMethod = this.FindAppInitializeMethod(type);
			}
		}

		// Token: 0x06000F4A RID: 3914 RVA: 0x00044C7D File Offset: 0x00043C7D
		internal override void SetPreservedAttributes(PreservationFileWriter pfw)
		{
			base.SetPreservedAttributes(pfw);
			if (this._appInitializeMethod != null)
			{
				pfw.SetAttribute("appInitializeClass", this._appInitializeMethod.ReflectedType.FullName);
			}
		}

		// Token: 0x06000F4B RID: 3915 RVA: 0x00044CAC File Offset: 0x00043CAC
		private void FindAppInitializeMethod()
		{
			foreach (Type type in this.ResultAssembly.GetExportedTypes())
			{
				MethodInfo methodInfo = this.FindAppInitializeMethod(type);
				if (methodInfo != null)
				{
					if (this._appInitializeMethod != null)
					{
						throw new HttpException(SR.GetString("Duplicate_appinitialize", new object[]
						{
							this._appInitializeMethod.ReflectedType.FullName,
							type.FullName
						}));
					}
					this._appInitializeMethod = methodInfo;
				}
			}
		}

		// Token: 0x06000F4C RID: 3916 RVA: 0x00044D29 File Offset: 0x00043D29
		private MethodInfo FindAppInitializeMethod(Type t)
		{
			return t.GetMethod("AppInitialize", BindingFlags.IgnoreCase | BindingFlags.Static | BindingFlags.Public, null, new Type[0], null);
		}

		// Token: 0x06000F4D RID: 3917 RVA: 0x00044D40 File Offset: 0x00043D40
		internal void CallAppInitializeMethod()
		{
			if (this._appInitializeMethod != null)
			{
				using (new ApplicationImpersonationContext())
				{
					using (HostingEnvironment.SetCultures())
					{
						this._appInitializeMethod.Invoke(null, null);
					}
				}
			}
		}

		// Token: 0x040015E1 RID: 5601
		private const string appInitializeMethodName = "AppInitialize";

		// Token: 0x040015E2 RID: 5602
		private MethodInfo _appInitializeMethod;
	}
}
