using System;
using System.Linq;
using System.Threading.Tasks;
using TechnoPro.ClockWorkServer.Common.Services.Impl.Adapters;
using TechnoPro.ClockWorkServer.Contracts;
using TechnoPro.ClockWorkServer.Contracts.DTO.Cards;
using TechnoPro.ClockWorkServer.Contracts.DTO.Cards.CardInfos;
using TechnoPro.Common.Core.Cards;
using TechnoPro.Common.Core.Mappers.Cards;
using TechnoPro.Common.ICore.Cards;
using TechnoPro.Common.Public;
using TechnoPro.Common.Public.Entities.Cards.CardInfos;

namespace TechnoPro.ClockWorkServer.Common.Services.Impl
{
	// Token: 0x02000029 RID: 41
	public class CardHubServiceManager : ICardHub, IService
	{
		// Token: 0x060001C2 RID: 450 RVA: 0x00008F84 File Offset: 0x00007184
		public async Task<LoadLoggedInUsersCardsResp> LoadLoggedInUsersCardsAsync(LoadLoggedInUsersCardsReq Request)
		{
			ICardManager cdm = new CardManager(Request.GetOperationContext());
			CardInfo[] array = await cdm.LoadLoggedInUsersCardsAsync();
			CardInfo[] cardInfos = array;
			array = null;
			LoadLoggedInUsersCardsResp loadLoggedInUsersCardsResp = new LoadLoggedInUsersCardsResp();
			CardInfo[] array2 = cardInfos;
			CardInfoDTO[] array3;
			if (array2 == null)
			{
				array3 = null;
			}
			else
			{
				array3 = array2.Select<CardInfo, CardInfoDTO>((CardInfo g) => g.ToDTO()).ToArray<CardInfoDTO>();
			}
			loadLoggedInUsersCardsResp.CardInfos = array3;
			return loadLoggedInUsersCardsResp;
		}
	}
}
