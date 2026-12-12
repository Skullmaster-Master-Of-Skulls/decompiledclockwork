using System;
using System.ServiceModel;
using TechnoPro.ClockWorkServer.Contracts.DTO.Inventory;
using TechnoPro.ClockWorkServer.Contracts.Faults;
using TechnoPro.Common.Public;
using TechnoPro.Common.WCF.Faults;
using WCFExtrasPlus.Soap;
using WCFExtrasPlus.Wsdl.Documentation;

namespace TechnoPro.ClockWorkServer.Contracts
{
	// Token: 0x02000054 RID: 84
	[ServiceContract(Name = "InventoryCategoryService", Namespace = "http://tpro.ca")]
	[SoapHeaders]
	[XmlComments]
	public interface IInventoryCategory : IService
	{
		/// <summary>
		/// Create a category and asign it to the catalog.
		/// Require inventory administrator permission
		/// </summary>
		// Token: 0x06000281 RID: 641
		[OperationContract]
		[FaultContract(typeof(HeaderNullFault))]
		[FaultContract(typeof(InvalidSessionIdentifierFault))]
		[FaultContract(typeof(PermissionDeniedFault))]
		[SoapHeader("operationDetails", typeof(OperationData), Direction = SoapHeaderDirection.In)]
		CreateCategoryResp CreateCategory(CreateCategoryReq request);

		/// <summary>
		/// Asign a dynamic form to a category if there is not one already asigned
		/// Require inventory administrator permission
		/// </summary>
		// Token: 0x06000282 RID: 642
		[OperationContract]
		[FaultContract(typeof(HeaderNullFault))]
		[FaultContract(typeof(InvalidSessionIdentifierFault))]
		[FaultContract(typeof(PermissionDeniedFault))]
		[SoapHeader("operationDetails", typeof(OperationData), Direction = SoapHeaderDirection.In)]
		AssignCategoryDynamicFormResp AssignCategoryDynamicForm(AssignCategoryDynamicFormReq request);

		/// <summary>
		/// Only allow to delete an empty category (no products in it).
		/// Requires inventory administration permission
		/// </summary>
		// Token: 0x06000283 RID: 643
		[OperationContract]
		[FaultContract(typeof(HeaderNullFault))]
		[FaultContract(typeof(InvalidSessionIdentifierFault))]
		[FaultContract(typeof(PermissionDeniedFault))]
		[SoapHeader("operationDetails", typeof(OperationData), Direction = SoapHeaderDirection.In)]
		DeleteEmptyCategoryResp DeleteEmptyCategory(DeleteEmptyCategoryReq request);

		// Token: 0x06000284 RID: 644
		[OperationContract]
		[FaultContract(typeof(HeaderNullFault))]
		[FaultContract(typeof(InvalidSessionIdentifierFault))]
		[SoapHeader("operationDetails", typeof(OperationData), Direction = SoapHeaderDirection.In)]
		GetCategoryByNameResp GetCategoryByName(GetCategoryByNameReq request);

		// Token: 0x06000285 RID: 645
		[OperationContract]
		[FaultContract(typeof(HeaderNullFault))]
		[FaultContract(typeof(InvalidSessionIdentifierFault))]
		[SoapHeader("operationDetails", typeof(OperationData), Direction = SoapHeaderDirection.In)]
		GetCategoriesByCatalogResp GetCategoriesByCatalog(GetCategoriesByCatalogReq request);
	}
}
