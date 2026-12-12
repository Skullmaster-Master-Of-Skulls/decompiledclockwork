using System;
using System.Security.Permissions;

namespace System.Web.Services.Description
{
	/// <summary>Provides a common interface and functionality for classes to add SOAP extension information to a <see cref="T:System.Web.Services.Description.ServiceDescription" /> object on a per-method basis.</summary>
	// Token: 0x02000087 RID: 135
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	public abstract class SoapExtensionReflector
	{
		/// <summary>
		///     <see langword="Abstract" /> method that a derived class must implement to add SOAP extension information to a <see cref="T:System.Web.Services.Description.ServiceDescription" /> object on a per-method basis.</summary>
		// Token: 0x060004C8 RID: 1224
		public abstract void ReflectMethod();

		/// <summary>Generates service-specific description information that gets placed in a <see cref="T:System.Web.Services.Description.ServiceDescription" /> object corresponding to a binding.</summary>
		// Token: 0x060004C9 RID: 1225 RVA: 0x0000722D File Offset: 0x0000542D
		public virtual void ReflectDescription()
		{
		}

		/// <summary>Gets or sets the instance of a class derived from the abstract <see cref="T:System.Web.Services.Description.ProtocolReflector" /> class that invokes the <see cref="M:System.Web.Services.Description.SoapExtensionReflector.ReflectMethod" /> method.</summary>
		/// <returns>The instance of a class derived from the abstract <see cref="T:System.Web.Services.Description.ProtocolReflector" /> class that invokes the <see cref="M:System.Web.Services.Description.SoapExtensionReflector.ReflectMethod" /> method.</returns>
		// Token: 0x17000146 RID: 326
		// (get) Token: 0x060004CA RID: 1226 RVA: 0x0002AC4A File Offset: 0x00028E4A
		// (set) Token: 0x060004CB RID: 1227 RVA: 0x0002AC52 File Offset: 0x00028E52
		public ProtocolReflector ReflectionContext
		{
			get
			{
				return this.protocolReflector;
			}
			set
			{
				this.protocolReflector = value;
			}
		}

		// Token: 0x040003FA RID: 1018
		private ProtocolReflector protocolReflector;
	}
}
