using System;
using System.Security.Permissions;

namespace System.Web.Services.Protocols
{
	/// <summary>Provides an abstract base class for all readers and writers for Web services and clients implemented using HTTP but without SOAP.</summary>
	// Token: 0x020000E5 RID: 229
	public abstract class MimeFormatter
	{
		/// <summary>When overridden in a derived class, returns an initializer for the specified method.</summary>
		/// <param name="methodInfo">A <see cref="T:System.Web.Services.Protocols.LogicalMethodInfo" /> that specifies the Web method for which the initializer is obtained.</param>
		/// <returns>An <see cref="T:System.Object" /> that contains the initializer for the specified method.</returns>
		// Token: 0x060007C7 RID: 1991
		public abstract object GetInitializer(LogicalMethodInfo methodInfo);

		/// <summary>When overridden in a derived class, initializes an instance.</summary>
		/// <param name="initializer">An object of a type appropriate to the particular class that is implementing the method. </param>
		// Token: 0x060007C8 RID: 1992
		public abstract void Initialize(object initializer);

		/// <summary>When overridden in a derived class, returns an array of initializer objects corresponding to an input array of method definitions.</summary>
		/// <param name="methodInfos">An array of Web methods where, for each method, the object of the corresponding index in the returned initializer array is obtained.</param>
		/// <returns>An array of initializer objects corresponding to the input array of method definitions.</returns>
		// Token: 0x060007C9 RID: 1993 RVA: 0x0003A5F8 File Offset: 0x000387F8
		public virtual object[] GetInitializers(LogicalMethodInfo[] methodInfos)
		{
			object[] array = new object[methodInfos.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = this.GetInitializer(methodInfos[i]);
			}
			return array;
		}

		/// <summary>Returns an initializer for the specified method.</summary>
		/// <param name="type">The Type, derived from <see cref="T:System.Web.Services.Protocols.MimeFormatter" />,- for which an initializer is obtained.</param>
		/// <param name="methodInfo">A <see cref="T:System.Web.Services.Protocols.LogicalMethodInfo" /> that specifies the Web method for which the initializer is obtained.</param>
		/// <returns>A <see cref="T:System.Object" /> object that contains the initializer for the specified method.</returns>
		// Token: 0x060007CA RID: 1994 RVA: 0x0003A629 File Offset: 0x00038829
		[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
		public static object GetInitializer(Type type, LogicalMethodInfo methodInfo)
		{
			return ((MimeFormatter)Activator.CreateInstance(type)).GetInitializer(methodInfo);
		}

		/// <summary>Returns an array of initializer objects corresponding to an input array of method definitions for a specified class derived from <see cref="T:System.Web.Services.Protocols.MimeFormatter" />.</summary>
		/// <param name="type">The Type, derived from <see cref="T:System.Web.Services.Protocols.MimeFormatter" />, for which initializers are obtained.</param>
		/// <param name="methodInfos">An array of type <see cref="T:System.Web.Services.Protocols.LogicalMethodInfo" /> that specifies the Web methods for which the initializers are obtained.</param>
		/// <returns>An array of initializer objects corresponding to the input array of method definitions for a specified class derived from <see cref="T:System.Web.Services.Protocols.MimeFormatter" />.</returns>
		// Token: 0x060007CB RID: 1995 RVA: 0x0003A63C File Offset: 0x0003883C
		[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
		public static object[] GetInitializers(Type type, LogicalMethodInfo[] methodInfos)
		{
			return ((MimeFormatter)Activator.CreateInstance(type)).GetInitializers(methodInfos);
		}

		/// <summary>Creates and initializes an instance of a concrete class derived from <see cref="T:System.Web.Services.Protocols.MimeFormatter" />.</summary>
		/// <param name="type">The Type, derived from <see cref="T:System.Web.Services.Protocols.MimeFormatter" />, of which to create an instance.</param>
		/// <param name="initializer">An object used to initialize the instance obtained earlier through the derived class's implementation of the <see cref="M:System.Web.Services.Protocols.MimeFormatter.GetInitializer(System.Web.Services.Protocols.LogicalMethodInfo)" /> method.</param>
		/// <returns>A <see cref="T:System.Web.Services.Protocols.MimeFormatter" /> object.</returns>
		// Token: 0x060007CC RID: 1996 RVA: 0x0003A650 File Offset: 0x00038850
		[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
		public static MimeFormatter CreateInstance(Type type, object initializer)
		{
			MimeFormatter mimeFormatter = (MimeFormatter)Activator.CreateInstance(type);
			mimeFormatter.Initialize(initializer);
			return mimeFormatter;
		}
	}
}
