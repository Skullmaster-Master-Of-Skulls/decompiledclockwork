using System;
using System.Runtime.Serialization;

namespace TechnoPro.ClockWorkServer.Contracts.DTO.ClockWorkServerConnection
{
	// Token: 0x02000886 RID: 2182
	[DataContract(Namespace = "http://tpro.ca")]
	public enum InternetInformationServicesVersionDTO
	{
		// Token: 0x0400106E RID: 4206
		[EnumMember]
		NoInstalled,
		/// <summary>
		/// Internet Information Services 4
		/// </summary>
		/// <remarks>Shipped in NT Option Pack for Windows NT 4</remarks>
		// Token: 0x0400106F RID: 4207
		[EnumMember]
		IIS4,
		/// <summary>
		/// Internet Information Services 5
		/// </summary>
		/// <remarks>Shipped in Windows 2000 Server</remarks>
		// Token: 0x04001070 RID: 4208
		[EnumMember]
		IIS5,
		/// <summary>
		/// Internet Information Services 5.1
		/// </summary>
		/// <remarks>Shipped in Windows XP Professional</remarks>
		// Token: 0x04001071 RID: 4209
		[EnumMember]
		IIS51,
		/// <summary>
		/// Internet Information Services 6
		/// </summary>
		/// <remarks>Shipped in Windows Server 2003</remarks>
		// Token: 0x04001072 RID: 4210
		[EnumMember]
		IIS6,
		/// <summary>
		/// Internet Information Services 7
		/// </summary>
		/// <remarks>Shipped in Windows Vista</remarks>
		// Token: 0x04001073 RID: 4211
		[EnumMember]
		IIS7,
		/// <summary>
		/// Internet Information Services 7.5
		/// </summary>
		/// <remarks>Shipped in Windows 7 and Windows Server 2008</remarks>
		// Token: 0x04001074 RID: 4212
		[EnumMember]
		IIS75,
		/// <summary>
		/// Internet Information Services 8.0
		/// </summary>
		/// <remarks>Shipped in Windows 8 and Windows Server 2012</remarks>
		// Token: 0x04001075 RID: 4213
		[EnumMember]
		IIS8
	}
}
