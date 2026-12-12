using System;
using System.IO;
using MailBee.Outlook;

namespace a.b
{
	// Token: 0x0200029A RID: 666
	internal class a0
	{
		// Token: 0x06001778 RID: 6008 RVA: 0x0006B07C File Offset: 0x0006A07C
		public static PropertySet a(Stream A_0)
		{
			PropertySet propertySet = new PropertySet(A_0);
			PropertySet propertySet2;
			try
			{
				if (propertySet.IsSummaryInformation)
				{
					propertySet2 = new SummaryInformation(propertySet);
				}
				else if (propertySet.IsDocumentSummaryInformation)
				{
					propertySet2 = new DocumentSummaryInformation(propertySet);
				}
				else
				{
					propertySet2 = propertySet;
				}
			}
			catch (UnexpectedPropertySetTypeException)
			{
				throw;
			}
			return propertySet2;
		}

		// Token: 0x06001779 RID: 6009 RVA: 0x0006B0CC File Offset: 0x0006A0CC
		public static SummaryInformation b()
		{
			MutablePropertySet mutablePropertySet = new MutablePropertySet();
			((d)mutablePropertySet.FirstSection).a(@as.a);
			SummaryInformation summaryInformation;
			try
			{
				summaryInformation = new SummaryInformation(mutablePropertySet);
			}
			catch (UnexpectedPropertySetTypeException ex)
			{
				throw new HPSFRuntimeException(ex);
			}
			return summaryInformation;
		}

		// Token: 0x0600177A RID: 6010 RVA: 0x0006B114 File Offset: 0x0006A114
		public static DocumentSummaryInformation a()
		{
			MutablePropertySet mutablePropertySet = new MutablePropertySet();
			((d)mutablePropertySet.FirstSection).a(@as.b);
			DocumentSummaryInformation documentSummaryInformation;
			try
			{
				documentSummaryInformation = new DocumentSummaryInformation(mutablePropertySet);
			}
			catch (UnexpectedPropertySetTypeException ex)
			{
				throw new HPSFRuntimeException(ex);
			}
			return documentSummaryInformation;
		}
	}
}
