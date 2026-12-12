using System;
using System.Globalization;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents a time zone period transition that occurs on a fixed (absolute) date.
	/// </summary>
	// Token: 0x020000BF RID: 191
	internal class AbsoluteDateTransition : TimeZoneTransition
	{
		/// <summary>
		/// Initializes this transition based on the specified transition time.
		/// </summary>
		/// <param name="transitionTime">The transition time to initialize from.</param>
		// Token: 0x06000866 RID: 2150 RVA: 0x0001C1BE File Offset: 0x0001B1BE
		internal override void InitializeFromTransitionTime(TimeZoneInfo.TransitionTime transitionTime)
		{
			throw new ServiceLocalException(Strings.UnsupportedTimeZonePeriodTransitionTarget);
		}

		/// <summary>
		/// Gets the XML element name associated with the transition.
		/// </summary>
		/// <returns>The XML element name associated with the transition.</returns>
		// Token: 0x06000867 RID: 2151 RVA: 0x0001C1CF File Offset: 0x0001B1CF
		internal override string GetXmlElementName()
		{
			return "AbsoluteDateTransition";
		}

		/// <summary>
		/// Tries to read element from XML.
		/// </summary>
		/// <param name="reader">The reader.</param>
		/// <returns>True if element was read.</returns>
		// Token: 0x06000868 RID: 2152 RVA: 0x0001C1D8 File Offset: 0x0001B1D8
		internal override bool TryReadElementFromXml(EwsServiceXmlReader reader)
		{
			bool flag = base.TryReadElementFromXml(reader);
			if (!flag && reader.LocalName == "DateTime")
			{
				this.dateTime = DateTime.Parse(reader.ReadElementValue(), CultureInfo.InvariantCulture);
				flag = true;
			}
			return flag;
		}

		/// <summary>
		/// Writes elements to XML.
		/// </summary>
		/// <param name="writer">The writer.</param>
		// Token: 0x06000869 RID: 2153 RVA: 0x0001C21B File Offset: 0x0001B21B
		internal override void WriteElementsToXml(EwsServiceXmlWriter writer)
		{
			base.WriteElementsToXml(writer);
			writer.WriteElementValue(XmlNamespace.Types, "DateTime", this.dateTime);
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.AbsoluteDateTransition" /> class.
		/// </summary>
		/// <param name="timeZoneDefinition">The time zone definition the transition will belong to.</param>
		// Token: 0x0600086A RID: 2154 RVA: 0x0001C23B File Offset: 0x0001B23B
		internal AbsoluteDateTransition(TimeZoneDefinition timeZoneDefinition)
			: base(timeZoneDefinition)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.AbsoluteDateTransition" /> class.
		/// </summary>
		/// <param name="timeZoneDefinition">The time zone definition the transition will belong to.</param>
		/// <param name="targetGroup">The transition group the transition will target.</param>
		// Token: 0x0600086B RID: 2155 RVA: 0x0001C244 File Offset: 0x0001B244
		internal AbsoluteDateTransition(TimeZoneDefinition timeZoneDefinition, TimeZoneTransitionGroup targetGroup)
			: base(timeZoneDefinition, targetGroup)
		{
		}

		/// <summary>
		/// Gets or sets the absolute date and time when the transition occurs.
		/// </summary>
		// Token: 0x1700020B RID: 523
		// (get) Token: 0x0600086C RID: 2156 RVA: 0x0001C24E File Offset: 0x0001B24E
		// (set) Token: 0x0600086D RID: 2157 RVA: 0x0001C256 File Offset: 0x0001B256
		internal DateTime DateTime
		{
			get
			{
				return this.dateTime;
			}
			set
			{
				this.dateTime = value;
			}
		}

		// Token: 0x040002A8 RID: 680
		private DateTime dateTime;
	}
}
