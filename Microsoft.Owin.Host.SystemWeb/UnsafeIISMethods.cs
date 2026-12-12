using System;
using System.Reflection;

namespace Microsoft.Owin.Host.SystemWeb
{
	// Token: 0x02000036 RID: 54
	internal static class UnsafeIISMethods
	{
		// Token: 0x17000090 RID: 144
		// (get) Token: 0x0600024A RID: 586 RVA: 0x0000C7B8 File Offset: 0x0000A9B8
		public static bool RequestedAppDomainRestart
		{
			get
			{
				return UnsafeIISMethods.IIS.Value.CheckConfigChanged != null && !UnsafeIISMethods.IIS.Value.CheckConfigChanged();
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x0600024B RID: 587 RVA: 0x0000C7E4 File Offset: 0x0000A9E4
		public static bool CanDetectAppDomainRestart
		{
			get
			{
				return UnsafeIISMethods.IIS.Value.CheckConfigChanged != null;
			}
		}

		// Token: 0x040000E2 RID: 226
		private static readonly Lazy<UnsafeIISMethods.UnsafeIISMethodsWrapper> IIS = new Lazy<UnsafeIISMethods.UnsafeIISMethodsWrapper>(() => new UnsafeIISMethods.UnsafeIISMethodsWrapper());

		// Token: 0x02000037 RID: 55
		private class UnsafeIISMethodsWrapper
		{
			// Token: 0x0600024E RID: 590 RVA: 0x0000C82C File Offset: 0x0000AA2C
			public UnsafeIISMethodsWrapper()
			{
				Type type = Type.GetType("System.Web.Hosting.UnsafeIISMethods, System.Web, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a");
				if (type == null)
				{
					return;
				}
				MethodInfo method = type.GetMethod("MgdHasConfigChanged", BindingFlags.Static | BindingFlags.NonPublic);
				if (method == null)
				{
					return;
				}
				try
				{
					this.CheckConfigChanged = (Func<bool>)Delegate.CreateDelegate(typeof(Func<bool>), method);
				}
				catch (ArgumentException)
				{
				}
				catch (MissingMethodException)
				{
				}
				catch (MethodAccessException)
				{
				}
			}

			// Token: 0x17000092 RID: 146
			// (get) Token: 0x0600024F RID: 591 RVA: 0x0000C8BC File Offset: 0x0000AABC
			// (set) Token: 0x06000250 RID: 592 RVA: 0x0000C8C4 File Offset: 0x0000AAC4
			public Func<bool> CheckConfigChanged { get; private set; }
		}
	}
}
