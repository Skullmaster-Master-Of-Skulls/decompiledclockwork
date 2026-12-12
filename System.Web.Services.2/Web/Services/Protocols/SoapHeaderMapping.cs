using System;
using System.Reflection;
using System.Security.Permissions;

namespace System.Web.Services.Protocols
{
	/// <summary>The <see cref="T:System.Web.Services.Protocols.SoapHeaderMapping" /> class represents a SOAP header mapping.</summary>
	// Token: 0x02000107 RID: 263
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	public sealed class SoapHeaderMapping
	{
		// Token: 0x0600090B RID: 2315 RVA: 0x000020FD File Offset: 0x000002FD
		internal SoapHeaderMapping()
		{
		}

		/// <summary>Gets a <see cref="T:System.Type" /> that represents the type of the SOAP header mapping.</summary>
		/// <returns>A <see cref="T:System.Type" /> that represents the type of the SOAP header mapping.</returns>
		// Token: 0x17000268 RID: 616
		// (get) Token: 0x0600090C RID: 2316 RVA: 0x0003FA46 File Offset: 0x0003DC46
		public Type HeaderType
		{
			get
			{
				return this.headerType;
			}
		}

		/// <summary>Gets a <see cref="T:System.Boolean" /> value that indicates whether the SOAP header mapping repeats.</summary>
		/// <returns>
		///     <see langword="true" /> if the SOAP header mapping repeats; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000269 RID: 617
		// (get) Token: 0x0600090D RID: 2317 RVA: 0x0003FA4E File Offset: 0x0003DC4E
		public bool Repeats
		{
			get
			{
				return this.repeats;
			}
		}

		/// <summary>Gets a <see cref="T:System.Boolean" /> value that indicates whether the SOAP header mapping is custom-defined.</summary>
		/// <returns>
		///     <see langword="true" /> if the SOAP header mapping is custom-defined; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700026A RID: 618
		// (get) Token: 0x0600090E RID: 2318 RVA: 0x0003FA56 File Offset: 0x0003DC56
		public bool Custom
		{
			get
			{
				return this.custom;
			}
		}

		/// <summary>Gets a <see cref="T:System.Web.Services.Protocols.SoapHeaderDirection" /> value that indicates the direction of the SOAP header mapping.</summary>
		/// <returns>A <see cref="T:System.Web.Services.Protocols.SoapHeaderDirection" /> value that indicates the direction of the SOAP header mapping.</returns>
		// Token: 0x1700026B RID: 619
		// (get) Token: 0x0600090F RID: 2319 RVA: 0x0003FA5E File Offset: 0x0003DC5E
		public SoapHeaderDirection Direction
		{
			get
			{
				return this.direction;
			}
		}

		/// <summary>Gets the <see cref="T:System.Reflection.MemberInfo" /> associated with the SOAP header mapping.</summary>
		/// <returns>The <see cref="T:System.Reflection.MemberInfo" /> associated with the SOAP header mapping.</returns>
		// Token: 0x1700026C RID: 620
		// (get) Token: 0x06000910 RID: 2320 RVA: 0x0003FA66 File Offset: 0x0003DC66
		public MemberInfo MemberInfo
		{
			get
			{
				return this.memberInfo;
			}
		}

		// Token: 0x04000587 RID: 1415
		internal Type headerType;

		// Token: 0x04000588 RID: 1416
		internal bool repeats;

		// Token: 0x04000589 RID: 1417
		internal bool custom;

		// Token: 0x0400058A RID: 1418
		internal SoapHeaderDirection direction;

		// Token: 0x0400058B RID: 1419
		internal MemberInfo memberInfo;
	}
}
