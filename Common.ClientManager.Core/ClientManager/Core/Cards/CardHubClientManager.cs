using System;
using System.Threading.Tasks;
using TechnoPro.ClockWorkServer.Client.ServiceFactory;
using TechnoPro.ClockWorkServer.Contracts;
using TechnoPro.ClockWorkServer.Contracts.DTO.Cards;
using TechnoPro.ClockWorkServer.Contracts.DTO.Cards.CardInfos;
using TechnoPro.Common.ClientManager.ICore;
using TechnoPro.Common.ClientManager.ICore.Cards;
using TechnoPro.Common.Public;
using TechnoPro.Common.Unity.IoC;

namespace TechnoPro.Common.ClientManager.Core.Cards
{
	// Token: 0x0200007A RID: 122
	public class CardHubClientManager : ICardHubClientManager, IWebService
	{
		// Token: 0x06000473 RID: 1139 RVA: 0x0001482C File Offset: 0x00012A2C
		public async Task<CardInfoDTO[]> LoadLoggedInUsersCardsAsync()
		{
			LoadLoggedInUsersCardsReq request = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<LoadLoggedInUsersCardsReq>();
			LoadLoggedInUsersCardsResp loadLoggedInUsersCardsResp = await ClientServiceFactory.GetClientInstance<ICardHub>().LoadLoggedInUsersCardsAsync(request).ConfigureAwait(false);
			LoadLoggedInUsersCardsResp result = loadLoggedInUsersCardsResp;
			loadLoggedInUsersCardsResp = null;
			return result.CardInfos;
		}
	}
}
