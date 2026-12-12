using System;
using System.Collections;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg2000.Icc;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.io;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.Color.boxes
{
	// Token: 0x02000D6A RID: 3434
	public abstract class JP2Box
	{
		// Token: 0x060066C3 RID: 26307 RVA: 0x00530B98 File Offset: 0x0052FB98
		public static string getTypeString(int t)
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			return JP2Box.BoxType.get_Renamed(t);
		}

		// Token: 0x060066C4 RID: 26308 RVA: 0x00530BDC File Offset: 0x0052FBDC
		public JP2Box()
		{
			int num = 9;
			base..ctor();
			try
			{
				throw new ColorSpaceException(PdfNamedAction.b("춆\ud988릊쾌\ue08e\ue990뎒\uf094殺\ue998\uef9a\ue49c뾞슠힢쪤햦覨좪첬쎮\uddb0횲톴隶颸", num));
			}
			catch (ColorSpaceException ex)
			{
				spr\u238D.ᜀ(ex, Console.Error);
				throw ex;
			}
		}

		// Token: 0x060066C5 RID: 26309 RVA: 0x00530C2C File Offset: 0x0052FC2C
		public JP2Box(RandomAccessIO in_Renamed, int boxStart)
		{
			int num = 17;
			base..ctor();
			byte[] array = new byte[16];
			this.in_Renamed = in_Renamed;
			this.boxStart = boxStart;
			this.in_Renamed.seek(this.boxStart);
			this.in_Renamed.readFully(array, 0, 8);
			this.dataStart = boxStart + 8;
			this.length = ICCProfile.getInt(array, 0);
			this.boxEnd = boxStart + this.length;
			if (this.length == 1)
			{
				throw new ColorSpaceException(PdfNamedAction.b("\uea8e\ue990\ue792\uf094練ﶘﺚ列뾞춠욢쮤삦\udda8쎪趬춮\udeb0쮲킴쒶馸햺튼쮾\ue1c0냂냄럆마\ua4ca뿌믎듐럒", num));
			}
		}

		// Token: 0x060066C6 RID: 26310 RVA: 0x00530CC0 File Offset: 0x0052FCC0
		public virtual string getTypeString()
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			return JP2Box.BoxType.get_Renamed(JP2Box.type);
		}

		// Token: 0x060066C7 RID: 26311 RVA: 0x00530D08 File Offset: 0x0052FD08
		// Note: this type is marked as 'beforefieldinit'.
		static JP2Box()
		{
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			JP2Box.eol = Environment.NewLine;
		}

		// Token: 0x04004E98 RID: 20120
		public static readonly string eol;

		// Token: 0x04004E99 RID: 20121
		public static int type;

		// Token: 0x04004E9A RID: 20122
		public int length;

		// Token: 0x04004E9B RID: 20123
		protected internal RandomAccessIO in_Renamed;

		// Token: 0x04004E9C RID: 20124
		protected internal int boxStart;

		// Token: 0x04004E9D RID: 20125
		protected internal int boxEnd;

		// Token: 0x04004E9E RID: 20126
		protected internal int dataStart;

		// Token: 0x02000D6B RID: 3435
		[Serializable]
		protected internal class BoxType : Hashtable
		{
			// Token: 0x060066C8 RID: 26312 RVA: 0x00530D50 File Offset: 0x0052FD50
			private static void ᜀ(int A_0, string A_1)
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				JP2Box.BoxType.ᜀ[A_0] = A_1;
			}

			// Token: 0x060066C9 RID: 26313 RVA: 0x00530D9C File Offset: 0x0052FD9C
			public static string get_Renamed(int type)
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				return (string)JP2Box.BoxType.ᜀ[type];
			}

			// Token: 0x060066CA RID: 26314 RVA: 0x00530DEC File Offset: 0x0052FDEC
			static BoxType()
			{
				int num = 12;
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				if (true)
				{
				}
				JP2Box.BoxType.ᜀ = Hashtable.Synchronized(new Hashtable());
				JP2Box.BoxType.ᜀ(1651532643, PdfNamedAction.b("좉얋\uda8d쎏춑쒓펕쪗얙\udf9b톝\ued9f\uf2a1\ueba3\ue8a5\ueda7\ue4a9\uf8ab\uf1ad\uf2afﶱ\uecb3", num));
				JP2Box.BoxType.ᜀ(1919251299, PdfNamedAction.b("즉춋\ude8d쒏작욓펕잗좙\ud99b춝\uef9f\ueea1\uf1a3\uf2a5\ue1a7\ue5a9\ue2ab\uf1ad\uf2afﶱ\uecb3", num));
				JP2Box.BoxType.ᜀ(1667523942, PdfNamedAction.b("즉쒋쾍\ude8f\udc91톓\uda95잗\ude99\ud99b\ud89d\ue99f\ueca1\ueda3\uf2a5\ue1a7\ue5a9\ue2ab\uf1ad\uf2afﶱ\uecb3", num));
				JP2Box.BoxType.ᜀ(1668246642, PdfNamedAction.b("즉쎋슍\udf8f작욓즕쮗쪙\ud99b\udd9d\ue99f\ue4a1\ueda3\ue5a5\ue9a7ﺩ\ue5ab\ue1adﺯ\uedb1\uf6b3例\ue0b7", num));
				JP2Box.BoxType.ᜀ(1668112752, PdfNamedAction.b("즉쎋쎍삏\udd91\uda93펕횗캙쎛펝\ue19f\uf2a1\uf4a3\uefa5\ue6a7\ueda9\uf3ab\uecadﾯ\ueab1", num));
				JP2Box.BoxType.ᜀ(1785737827, PdfNamedAction.b("즉쎋삍쒏\udb91펓쎕힗쾙쾛솝\ue39f\ueda1\ue0a3\ue3a5ﮧﺩﺫ\uebad\uf1afﾱ\uebb3\uf4b5\uf7b7\ue2b9", num));
				JP2Box.BoxType.ᜀ(1919251300, PdfNamedAction.b("캉즋좍톏작\ud893슕잗\ude99햛춝\uf09f\ueea1\ue5a3ﾥ\uf7a7\uf8a9\ue9abﶭﾯﺱ\ue1b3\ue2b5\uf1b7\uf5b9\uf2bb\ue1bd芿跁鳃", num));
				JP2Box.BoxType.ᜀ(1718909296, PdfNamedAction.b("첉얋슍햏춑삓쾕좗\udf99쎛\udc9d\uef9f瑱", num));
				JP2Box.BoxType.ᜀ(1768449138, PdfNamedAction.b("쎉솋쾍힏힑쮓\ude95\udd97\udb99\ud89b\udb9d\uf29fﶡ\ue6a3\ue9a5\uf0a7", num));
				JP2Box.BoxType.ᜀ(1685074537, PdfNamedAction.b("쎉슋\uda8d햏\ude91\ud893펕\udb97캙즛\udf9d\uec9fﶡ\uf4a3\uf4a5\ue7a7睊\ue9abﲭ\ue4af\uebb1\uebb3\uf4b5\uf7b7\ue2b9", num));
				JP2Box.BoxType.ᜀ(1785737832, PdfNamedAction.b("삉\udc8b벍쾏\uda91톓힕\udc97\udf99캛솝\ue29f\ueda1ﲣ", num));
				JP2Box.BoxType.ᜀ(1783636000, PdfNamedAction.b("삉\udc8b벍쾏솑\udd93톕횗\udb99좛쮝\uf29f\ue7a1ﮣ\ue4a5\ue7a7\uf2a9", num));
				JP2Box.BoxType.ᜀ(1885564018, PdfNamedAction.b("\uda89춋슍햏욑삓펕잗\ud899펛욝", num));
				JP2Box.BoxType.ᜀ(1919251232, PdfNamedAction.b("\ud889즋\udd8d\udf8f\ude91솓슕톗햙튛솝\ue29f\ueda1ﲣ", num));
				JP2Box.BoxType.ᜀ(1970433056, PdfNamedAction.b("\udf89\ude8b슍쾏킑\udb93캕", num));
				JP2Box.BoxType.ᜀ(1970628964, PdfNamedAction.b("\udf89\ud98b잍풏춑횓\ud995삗", num));
				JP2Box.BoxType.ᜀ(1969843814, PdfNamedAction.b("\udf89\ud98b잍풏춑\udd93\ud895\ude97햙쎛\udc9d\uef9f瑱", num));
				JP2Box.BoxType.ᜀ(1969451892, PdfNamedAction.b("\udf89\ud98b잍풏춑\ud893\udf95쮗캙쎛\udc9d\uef9f瑱", num));
				JP2Box.BoxType.ᜀ(2020437024, PdfNamedAction.b("튉솋슍쾏킑\udb93캕", num));
			}

			// Token: 0x04004E9F RID: 20127
			private static Hashtable ᜀ;
		}
	}
}
