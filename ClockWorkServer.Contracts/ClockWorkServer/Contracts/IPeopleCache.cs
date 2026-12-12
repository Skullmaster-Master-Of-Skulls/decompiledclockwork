using System;
using System.ServiceModel;
using TechnoPro.ClockWorkServer.Contracts.DTO.People;
using TechnoPro.Common.Public;

namespace TechnoPro.ClockWorkServer.Contracts
{
	/// <summary>
	/// Service for adding all users to cache
	/// </summary>
	/// <remarks>
	/// This is a one-way service only.
	/// For use in Msmq-based services
	/// </remarks>
	// Token: 0x02000071 RID: 113
	[ServiceContract]
	public interface IPeopleCache : IService
	{
		// Token: 0x0600035E RID: 862
		[OperationContract(IsOneWay = true)]
		void LoadAllUserObjectsIntoCache(LoadAllUserObjectsIntoCacheReq request);
	}
}
