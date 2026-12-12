using System;

namespace System.Web.Services.Protocols
{
	// Token: 0x02000112 RID: 274
	internal class SoapReflectedExtension : IComparable
	{
		// Token: 0x06000954 RID: 2388 RVA: 0x00040905 File Offset: 0x0003EB05
		internal SoapReflectedExtension(Type type, SoapExtensionAttribute attribute)
			: this(type, attribute, attribute.Priority)
		{
		}

		// Token: 0x06000955 RID: 2389 RVA: 0x00040918 File Offset: 0x0003EB18
		internal SoapReflectedExtension(Type type, SoapExtensionAttribute attribute, int priority)
		{
			if (priority < 0)
			{
				throw new ArgumentException(Res.GetString("WebConfigInvalidExtensionPriority", new object[] { priority }), "priority");
			}
			this.type = type;
			this.attribute = attribute;
			this.priority = priority;
		}

		// Token: 0x06000956 RID: 2390 RVA: 0x00040968 File Offset: 0x0003EB68
		internal SoapExtension CreateInstance(object initializer)
		{
			SoapExtension soapExtension = (SoapExtension)Activator.CreateInstance(this.type);
			soapExtension.Initialize(initializer);
			return soapExtension;
		}

		// Token: 0x06000957 RID: 2391 RVA: 0x00040990 File Offset: 0x0003EB90
		internal object GetInitializer(LogicalMethodInfo methodInfo)
		{
			SoapExtension soapExtension = (SoapExtension)Activator.CreateInstance(this.type);
			return soapExtension.GetInitializer(methodInfo, this.attribute);
		}

		// Token: 0x06000958 RID: 2392 RVA: 0x000409BC File Offset: 0x0003EBBC
		internal object GetInitializer(Type serviceType)
		{
			SoapExtension soapExtension = (SoapExtension)Activator.CreateInstance(this.type);
			return soapExtension.GetInitializer(serviceType);
		}

		// Token: 0x06000959 RID: 2393 RVA: 0x000409E4 File Offset: 0x0003EBE4
		internal static object[] GetInitializers(LogicalMethodInfo methodInfo, SoapReflectedExtension[] extensions)
		{
			object[] array = new object[extensions.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = extensions[i].GetInitializer(methodInfo);
			}
			return array;
		}

		// Token: 0x0600095A RID: 2394 RVA: 0x00040A18 File Offset: 0x0003EC18
		internal static object[] GetInitializers(Type serviceType, SoapReflectedExtension[] extensions)
		{
			object[] array = new object[extensions.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = extensions[i].GetInitializer(serviceType);
			}
			return array;
		}

		// Token: 0x0600095B RID: 2395 RVA: 0x00040A49 File Offset: 0x0003EC49
		public int CompareTo(object o)
		{
			return this.priority - ((SoapReflectedExtension)o).priority;
		}

		// Token: 0x040005B2 RID: 1458
		private Type type;

		// Token: 0x040005B3 RID: 1459
		private SoapExtensionAttribute attribute;

		// Token: 0x040005B4 RID: 1460
		private int priority;
	}
}
