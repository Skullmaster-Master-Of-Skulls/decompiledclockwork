using System;
using System.Reflection;
using System.Web.Hosting;

namespace System.Web.Compilation
{
	// Token: 0x02000815 RID: 2069
	internal class BuildResultMainCodeAssembly : BuildResultCompiledAssembly
	{
		// Token: 0x06006324 RID: 25380 RVA: 0x0015B4FB File Offset: 0x001596FB
		internal BuildResultMainCodeAssembly()
		{
		}

		// Token: 0x06006325 RID: 25381 RVA: 0x0015B7E5 File Offset: 0x001599E5
		internal BuildResultMainCodeAssembly(Assembly a)
			: base(a)
		{
			this.FindAppInitializeMethod();
		}

		// Token: 0x06006326 RID: 25382 RVA: 0x0015B7F4 File Offset: 0x001599F4
		internal override BuildResultTypeCode GetCode()
		{
			return BuildResultTypeCode.BuildResultMainCodeAssembly;
		}

		// Token: 0x06006327 RID: 25383 RVA: 0x0015B7F8 File Offset: 0x001599F8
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

		// Token: 0x06006328 RID: 25384 RVA: 0x0015B835 File Offset: 0x00159A35
		internal override void SetPreservedAttributes(PreservationFileWriter pfw)
		{
			base.SetPreservedAttributes(pfw);
			if (this._appInitializeMethod != null)
			{
				pfw.SetAttribute("appInitializeClass", this._appInitializeMethod.ReflectedType.FullName);
			}
		}

		// Token: 0x06006329 RID: 25385 RVA: 0x0015B868 File Offset: 0x00159A68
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

		// Token: 0x0600632A RID: 25386 RVA: 0x0015B8EB File Offset: 0x00159AEB
		private MethodInfo FindAppInitializeMethod(Type t)
		{
			return t.GetMethod("AppInitialize", BindingFlags.IgnoreCase | BindingFlags.Static | BindingFlags.Public, null, new Type[0], null);
		}

		// Token: 0x0600632B RID: 25387 RVA: 0x0015B904 File Offset: 0x00159B04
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

		// Token: 0x0400336F RID: 13167
		private const string appInitializeMethodName = "AppInitialize";

		// Token: 0x04003370 RID: 13168
		private MethodInfo _appInitializeMethod;
	}
}
