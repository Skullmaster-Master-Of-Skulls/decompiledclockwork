using System;
using System.Threading.Tasks;
using TechnoPro.Common.Core.Vets;
using TechnoPro.Common.ICore.Vets;
using TechnoPro.Common.Public.Entities;
using TechnoPro.Common.Public.Entities.Cards;
using TechnoPro.Common.Public.Entities.Cards.CardInfos;
using TechnoPro.Common.Public.Entities.Vets;

namespace TechnoPro.Common.Core.Cards.CardLoaders
{
	// Token: 0x02000123 RID: 291
	public class CardLoaderVetsApplicationsStudent : ICardLoader
	{
		// Token: 0x06000C45 RID: 3141 RVA: 0x00055CA8 File Offset: 0x00053EA8
		public async Task<CardInfo> LoadCardInfo(OperationContext opContext, CardLayout cardLayout, int studentPersonId)
		{
			return await this.LoadStudentVeteranCardInfoAsync(opContext, cardLayout, studentPersonId);
		}

		// Token: 0x06000C46 RID: 3142 RVA: 0x00055D04 File Offset: 0x00053F04
		private async Task<CardInfoVetsApplicationsStudent> LoadStudentVeteranCardInfoAsync(OperationContext opContext, CardLayout cardLayout, int studentPersonId)
		{
			IVetsBenefitApplicationManager bam = new VetsBenefitApplicationManager(opContext);
			VetsStudentCardInfo vetsStudentCardInfo = await bam.LoadStudentVeteranCardInfoAsync(studentPersonId);
			VetsStudentCardInfo cardInfo = vetsStudentCardInfo;
			vetsStudentCardInfo = null;
			return new CardInfoVetsApplicationsStudent
			{
				Layout = cardLayout,
				CardInfo = cardInfo
			};
		}
	}
}
