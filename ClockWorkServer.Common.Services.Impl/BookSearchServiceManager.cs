using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TechnoPro.ClockWorkServer.Common.Services.Impl.Adapters;
using TechnoPro.ClockWorkServer.Contracts;
using TechnoPro.ClockWorkServer.Contracts.DTO.AlternativeFormat.BookSearch;
using TechnoPro.Common.Core.AlternativeFormat.BookSearch;
using TechnoPro.Common.Core.Mappers.AlternativeFormat.BookSearch;
using TechnoPro.Common.ICore.AlternativeFormat.BookSearch;
using TechnoPro.Common.Public;
using TechnoPro.Common.Public.Entities.AlternativeFormat.BookSearch;

namespace TechnoPro.ClockWorkServer.Common.Services.Impl
{
	// Token: 0x02000003 RID: 3
	public class BookSearchServiceManager : IBookSearch, IService
	{
		// Token: 0x06000004 RID: 4 RVA: 0x000020D4 File Offset: 0x000002D4
		public SearchForVolumesResp SearchForVolumes(SearchForVolumesReq request)
		{
			IBookSearchManager bookSearchManager = new BookSearchManager(request.GetOperationContext());
			return new SearchForVolumesResp
			{
				BookSearchResult = bookSearchManager.SearchForVolumes(request.BookSearchRequest.ToDomainObject()).ToDTO()
			};
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002114 File Offset: 0x00000314
		public GetVolumeByISBNResp GetVolumeByISBN(GetVolumeByISBNReq request)
		{
			IBookSearchManager bookSearchManager = new BookSearchManager(request.GetOperationContext());
			return new GetVolumeByISBNResp
			{
				BookSearchResult = bookSearchManager.GetVolumeByISBN(request.ISBN, request.SearchType).ToDTO()
			};
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002158 File Offset: 0x00000358
		public GetVolumeByIdResp GetVolumeById(GetVolumeByIdReq request)
		{
			IBookSearchManager bookSearchManager = new BookSearchManager(request.GetOperationContext());
			return new GetVolumeByIdResp
			{
				BookSearchResult = bookSearchManager.GetVolumeById(request.Id, request.SearchType).ToDTO()
			};
		}

		// Token: 0x06000007 RID: 7 RVA: 0x0000219C File Offset: 0x0000039C
		public async Task<SearchForVolumesResp> SearchForVolumesAsync(SearchForVolumesReq request)
		{
			IBookSearchManager bookSearchManager = new BookSearchManager(request.GetOperationContext());
			SearchForVolumesResp searchForVolumesResp = new SearchForVolumesResp();
			SearchForVolumesResp searchForVolumesResp2 = searchForVolumesResp;
			IList<EBookSearchResult> list = await bookSearchManager.SearchForVolumesAsync(request.BookSearchRequest.ToDomainObject());
			searchForVolumesResp2.BookSearchResult = list.ToDTO();
			return searchForVolumesResp;
		}

		// Token: 0x06000008 RID: 8 RVA: 0x000021E8 File Offset: 0x000003E8
		public async Task<GetVolumeByISBNResp> GetVolumeByISBNAsync(GetVolumeByISBNReq request)
		{
			IBookSearchManager bookSearchManager = new BookSearchManager(request.GetOperationContext());
			GetVolumeByISBNResp getVolumeByISBNResp = new GetVolumeByISBNResp();
			GetVolumeByISBNResp getVolumeByISBNResp2 = getVolumeByISBNResp;
			EBookSearchResult ebookSearchResult = await bookSearchManager.GetVolumeByISBNAsync(request.ISBN, request.SearchType);
			getVolumeByISBNResp2.BookSearchResult = ebookSearchResult.ToDTO();
			return getVolumeByISBNResp;
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002234 File Offset: 0x00000434
		public async Task<GetVolumeByIdResp> GetVolumeByIdAsync(GetVolumeByIdReq request)
		{
			IBookSearchManager bookSearchManager = new BookSearchManager(request.GetOperationContext());
			GetVolumeByIdResp getVolumeByIdResp = new GetVolumeByIdResp();
			GetVolumeByIdResp getVolumeByIdResp2 = getVolumeByIdResp;
			EBookSearchResult ebookSearchResult = await bookSearchManager.GetVolumeByIdAsync(request.Id, request.SearchType);
			getVolumeByIdResp2.BookSearchResult = ebookSearchResult.ToDTO();
			return getVolumeByIdResp;
		}
	}
}
