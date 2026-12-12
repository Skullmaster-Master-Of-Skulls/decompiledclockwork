using System;
using System.ServiceModel;
using TechnoPro.Common.Public;
using WCFExtrasPlus.Soap;
using WCFExtrasPlus.Wsdl.Documentation;

namespace TechnoPro.ClockWorkServer.Contracts
{
	/// <summary>
	///  Service to check connection to the server
	/// </summary>
	// Token: 0x02000033 RID: 51
	[ServiceContract(Namespace = "http://tpro.ca")]
	[SoapHeaders]
	[XmlComments]
	public interface IClockWorkServerConnection : IService
	{
		/// <summary>
		/// Check connection between client and server
		/// </summary>
		/// <returns> return 1 </returns>
		// Token: 0x060001A4 RID: 420
		[OperationContract]
		int CheckConnection();
	}
}
