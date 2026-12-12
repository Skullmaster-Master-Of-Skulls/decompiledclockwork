using System;

namespace System.Web.UI
{
	/// <summary>Specifies the HTML tags that can be passed to an <see cref="T:System.Web.UI.HtmlTextWriter" /> or <see cref="T:System.Web.UI.Html32TextWriter" /> object output stream.</summary>
	// Token: 0x02000295 RID: 661
	public enum HtmlTextWriterTag
	{
		/// <summary>The string passed as an HTML tag is not recognized. </summary>
		// Token: 0x04001A4E RID: 6734
		Unknown,
		/// <summary>The HTML <see langword="a" /> element. </summary>
		// Token: 0x04001A4F RID: 6735
		A,
		/// <summary>The HTML <see langword="acronym" /> element. </summary>
		// Token: 0x04001A50 RID: 6736
		Acronym,
		/// <summary>The HTML <see langword="address" /> element. </summary>
		// Token: 0x04001A51 RID: 6737
		Address,
		/// <summary>The HTML <see langword="area" /> element. </summary>
		// Token: 0x04001A52 RID: 6738
		Area,
		/// <summary>The HTML <see langword="b" /> element. </summary>
		// Token: 0x04001A53 RID: 6739
		B,
		/// <summary>The HTML <see langword="base" /> element. </summary>
		// Token: 0x04001A54 RID: 6740
		Base,
		/// <summary>The HTML <see langword="basefont" /> element. </summary>
		// Token: 0x04001A55 RID: 6741
		Basefont,
		/// <summary>The HTML <see langword="bdo" /> element. </summary>
		// Token: 0x04001A56 RID: 6742
		Bdo,
		/// <summary>The HTML <see langword="bgsound" /> element. </summary>
		// Token: 0x04001A57 RID: 6743
		Bgsound,
		/// <summary>The HTML <see langword="big" /> element. </summary>
		// Token: 0x04001A58 RID: 6744
		Big,
		/// <summary>The HTML <see langword="blockquote" /> element. </summary>
		// Token: 0x04001A59 RID: 6745
		Blockquote,
		/// <summary>The HTML <see langword="body" /> element. </summary>
		// Token: 0x04001A5A RID: 6746
		Body,
		/// <summary>The HTML <see langword="br" /> element. </summary>
		// Token: 0x04001A5B RID: 6747
		Br,
		/// <summary>The HTML <see langword="button" /> element. </summary>
		// Token: 0x04001A5C RID: 6748
		Button,
		/// <summary>The HTML <see langword="caption" /> element. </summary>
		// Token: 0x04001A5D RID: 6749
		Caption,
		/// <summary>The HTML <see langword="center" /> element. </summary>
		// Token: 0x04001A5E RID: 6750
		Center,
		/// <summary>The HTML <see langword="cite" /> element. </summary>
		// Token: 0x04001A5F RID: 6751
		Cite,
		/// <summary>The HTML <see langword="code" /> element. </summary>
		// Token: 0x04001A60 RID: 6752
		Code,
		/// <summary>The HTML <see langword="col" /> element. </summary>
		// Token: 0x04001A61 RID: 6753
		Col,
		/// <summary>The HTML <see langword="colgroup" /> element. </summary>
		// Token: 0x04001A62 RID: 6754
		Colgroup,
		/// <summary>The HTML <see langword="dd" /> element. </summary>
		// Token: 0x04001A63 RID: 6755
		Dd,
		/// <summary>The HTML <see langword="del" /> element. </summary>
		// Token: 0x04001A64 RID: 6756
		Del,
		/// <summary>The HTML <see langword="dfn" /> element. </summary>
		// Token: 0x04001A65 RID: 6757
		Dfn,
		/// <summary>The HTML <see langword="dir" /> element. </summary>
		// Token: 0x04001A66 RID: 6758
		Dir,
		/// <summary>The HTML <see langword="div" /> element. </summary>
		// Token: 0x04001A67 RID: 6759
		Div,
		/// <summary>The HTML <see langword="dl" /> element. </summary>
		// Token: 0x04001A68 RID: 6760
		Dl,
		/// <summary>The HTML <see langword="dt" /> element. </summary>
		// Token: 0x04001A69 RID: 6761
		Dt,
		/// <summary>The HTML <see langword="em" /> element. </summary>
		// Token: 0x04001A6A RID: 6762
		Em,
		/// <summary>The HTML <see langword="embed" /> element. </summary>
		// Token: 0x04001A6B RID: 6763
		Embed,
		/// <summary>The HTML <see langword="fieldset" /> element. </summary>
		// Token: 0x04001A6C RID: 6764
		Fieldset,
		/// <summary>The HTML <see langword="font" /> element. </summary>
		// Token: 0x04001A6D RID: 6765
		Font,
		/// <summary>The HTML <see langword="form" /> element. </summary>
		// Token: 0x04001A6E RID: 6766
		Form,
		/// <summary>The HTML <see langword="frame" /> element. </summary>
		// Token: 0x04001A6F RID: 6767
		Frame,
		/// <summary>The HTML <see langword="frameset" /> element. </summary>
		// Token: 0x04001A70 RID: 6768
		Frameset,
		/// <summary>The HTML <see langword="H1" /> element. </summary>
		// Token: 0x04001A71 RID: 6769
		H1,
		/// <summary>The HTML <see langword="H2" /> element. </summary>
		// Token: 0x04001A72 RID: 6770
		H2,
		/// <summary>The HTML <see langword="H3" /> element. </summary>
		// Token: 0x04001A73 RID: 6771
		H3,
		/// <summary>The HTML <see langword="H4" /> element. </summary>
		// Token: 0x04001A74 RID: 6772
		H4,
		/// <summary>The HTML <see langword="H5" /> element. </summary>
		// Token: 0x04001A75 RID: 6773
		H5,
		/// <summary>The HTML <see langword="H6" /> element. </summary>
		// Token: 0x04001A76 RID: 6774
		H6,
		/// <summary>The HTML <see langword="head" /> element. </summary>
		// Token: 0x04001A77 RID: 6775
		Head,
		/// <summary>The HTML <see langword="hr" /> element. </summary>
		// Token: 0x04001A78 RID: 6776
		Hr,
		/// <summary>The HTML <see langword="html" /> element. </summary>
		// Token: 0x04001A79 RID: 6777
		Html,
		/// <summary>The HTML <see langword="i" /> element. </summary>
		// Token: 0x04001A7A RID: 6778
		I,
		/// <summary>The HTML <see langword="iframe" /> element. </summary>
		// Token: 0x04001A7B RID: 6779
		Iframe,
		/// <summary>The HTML <see langword="img" /> element. </summary>
		// Token: 0x04001A7C RID: 6780
		Img,
		/// <summary>The HTML <see langword="input" /> element. </summary>
		// Token: 0x04001A7D RID: 6781
		Input,
		/// <summary>The HTML <see langword="ins" /> element. </summary>
		// Token: 0x04001A7E RID: 6782
		Ins,
		/// <summary>The HTML <see langword="isindex" /> element. </summary>
		// Token: 0x04001A7F RID: 6783
		Isindex,
		/// <summary>The HTML <see langword="kbd" /> element. </summary>
		// Token: 0x04001A80 RID: 6784
		Kbd,
		/// <summary>The HTML <see langword="label" /> element. </summary>
		// Token: 0x04001A81 RID: 6785
		Label,
		/// <summary>The HTML <see langword="legend" /> element. </summary>
		// Token: 0x04001A82 RID: 6786
		Legend,
		/// <summary>The HTML <see langword="li" /> element. </summary>
		// Token: 0x04001A83 RID: 6787
		Li,
		/// <summary>The HTML <see langword="link" /> element. </summary>
		// Token: 0x04001A84 RID: 6788
		Link,
		/// <summary>The HTML <see langword="map" /> element. </summary>
		// Token: 0x04001A85 RID: 6789
		Map,
		/// <summary>The HTML <see langword="marquee" /> element. </summary>
		// Token: 0x04001A86 RID: 6790
		Marquee,
		/// <summary>The HTML <see langword="menu" /> element. </summary>
		// Token: 0x04001A87 RID: 6791
		Menu,
		/// <summary>The HTML <see langword="meta" /> element. </summary>
		// Token: 0x04001A88 RID: 6792
		Meta,
		/// <summary>The HTML <see langword="nobr" /> element. </summary>
		// Token: 0x04001A89 RID: 6793
		Nobr,
		/// <summary>The HTML <see langword="noframes" /> element. </summary>
		// Token: 0x04001A8A RID: 6794
		Noframes,
		/// <summary>The HTML <see langword="noscript" /> element. </summary>
		// Token: 0x04001A8B RID: 6795
		Noscript,
		/// <summary>The HTML <see langword="object" /> element. </summary>
		// Token: 0x04001A8C RID: 6796
		Object,
		/// <summary>The HTML <see langword="ol" /> element. </summary>
		// Token: 0x04001A8D RID: 6797
		Ol,
		/// <summary>The HTML <see langword="option" /> element. </summary>
		// Token: 0x04001A8E RID: 6798
		Option,
		/// <summary>The HTML <see langword="p" /> element. </summary>
		// Token: 0x04001A8F RID: 6799
		P,
		/// <summary>The HTML <see langword="param" /> element. </summary>
		// Token: 0x04001A90 RID: 6800
		Param,
		/// <summary>The HTML <see langword="pre" /> element. </summary>
		// Token: 0x04001A91 RID: 6801
		Pre,
		/// <summary>The HTML <see langword="q" /> element. </summary>
		// Token: 0x04001A92 RID: 6802
		Q,
		/// <summary>The DHTML <see langword="rt" /> element, which specifies text for the <see langword="ruby" /> element. </summary>
		// Token: 0x04001A93 RID: 6803
		Rt,
		/// <summary>The DHTML <see langword="ruby" /> element. </summary>
		// Token: 0x04001A94 RID: 6804
		Ruby,
		/// <summary>The HTML <see langword="s" /> element. </summary>
		// Token: 0x04001A95 RID: 6805
		S,
		/// <summary>The HTML <see langword="samp" /> element. </summary>
		// Token: 0x04001A96 RID: 6806
		Samp,
		/// <summary>The HTML <see langword="script" /> element. </summary>
		// Token: 0x04001A97 RID: 6807
		Script,
		/// <summary>The HTML <see langword="select" /> element. </summary>
		// Token: 0x04001A98 RID: 6808
		Select,
		/// <summary>The HTML <see langword="small" /> element. </summary>
		// Token: 0x04001A99 RID: 6809
		Small,
		/// <summary>The HTML <see langword="span" /> element. </summary>
		// Token: 0x04001A9A RID: 6810
		Span,
		/// <summary>The HTML <see langword="strike" /> element. </summary>
		// Token: 0x04001A9B RID: 6811
		Strike,
		/// <summary>The HTML <see langword="strong" /> element. </summary>
		// Token: 0x04001A9C RID: 6812
		Strong,
		/// <summary>The HTML <see langword="style" /> element. </summary>
		// Token: 0x04001A9D RID: 6813
		Style,
		/// <summary>The HTML <see langword="sub" /> element. </summary>
		// Token: 0x04001A9E RID: 6814
		Sub,
		/// <summary>The HTML <see langword="sup" /> element. </summary>
		// Token: 0x04001A9F RID: 6815
		Sup,
		/// <summary>The HTML <see langword="table" /> element. </summary>
		// Token: 0x04001AA0 RID: 6816
		Table,
		/// <summary>The HTML <see langword="tbody" /> element. </summary>
		// Token: 0x04001AA1 RID: 6817
		Tbody,
		/// <summary>The HTML <see langword="td" /> element. </summary>
		// Token: 0x04001AA2 RID: 6818
		Td,
		/// <summary>The HTML <see langword="textarea" /> element. </summary>
		// Token: 0x04001AA3 RID: 6819
		Textarea,
		/// <summary>The HTML <see langword="tfoot" /> element. </summary>
		// Token: 0x04001AA4 RID: 6820
		Tfoot,
		/// <summary>The HTML <see langword="th" /> element. </summary>
		// Token: 0x04001AA5 RID: 6821
		Th,
		/// <summary>The HTML <see langword="thead" /> element. </summary>
		// Token: 0x04001AA6 RID: 6822
		Thead,
		/// <summary>The HTML <see langword="title" /> element. </summary>
		// Token: 0x04001AA7 RID: 6823
		Title,
		/// <summary>The HTML <see langword="tr" /> element. </summary>
		// Token: 0x04001AA8 RID: 6824
		Tr,
		/// <summary>The HTML <see langword="tt" /> element. </summary>
		// Token: 0x04001AA9 RID: 6825
		Tt,
		/// <summary>The HTML <see langword="u" /> element. </summary>
		// Token: 0x04001AAA RID: 6826
		U,
		/// <summary>The HTML <see langword="ul" /> element. </summary>
		// Token: 0x04001AAB RID: 6827
		Ul,
		/// <summary>The HTML <see langword="var" /> element. </summary>
		// Token: 0x04001AAC RID: 6828
		Var,
		/// <summary>The HTML <see langword="wbr" /> element. </summary>
		// Token: 0x04001AAD RID: 6829
		Wbr,
		/// <summary>The HTML <see langword="xml" /> element. </summary>
		// Token: 0x04001AAE RID: 6830
		Xml
	}
}
