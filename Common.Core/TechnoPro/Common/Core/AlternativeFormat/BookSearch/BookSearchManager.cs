using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechnoPro.Common.Core.AlternativeFormat.Adapters;
using TechnoPro.Common.ICore.AlternativeFormat.BookSearch;
using TechnoPro.Common.Public;
using TechnoPro.Common.Public.Entities;
using TechnoPro.Common.Public.Entities.AlternativeFormat.BookSearch;

namespace TechnoPro.Common.Core.AlternativeFormat.BookSearch
{
	// Token: 0x0200015F RID: 351
	public class BookSearchManager : IBookSearchManager, IOperationContext, IBaseOperationContext<OperationContext>
	{
		// Token: 0x06000FF3 RID: 4083 RVA: 0x00074CAB File Offset: 0x00072EAB
		public BookSearchManager(OperationContext opContext)
		{
			this.OpContext = opContext;
		}

		// Token: 0x06000FF4 RID: 4084 RVA: 0x00074CC0 File Offset: 0x00072EC0
		public IList<EBookSearchResult> SearchForVolumes(EBookSearchRequest request)
		{
			List<EBookSearchResult> list = new List<EBookSearchResult>();
			bool flag = !request.IsValid();
			IList<EBookSearchResult> list2;
			if (flag)
			{
				list2 = list;
			}
			else
			{
				IList<IBookSearchProvider> bookSearchProviderList = BookSearchProviderFactory.GetBookSearchProviderList(this.OpContext, request.SearchProviderType);
				foreach (IBookSearchProvider bookSearchProvider in bookSearchProviderList)
				{
					bool flag2 = !string.IsNullOrEmpty(request.Id);
					if (flag2)
					{
						EBookSearchResult volumeById = bookSearchProvider.GetVolumeById(request.Id);
						bool flag3 = volumeById != null;
						if (flag3)
						{
							return new List<EBookSearchResult> { volumeById };
						}
					}
					bool flag4 = !string.IsNullOrEmpty(request.ISBN);
					if (flag4)
					{
						EBookSearchResult volumeByISBN = bookSearchProvider.GetVolumeByISBN(request.ISBN);
						bool flag5 = volumeByISBN != null;
						if (flag5)
						{
							return new List<EBookSearchResult> { volumeByISBN };
						}
					}
					IList<EBookSearchResult> list3 = bookSearchProvider.SearchForVolumes(request);
					bool flag6 = list3 != null;
					if (flag6)
					{
						list.AddRange(list3);
					}
				}
				list2 = list;
			}
			return list2;
		}

		// Token: 0x06000FF5 RID: 4085 RVA: 0x00074DE8 File Offset: 0x00072FE8
		public EBookSearchResult GetVolumeByISBN(string isbn, eBookSearchProviderType searchType = eBookSearchProviderType.All)
		{
			IList<IBookSearchProvider> bookSearchProviderList = BookSearchProviderFactory.GetBookSearchProviderList(this.OpContext, searchType);
			return bookSearchProviderList.Select<IBookSearchProvider, EBookSearchResult>((IBookSearchProvider provider) => (provider != null) ? provider.GetVolumeByISBN(isbn) : null).FirstOrDefault<EBookSearchResult>((EBookSearchResult result) => result != null);
		}

		// Token: 0x06000FF6 RID: 4086 RVA: 0x00074E4C File Offset: 0x0007304C
		public EBookSearchResult GetVolumeById(string id, eBookSearchProviderType searchType = eBookSearchProviderType.All)
		{
			IList<IBookSearchProvider> bookSearchProviderList = BookSearchProviderFactory.GetBookSearchProviderList(this.OpContext, searchType);
			return bookSearchProviderList.Select<IBookSearchProvider, EBookSearchResult>((IBookSearchProvider provider) => (provider != null) ? provider.GetVolumeById(id) : null).FirstOrDefault<EBookSearchResult>((EBookSearchResult result) => result != null);
		}

