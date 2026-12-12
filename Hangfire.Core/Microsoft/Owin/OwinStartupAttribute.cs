using System;

namespace Microsoft.Owin
{
	// Token: 0x02000147 RID: 327
	[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
	internal sealed class OwinStartupAttribute : Attribute
	{
		// Token: 0x060008FB RID: 2299 RVA: 0x0001D6BC File Offset: 0x0001B8BC
		public OwinStartupAttribute(Type startupType)
			: this(string.Empty, startupType, string.Empty)
		{
		}

		// Token: 0x060008FC RID: 2300 RVA: 0x0001D6D0 File Offset: 0x0001B8D0
		public OwinStartupAttribute(string friendlyName, Type startupType)
			: this(friendlyName, startupType, string.Empty)
		{
		}

		// Token: 0x060008FD RID: 2301 RVA: 0x0001D6E0 File Offset: 0x0001B8E0
		public OwinStartupAttribute(Type startupType, string methodName)
			: this(string.Empty, startupType, methodName)
		{
		}

		// Token: 0x060008FE RID: 2302 RVA: 0x0001D6F0 File Offset: 0x0001B8F0
		public OwinStartupAttribute(string friendlyName, Type startupType, string methodName)
		{
			if (friendlyName == null)
			{
				throw new ArgumentNullException("friendlyName");
			}
			if (startupType == null)
			{
				throw new ArgumentNullException("startupType");
			}
			if (methodName == null)
			{
				throw new ArgumentNullException("methodName");
			}
			this.FriendlyName = friendlyName;
			this.StartupType = startupType;
			this.MethodName = methodName;
		}

		// Token: 0x170002A6 RID: 678
		// (get) Token: 0x060008FF RID: 2303 RVA: 0x0001D758 File Offset: 0x0001B958
		// (set) Token: 0x06000900 RID: 2304 RVA: 0x0001D760 File Offset: 0x0001B960
		public string FriendlyName { get; private set; }

		// Token: 0x170002A7 RID: 679
		// (get) Token: 0x06000901 RID: 2305 RVA: 0x0001D76C File Offset: 0x0001B96C
		// (set) Token: 0x06000902 RID: 2306 RVA: 0x0001D774 File Offset: 0x0001B974
		public Type StartupType { get; private set; }

		// Token: 0x170002A8 RID: 680
		// (get) Token: 0x06000903 RID: 2307 RVA: 0x0001D780 File Offset: 0x0001B980
		// (set) Token: 0x06000904 RID: 2308 RVA: 0x0001D788 File Offset: 0x0001B988
		public string MethodName { get; private set; }
	}
}
