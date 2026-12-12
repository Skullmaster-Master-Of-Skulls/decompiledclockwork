using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ClockWorkLogger;
using TechnoPro.Common.Core.Cards.CardLoaders;
using TechnoPro.Common.Core.People;
using TechnoPro.Common.ICore.Cards;
using TechnoPro.Common.Public;
using TechnoPro.Common.Public.Adapters;
using TechnoPro.Common.Public.Entities;
using TechnoPro.Common.Public.Entities.Cards;
using TechnoPro.Common.Public.Entities.Cards.CardInfos;
using TechnoPro.Common.Public.Entities.People;

namespace TechnoPro.Common.Core.Cards
{
	// Token: 0x02000122 RID: 290
	public class CardManager : ICardManager, IOperationContext, IBaseOperationContext<OperationContext>
	{
		// Token: 0x06000C3E RID: 3134 RVA: 0x00055A03 File Offset: 0x00053C03
		public CardManager(OperationContext opContext)
		{
			this.OpContext = opContext;
		}

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x06000C3F RID: 3135 RVA: 0x00055A15 File Offset: 0x00053C15
		// (set) Token: 0x06000C40 RID: 3136 RVA: 0x00055A1D File Offset: 0x00053C1D
		public OperationContext OpContext { get; set; }

		// Token: 0x06000C41 RID: 3137 RVA: 0x00055A28 File Offset: 0x00053C28
		private IDictionary<eCardType, CardLayout> GetPreferredCardTypesAndLayoutsForUser(int personId)
		{
			bool flag = personId < 1;
			IDictionary<eCardType, CardLayout> dictionary;
			if (flag)
			{
				dictionary = new Dictionary<eCardType, CardLayout>();
			}
			else
			{
				dictionary = ((eCardType[])Enum.GetValues(typeof(eCardType))).Where<eCardType>((eCardType g) => !g.GetAttribute<CardTypeAttribute>().IsDisabled).ToDictionary<eCardType, eCardType, CardLayout>((eCardType g) => g, (eCardType g) => new CardLayout());
			}
			return dictionary;
		}

		// Token: 0x06000C42 RID: 3138 RVA: 0x00055AC8 File Offset: 0x00053CC8
		private IDictionary<eCardType, CardLayout> GetPreferredAndAllowedCardTypesForUser(int personId)
		{
			CardManager.<>c__DisplayClass6_0 CS$<>8__locals1 = new CardManager.<>c__DisplayClass6_0();
			IDictionary<eCardType, CardLayout> preferredCardTypesAndLayoutsForUser = this.GetPreferredCardTypesAndLayoutsForUser(personId);
			CS$<>8__locals1.pm = new PeopleManager(this.OpContext);
			PersonBase personBase = CS$<>8__locals1.pm.LoadPerson(personId);
			CardManager.<>c__DisplayClass6_0 CS$<>8__locals2 = CS$<>8__locals1;
			int[] array;
			if (personBase == null)
			{
				array = null;
			}
			else
			{
				List<Group> groups = personBase.Groups;
				if (groups == null)
				{
					array = null;
				}
				else
				{
					array = groups.Select<Group, int>((Group g) => g.GroupId).ToArray<int>();
				}
			}
			CS$<>8__locals2.personGroupids = array;
			return preferredCardTypesAndLayoutsForUser.Where<KeyValuePair<eCardType, CardLayout>>(delegate(KeyValuePair<eCardType, CardLayout> g)
			{
				eCoreGroup[] array2 = g.Key.GetAttribute<CardTypeAttribute>().AllowedCoreGroups ?? new eCoreGroup[0];
				return (array2.Length != 0 && array2[0] == eCoreGroup.Unknown) || CS$<>8__locals1.pm.IsPersonInAtLeastOneCoreGroup(CS$<>8__locals1.personGroupids, array2);
			}).ToDictionary<KeyValuePair<eCardType, CardLayout>, eCardType, CardLayout>((KeyValuePair<eCardType, CardLayout> m) => m.Key, (KeyValuePair<eCardType, CardLayout> m) => m.Value);
		}

		// Token: 0x06000C43 RID: 3139 RVA: 0x00055BA0 File Offset: 0x00053DA0
		public async Task<CardInfo[]> LoadLoggedInUsersCardsAsync()
		{
			IDictionary<eCardType, CardLayout> cardLayouts = this.GetPreferredAndAllowedCardTypesForUser(this.OpContext.WhoAmI);
			Task<CardInfo>[] jobs = (from m in cardLayouts.Select<KeyValuePair<eCardType, CardLayout>, Task<CardInfo>>(delegate(KeyValuePair<eCardType, CardLayout> kvp)
				{
					string text = "TechnoPro.Common.Core.Cards.CardLoaders." + "CardLoader" + kvp.Key.ToString();
					Task<CardInfo> task;
					try
					{
						Type type = Type.GetType(text);
						ICardLoader cardLoader = (ICardLoader)Activator.CreateInstance(type);
						task = cardLoader.LoadCardInfo(this.OpContext, kvp.Value, this.OpContext.WhoAmI);
					}
					catch (Exception ex)
					{
						CWLogger.Logger.Error("CardManager:LoadLoggedInUsersCardsAsync:Can'tGetType:classname={0}:type={1}:err={2}", text ?? "NULL", kvp.Key.ToString() ?? "NULL", ex.ToString());
						task = null;
					}
					return task;
				})
				where m != null
				select m).ToArray<Task<CardInfo>>();
			return await Task.WhenAll<CardInfo>(jobs);
		}
	}
}