		// Token: 0x06000FF7 RID: 4087 RVA: 0x00074EB0 File Offset: 0x000730B0
		public async Task<IList<EBookSearchResult>> SearchForVolumesAsync(EBookSearchRequest request)
		{
			List<EBookSearchResult> resultList = new List<EBookSearchResult>();
			bool flag = !request.IsValid();
			IList<EBookSearchResult> list;
			if (flag)
			{
				list = resultList;
			}
			else
			{
				IList<IBookSearchProvider> providers = BookSearchProviderFactory.GetBookSearchProviderList(this.OpContext, request.SearchProviderType);
				foreach (IBookSearchProvider provider in providers)
				{
					bool flag2 = !string.IsNullOrEmpty(request.Id);
					if (flag2)
					{
						EBookSearchResult ebookSearchResult = await provider.GetVolumeByIdAsync(request.Id);
						EBookSearchResult volumen = ebookSearchResult;
						ebookSearchResult = null;
						if (volumen != null)
						{
							return new List<EBookSearchResult> { volumen };
						}
						volumen = null;
					}
					if (!string.IsNullOrEmpty(request.ISBN))
					{
						EBookSearchResult ebookSearchResult2 = await provider.GetVolumeByISBNAsync(request.ISBN);
						EBookSearchResult volumen2 = ebookSearchResult2;
						ebookSearchResult2 = null;
						if (volumen2 != null)
						{
							return new List<EBookSearchResult> { volumen2 };
						}
						volumen2 = null;
					}
					IList<EBookSearchResult> list2 = await provider.SearchForVolumesAsync(request);
					IList<EBookSearchResult> result = list2;
					list2 = null;
					if (result != null)
					{
						resultList.AddRange(result);
					}
					result = null;
					provider = null;
				}
				IEnumerator<IBookSearchProvider> enumerator = null;
				list = resultList;
			}
			return list;
		}

		// Token: 0x06000FF8 RID: 4088 RVA: 0x00074EFC File Offset: 0x000730FC
		public async Task<EBookSearchResult> GetVolumeByISBNAsync(string isbn, eBookSearchProviderType searchType = eBookSearchProviderType.All)
		{
			IList<IBookSearchProvider> providers = BookSearchProviderFactory.GetBookSearchProviderList(this.OpContext, searchType);
			foreach (IBookSearchProvider provider in providers)
			{
				EBookSearchResult ebookSearchResult = await provider.GetVolumeByISBNAsync(isbn).ConfigureAwait(false);
				EBookSearchResult result = ebookSearchResult;
				ebookSearchResult = null;
				if (result != null)
				{
					return result;
				}
				result = null;
				provider = null;
			}
			IEnumerator<IBookSearchProvider> enumerator = null;
			return null;
		}

		// Token: 0x06000FF9 RID: 4089 RVA: 0x00074F50 File Offset: 0x00073150
		public async Task<EBookSearchResult> GetVolumeByIdAsync(string id, eBookSearchProviderType searchType = eBookSearchProviderType.All)
		{
			IList<IBookSearchProvider> providers = BookSearchProviderFactory.GetBookSearchProviderList(this.OpContext, searchType);
			foreach (IBookSearchProvider provider in providers)
			{
				EBookSearchResult ebookSearchResult = await provider.GetVolumeByIdAsync(id).ConfigureAwait(false);
				EBookSearchResult result = ebookSearchResult;
				ebookSearchResult = null;
				if (result != null)
				{
					return result;
				}
				result = null;
				provider = null;
			}
			IEnumerator<IBookSearchProvider> enumerator = null;
			return null;
		}

		// Token: 0x17000226 RID: 550
		// (get) Token: 0x06000FFA RID: 4090 RVA: 0x00074FA2 File Offset: 0x000731A2
		// (set) Token: 0x06000FFB RID: 4091 RVA: 0x00074FAA File Offset: 0x000731AA
		public OperationContext OpContext { get; set; }
	}
}
