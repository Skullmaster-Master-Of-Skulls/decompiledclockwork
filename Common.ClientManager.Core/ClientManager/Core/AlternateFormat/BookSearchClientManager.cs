using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TechnoPro.ClockWorkServer.Client.ServiceFactory;
using TechnoPro.ClockWorkServer.Contracts;
using TechnoPro.ClockWorkServer.Contracts.DTO.AlternativeFormat.BookSearch;
using TechnoPro.Common.ClientManager.ICore;
using TechnoPro.Common.ClientManager.ICore.AlternateFormat;
using TechnoPro.Common.Core.AlternativeFormat.BookSearch;
using TechnoPro.Common.Core.Mappers.AlternativeFormat.BookSearch;
using TechnoPro.Common.ICore.AlternativeFormat.BookSearch;
using TechnoPro.Common.Public;
using TechnoPro.Common.Public.Entities;
using TechnoPro.Common.Public.Entities.AlternativeFormat.BookSearch;
using TechnoPro.Common.Unity.IoC;

namespace TechnoPro.Common.ClientManager.Core.AlternateFormat
{
	// Token: 0x0200009C RID: 156
	public class BookSearchClientManager : IBookSearchClientManager, IWebService
	{
		// Token: 0x060005C9 RID: 1481 RVA: 0x00019934 File Offset: 0x00017B34
		public IList<EBookSearchResultDTO> SearchForVolumes(EBookSearchRequestDTO bRequest)
		{
			List<EBookSearchResultDTO> list = new List<EBookSearchResultDTO>();
			SearchForVolumesReq searchForVolumesReq = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<SearchForVolumesReq>();
			bool flag = bRequest.SearchProviderType.HasFlag(eBookSearchProviderType.ExternalOnly);
			if (flag)
			{
				IBookSearchManager bookSearchManager = new BookSearchManager(new OperationContext
				{
					TenantId = searchForVolumesReq.TenantId,
					AppContext = searchForVolumesReq.ApplicationContext,
					WhoAmI = searchForVolumesReq.WhoAmI
				});
				EBookSearchRequest ebookSearchRequest = bRequest.ToDomainObject();
				ebookSearchRequest.SearchProviderType = eBookSearchProviderType.ExternalOnly;
				list.AddRange(bookSearchManager.SearchForVolumes(ebookSearchRequest).ToDTO());
			}
			bool flag2 = bRequest.SearchProviderType.HasFlag(eBookSearchProviderType.LocalOnly);
			if (flag2)
			{
				bRequest.SearchProviderType = eBookSearchProviderType.LocalOnly;
				searchForVolumesReq.BookSearchRequest = bRequest;
				list.AddRange(ClientServiceFactory.GetClientInstance<IBookSearch>().SearchForVolumes(searchForVolumesReq).BookSearchResult);
			}
			return list;
		}

		// Token: 0x060005CA RID: 1482 RVA: 0x00019A14 File Offset: 0x00017C14
		public async Task<IList<EBookSearchResultDTO>> SearchForVolumesAsync(EBookSearchRequestDTO bRequest)
		{
			List<EBookSearchResultDTO> volumes = new List<EBookSearchResultDTO>();
			SearchForVolumesReq request = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<SearchForVolumesReq>();
			List<Task> tasks = new List<Task>();
			bool flag = bRequest.SearchProviderType.HasFlag(eBookSearchProviderType.ExternalOnly);
			if (flag)
			{
				IBookSearchManager bookSearchManager = new BookSearchManager(new OperationContext
				{
					TenantId = request.TenantId,
					AppContext = request.ApplicationContext,
					WhoAmI = request.WhoAmI
				});
				EBookSearchRequest req = bRequest.ToDomainObject();
				req.SearchProviderType = eBookSearchProviderType.ExternalOnly;
				tasks.Add(bookSearchManager.SearchForVolumesAsync(req).ContinueWith(delegate(Task<IList<EBookSearchResult>> res)
				{
					volumes.AddRange(res.Result.ToDTO());
				}));
				bookSearchManager = null;
				req = null;
			}
			bool flag2 = bRequest.SearchProviderType.HasFlag(eBookSearchProviderType.LocalOnly);
			if (flag2)
			{
				bRequest.SearchProviderType = eBookSearchProviderType.LocalOnly;
				request.BookSearchRequest = bRequest;
				tasks.Add(ClientServiceFactory.GetClientInstance<IBookSearch>().SearchForVolumesAsync(request).ContinueWith(delegate(Task<SearchForVolumesResp> res2)
				{
					volumes.AddRange(res2.Result.BookSearchResult);
				}));
			}
			await Task.WhenAll(tasks.ToArray());
			return volumes;
		}

		// Token: 0x060005CB RID: 1483 RVA: 0x00019A60 File Offset: 0x00017C60
		public EBookSearchResultDTO GetVolumeByISBN(string isbn, eBookSearchProviderType searchType = eBookSearchProviderType.All)
		{
			GetVolumeByISBNReq getVolumeByISBNReq = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<GetVolumeByISBNReq>();
			bool flag = searchType.HasFlag(eBookSearchProviderType.ExternalOnly);
			if (flag)
			{
				IBookSearchManager bookSearchManager = new BookSearchManager(new OperationContext
				{
					TenantId = getVolumeByISBNReq.TenantId,
					AppContext = getVolumeByISBNReq.ApplicationContext,
					WhoAmI = getVolumeByISBNReq.WhoAmI
				});
				EBookSearchResult volumeByISBN = bookSearchManager.GetVolumeByISBN(isbn, eBookSearchProviderType.ExternalOnly);
				bool flag2 = volumeByISBN != null;
				if (flag2)
				{
					return volumeByISBN.ToDTO();
				}
			}
			bool flag3 = searchType.HasFlag(eBookSearchProviderType.LocalOnly);
			EBookSearchResultDTO ebookSearchResultDTO;
			if (flag3)
			{
				getVolumeByISBNReq.ISBN = isbn;
				getVolumeByISBNReq.SearchType = eBookSearchProviderType.LocalOnly;
				ebookSearchResultDTO = ClientServiceFactory.GetClientInstance<IBookSearch>().GetVolumeByISBN(getVolumeByISBNReq).BookSearchResult;
			}
			else
			{
				ebookSearchResultDTO = null;
			}
			return ebookSearchResultDTO;
		}

