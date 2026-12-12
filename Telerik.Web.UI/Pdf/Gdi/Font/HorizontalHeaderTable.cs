using System;

namespace Telerik.Pdf.Gdi.Font
{
	/// <summary>
	///     Class that represents the Horizontal Header table.
	/// </summary>
	/// <remarks>
	///     http://www.microsoft.com/typography/otspec/hhea.htm
	/// </remarks>
	// Token: 0x0200161F RID: 5663
	internal class HorizontalHeaderTable : FontTable
	{
		/// <summary>
		///     Class constructor.
		/// </summary>
		/// <param name="entry"></param>
		// Token: 0x0600DC56 RID: 56406 RVA: 0x003028A7 File Offset: 0x00300AA7
		public HorizontalHeaderTable(DirectoryEntry entry)
			: base("hhea", entry)
		{
		}

		/// <summary>
		///     Gets the number of horiztonal metrics.
		/// </summary>
		// Token: 0x1700436C RID: 17260
		// (get) Token: 0x0600DC57 RID: 56407 RVA: 0x003028B5 File Offset: 0x00300AB5
		// (set) Token: 0x0600DC58 RID: 56408 RVA: 0x003028BD File Offset: 0x00300ABD
		public int HMetricCount
		{
			get
			{
				return this.numberOfHMetrics;
			}
			set
			{
				this.numberOfHMetrics = (int)Convert.ToUInt16(value);
			}
		}

		/// <summary>
		///     Reads the contents of the "hhea" table from the current position 
		///     in the supplied stream.
		/// </summary>
		/// <param name="reader"></param>
		// Token: 0x0600DC59 RID: 56409 RVA: 0x003028CC File Offset: 0x00300ACC
		protected internal override void Read(FontFileReader reader)
		{
			FontFileStream stream = reader.Stream;
			this.versionNo = stream.ReadFixed();
			this.ascender = stream.ReadFWord();
			this.decender = stream.ReadFWord();
			this.lineGap = stream.ReadFWord();
			this.advanceWidthMax = stream.ReadUFWord();
			this.minLeftSideBearing = stream.ReadFWord();
			this.minRightSideBearing = stream.ReadFWord();
			this.xMaxExtent = stream.ReadFWord();
			this.caretSlopeRise = stream.ReadShort();
			this.caretSlopeRun = stream.ReadShort();
			this.caretOffset = stream.ReadShort();
			stream.ReadShort();
			stream.ReadShort();
			stream.ReadShort();
			stream.ReadShort();
			this.metricDataFormat = stream.ReadShort();
			this.numberOfHMetrics = stream.ReadUShort();
		}

		// Token: 0x0600DC5A RID: 56410 RVA: 0x00302998 File Offset: 0x00300B98
		protected internal override void Write(FontFileWriter writer)
		{
			FontFileStream stream = writer.Stream;
			stream.WriteFixed(this.versionNo);
			stream.WriteFWord((int)this.ascender);
			stream.WriteFWord((int)this.decender);
			stream.WriteFWord((int)this.lineGap);
			stream.WriteUFWord(this.advanceWidthMax);
			stream.WriteFWord((int)this.minLeftSideBearing);
			stream.WriteFWord((int)this.minRightSideBearing);
			stream.WriteFWord((int)this.xMaxExtent);
			stream.WriteShort((int)this.caretSlopeRise);
			stream.WriteShort((int)this.caretSlopeRun);
			stream.WriteShort((int)this.caretOffset);
			stream.WriteShort(0);
			stream.WriteShort(0);
			stream.WriteShort(0);
			stream.WriteShort(0);
			stream.WriteShort((int)this.metricDataFormat);
			stream.WriteUShort(this.numberOfHMetrics);
		}

		/// <summary>
		///     Table version number 0x00010000 for version 1.0. 
		/// </summary>
		// Token: 0x04003DCF RID: 15823
		internal int versionNo;

		/// <summary>
		///     Typographic ascent. (Distance from baseline of highest ascender).
		/// </summary>
		// Token: 0x04003DD0 RID: 15824
		internal short ascender;

		/// <summary>
		///     Typographic descent. (Distance from baseline of lowest descender).
		/// </summary>
		// Token: 0x04003DD1 RID: 15825
		internal short decender;

		/// <summary>
		///     Typographic line gap.  Negative LineGap values are treated as zero 
		///     in Windows 3.1, System 6, and System 7. 
		/// </summary>
		// Token: 0x04003DD2 RID: 15826
		internal short lineGap;

		/// <summary>
		///     Maximum advance width value in 'hmtx' table. 
		/// </summary>
		// Token: 0x04003DD3 RID: 15827
		internal int advanceWidthMax;

		/// <summary>
		///     Minimum left sidebearing value in 'hmtx' table.
		/// </summary>
		// Token: 0x04003DD4 RID: 15828
		internal short minLeftSideBearing;

		/// <summary>
		///     Minimum right sidebearing value.
		/// </summary>
		// Token: 0x04003DD5 RID: 15829
		internal short minRightSideBearing;

		/// <summary>
		///     Max(lsb + (xMax - xMin)).
		/// </summary>
		// Token: 0x04003DD6 RID: 15830
		internal short xMaxExtent;

		/// <summary>
		///     Used to calculate the slope of the cursor (rise/run); 1 for vertical.
		/// </summary>
		// Token: 0x04003DD7 RID: 15831
		internal short caretSlopeRise;

		/// <summary>
		///     0 for vertical.
		/// </summary>
		// Token: 0x04003DD8 RID: 15832
		internal short caretSlopeRun;

		/// <summary>
		///     The amount by which a slanted highlight on a glyph needs to be 
		///     shifted to produce the best appearance. Set to 0 for non-slanted fonts.
		/// </summary>
		// Token: 0x04003DD9 RID: 15833
		internal short caretOffset;

		/// <summary>
		///     0 for current format.
		/// </summary>
		// Token: 0x04003DDA RID: 15834
		internal short metricDataFormat;

		/// <summary>
		///     Number of hMetric entries in 'hmtx' table.
		/// </summary>
		// Token: 0x04003DDB RID: 15835
		internal int numberOfHMetrics;
	}
}
