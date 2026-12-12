using System;
using TechnoPro.Common.Core.MarkedForDeletion.MarkedForDeletionImplementations;
using TechnoPro.Common.Public.Entities;
using TechnoPro.Common.Public.Entities.MarkedForDeletion;

namespace TechnoPro.Common.Core.MarkedForDeletion
{
	// Token: 0x020000BA RID: 186
	public static class MarkedForDeletionFactory
	{
		// Token: 0x06000700 RID: 1792 RVA: 0x00029210 File Offset: 0x00027410
		public static MarkedForDeletion_Base GetInstance(this MarkedForDeletionJob job, OperationContext opContext)
		{
			string text = job.MarkedForDeletionType.ToString();
			string text2 = "TechnoPro.Common.Core.MarkedForDeletion.MarkedForDeletionImplementations.MarkedForDeletion" + text;
			Type type = Type.GetType(text2);
			bool flag = type == null;
			MarkedForDeletion_Base markedForDeletion_Base;
			if (flag)
			{
				markedForDeletion_Base = null;
			}
			else
			{
				MarkedForDeletion_Base markedForDeletion_Base2 = (MarkedForDeletion_Base)Activator.CreateInstance(type);
				markedForDeletion_Base2.OpContext = opContext;
				markedForDeletion_Base = markedForDeletion_Base2;
			}
			return markedForDeletion_Base;
		}
	}
}