		// Token: 0x060005CC RID: 1484 RVA: 0x00019B24 File Offset: 0x00017D24
		public async Task<EBookSearchResultDTO> GetVolumeByISBNAsync(string isbn, eBookSearchProviderType searchType = eBookSearchProviderType.All)
		{
			GetVolumeByISBNReq request = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<GetVolumeByISBNReq>();
			bool flag = searchType.HasFlag(eBookSearchProviderType.ExternalOnly);
			if (flag)
			{
				IBookSearchManager bookSearchManager = new BookSearchManager(new OperationContext
				{
					TenantId = request.TenantId,
					AppContext = request.ApplicationContext,
					WhoAmI = request.WhoAmI
				});
				EBookSearchResult ebookSearchResult = await bookSearchManager.GetVolumeByISBNAsync(isbn, eBookSearchProviderType.ExternalOnly).ConfigureAwait(false);
				EBookSearchResult result = ebookSearchResult;
				ebookSearchResult = null;
				if (result != null)
				{
					return result.ToDTO();
				}
				bookSearchManager = null;
				result = null;
			}
			EBookSearchResultDTO ebookSearchResultDTO;
			if (searchType.HasFlag(eBookSearchProviderType.LocalOnly))
			{
				request.ISBN = isbn;
				request.SearchType = eBookSearchProviderType.LocalOnly;
				GetVolumeByISBNResp getVolumeByISBNResp = await ClientServiceFactory.GetClientInstance<IBookSearch>().GetVolumeByISBNAsync(request).ConfigureAwait(false);
				GetVolumeByISBNResp result2 = getVolumeByISBNResp;
				getVolumeByISBNResp = null;
				ebookSearchResultDTO = result2.BookSearchResult;
			}
			else
			{
				ebookSearchResultDTO = null;
			}
			return ebookSearchResultDTO;
		}

		// Token: 0x060005CD RID: 1485 RVA: 0x00019B78 File Offset: 0x00017D78
		public EBookSearchResultDTO GetVolumeById(string id, eBookSearchProviderType searchType = eBookSearchProviderType.All)
		{
			GetVolumeByIdReq getVolumeByIdReq = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<GetVolumeByIdReq>();
			bool flag = searchType.HasFlag(eBookSearchProviderType.ExternalOnly);
			if (flag)
			{
				IBookSearchManager bookSearchManager = new BookSearchManager(new OperationContext
				{
					TenantId = getVolumeByIdReq.TenantId,
					AppContext = getVolumeByIdReq.ApplicationContext,
					WhoAmI = getVolumeByIdReq.WhoAmI
				});
				EBookSearchResult volumeById = bookSearchManager.GetVolumeById(id, eBookSearchProviderType.ExternalOnly);
				bool flag2 = volumeById != null;
				if (flag2)
				{
					return volumeById.ToDTO();
				}
			}
			bool flag3 = searchType.HasFlag(eBookSearchProviderType.LocalOnly);
			EBookSearchResultDTO ebookSearchResultDTO;
			if (flag3)
			{
				getVolumeByIdReq.Id = id;
				getVolumeByIdReq.SearchType = searchType;
				ebookSearchResultDTO = ClientServiceFactory.GetClientInstance<IBookSearch>().GetVolumeById(getVolumeByIdReq).BookSearchResult;
			}
			else
			{
				ebookSearchResultDTO = null;
			}
			return ebookSearchResultDTO;
		}

		// Token: 0x060005CE RID: 1486 RVA: 0x00019C3C File Offset: 0x00017E3C
		public async Task<EBookSearchResultDTO> GetVolumeByIdAsync(string id, eBookSearchProviderType searchType = eBookSearchProviderType.All)
		{
			GetVolumeByIdReq request = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<GetVolumeByIdReq>();
			bool flag = searchType.HasFlag(eBookSearchProviderType.ExternalOnly);
			if (flag)
			{
				IBookSearchManager bookSearchManager = new BookSearchManager(new OperationContext
				{
					TenantId = request.TenantId,
					AppContext = request.ApplicationContext,
					WhoAmI = request.WhoAmI
				});
				EBookSearchResult ebookSearchResult = await bookSearchManager.GetVolumeByIdAsync(id, eBookSearchProviderType.ExternalOnly).ConfigureAwait(false);
				EBookSearchResult result = ebookSearchResult;
				ebookSearchResult = null;
				if (result != null)
				{
					return result.ToDTO();
				}
				bookSearchManager = null;
				result = null;
			}
			EBookSearchResultDTO ebookSearchResultDTO;
			if (searchType.HasFlag(eBookSearchProviderType.LocalOnly))
			{
				request.Id = id;
				request.SearchType = searchType;
				GetVolumeByIdResp getVolumeByIdResp = await ClientServiceFactory.GetClientInstance<IBookSearch>().GetVolumeByIdAsync(request).ConfigureAwait(false);
				GetVolumeByIdResp result2 = getVolumeByIdResp;
				getVolumeByIdResp = null;
				ebookSearchResultDTO = result2.BookSearchResult;
			}
			else
			{
				ebookSearchResultDTO = null;
			}
			return ebookSearchResultDTO;
		}
	}
}
