using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Xml;
using System.Xml.Serialization;
using System.Xml.Xsl;
using Microsoft.Win32;

namespace HtmlAgilityPack
{
	/// <summary>
	/// A utility class to get HTML document from HTTP.
	/// </summary>
	// Token: 0x02000015 RID: 21
	public class HtmlWeb
	{
		// Token: 0x17000058 RID: 88
		// (get) Token: 0x0600018A RID: 394 RVA: 0x0000B1BC File Offset: 0x000093BC
		internal static Dictionary<string, string> MimeTypes
		{
			get
			{
				if (HtmlWeb._mimeTypes != null)
				{
					return HtmlWeb._mimeTypes;
				}
				HtmlWeb._mimeTypes = new Dictionary<string, string>();
				HtmlWeb._mimeTypes.Add(".3dm", "x-world/x-3dmf");
				HtmlWeb._mimeTypes.Add(".3dmf", "x-world/x-3dmf");
				HtmlWeb._mimeTypes.Add(".a", "application/octet-stream");
				HtmlWeb._mimeTypes.Add(".aab", "application/x-authorware-bin");
				HtmlWeb._mimeTypes.Add(".aam", "application/x-authorware-map");
				HtmlWeb._mimeTypes.Add(".aas", "application/x-authorware-seg");
				HtmlWeb._mimeTypes.Add(".abc", "text/vnd.abc");
				HtmlWeb._mimeTypes.Add(".acgi", "text/html");
				HtmlWeb._mimeTypes.Add(".afl", "video/animaflex");
				HtmlWeb._mimeTypes.Add(".ai", "application/postscript");
				HtmlWeb._mimeTypes.Add(".aif", "audio/aiff");
				HtmlWeb._mimeTypes.Add(".aif", "audio/x-aiff");
				HtmlWeb._mimeTypes.Add(".aifc", "audio/aiff");
				HtmlWeb._mimeTypes.Add(".aifc", "audio/x-aiff");
				HtmlWeb._mimeTypes.Add(".aiff", "audio/aiff");
				HtmlWeb._mimeTypes.Add(".aiff", "audio/x-aiff");
				HtmlWeb._mimeTypes.Add(".aim", "application/x-aim");
				HtmlWeb._mimeTypes.Add(".aip", "text/x-audiosoft-intra");
				HtmlWeb._mimeTypes.Add(".ani", "application/x-navi-animation");
				HtmlWeb._mimeTypes.Add(".aos", "application/x-nokia-9000-communicator-add-on-software");
				HtmlWeb._mimeTypes.Add(".aps", "application/mime");
				HtmlWeb._mimeTypes.Add(".arc", "application/octet-stream");
				HtmlWeb._mimeTypes.Add(".arj", "application/arj");
				HtmlWeb._mimeTypes.Add(".arj", "application/octet-stream");
				HtmlWeb._mimeTypes.Add(".art", "image/x-jg");
				HtmlWeb._mimeTypes.Add(".asf", "video/x-ms-asf");
				HtmlWeb._mimeTypes.Add(".asm", "text/x-asm");
				HtmlWeb._mimeTypes.Add(".asp", "text/asp");
				HtmlWeb._mimeTypes.Add(".asx", "application/x-mplayer2");
				HtmlWeb._mimeTypes.Add(".asx", "video/x-ms-asf");
				HtmlWeb._mimeTypes.Add(".asx", "video/x-ms-asf-plugin");
				HtmlWeb._mimeTypes.Add(".au", "audio/basic");
				HtmlWeb._mimeTypes.Add(".au", "audio/x-au");
				HtmlWeb._mimeTypes.Add(".avi", "application/x-troff-msvideo");
				HtmlWeb._mimeTypes.Add(".avi", "video/avi");
				HtmlWeb._mimeTypes.Add(".avi", "video/msvideo");
				HtmlWeb._mimeTypes.Add(".avi", "video/x-msvideo");
				HtmlWeb._mimeTypes.Add(".avs", "video/avs-video");
				HtmlWeb._mimeTypes.Add(".bcpio", "application/x-bcpio");
				HtmlWeb._mimeTypes.Add(".bin", "application/mac-binary");
				HtmlWeb._mimeTypes.Add(".bin", "application/macbinary");
				HtmlWeb._mimeTypes.Add(".bin", "application/octet-stream");
				HtmlWeb._mimeTypes.Add(".bin", "application/x-binary");
				HtmlWeb._mimeTypes.Add(".bin", "application/x-macbinary");
				HtmlWeb._mimeTypes.Add(".bm", "image/bmp");
				HtmlWeb._mimeTypes.Add(".bmp", "image/bmp");
				HtmlWeb._mimeTypes.Add(".bmp", "image/x-windows-bmp");
				HtmlWeb._mimeTypes.Add(".boo", "application/book");
				HtmlWeb._mimeTypes.Add(".book", "application/book");
				HtmlWeb._mimeTypes.Add(".boz", "application/x-bzip2");
				HtmlWeb._mimeTypes.Add(".bsh", "application/x-bsh");
				HtmlWeb._mimeTypes.Add(".bz", "application/x-bzip");
				HtmlWeb._mimeTypes.Add(".bz2", "application/x-bzip2");
				HtmlWeb._mimeTypes.Add(".c", "text/plain");
				HtmlWeb._mimeTypes.Add(".c", "text/x-c");
				HtmlWeb._mimeTypes.Add(".c++", "text/plain");
				HtmlWeb._mimeTypes.Add(".cat", "application/vnd.ms-pki.seccat");
				HtmlWeb._mimeTypes.Add(".cc", "text/plain");
				HtmlWeb._mimeTypes.Add(".cc", "text/x-c");
				HtmlWeb._mimeTypes.Add(".ccad", "application/clariscad");
				HtmlWeb._mimeTypes.Add(".cco", "application/x-cocoa");
				HtmlWeb._mimeTypes.Add(".cdf", "application/cdf");
				HtmlWeb._mimeTypes.Add(".cdf", "application/x-cdf");
				HtmlWeb._mimeTypes.Add(".cdf", "application/x-netcdf");
				HtmlWeb._mimeTypes.Add(".cer", "application/pkix-cert");
				HtmlWeb._mimeTypes.Add(".cer", "application/x-x509-ca-cert");
				HtmlWeb._mimeTypes.Add(".cha", "application/x-chat");
				HtmlWeb._mimeTypes.Add(".chat", "application/x-chat");
				HtmlWeb._mimeTypes.Add(".class", "application/java");
				HtmlWeb._mimeTypes.Add(".class", "application/java-byte-code");
				HtmlWeb._mimeTypes.Add(".class", "application/x-java-class");
				HtmlWeb._mimeTypes.Add(".com", "application/octet-stream");
				HtmlWeb._mimeTypes.Add(".com", "text/plain");
				HtmlWeb._mimeTypes.Add(".conf", "text/plain");
				HtmlWeb._mimeTypes.Add(".cpio", "application/x-cpio");
				HtmlWeb._mimeTypes.Add(".cpp", "text/x-c");
				HtmlWeb._mimeTypes.Add(".cpt", "application/mac-compactpro");
				HtmlWeb._mimeTypes.Add(".cpt", "application/x-compactpro");
				HtmlWeb._mimeTypes.Add(".cpt", "application/x-cpt");
				HtmlWeb._mimeTypes.Add(".crl", "application/pkcs-crl");
				HtmlWeb._mimeTypes.Add(".crl", "application/pkix-crl");
				HtmlWeb._mimeTypes.Add(".crt", "application/pkix-cert");
				HtmlWeb._mimeTypes.Add(".crt", "application/x-x509-ca-cert");
				HtmlWeb._mimeTypes.Add(".crt", "application/x-x509-user-cert");
				HtmlWeb._mimeTypes.Add(".csh", "application/x-csh");
				HtmlWeb._mimeTypes.Add(".csh", "text/x-script.csh");
				HtmlWeb._mimeTypes.Add(".css", "application/x-pointplus");
				HtmlWeb._mimeTypes.Add(".css", "text/css");
				HtmlWeb._mimeTypes.Add(".cxx", "text/plain");
				HtmlWeb._mimeTypes.Add(".dcr", "application/x-director");
				HtmlWeb._mimeTypes.Add(".deepv", "application/x-deepv");
				HtmlWeb._mimeTypes.Add(".def", "text/plain");
				HtmlWeb._mimeTypes.Add(".der", "application/x-x509-ca-cert");
				HtmlWeb._mimeTypes.Add(".dif", "video/x-dv");
				HtmlWeb._mimeTypes.Add(".dir", "application/x-director");
				HtmlWeb._mimeTypes.Add(".dl", "video/dl");
				HtmlWeb._mimeTypes.Add(".dl", "video/x-dl");
				HtmlWeb._mimeTypes.Add(".doc", "application/msword");
				HtmlWeb._mimeTypes.Add(".dot", "application/msword");
				HtmlWeb._mimeTypes.Add(".dp", "application/commonground");
				HtmlWeb._mimeTypes.Add(".drw", "application/drafting");
				HtmlWeb._mimeTypes.Add(".dump", "application/octet-stream");
				HtmlWeb._mimeTypes.Add(".dv", "video/x-dv");
				HtmlWeb._mimeTypes.Add(".dvi", "application/x-dvi");
				HtmlWeb._mimeTypes.Add(".dwf", "model/vnd.dwf");
				HtmlWeb._mimeTypes.Add(".dwg", "application/acad");
				HtmlWeb._mimeTypes.Add(".dwg", "image/vnd.dwg");
				HtmlWeb._mimeTypes.Add(".dwg", "image/x-dwg");
				HtmlWeb._mimeTypes.Add(".dxf", "application/dxf");
				HtmlWeb._mimeTypes.Add(".dxf", "image/vnd.dwg");
				HtmlWeb._mimeTypes.Add(".dxf", "image/x-dwg");
				HtmlWeb._mimeTypes.Add(".dxr", "application/x-director");
				HtmlWeb._mimeTypes.Add(".el", "text/x-script.elisp");
				HtmlWeb._mimeTypes.Add(".elc", "application/x-bytecode.elisp");
				HtmlWeb._mimeTypes.Add(".elc", "application/x-elc");
				HtmlWeb._mimeTypes.Add(".env", "application/x-envoy");
				HtmlWeb._mimeTypes.Add(".eps", "application/postscript");
				HtmlWeb._mimeTypes.Add(".es", "application/x-esrehber");
				HtmlWeb._mimeTypes.Add(".etx", "text/x-setext");
				HtmlWeb._mimeTypes.Add(".evy", "application/envoy");
				HtmlWeb._mimeTypes.Add(".evy", "application/x-envoy");
				HtmlWeb._mimeTypes.Add(".exe", "application/octet-stream");
				HtmlWeb._mimeTypes.Add(".f", "text/plain");
				HtmlWeb._mimeTypes.Add(".f", "text/x-fortran");
				HtmlWeb._mimeTypes.Add(".f77", "text/x-fortran");
				HtmlWeb._mimeTypes.Add(".f90", "text/plain");
				HtmlWeb._mimeTypes.Add(".f90", "text/x-fortran");
				HtmlWeb._mimeTypes.Add(".fdf", "application/vnd.fdf");
				HtmlWeb._mimeTypes.Add(".fif", "application/fractals");
				HtmlWeb._mimeTypes.Add(".fif", "image/fif");
				HtmlWeb._mimeTypes.Add(".fli", "video/fli");
				HtmlWeb._mimeTypes.Add(".fli", "video/x-fli");
				HtmlWeb._mimeTypes.Add(".flo", "image/florian");
				HtmlWeb._mimeTypes.Add(".flx", "text/vnd.fmi.flexstor");
				HtmlWeb._mimeTypes.Add(".fmf", "video/x-atomic3d-feature");
				HtmlWeb._mimeTypes.Add(".for", "text/plain");
				HtmlWeb._mimeTypes.Add(".for", "text/x-fortran");
				HtmlWeb._mimeTypes.Add(".fpx", "image/vnd.fpx");
				HtmlWeb._mimeTypes.Add(".fpx", "image/vnd.net-fpx");
				HtmlWeb._mimeTypes.Add(".frl", "application/freeloader");
				HtmlWeb._mimeTypes.Add(".funk", "audio/make");
				HtmlWeb._mimeTypes.Add(".g", "text/plain");
				HtmlWeb._mimeTypes.Add(".g3", "image/g3fax");
				HtmlWeb._mimeTypes.Add(".gif", "image/gif");
				HtmlWeb._mimeTypes.Add(".gl", "video/gl");
				HtmlWeb._mimeTypes.Add(".gl", "video/x-gl");
				HtmlWeb._mimeTypes.Add(".gsd", "audio/x-gsm");
				HtmlWeb._mimeTypes.Add(".gsm", "audio/x-gsm");
				HtmlWeb._mimeTypes.Add(".gsp", "application/x-gsp");
				HtmlWeb._mimeTypes.Add(".gss", "application/x-gss");
				HtmlWeb._mimeTypes.Add(".gtar", "application/x-gtar");
				HtmlWeb._mimeTypes.Add(".gz", "application/x-compressed");
				HtmlWeb._mimeTypes.Add(".gz", "application/x-gzip");
				HtmlWeb._mimeTypes.Add(".gzip", "application/x-gzip");
				HtmlWeb._mimeTypes.Add(".gzip", "multipart/x-gzip");
				HtmlWeb._mimeTypes.Add(".h", "text/plain");
				HtmlWeb._mimeTypes.Add(".h", "text/x-h");
				HtmlWeb._mimeTypes.Add(".hdf", "application/x-hdf");
				HtmlWeb._mimeTypes.Add(".help", "application/x-helpfile");
				HtmlWeb._mimeTypes.Add(".hgl", "application/vnd.hp-hpgl");
				HtmlWeb._mimeTypes.Add(".hh", "text/plain");
				HtmlWeb._mimeTypes.Add(".hh", "text/x-h");
				HtmlWeb._mimeTypes.Add(".hlb", "text/x-script");
				HtmlWeb._mimeTypes.Add(".hlp", "application/hlp");
				HtmlWeb._mimeTypes.Add(".hlp", "application/x-helpfile");
				HtmlWeb._mimeTypes.Add(".hlp", "application/x-winhelp");
				HtmlWeb._mimeTypes.Add(".hpg", "application/vnd.hp-hpgl");
				HtmlWeb._mimeTypes.Add(".hpgl", "application/vnd.hp-hpgl");
				HtmlWeb._mimeTypes.Add(".hqx", "application/binhex");
				HtmlWeb._mimeTypes.Add(".hqx", "application/binhex4");
				HtmlWeb._mimeTypes.Add(".hqx", "application/mac-binhex");
				HtmlWeb._mimeTypes.Add(".hqx", "application/mac-binhex40");
				HtmlWeb._mimeTypes.Add(".hqx", "application/x-binhex40");
				HtmlWeb._mimeTypes.Add(".hqx", "application/x-mac-binhex40");
				HtmlWeb._mimeTypes.Add(".hta", "application/hta");
				HtmlWeb._mimeTypes.Add(".htc", "text/x-component");
				HtmlWeb._mimeTypes.Add(".htm", "text/html");
				HtmlWeb._mimeTypes.Add(".html", "text/html");
				HtmlWeb._mimeTypes.Add(".htmls", "text/html");
				HtmlWeb._mimeTypes.Add(".htt", "text/webviewhtml");
				HtmlWeb._mimeTypes.Add(".htx", "text/html");
				HtmlWeb._mimeTypes.Add(".ice", "x-conference/x-cooltalk");
				HtmlWeb._mimeTypes.Add(".ico", "image/x-icon");
				HtmlWeb._mimeTypes.Add(".idc", "text/plain");
				HtmlWeb._mimeTypes.Add(".ief", "image/ief");
				HtmlWeb._mimeTypes.Add(".iefs", "image/ief");
				HtmlWeb._mimeTypes.Add(".iges", "application/iges");
				HtmlWeb._mimeTypes.Add(".iges", "model/iges");
				HtmlWeb._mimeTypes.Add(".igs", "application/iges");
				HtmlWeb._mimeTypes.Add(".igs", "model/iges");
				HtmlWeb._mimeTypes.Add(".ima", "application/x-ima");
				HtmlWeb._mimeTypes.Add(".imap", "application/x-httpd-imap");
				HtmlWeb._mimeTypes.Add(".inf", "application/inf");
				HtmlWeb._mimeTypes.Add(".ins", "application/x-internett-signup");
				HtmlWeb._mimeTypes.Add(".ip", "application/x-ip2");
				HtmlWeb._mimeTypes.Add(".isu", "video/x-isvideo");
				HtmlWeb._mimeTypes.Add(".it", "audio/it");
				HtmlWeb._mimeTypes.Add(".iv", "application/x-inventor");
				HtmlWeb._mimeTypes.Add(".ivr", "i-world/i-vrml");
				HtmlWeb._mimeTypes.Add(".ivy", "application/x-livescreen");
				HtmlWeb._mimeTypes.Add(".jam", "audio/x-jam");
				HtmlWeb._mimeTypes.Add(".jav", "text/plain");
				HtmlWeb._mimeTypes.Add(".jav", "text/x-java-source");
				HtmlWeb._mimeTypes.Add(".java", "text/plain");
				HtmlWeb._mimeTypes.Add(".java", "text/x-java-source");
				HtmlWeb._mimeTypes.Add(".jcm", "application/x-java-commerce");
				HtmlWeb._mimeTypes.Add(".jfif", "image/jpeg");
				HtmlWeb._mimeTypes.Add(".jfif", "image/pjpeg");
				HtmlWeb._mimeTypes.Add(".jfif-tbnl", "image/jpeg");
				HtmlWeb._mimeTypes.Add(".jpe", "image/jpeg");
				HtmlWeb._mimeTypes.Add(".jpe", "image/pjpeg");
				HtmlWeb._mimeTypes.Add(".jpeg", "image/jpeg");
				HtmlWeb._mimeTypes.Add(".jpeg", "image/pjpeg");
				HtmlWeb._mimeTypes.Add(".jpg", "image/jpeg");
				HtmlWeb._mimeTypes.Add(".jpg", "image/pjpeg");
				HtmlWeb._mimeTypes.Add(".jps", "image/x-jps");
				HtmlWeb._mimeTypes.Add(".js", "application/x-javascript");
				HtmlWeb._mimeTypes.Add(".js", "application/javascript");
				HtmlWeb._mimeTypes.Add(".js", "application/ecmascript");
				HtmlWeb._mimeTypes.Add(".js", "text/javascript");
				HtmlWeb._mimeTypes.Add(".js", "text/ecmascript");
				HtmlWeb._mimeTypes.Add(".jut", "image/jutvision");
				HtmlWeb._mimeTypes.Add(".kar", "audio/midi");
				HtmlWeb._mimeTypes.Add(".kar", "music/x-karaoke");
				HtmlWeb._mimeTypes.Add(".ksh", "application/x-ksh");
				HtmlWeb._mimeTypes.Add(".ksh", "text/x-script.ksh");
				HtmlWeb._mimeTypes.Add(".la", "audio/nspaudio");
				HtmlWeb._mimeTypes.Add(".la", "audio/x-nspaudio");
				HtmlWeb._mimeTypes.Add(".lam", "audio/x-liveaudio");
				HtmlWeb._mimeTypes.Add(".latex", "application/x-latex");
				HtmlWeb._mimeTypes.Add(".lha", "application/lha");
				HtmlWeb._mimeTypes.Add(".lha", "application/octet-stream");
				HtmlWeb._mimeTypes.Add(".lha", "application/x-lha");
				HtmlWeb._mimeTypes.Add(".lhx", "application/octet-stream");
				HtmlWeb._mimeTypes.Add(".list", "text/plain");
				HtmlWeb._mimeTypes.Add(".lma", "audio/nspaudio");
				HtmlWeb._mimeTypes.Add(".lma", "audio/x-nspaudio");
				HtmlWeb._mimeTypes.Add(".log", "text/plain");
				HtmlWeb._mimeTypes.Add(".lsp", "application/x-lisp");
				HtmlWeb._mimeTypes.Add(".lsp", "text/x-script.lisp");
				HtmlWeb._mimeTypes.Add(".lst", "text/plain");
				HtmlWeb._mimeTypes.Add(".lsx", "text/x-la-asf");
				HtmlWeb._mimeTypes.Add(".ltx", "application/x-latex");
				HtmlWeb._mimeTypes.Add(".lzh", "application/octet-stream");
				HtmlWeb._mimeTypes.Add(".lzh", "application/x-lzh");
				HtmlWeb._mimeTypes.Add(".lzx", "application/lzx");
				HtmlWeb._mimeTypes.Add(".lzx", "application/octet-stream");
				HtmlWeb._mimeTypes.Add(".lzx", "application/x-lzx");
				HtmlWeb._mimeTypes.Add(".m", "text/plain");
				HtmlWeb._mimeTypes.Add(".m", "text/x-m");
				HtmlWeb._mimeTypes.Add(".m1v", "video/mpeg");
				HtmlWeb._mimeTypes.Add(".m2a", "audio/mpeg");
				HtmlWeb._mimeTypes.Add(".m2v", "video/mpeg");
				HtmlWeb._mimeTypes.Add(".m3u", "audio/x-mpequrl");
				HtmlWeb._mimeTypes.Add(".man", "application/x-troff-man");
				HtmlWeb._mimeTypes.Add(".map", "application/x-navimap");
				HtmlWeb._mimeTypes.Add(".mar", "text/plain");
				HtmlWeb._mimeTypes.Add(".mbd", "application/mbedlet");
				HtmlWeb._mimeTypes.Add(".mc$", "application/x-magic-cap-package-1.0");
				HtmlWeb._mimeTypes.Add(".mcd", "application/mcad");
				HtmlWeb._mimeTypes.Add(".mcd", "application/x-mathcad");
				HtmlWeb._mimeTypes.Add(".mcf", "image/vasa");
				HtmlWeb._mimeTypes.Add(".mcf", "text/mcf");
				HtmlWeb._mimeTypes.Add(".mcp", "application/netmc");
				HtmlWeb._mimeTypes.Add(".me", "application/x-troff-me");
				HtmlWeb._mimeTypes.Add(".mht", "message/rfc822");
				HtmlWeb._mimeTypes.Add(".mhtml", "message/rfc822");
				HtmlWeb._mimeTypes.Add(".mid", "application/x-midi");
				HtmlWeb._mimeTypes.Add(".mid", "audio/midi");
				HtmlWeb._mimeTypes.Add(".mid", "audio/x-mid");
				HtmlWeb._mimeTypes.Add(".mid", "audio/x-midi");
				HtmlWeb._mimeTypes.Add(".mid", "music/crescendo");
				HtmlWeb._mimeTypes.Add(".mid", "x-music/x-midi");
				HtmlWeb._mimeTypes.Add(".midi", "application/x-midi");
				HtmlWeb._mimeTypes.Add(".midi", "audio/midi");
				HtmlWeb._mimeTypes.Add(".midi", "audio/x-mid");
				HtmlWeb._mimeTypes.Add(".midi", "audio/x-midi");
				HtmlWeb._mimeTypes.Add(".midi", "music/crescendo");
				HtmlWeb._mimeTypes.Add(".midi", "x-music/x-midi");
				HtmlWeb._mimeTypes.Add(".mif", "application/x-frame");
				HtmlWeb._mimeTypes.Add(".mif", "application/x-mif");
				HtmlWeb._mimeTypes.Add(".mime", "message/rfc822");
				HtmlWeb._mimeTypes.Add(".mime", "www/mime");
				HtmlWeb._mimeTypes.Add(".mjf", "audio/x-vnd.audioexplosion.mjuicemediafile");
				HtmlWeb._mimeTypes.Add(".mjpg", "video/x-motion-jpeg");
				HtmlWeb._mimeTypes.Add(".mm", "application/base64");
				HtmlWeb._mimeTypes.Add(".mm", "application/x-meme");
				HtmlWeb._mimeTypes.Add(".mme", "application/base64");
				HtmlWeb._mimeTypes.Add(".mod", "audio/mod");
				HtmlWeb._mimeTypes.Add(".mod", "audio/x-mod");
				HtmlWeb._mimeTypes.Add(".moov", "video/quicktime");
				HtmlWeb._mimeTypes.Add(".mov", "video/quicktime");
				HtmlWeb._mimeTypes.Add(".movie", "video/x-sgi-movie");
				HtmlWeb._mimeTypes.Add(".mp2", "audio/mpeg");
				HtmlWeb._mimeTypes.Add(".mp2", "audio/x-mpeg");
				HtmlWeb._mimeTypes.Add(".mp2", "video/mpeg");
				HtmlWeb._mimeTypes.Add(".mp2", "video/x-mpeg");
				HtmlWeb._mimeTypes.Add(".mp2", "video/x-mpeq2a");
				HtmlWeb._mimeTypes.Add(".mp3", "audio/mpeg3");
				HtmlWeb._mimeTypes.Add(".mp3", "audio/x-mpeg-3");
				HtmlWeb._mimeTypes.Add(".mp3", "video/mpeg");
				HtmlWeb._mimeTypes.Add(".mp3", "video/x-mpeg");
				HtmlWeb._mimeTypes.Add(".mpa", "audio/mpeg");
				HtmlWeb._mimeTypes.Add(".mpa", "video/mpeg");
				HtmlWeb._mimeTypes.Add(".mpc", "application/x-project");
				HtmlWeb._mimeTypes.Add(".mpe", "video/mpeg");
				HtmlWeb._mimeTypes.Add(".mpeg", "video/mpeg");
				HtmlWeb._mimeTypes.Add(".mpg", "audio/mpeg");
				HtmlWeb._mimeTypes.Add(".mpg", "video/mpeg");
				HtmlWeb._mimeTypes.Add(".mpga", "audio/mpeg");
				HtmlWeb._mimeTypes.Add(".mpp", "application/vnd.ms-project");
				HtmlWeb._mimeTypes.Add(".mpt", "application/x-project");
				HtmlWeb._mimeTypes.Add(".mpv", "application/x-project");
				HtmlWeb._mimeTypes.Add(".mpx", "application/x-project");
				HtmlWeb._mimeTypes.Add(".mrc", "application/marc");
				HtmlWeb._mimeTypes.Add(".ms", "application/x-troff-ms");
				HtmlWeb._mimeTypes.Add(".mv", "video/x-sgi-movie");
				HtmlWeb._mimeTypes.Add(".my", "audio/make");
				HtmlWeb._mimeTypes.Add(".mzz", "application/x-vnd.audioexplosion.mzz");
				HtmlWeb._mimeTypes.Add(".nap", "image/naplps");
				HtmlWeb._mimeTypes.Add(".naplps", "image/naplps");
				HtmlWeb._mimeTypes.Add(".nc", "application/x-netcdf");
				HtmlWeb._mimeTypes.Add(".ncm", "application/vnd.nokia.configuration-message");
				HtmlWeb._mimeTypes.Add(".nif", "image/x-niff");
				HtmlWeb._mimeTypes.Add(".niff", "image/x-niff");
				HtmlWeb._mimeTypes.Add(".nix", "application/x-mix-transfer");
				HtmlWeb._mimeTypes.Add(".nsc", "application/x-conference");
				HtmlWeb._mimeTypes.Add(".nvd", "application/x-navidoc");
				HtmlWeb._mimeTypes.Add(".o", "application/octet-stream");
				HtmlWeb._mimeTypes.Add(".oda", "application/oda");
				HtmlWeb._mimeTypes.Add(".omc", "application/x-omc");
				HtmlWeb._mimeTypes.Add(".omcd", "application/x-omcdatamaker");
				HtmlWeb._mimeTypes.Add(".omcr", "application/x-omcregerator");
				HtmlWeb._mimeTypes.Add(".p", "text/x-pascal");
				HtmlWeb._mimeTypes.Add(".p10", "application/pkcs10");
				HtmlWeb._mimeTypes.Add(".p10", "application/x-pkcs10");
				HtmlWeb._mimeTypes.Add(".p12", "application/pkcs-12");
				HtmlWeb._mimeTypes.Add(".p12", "application/x-pkcs12");
				HtmlWeb._mimeTypes.Add(".p7a", "application/x-pkcs7-signature");
				HtmlWeb._mimeTypes.Add(".p7c", "application/pkcs7-mime");
				HtmlWeb._mimeTypes.Add(".p7c", "application/x-pkcs7-mime");
				HtmlWeb._mimeTypes.Add(".p7m", "application/pkcs7-mime");
				HtmlWeb._mimeTypes.Add(".p7m", "application/x-pkcs7-mime");
				HtmlWeb._mimeTypes.Add(".p7r", "application/x-pkcs7-certreqresp");
				HtmlWeb._mimeTypes.Add(".p7s", "application/pkcs7-signature");
				HtmlWeb._mimeTypes.Add(".part", "application/pro_eng");
				HtmlWeb._mimeTypes.Add(".pas", "text/pascal");
				HtmlWeb._mimeTypes.Add(".pbm", "image/x-portable-bitmap");
				HtmlWeb._mimeTypes.Add(".pcl", "application/vnd.hp-pcl");
				HtmlWeb._mimeTypes.Add(".pcl", "application/x-pcl");
				HtmlWeb._mimeTypes.Add(".pct", "image/x-pict");
				HtmlWeb._mimeTypes.Add(".pcx", "image/x-pcx");
				HtmlWeb._mimeTypes.Add(".pdb", "chemical/x-pdb");
				HtmlWeb._mimeTypes.Add(".pdf", "application/pdf");
				HtmlWeb._mimeTypes.Add(".pfunk", "audio/make");
				HtmlWeb._mimeTypes.Add(".pfunk", "audio/make.my.funk");
				HtmlWeb._mimeTypes.Add(".pgm", "image/x-portable-graymap");
				HtmlWeb._mimeTypes.Add(".pgm", "image/x-portable-greymap");
				HtmlWeb._mimeTypes.Add(".pic", "image/pict");
				HtmlWeb._mimeTypes.Add(".pict", "image/pict");
				HtmlWeb._mimeTypes.Add(".pkg", "application/x-newton-compatible-pkg");
				HtmlWeb._mimeTypes.Add(".pko", "application/vnd.ms-pki.pko");
				HtmlWeb._mimeTypes.Add(".pl", "text/plain");
				HtmlWeb._mimeTypes.Add(".pl", "text/x-script.perl");
				HtmlWeb._mimeTypes.Add(".plx", "application/x-pixclscript");
				HtmlWeb._mimeTypes.Add(".pm", "image/x-xpixmap");
				HtmlWeb._mimeTypes.Add(".pm", "text/x-script.perl-module");
				HtmlWeb._mimeTypes.Add(".pm4", "application/x-pagemaker");
				HtmlWeb._mimeTypes.Add(".pm5", "application/x-pagemaker");
				HtmlWeb._mimeTypes.Add(".png", "image/png");
				HtmlWeb._mimeTypes.Add(".pnm", "application/x-portable-anymap");
				HtmlWeb._mimeTypes.Add(".pnm", "image/x-portable-anymap");
				HtmlWeb._mimeTypes.Add(".pot", "application/mspowerpoint");
				HtmlWeb._mimeTypes.Add(".pot", "application/vnd.ms-powerpoint");
				HtmlWeb._mimeTypes.Add(".pov", "model/x-pov");
				HtmlWeb._mimeTypes.Add(".ppa", "application/vnd.ms-powerpoint");
				HtmlWeb._mimeTypes.Add(".ppm", "image/x-portable-pixmap");
				HtmlWeb._mimeTypes.Add(".pps", "application/mspowerpoint");
				HtmlWeb._mimeTypes.Add(".pps", "application/vnd.ms-powerpoint");
				HtmlWeb._mimeTypes.Add(".ppt", "application/mspowerpoint");
				HtmlWeb._mimeTypes.Add(".ppt", "application/powerpoint");
				HtmlWeb._mimeTypes.Add(".ppt", "application/vnd.ms-powerpoint");
				HtmlWeb._mimeTypes.Add(".ppt", "application/x-mspowerpoint");
				HtmlWeb._mimeTypes.Add(".ppz", "application/mspowerpoint");
				HtmlWeb._mimeTypes.Add(".pre", "application/x-freelance");
				HtmlWeb._mimeTypes.Add(".prt", "application/pro_eng");
				HtmlWeb._mimeTypes.Add(".ps", "application/postscript");
				HtmlWeb._mimeTypes.Add(".psd", "application/octet-stream");
				HtmlWeb._mimeTypes.Add(".pvu", "paleovu/x-pv");
				HtmlWeb._mimeTypes.Add(".pwz", "application/vnd.ms-powerpoint");
				HtmlWeb._mimeTypes.Add(".py", "text/x-script.phyton");
				HtmlWeb._mimeTypes.Add(".pyc", "applicaiton/x-bytecode.python");
				HtmlWeb._mimeTypes.Add(".qcp", "audio/vnd.qcelp");
				HtmlWeb._mimeTypes.Add(".qd3", "x-world/x-3dmf");
				HtmlWeb._mimeTypes.Add(".qd3d", "x-world/x-3dmf");
				HtmlWeb._mimeTypes.Add(".qif", "image/x-quicktime");
				HtmlWeb._mimeTypes.Add(".qt", "video/quicktime");
				HtmlWeb._mimeTypes.Add(".qtc", "video/x-qtc");
				HtmlWeb._mimeTypes.Add(".qti", "image/x-quicktime");
				HtmlWeb._mimeTypes.Add(".qtif", "image/x-quicktime");
				HtmlWeb._mimeTypes.Add(".ra", "audio/x-pn-realaudio");
				HtmlWeb._mimeTypes.Add(".ra", "audio/x-pn-realaudio-plugin");
				HtmlWeb._mimeTypes.Add(".ra", "audio/x-realaudio");
				HtmlWeb._mimeTypes.Add(".ram", "audio/x-pn-realaudio");
				HtmlWeb._mimeTypes.Add(".ras", "application/x-cmu-raster");
				HtmlWeb._mimeTypes.Add(".ras", "image/cmu-raster");
				HtmlWeb._mimeTypes.Add(".ras", "image/x-cmu-raster");
				HtmlWeb._mimeTypes.Add(".rast", "image/cmu-raster");
				HtmlWeb._mimeTypes.Add(".rexx", "text/x-script.rexx");
				HtmlWeb._mimeTypes.Add(".rf", "image/vnd.rn-realflash");
				HtmlWeb._mimeTypes.Add(".rgb", "image/x-rgb");
				HtmlWeb._mimeTypes.Add(".rm", "application/vnd.rn-realmedia");
				HtmlWeb._mimeTypes.Add(".rm", "audio/x-pn-realaudio");
				HtmlWeb._mimeTypes.Add(".rmi", "audio/mid");
				HtmlWeb._mimeTypes.Add(".rmm", "audio/x-pn-realaudio");
				HtmlWeb._mimeTypes.Add(".rmp", "audio/x-pn-realaudio");
				HtmlWeb._mimeTypes.Add(".rmp", "audio/x-pn-realaudio-plugin");
				HtmlWeb._mimeTypes.Add(".rng", "application/ringing-tones");
				HtmlWeb._mimeTypes.Add(".rng", "application/vnd.nokia.ringing-tone");
				HtmlWeb._mimeTypes.Add(".rnx", "application/vnd.rn-realplayer");
				HtmlWeb._mimeTypes.Add(".roff", "application/x-troff");
				HtmlWeb._mimeTypes.Add(".rp", "image/vnd.rn-realpix");
				HtmlWeb._mimeTypes.Add(".rpm", "audio/x-pn-realaudio-plugin");
				HtmlWeb._mimeTypes.Add(".rt", "text/richtext");
				HtmlWeb._mimeTypes.Add(".rt", "text/vnd.rn-realtext");
				HtmlWeb._mimeTypes.Add(".rtf", "application/rtf");
				HtmlWeb._mimeTypes.Add(".rtf", "application/x-rtf");
				HtmlWeb._mimeTypes.Add(".rtf", "text/richtext");
				HtmlWeb._mimeTypes.Add(".rtx", "application/rtf");
				HtmlWeb._mimeTypes.Add(".rtx", "text/richtext");
				HtmlWeb._mimeTypes.Add(".rv", "video/vnd.rn-realvideo");
				HtmlWeb._mimeTypes.Add(".s", "text/x-asm");
				HtmlWeb._mimeTypes.Add(".s3m", "audio/s3m");
				HtmlWeb._mimeTypes.Add(".saveme", "application/octet-stream");
				HtmlWeb._mimeTypes.Add(".sbk", "application/x-tbook");
				HtmlWeb._mimeTypes.Add(".scm", "application/x-lotusscreencam");
				HtmlWeb._mimeTypes.Add(".scm", "text/x-script.guile");
				HtmlWeb._mimeTypes.Add(".scm", "text/x-script.scheme");
				HtmlWeb._mimeTypes.Add(".scm", "video/x-scm");
				HtmlWeb._mimeTypes.Add(".sdml", "text/plain");
				HtmlWeb._mimeTypes.Add(".sdp", "application/sdp");
				HtmlWeb._mimeTypes.Add(".sdp", "application/x-sdp");
				HtmlWeb._mimeTypes.Add(".sdr", "application/sounder");
				HtmlWeb._mimeTypes.Add(".sea", "application/sea");
				HtmlWeb._mimeTypes.Add(".sea", "application/x-sea");
				HtmlWeb._mimeTypes.Add(".set", "application/set");
				HtmlWeb._mimeTypes.Add(".sgm", "text/sgml");
				HtmlWeb._mimeTypes.Add(".sgm", "text/x-sgml");
				HtmlWeb._mimeTypes.Add(".sgml", "text/sgml");
				HtmlWeb._mimeTypes.Add(".sgml", "text/x-sgml");
				HtmlWeb._mimeTypes.Add(".sh", "application/x-bsh");
				HtmlWeb._mimeTypes.Add(".sh", "application/x-sh");
				HtmlWeb._mimeTypes.Add(".sh", "application/x-shar");
				HtmlWeb._mimeTypes.Add(".sh", "text/x-script.sh");
				HtmlWeb._mimeTypes.Add(".shar", "application/x-bsh");
				HtmlWeb._mimeTypes.Add(".shar", "application/x-shar");
				HtmlWeb._mimeTypes.Add(".shtml", "text/html");
				HtmlWeb._mimeTypes.Add(".shtml", "text/x-server-parsed-html");
				HtmlWeb._mimeTypes.Add(".sid", "audio/x-psid");
				HtmlWeb._mimeTypes.Add(".sit", "application/x-sit");
				HtmlWeb._mimeTypes.Add(".sit", "application/x-stuffit");
				HtmlWeb._mimeTypes.Add(".skd", "application/x-koan");
				HtmlWeb._mimeTypes.Add(".skm", "application/x-koan");
				HtmlWeb._mimeTypes.Add(".skp", "application/x-koan");
				HtmlWeb._mimeTypes.Add(".skt", "application/x-koan");
				HtmlWeb._mimeTypes.Add(".sl", "application/x-seelogo");
				HtmlWeb._mimeTypes.Add(".smi", "application/smil");
				HtmlWeb._mimeTypes.Add(".smil", "application/smil");
				HtmlWeb._mimeTypes.Add(".snd", "audio/basic");
				HtmlWeb._mimeTypes.Add(".snd", "audio/x-adpcm");
				HtmlWeb._mimeTypes.Add(".sol", "application/solids");
				HtmlWeb._mimeTypes.Add(".spc", "application/x-pkcs7-certificates");
				HtmlWeb._mimeTypes.Add(".spc", "text/x-speech");
				HtmlWeb._mimeTypes.Add(".spl", "application/futuresplash");
				HtmlWeb._mimeTypes.Add(".spr", "application/x-sprite");
				HtmlWeb._mimeTypes.Add(".sprite", "application/x-sprite");
				HtmlWeb._mimeTypes.Add(".src", "application/x-wais-source");
				HtmlWeb._mimeTypes.Add(".ssi", "text/x-server-parsed-html");
				HtmlWeb._mimeTypes.Add(".ssm", "application/streamingmedia");
				HtmlWeb._mimeTypes.Add(".sst", "application/vnd.ms-pki.certstore");
				HtmlWeb._mimeTypes.Add(".step", "application/step");
				HtmlWeb._mimeTypes.Add(".stl", "application/sla");
				HtmlWeb._mimeTypes.Add(".stl", "application/vnd.ms-pki.stl");
				HtmlWeb._mimeTypes.Add(".stl", "application/x-navistyle");
				HtmlWeb._mimeTypes.Add(".stp", "application/step");
				HtmlWeb._mimeTypes.Add(".sv4cpio", "application/x-sv4cpio");
				HtmlWeb._mimeTypes.Add(".sv4crc", "application/x-sv4crc");
				HtmlWeb._mimeTypes.Add(".svf", "image/vnd.dwg");
				HtmlWeb._mimeTypes.Add(".svf", "image/x-dwg");
				HtmlWeb._mimeTypes.Add(".svr", "application/x-world");
				HtmlWeb._mimeTypes.Add(".svr", "x-world/x-svr");
				HtmlWeb._mimeTypes.Add(".swf", "application/x-shockwave-flash");
				HtmlWeb._mimeTypes.Add(".t", "application/x-troff");
				HtmlWeb._mimeTypes.Add(".talk", "text/x-speech");
				HtmlWeb._mimeTypes.Add(".tar", "application/x-tar");
				HtmlWeb._mimeTypes.Add(".tbk", "application/toolbook");
				HtmlWeb._mimeTypes.Add(".tbk", "application/x-tbook");
				HtmlWeb._mimeTypes.Add(".tcl", "application/x-tcl");
				HtmlWeb._mimeTypes.Add(".tcl", "text/x-script.tcl");
				HtmlWeb._mimeTypes.Add(".tcsh", "text/x-script.tcsh");
				HtmlWeb._mimeTypes.Add(".tex", "application/x-tex");
				HtmlWeb._mimeTypes.Add(".texi", "application/x-texinfo");
				HtmlWeb._mimeTypes.Add(".texinfo", "application/x-texinfo");
				HtmlWeb._mimeTypes.Add(".text", "application/plain");
				HtmlWeb._mimeTypes.Add(".text", "text/plain");
				HtmlWeb._mimeTypes.Add(".tgz", "application/gnutar");
				HtmlWeb._mimeTypes.Add(".tgz", "application/x-compressed");
				HtmlWeb._mimeTypes.Add(".tif", "image/tiff");
				HtmlWeb._mimeTypes.Add(".tif", "image/x-tiff");
				HtmlWeb._mimeTypes.Add(".tiff", "image/tiff");
				HtmlWeb._mimeTypes.Add(".tiff", "image/x-tiff");
				HtmlWeb._mimeTypes.Add(".tr", "application/x-troff");
				HtmlWeb._mimeTypes.Add(".tsi", "audio/tsp-audio");
				HtmlWeb._mimeTypes.Add(".tsp", "application/dsptype");
				HtmlWeb._mimeTypes.Add(".tsp", "audio/tsplayer");
				HtmlWeb._mimeTypes.Add(".tsv", "text/tab-separated-values");
				HtmlWeb._mimeTypes.Add(".turbot", "image/florian");
				HtmlWeb._mimeTypes.Add(".txt", "text/plain");
				HtmlWeb._mimeTypes.Add(".uil", "text/x-uil");
				HtmlWeb._mimeTypes.Add(".uni", "text/uri-list");
				HtmlWeb._mimeTypes.Add(".unis", "text/uri-list");
				HtmlWeb._mimeTypes.Add(".unv", "application/i-deas");
				HtmlWeb._mimeTypes.Add(".uri", "text/uri-list");
				HtmlWeb._mimeTypes.Add(".uris", "text/uri-list");
				HtmlWeb._mimeTypes.Add(".ustar", "application/x-ustar");
				HtmlWeb._mimeTypes.Add(".ustar", "multipart/x-ustar");
				HtmlWeb._mimeTypes.Add(".uu", "application/octet-stream");
				HtmlWeb._mimeTypes.Add(".uu", "text/x-uuencode");
				HtmlWeb._mimeTypes.Add(".uue", "text/x-uuencode");
				HtmlWeb._mimeTypes.Add(".vcd", "application/x-cdlink");
				HtmlWeb._mimeTypes.Add(".vcs", "text/x-vcalendar");
				HtmlWeb._mimeTypes.Add(".vda", "application/vda");
				HtmlWeb._mimeTypes.Add(".vdo", "video/vdo");
				HtmlWeb._mimeTypes.Add(".vew", "application/groupwise");
				HtmlWeb._mimeTypes.Add(".viv", "video/vivo");
				HtmlWeb._mimeTypes.Add(".viv", "video/vnd.vivo");
				HtmlWeb._mimeTypes.Add(".vivo", "video/vivo");
				HtmlWeb._mimeTypes.Add(".vivo", "video/vnd.vivo");
				HtmlWeb._mimeTypes.Add(".vmd", "application/vocaltec-media-desc");
				HtmlWeb._mimeTypes.Add(".vmf", "application/vocaltec-media-file");
				HtmlWeb._mimeTypes.Add(".voc", "audio/voc");
				HtmlWeb._mimeTypes.Add(".voc", "audio/x-voc");
				HtmlWeb._mimeTypes.Add(".vos", "video/vosaic");
				HtmlWeb._mimeTypes.Add(".vox", "audio/voxware");
				HtmlWeb._mimeTypes.Add(".vqe", "audio/x-twinvq-plugin");
				HtmlWeb._mimeTypes.Add(".vqf", "audio/x-twinvq");
				HtmlWeb._mimeTypes.Add(".vql", "audio/x-twinvq-plugin");
				HtmlWeb._mimeTypes.Add(".vrml", "application/x-vrml");
				HtmlWeb._mimeTypes.Add(".vrml", "model/vrml");
				HtmlWeb._mimeTypes.Add(".vrml", "x-world/x-vrml");
				HtmlWeb._mimeTypes.Add(".vrt", "x-world/x-vrt");
				HtmlWeb._mimeTypes.Add(".vsd", "application/x-visio");
				HtmlWeb._mimeTypes.Add(".vst", "application/x-visio");
				HtmlWeb._mimeTypes.Add(".vsw", "application/x-visio");
				HtmlWeb._mimeTypes.Add(".w60", "application/wordperfect6.0");
				HtmlWeb._mimeTypes.Add(".w61", "application/wordperfect6.1");
				HtmlWeb._mimeTypes.Add(".w6w", "application/msword");
				HtmlWeb._mimeTypes.Add(".wav", "audio/wav");
				HtmlWeb._mimeTypes.Add(".wav", "audio/x-wav");
				HtmlWeb._mimeTypes.Add(".wb1", "application/x-qpro");
				HtmlWeb._mimeTypes.Add(".wbmp", "image/vnd.wap.wbmp");
				HtmlWeb._mimeTypes.Add(".web", "application/vnd.xara");
				HtmlWeb._mimeTypes.Add(".wiz", "application/msword");
				HtmlWeb._mimeTypes.Add(".wk1", "application/x-123");
				HtmlWeb._mimeTypes.Add(".wmf", "windows/metafile");
				HtmlWeb._mimeTypes.Add(".wml", "text/vnd.wap.wml");
				HtmlWeb._mimeTypes.Add(".wmlc", "application/vnd.wap.wmlc");
				HtmlWeb._mimeTypes.Add(".wmls", "text/vnd.wap.wmlscript");
				HtmlWeb._mimeTypes.Add(".wmlsc", "application/vnd.wap.wmlscriptc");
				HtmlWeb._mimeTypes.Add(".word", "application/msword");
				HtmlWeb._mimeTypes.Add(".wp", "application/wordperfect");
				HtmlWeb._mimeTypes.Add(".wp5", "application/wordperfect");
				HtmlWeb._mimeTypes.Add(".wp5", "application/wordperfect6.0");
				HtmlWeb._mimeTypes.Add(".wp6", "application/wordperfect");
				HtmlWeb._mimeTypes.Add(".wpd", "application/wordperfect");
				HtmlWeb._mimeTypes.Add(".wpd", "application/x-wpwin");
				HtmlWeb._mimeTypes.Add(".wq1", "application/x-lotus");
				HtmlWeb._mimeTypes.Add(".wri", "application/mswrite");
				HtmlWeb._mimeTypes.Add(".wri", "application/x-wri");
				HtmlWeb._mimeTypes.Add(".wrl", "application/x-world");
				HtmlWeb._mimeTypes.Add(".wrl", "model/vrml");
				HtmlWeb._mimeTypes.Add(".wrl", "x-world/x-vrml");
				HtmlWeb._mimeTypes.Add(".wrz", "model/vrml");
				HtmlWeb._mimeTypes.Add(".wrz", "x-world/x-vrml");
				HtmlWeb._mimeTypes.Add(".wsc", "text/scriplet");
				HtmlWeb._mimeTypes.Add(".wsrc", "application/x-wais-source");
				HtmlWeb._mimeTypes.Add(".wtk", "application/x-wintalk");
				HtmlWeb._mimeTypes.Add(".xbm", "image/x-xbitmap");
				HtmlWeb._mimeTypes.Add(".xbm", "image/x-xbm");
				HtmlWeb._mimeTypes.Add(".xbm", "image/xbm");
				HtmlWeb._mimeTypes.Add(".xdr", "video/x-amt-demorun");
				HtmlWeb._mimeTypes.Add(".xgz", "xgl/drawing");
				HtmlWeb._mimeTypes.Add(".xif", "image/vnd.xiff");
				HtmlWeb._mimeTypes.Add(".xl", "application/excel");
				HtmlWeb._mimeTypes.Add(".xla", "application/excel");
				HtmlWeb._mimeTypes.Add(".xla", "application/x-excel");
				HtmlWeb._mimeTypes.Add(".xla", "application/x-msexcel");
				HtmlWeb._mimeTypes.Add(".xlb", "application/excel");
				HtmlWeb._mimeTypes.Add(".xlb", "application/vnd.ms-excel");
				HtmlWeb._mimeTypes.Add(".xlb", "application/x-excel");
				HtmlWeb._mimeTypes.Add(".xlc", "application/excel");
				HtmlWeb._mimeTypes.Add(".xlc", "application/vnd.ms-excel");
				HtmlWeb._mimeTypes.Add(".xlc", "application/x-excel");
				HtmlWeb._mimeTypes.Add(".xld", "application/excel");
				HtmlWeb._mimeTypes.Add(".xld", "application/x-excel");
				HtmlWeb._mimeTypes.Add(".xlk", "application/excel");
				HtmlWeb._mimeTypes.Add(".xlk", "application/x-excel");
				HtmlWeb._mimeTypes.Add(".xll", "application/excel");
				HtmlWeb._mimeTypes.Add(".xll", "application/vnd.ms-excel");
				HtmlWeb._mimeTypes.Add(".xll", "application/x-excel");
				HtmlWeb._mimeTypes.Add(".xlm", "application/excel");
				HtmlWeb._mimeTypes.Add(".xlm", "application/vnd.ms-excel");
				HtmlWeb._mimeTypes.Add(".xlm", "application/x-excel");
				HtmlWeb._mimeTypes.Add(".xls", "application/excel");
				HtmlWeb._mimeTypes.Add(".xls", "application/vnd.ms-excel");
				HtmlWeb._mimeTypes.Add(".xls", "application/x-excel");
				HtmlWeb._mimeTypes.Add(".xls", "application/x-msexcel");
				HtmlWeb._mimeTypes.Add(".xlt", "application/excel");
				HtmlWeb._mimeTypes.Add(".xlt", "application/x-excel");
				HtmlWeb._mimeTypes.Add(".xlv", "application/excel");
				HtmlWeb._mimeTypes.Add(".xlv", "application/x-excel");
				HtmlWeb._mimeTypes.Add(".xlw", "application/excel");
				HtmlWeb._mimeTypes.Add(".xlw", "application/vnd.ms-excel");
				HtmlWeb._mimeTypes.Add(".xlw", "application/x-excel");
				HtmlWeb._mimeTypes.Add(".xlw", "application/x-msexcel");
				HtmlWeb._mimeTypes.Add(".xm", "audio/xm");
				HtmlWeb._mimeTypes.Add(".xml", "application/xml");
				HtmlWeb._mimeTypes.Add(".xml", "text/xml");
				HtmlWeb._mimeTypes.Add(".xmz", "xgl/movie");
				HtmlWeb._mimeTypes.Add(".xpix", "application/x-vnd.ls-xpix");
				HtmlWeb._mimeTypes.Add(".xpm", "image/x-xpixmap");
				HtmlWeb._mimeTypes.Add(".xpm", "image/xpm");
				HtmlWeb._mimeTypes.Add(".x-png", "image/png");
				HtmlWeb._mimeTypes.Add(".xsr", "video/x-amt-showrun");
				HtmlWeb._mimeTypes.Add(".xwd", "image/x-xwd");
				HtmlWeb._mimeTypes.Add(".xwd", "image/x-xwindowdump");
				HtmlWeb._mimeTypes.Add(".xyz", "chemical/x-pdb");
				HtmlWeb._mimeTypes.Add(".z", "application/x-compress");
				HtmlWeb._mimeTypes.Add(".z", "application/x-compressed");
				HtmlWeb._mimeTypes.Add(".zip", "application/x-compressed");
				HtmlWeb._mimeTypes.Add(".zip", "application/x-zip-compressed");
				HtmlWeb._mimeTypes.Add(".zip", "application/zip");
				HtmlWeb._mimeTypes.Add(".zip", "multipart/x-zip");
				HtmlWeb._mimeTypes.Add(".zoo", "application/octet-stream");
				HtmlWeb._mimeTypes.Add(".zsh", "text/x-script.zsh");
				return HtmlWeb._mimeTypes;
			}
		}

		/// <summary>
		/// Gets or Sets a value indicating if document encoding must be automatically detected.
		/// </summary>
		// Token: 0x17000059 RID: 89
		// (get) Token: 0x0600018B RID: 395 RVA: 0x0000E449 File Offset: 0x0000C649
		// (set) Token: 0x0600018C RID: 396 RVA: 0x0000E451 File Offset: 0x0000C651
		public bool AutoDetectEncoding
		{
			get
			{
				return this._autoDetectEncoding;
			}
			set
			{
				this._autoDetectEncoding = value;
			}
		}

		/// <summary>
		/// Gets or sets the Encoding used to override the response stream from any web request
		/// </summary>
		// Token: 0x1700005A RID: 90
		// (get) Token: 0x0600018D RID: 397 RVA: 0x0000E45A File Offset: 0x0000C65A
		// (set) Token: 0x0600018E RID: 398 RVA: 0x0000E462 File Offset: 0x0000C662
		public Encoding OverrideEncoding
		{
			get
			{
				return this._encoding;
			}
			set
			{
				this._encoding = value;
			}
		}

		/// <summary>
		/// Gets or Sets a value indicating whether to get document only from the cache.
		/// If this is set to true and document is not found in the cache, nothing will be loaded.
		/// </summary>
		// Token: 0x1700005B RID: 91
		// (get) Token: 0x0600018F RID: 399 RVA: 0x0000E46B File Offset: 0x0000C66B
		// (set) Token: 0x06000190 RID: 400 RVA: 0x0000E473 File Offset: 0x0000C673
		public bool CacheOnly
		{
			get
			{
				return this._cacheOnly;
			}
			set
			{
				if (value && !this.UsingCache)
				{
					throw new HtmlWebException("Cache is not enabled. Set UsingCache to true first.");
				}
				this._cacheOnly = value;
			}
		}

		/// <summary>
		/// Gets or Sets the cache path. If null, no caching mechanism will be used.
		/// </summary>
		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000191 RID: 401 RVA: 0x0000E492 File Offset: 0x0000C692
		// (set) Token: 0x06000192 RID: 402 RVA: 0x0000E49A File Offset: 0x0000C69A
		public string CachePath
		{
			get
			{
				return this._cachePath;
			}
			set
			{
				this._cachePath = value;
			}
		}

		/// <summary>
		/// Gets a value indicating if the last document was retrieved from the cache.
		/// </summary>
		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000193 RID: 403 RVA: 0x0000E4A3 File Offset: 0x0000C6A3
		public bool FromCache
		{
			get
			{
				return this._fromCache;
			}
		}

		/// <summary>
		/// Gets the last request duration in milliseconds.
		/// </summary>
		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000194 RID: 404 RVA: 0x0000E4AB File Offset: 0x0000C6AB
		public int RequestDuration
		{
			get
			{
				return this._requestDuration;
			}
		}

		/// <summary>
		/// Gets the URI of the Internet resource that actually responded to the request.
		/// </summary>
		// Token: 0x1700005F RID: 95
		// (get) Token: 0x06000195 RID: 405 RVA: 0x0000E4B3 File Offset: 0x0000C6B3
		public Uri ResponseUri
		{
			get
			{
				return this._responseUri;
			}
		}

		/// <summary>
		/// Gets the last request status.
		/// </summary>
		// Token: 0x17000060 RID: 96
		// (get) Token: 0x06000196 RID: 406 RVA: 0x0000E4BB File Offset: 0x0000C6BB
		public HttpStatusCode StatusCode
		{
			get
			{
				return this._statusCode;
			}
		}

		/// <summary>
		/// Gets or Sets the size of the buffer used for memory operations.
		/// </summary>
		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000197 RID: 407 RVA: 0x0000E4C3 File Offset: 0x0000C6C3
		// (set) Token: 0x06000198 RID: 408 RVA: 0x0000E4CB File Offset: 0x0000C6CB
		public int StreamBufferSize
		{
			get
			{
				return this._streamBufferSize;
			}
			set
			{
				if (this._streamBufferSize <= 0)
				{
					throw new ArgumentException("Size must be greater than zero.");
				}
				this._streamBufferSize = value;
			}
		}

		/// <summary>
		/// Gets or Sets a value indicating if cookies will be stored.
		/// </summary>
		// Token: 0x17000062 RID: 98
		// (get) Token: 0x06000199 RID: 409 RVA: 0x0000E4E8 File Offset: 0x0000C6E8
		// (set) Token: 0x0600019A RID: 410 RVA: 0x0000E4F0 File Offset: 0x0000C6F0
		public bool UseCookies
		{
			get
			{
				return this._useCookies;
			}
			set
			{
				this._useCookies = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether redirect should be captured instead of the current location.</summary>
		/// <value>True if capture redirect, false if not.</value>
		// Token: 0x17000063 RID: 99
		// (get) Token: 0x0600019B RID: 411 RVA: 0x0000E4F9 File Offset: 0x0000C6F9
		// (set) Token: 0x0600019C RID: 412 RVA: 0x0000E501 File Offset: 0x0000C701
		public bool CaptureRedirect { get; set; }

		/// <summary>
		/// Gets or Sets the User Agent HTTP 1.1 header sent on any webrequest
		/// </summary>
		// Token: 0x17000064 RID: 100
		// (get) Token: 0x0600019D RID: 413 RVA: 0x0000E50A File Offset: 0x0000C70A
		// (set) Token: 0x0600019E RID: 414 RVA: 0x0000E512 File Offset: 0x0000C712
		public string UserAgent
		{
			get
			{
				return this._userAgent;
			}
			set
			{
				this._userAgent = value;
			}
		}

		/// <summary>
		/// Gets or Sets a value indicating whether the caching mechanisms should be used or not.
		/// </summary>
		// Token: 0x17000065 RID: 101
		// (get) Token: 0x0600019F RID: 415 RVA: 0x0000E51B File Offset: 0x0000C71B
		// (set) Token: 0x060001A0 RID: 416 RVA: 0x0000E52D File Offset: 0x0000C72D
		public bool UsingCache
		{
			get
			{
				return this._cachePath != null && this._usingCache;
			}
			set
			{
				if (value && this._cachePath == null)
				{
					throw new HtmlWebException("You need to define a CachePath first.");
				}
				this._usingCache = value;
			}
		}

		/// <summary>
		/// Gets the MIME content type for a given path extension.
		/// </summary>
		/// <param name="extension">The input path extension.</param>
		/// <param name="def">The default content type to return if any error occurs.</param>
		/// <returns>The path extension's MIME content type.</returns>
		// Token: 0x060001A1 RID: 417 RVA: 0x0000E54C File Offset: 0x0000C74C
		public static string GetContentTypeForExtension(string extension, string def)
		{
			PermissionHelper permissionHelper = new PermissionHelper();
			if (string.IsNullOrEmpty(extension))
			{
				return def;
			}
			string text = "";
			if (!permissionHelper.GetIsRegistryAvailable())
			{
				if (HtmlWeb.MimeTypes.ContainsKey(extension))
				{
					text = HtmlWeb.MimeTypes[extension];
				}
				else
				{
					text = def;
				}
			}
			if (!permissionHelper.GetIsDnsAvailable())
			{
				try
				{
					RegistryKey registryKey = Registry.ClassesRoot;
					registryKey = registryKey.OpenSubKey(extension, false);
					if (registryKey != null)
					{
						text = (string)registryKey.GetValue("", def);
					}
				}
				catch (Exception)
				{
					text = def;
				}
			}
			return text;
		}

		/// <summary>
		/// Gets the path extension for a given MIME content type.
		/// </summary>
		/// <param name="contentType">The input MIME content type.</param>
		/// <param name="def">The default path extension to return if any error occurs.</param>
		/// <returns>The MIME content type's path extension.</returns>
		// Token: 0x060001A2 RID: 418 RVA: 0x0000E5D8 File Offset: 0x0000C7D8
		public static string GetExtensionForContentType(string contentType, string def)
		{
			PermissionHelper permissionHelper = new PermissionHelper();
			if (string.IsNullOrEmpty(contentType))
			{
				return def;
			}
			string text = "";
			if (!permissionHelper.GetIsRegistryAvailable())
			{
				if (HtmlWeb.MimeTypes.ContainsValue(contentType))
				{
					foreach (KeyValuePair<string, string> keyValuePair in HtmlWeb.MimeTypes)
					{
						if (keyValuePair.Value == contentType)
						{
							return keyValuePair.Value;
						}
					}
					return def;
				}
				return def;
			}
			if (permissionHelper.GetIsRegistryAvailable())
			{
				try
				{
					RegistryKey registryKey = Registry.ClassesRoot;
					registryKey = registryKey.OpenSubKey("MIME\\Database\\Content Type\\" + contentType, false);
					if (registryKey != null)
					{
						text = (string)registryKey.GetValue("Extension", def);
					}
				}
				catch (Exception)
				{
					text = def;
				}
			}
			return text;
		}

		/// <summary>
		/// Creates an instance of the given type from the specified Internet resource.
		/// </summary>
		/// <param name="url">The requested URL, such as "http://Myserver/Mypath/Myfile.asp".</param>
		/// <param name="type">The requested type.</param>
		/// <returns>An newly created instance.</returns>
		// Token: 0x060001A3 RID: 419 RVA: 0x0000E6BC File Offset: 0x0000C8BC
		public object CreateInstance(string url, Type type)
		{
			return this.CreateInstance(url, null, null, type);
		}

		/// <summary>
		/// Gets an HTML document from an Internet resource and saves it to the specified file.
		/// </summary>
		/// <param name="url">The requested URL, such as "http://Myserver/Mypath/Myfile.asp".</param>
		/// <param name="path">The location of the file where you want to save the document.</param>
		// Token: 0x060001A4 RID: 420 RVA: 0x0000E6C8 File Offset: 0x0000C8C8
		public void Get(string url, string path)
		{
			this.Get(url, path, "GET");
		}

		/// <summary>
		/// Gets an HTML document from an Internet resource and saves it to the specified file. - Proxy aware
		/// </summary>
		/// <param name="url">The requested URL, such as "http://Myserver/Mypath/Myfile.asp".</param>
		/// <param name="path">The location of the file where you want to save the document.</param>
		/// <param name="proxy"></param>
		/// <param name="credentials"></param>
		// Token: 0x060001A5 RID: 421 RVA: 0x0000E6D7 File Offset: 0x0000C8D7
		public void Get(string url, string path, WebProxy proxy, NetworkCredential credentials)
		{
			this.Get(url, path, proxy, credentials, "GET");
		}

		/// <summary>
		/// Gets an HTML document from an Internet resource and saves it to the specified file.
		/// </summary>
		/// <param name="url">The requested URL, such as "http://Myserver/Mypath/Myfile.asp".</param>
		/// <param name="path">The location of the file where you want to save the document.</param>
		/// <param name="method">The HTTP method used to open the connection, such as GET, POST, PUT, or PROPFIND.</param>
		// Token: 0x060001A6 RID: 422 RVA: 0x0000E6EC File Offset: 0x0000C8EC
		public void Get(string url, string path, string method)
		{
			Uri uri = new Uri(url);
			if (uri.Scheme == Uri.UriSchemeHttps || uri.Scheme == Uri.UriSchemeHttp)
			{
				this.Get(uri, method, path, null, null, null);
				return;
			}
			throw new HtmlWebException("Unsupported uri scheme: '" + uri.Scheme + "'.");
		}

		/// <summary>
		/// Gets an HTML document from an Internet resource and saves it to the specified file.  Understands Proxies
		/// </summary>
		/// <param name="url">The requested URL, such as "http://Myserver/Mypath/Myfile.asp".</param>
		/// <param name="path">The location of the file where you want to save the document.</param>
		/// <param name="credentials"></param>
		/// <param name="method">The HTTP method used to open the connection, such as GET, POST, PUT, or PROPFIND.</param>
		/// <param name="proxy"></param>
		// Token: 0x060001A7 RID: 423 RVA: 0x0000E74C File Offset: 0x0000C94C
		public void Get(string url, string path, WebProxy proxy, NetworkCredential credentials, string method)
		{
			Uri uri = new Uri(url);
			if (uri.Scheme == Uri.UriSchemeHttps || uri.Scheme == Uri.UriSchemeHttp)
			{
				this.Get(uri, method, path, null, proxy, credentials);
				return;
			}
			throw new HtmlWebException("Unsupported uri scheme: '" + uri.Scheme + "'.");
		}

		/// <summary>
		/// Gets the cache file path for a specified url.
		/// </summary>
		/// <param name="uri">The url fo which to retrieve the cache path. May not be null.</param>
		/// <returns>The cache file path.</returns>
		// Token: 0x060001A8 RID: 424 RVA: 0x0000E7B0 File Offset: 0x0000C9B0
		public string GetCachePath(Uri uri)
		{
			if (uri == null)
			{
				throw new ArgumentNullException("uri");
			}
			if (!this.UsingCache)
			{
				throw new HtmlWebException("Cache is not enabled. Set UsingCache to true first.");
			}
			string text;
			if (uri.AbsolutePath == "/")
			{
				text = Path.Combine(this._cachePath, ".htm");
			}
			else if (uri.AbsolutePath[uri.AbsolutePath.Length - 1] == Path.AltDirectorySeparatorChar)
			{
				text = Path.Combine(this._cachePath, (uri.Host + uri.AbsolutePath.TrimEnd(new char[] { Path.AltDirectorySeparatorChar })).Replace('/', '\\') + ".htm");
			}
			else
			{
				text = Path.Combine(this._cachePath, uri.Host + uri.AbsolutePath.Replace('/', '\\'));
			}
			return text;
		}

		/// <summary>
		/// Gets an HTML document from an Internet resource.
		/// </summary>
		/// <param name="url">The requested URL, such as "http://Myserver/Mypath/Myfile.asp".</param>
		/// <returns>A new HTML document.</returns>
		// Token: 0x060001A9 RID: 425 RVA: 0x0000E897 File Offset: 0x0000CA97
		public HtmlDocument Load(string url)
		{
			return this.Load(url, "GET");
		}

		/// <summary>
		/// Gets an HTML document from an Internet resource.
		/// </summary>
		/// <param name="uri">The requested Uri, such as new Uri("http://Myserver/Mypath/Myfile.asp").</param>
		/// <returns>A new HTML document.</returns>
		// Token: 0x060001AA RID: 426 RVA: 0x0000E8A5 File Offset: 0x0000CAA5
		public HtmlDocument Load(Uri uri)
		{
			return this.Load(uri, "GET");
		}

		/// <summary>
		/// Gets an HTML document from an Internet resource.
		/// </summary>
		/// <param name="url">The requested URL, such as "http://Myserver/Mypath/Myfile.asp".</param>
		/// <param name="proxyHost">Host to use for Proxy</param>
		/// <param name="proxyPort">Port the Proxy is on</param>
		/// <param name="userId">User Id for Authentication</param>
		/// <param name="password">Password for Authentication</param>
		/// <returns>A new HTML document.</returns>
		// Token: 0x060001AB RID: 427 RVA: 0x0000E8B4 File Offset: 0x0000CAB4
		public HtmlDocument Load(string url, string proxyHost, int proxyPort, string userId, string password)
		{
			WebProxy webProxy = new WebProxy(proxyHost, proxyPort);
			webProxy.BypassProxyOnLocal = true;
			NetworkCredential networkCredential = null;
			if (userId != null && password != null)
			{
				networkCredential = new NetworkCredential(userId, password);
				CredentialCache credentialCache = new CredentialCache();
				credentialCache.Add(webProxy.Address, "Basic", networkCredential);
				credentialCache.Add(webProxy.Address, "Digest", networkCredential);
			}
			return this.Load(url, "GET", webProxy, networkCredential);
		}

		/// <summary>
		/// Gets an HTML document from an Internet resource.
		/// </summary>
		/// <param name="uri">The requested Uri, such as new Uri("http://Myserver/Mypath/Myfile.asp").</param>
		/// <param name="proxyHost">Host to use for Proxy</param>
		/// <param name="proxyPort">Port the Proxy is on</param>
		/// <param name="userId">User Id for Authentication</param>
		/// <param name="password">Password for Authentication</param>
		/// <returns>A new HTML document.</returns>
		// Token: 0x060001AC RID: 428 RVA: 0x0000E91C File Offset: 0x0000CB1C
		public HtmlDocument Load(Uri uri, string proxyHost, int proxyPort, string userId, string password)
		{
			WebProxy webProxy = new WebProxy(proxyHost, proxyPort);
			webProxy.BypassProxyOnLocal = true;
			NetworkCredential networkCredential = null;
			if (userId != null && password != null)
			{
				networkCredential = new NetworkCredential(userId, password);
				CredentialCache credentialCache = new CredentialCache();
				credentialCache.Add(webProxy.Address, "Basic", networkCredential);
				credentialCache.Add(webProxy.Address, "Digest", networkCredential);
			}
			return this.Load(uri, "GET", webProxy, networkCredential);
		}

		/// <summary>
		/// Loads an HTML document from an Internet resource.
		/// </summary>
		/// <param name="url">The requested URL, such as "http://Myserver/Mypath/Myfile.asp".</param>
		/// <param name="method">The HTTP method used to open the connection, such as GET, POST, PUT, or PROPFIND.</param>
		/// <returns>A new HTML document.</returns>
		// Token: 0x060001AD RID: 429 RVA: 0x0000E984 File Offset: 0x0000CB84
		public HtmlDocument Load(string url, string method)
		{
			Uri uri = new Uri(url);
			return this.Load(uri, method);
		}

		/// <summary>
		/// Loads an HTML document from an Internet resource.
		/// </summary>
		/// <param name="uri">The requested URL, such as new Uri("http://Myserver/Mypath/Myfile.asp").</param>
		/// <param name="method">The HTTP method used to open the connection, such as GET, POST, PUT, or PROPFIND.</param>
		/// <returns>A new HTML document.</returns>
		// Token: 0x060001AE RID: 430 RVA: 0x0000E9A0 File Offset: 0x0000CBA0
		public HtmlDocument Load(Uri uri, string method)
		{
			if (this.UsingCache)
			{
				this._usingCacheAndLoad = true;
			}
			HtmlDocument htmlDocument;
			if (uri.Scheme == Uri.UriSchemeHttps || uri.Scheme == Uri.UriSchemeHttp)
			{
				htmlDocument = this.LoadUrl(uri, method, null, null);
			}
			else
			{
				if (!(uri.Scheme == Uri.UriSchemeFile))
				{
					throw new HtmlWebException("Unsupported uri scheme: '" + uri.Scheme + "'.");
				}
				htmlDocument = new HtmlDocument();
				htmlDocument.OptionAutoCloseOnEnd = false;
				htmlDocument.OptionAutoCloseOnEnd = true;
				if (this.OverrideEncoding != null)
				{
					htmlDocument.Load(uri.OriginalString, this.OverrideEncoding);
				}
				else
				{
					htmlDocument.DetectEncodingAndLoad(uri.OriginalString, this._autoDetectEncoding);
				}
			}
			if (this.PreHandleDocument != null)
			{
				this.PreHandleDocument(htmlDocument);
			}
			return htmlDocument;
		}

		/// <summary>
		/// Loads an HTML document from an Internet resource.
		/// </summary>
		/// <param name="url">The requested URL, such as "http://Myserver/Mypath/Myfile.asp".</param>
		/// <param name="method">The HTTP method used to open the connection, such as GET, POST, PUT, or PROPFIND.</param>
		/// <param name="proxy">Proxy to use with this request</param>
		/// <param name="credentials">Credentials to use when authenticating</param>
		/// <returns>A new HTML document.</returns>
		// Token: 0x060001AF RID: 431 RVA: 0x0000EA74 File Offset: 0x0000CC74
		public HtmlDocument Load(string url, string method, WebProxy proxy, NetworkCredential credentials)
		{
			Uri uri = new Uri(url);
			return this.Load(uri, method, proxy, credentials);
		}

		/// <summary>
		/// Loads an HTML document from an Internet resource.
		/// </summary>
		/// <param name="uri">The requested Uri, such as new Uri("http://Myserver/Mypath/Myfile.asp").</param>
		/// <param name="method">The HTTP method used to open the connection, such as GET, POST, PUT, or PROPFIND.</param>
		/// <param name="proxy">Proxy to use with this request</param>
		/// <param name="credentials">Credentials to use when authenticating</param>
		/// <returns>A new HTML document.</returns>
		// Token: 0x060001B0 RID: 432 RVA: 0x0000EA94 File Offset: 0x0000CC94
		public HtmlDocument Load(Uri uri, string method, WebProxy proxy, NetworkCredential credentials)
		{
			if (this.UsingCache)
			{
				this._usingCacheAndLoad = true;
			}
			HtmlDocument htmlDocument;
			if (uri.Scheme == Uri.UriSchemeHttps || uri.Scheme == Uri.UriSchemeHttp)
			{
				htmlDocument = this.LoadUrl(uri, method, proxy, credentials);
			}
			else
			{
				if (!(uri.Scheme == Uri.UriSchemeFile))
				{
					throw new HtmlWebException("Unsupported uri scheme: '" + uri.Scheme + "'.");
				}
				htmlDocument = new HtmlDocument();
				htmlDocument.OptionAutoCloseOnEnd = false;
				htmlDocument.OptionAutoCloseOnEnd = true;
				htmlDocument.DetectEncodingAndLoad(uri.OriginalString, this._autoDetectEncoding);
			}
			if (this.PreHandleDocument != null)
			{
				this.PreHandleDocument(htmlDocument);
			}
			return htmlDocument;
		}

		/// <summary>
		/// Loads an HTML document from an Internet resource and saves it to the specified XmlTextWriter.
		/// </summary>
		/// <param name="htmlUrl">The requested URL, such as "http://Myserver/Mypath/Myfile.asp".</param>
		/// <param name="writer">The XmlTextWriter to which you want to save to.</param>
		// Token: 0x060001B1 RID: 433 RVA: 0x0000EB4C File Offset: 0x0000CD4C
		public void LoadHtmlAsXml(string htmlUrl, XmlTextWriter writer)
		{
			this.Load(htmlUrl).Save(writer);
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x0000EB5C File Offset: 0x0000CD5C
		private static void FilePreparePath(string target)
		{
			if (File.Exists(target))
			{
				FileAttributes attributes = File.GetAttributes(target);
				File.SetAttributes(target, attributes & ~FileAttributes.ReadOnly);
				return;
			}
			string directoryName = Path.GetDirectoryName(target);
			if (!Directory.Exists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x0000EB99 File Offset: 0x0000CD99
		private static DateTime RemoveMilliseconds(DateTime t)
		{
			return new DateTime(t.Year, t.Month, t.Day, t.Hour, t.Minute, t.Second, 0);
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x0000EBCC File Offset: 0x0000CDCC
		private static DateTime RemoveMilliseconds(DateTimeOffset? offset)
		{
			DateTimeOffset dateTimeOffset = offset ?? DateTimeOffset.Now;
			return new DateTime(dateTimeOffset.Year, dateTimeOffset.Month, dateTimeOffset.Day, dateTimeOffset.Hour, dateTimeOffset.Minute, dateTimeOffset.Second, 0);
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x0000EC24 File Offset: 0x0000CE24
		private static long SaveStream(Stream stream, string path, DateTime touchDate, int streamBufferSize)
		{
			HtmlWeb.FilePreparePath(path);
			long num = 0L;
			using (FileStream fileStream = new FileStream(path, FileMode.Create, FileAccess.Write))
			{
				using (BinaryReader binaryReader = new BinaryReader(stream))
				{
					using (BinaryWriter binaryWriter = new BinaryWriter(fileStream))
					{
						byte[] array;
						do
						{
							array = binaryReader.ReadBytes(streamBufferSize);
							num += (long)array.Length;
							if (array.Length != 0)
							{
								binaryWriter.Write(array);
							}
						}
						while (array.Length != 0);
						binaryWriter.Flush();
					}
				}
			}
			File.SetLastWriteTime(path, touchDate);
			return num;
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x0000ECCC File Offset: 0x0000CECC
		private HttpStatusCode Get(Uri uri, string method, string path, HtmlDocument doc, IWebProxy proxy, ICredentials creds)
		{
			string text = null;
			bool flag = false;
			HttpWebRequest httpWebRequest = WebRequest.Create(uri) as HttpWebRequest;
			httpWebRequest.Method = method;
			httpWebRequest.UserAgent = this.UserAgent;
			if (this.CaptureRedirect)
			{
				httpWebRequest.AllowAutoRedirect = false;
			}
			if (proxy != null)
			{
				if (creds != null)
				{
					proxy.Credentials = creds;
					httpWebRequest.Credentials = creds;
				}
				else
				{
					proxy.Credentials = CredentialCache.DefaultCredentials;
					httpWebRequest.Credentials = CredentialCache.DefaultCredentials;
				}
				httpWebRequest.Proxy = proxy;
			}
			this._fromCache = false;
			this._requestDuration = 0;
			int tickCount = Environment.TickCount;
			if (this.UsingCache)
			{
				text = this.GetCachePath(httpWebRequest.RequestUri);
				if (File.Exists(text))
				{
					httpWebRequest.IfModifiedSince = File.GetLastAccessTime(text);
					flag = true;
				}
			}
			if (this._cacheOnly)
			{
				if (!File.Exists(text))
				{
					throw new HtmlWebException("File was not found at cache path: '" + text + "'");
				}
				if (path != null)
				{
					IOLibrary.CopyAlways(text, path);
					if (text != null)
					{
						File.SetLastWriteTime(path, File.GetLastWriteTime(text));
					}
				}
				this._fromCache = true;
				return HttpStatusCode.NotModified;
			}
			else
			{
				if (this._useCookies)
				{
					httpWebRequest.CookieContainer = new CookieContainer();
				}
				if (this.PreRequest != null && !this.PreRequest(httpWebRequest))
				{
					return HttpStatusCode.ResetContent;
				}
				HttpWebResponse httpWebResponse;
				try
				{
					httpWebResponse = httpWebRequest.GetResponse() as HttpWebResponse;
				}
				catch (WebException ex)
				{
					this._requestDuration = Environment.TickCount - tickCount;
					httpWebResponse = (HttpWebResponse)ex.Response;
					if (httpWebResponse == null)
					{
						if (flag)
						{
							if (path != null)
							{
								IOLibrary.CopyAlways(text, path);
								File.SetLastWriteTime(path, File.GetLastWriteTime(text));
							}
							return HttpStatusCode.NotModified;
						}
						throw;
					}
				}
				catch (Exception)
				{
					this._requestDuration = Environment.TickCount - tickCount;
					throw;
				}
				if (this.PostResponse != null)
				{
					this.PostResponse(httpWebRequest, httpWebResponse);
				}
				this._requestDuration = Environment.TickCount - tickCount;
				this._responseUri = httpWebResponse.ResponseUri;
				bool flag2 = this.IsHtmlContent(httpWebResponse.ContentType);
				bool flag3 = string.IsNullOrEmpty(httpWebResponse.ContentType);
				Encoding encoding = ((!string.IsNullOrEmpty(httpWebResponse.ContentEncoding)) ? Encoding.GetEncoding(httpWebResponse.ContentEncoding) : null);
				if (this.OverrideEncoding != null)
				{
					encoding = this.OverrideEncoding;
				}
				if (this.CaptureRedirect && httpWebResponse.StatusCode == HttpStatusCode.Found)
				{
					string text2 = httpWebResponse.Headers["Location"];
					Uri uri2;
					if (!Uri.TryCreate(text2, UriKind.Absolute, out uri2))
					{
						uri2 = new Uri(uri, text2);
					}
					return this.Get(uri2, "GET", path, doc, proxy, creds);
				}
				if (httpWebResponse.StatusCode != HttpStatusCode.NotModified)
				{
					Stream responseStream = httpWebResponse.GetResponseStream();
					if (responseStream != null)
					{
						if (this.UsingCache)
						{
							HtmlWeb.SaveStream(responseStream, text, HtmlWeb.RemoveMilliseconds(httpWebResponse.LastModified), this._streamBufferSize);
							this.SaveCacheHeaders(httpWebRequest.RequestUri, httpWebResponse);
							if (path != null)
							{
								IOLibrary.CopyAlways(text, path);
								File.SetLastWriteTime(path, File.GetLastWriteTime(text));
							}
							if (this._usingCacheAndLoad)
							{
								doc.Load(text);
							}
						}
						else
						{
							if (doc != null && flag2)
							{
								if (encoding == null)
								{
									doc.Load(responseStream, true);
								}
								else
								{
									doc.Load(responseStream, encoding);
								}
							}
							if (doc != null && flag3)
							{
								try
								{
									if (encoding == null)
									{
										doc.Load(responseStream, true);
									}
									else
									{
										doc.Load(responseStream, encoding);
									}
								}
								catch
								{
								}
							}
						}
						httpWebResponse.Close();
					}
					return httpWebResponse.StatusCode;
				}
				if (this.UsingCache)
				{
					this._fromCache = true;
					if (path != null)
					{
						IOLibrary.CopyAlways(text, path);
						File.SetLastWriteTime(path, File.GetLastWriteTime(text));
					}
					return httpWebResponse.StatusCode;
				}
				throw new HtmlWebException("Server has send a NotModifed code, without cache enabled.");
			}
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x0000F06C File Offset: 0x0000D26C
		private string GetCacheHeader(Uri requestUri, string name, string def)
		{
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(this.GetCacheHeadersPath(requestUri));
			XmlNode xmlNode = xmlDocument.SelectSingleNode("//h[translate(@n, 'abcdefghijklmnopqrstuvwxyz','ABCDEFGHIJKLMNOPQRSTUVWXYZ')='" + name.ToUpper() + "']");
			if (xmlNode == null)
			{
				return def;
			}
			return xmlNode.Attributes[name].Value;
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x0000F0BC File Offset: 0x0000D2BC
		private string GetCacheHeadersPath(Uri uri)
		{
			return this.GetCachePath(uri) + ".h.xml";
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x0000F0D0 File Offset: 0x0000D2D0
		private bool IsCacheHtmlContent(string path)
		{
			string contentTypeForExtension = HtmlWeb.GetContentTypeForExtension(Path.GetExtension(path), null);
			return this.IsHtmlContent(contentTypeForExtension);
		}

		// Token: 0x060001BA RID: 442 RVA: 0x0000F0F1 File Offset: 0x0000D2F1
		private bool IsHtmlContent(string contentType)
		{
			return contentType.ToLower().StartsWith("text/html");
		}

		// Token: 0x060001BB RID: 443 RVA: 0x0000F103 File Offset: 0x0000D303
		private bool IsGZipEncoding(string contentEncoding)
		{
			return contentEncoding.ToLower().StartsWith("gzip");
		}

		// Token: 0x060001BC RID: 444 RVA: 0x0000F118 File Offset: 0x0000D318
		private HtmlDocument LoadUrl(Uri uri, string method, WebProxy proxy, NetworkCredential creds)
		{
			HtmlDocument htmlDocument = new HtmlDocument();
			htmlDocument.OptionAutoCloseOnEnd = false;
			htmlDocument.OptionFixNestedTags = true;
			this._statusCode = this.Get(uri, method, null, htmlDocument, proxy, creds);
			if (this._statusCode == HttpStatusCode.NotModified)
			{
				htmlDocument.DetectEncodingAndLoad(this.GetCachePath(uri));
			}
			return htmlDocument;
		}

		// Token: 0x060001BD RID: 445 RVA: 0x0000F168 File Offset: 0x0000D368
		private void SaveCacheHeaders(Uri requestUri, HttpWebResponse resp)
		{
			string cacheHeadersPath = this.GetCacheHeadersPath(requestUri);
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.LoadXml("<c></c>");
			XmlNode firstChild = xmlDocument.FirstChild;
			foreach (object obj in resp.Headers)
			{
				string text = (string)obj;
				XmlNode xmlNode = xmlDocument.CreateElement("h");
				XmlAttribute xmlAttribute = xmlDocument.CreateAttribute("n");
				xmlAttribute.Value = text;
				xmlNode.Attributes.Append(xmlAttribute);
				xmlAttribute = xmlDocument.CreateAttribute("v");
				xmlAttribute.Value = resp.Headers[text];
				xmlNode.Attributes.Append(xmlAttribute);
				firstChild.AppendChild(xmlNode);
			}
			xmlDocument.Save(cacheHeadersPath);
		}

		/// <summary>Gets or sets the web browser timeout.</summary>
		// Token: 0x17000066 RID: 102
		// (get) Token: 0x060001BE RID: 446 RVA: 0x0000F250 File Offset: 0x0000D450
		// (set) Token: 0x060001BF RID: 447 RVA: 0x0000F258 File Offset: 0x0000D458
		public TimeSpan BrowserTimeout
		{
			get
			{
				return this._browserTimeout;
			}
			set
			{
				this._browserTimeout = value;
			}
		}

		/// <summary>Gets or sets the web browser delay.</summary>
		// Token: 0x17000067 RID: 103
		// (get) Token: 0x060001C0 RID: 448 RVA: 0x0000F261 File Offset: 0x0000D461
		// (set) Token: 0x060001C1 RID: 449 RVA: 0x0000F269 File Offset: 0x0000D469
		public TimeSpan BrowserDelay
		{
			get
			{
				return this._browserDelay;
			}
			set
			{
				this._browserDelay = value;
			}
		}

		/// <summary>Loads HTML using a WebBrowser and Application.DoEvents.</summary>
		/// <exception cref="T:System.Exception">Thrown when an exception error condition occurs.</exception>
		/// <param name="url">The requested URL, such as "http://html-agility-pack.net/".</param>
		/// <returns>A new HTML document.</returns>
		// Token: 0x060001C2 RID: 450 RVA: 0x0000F272 File Offset: 0x0000D472
		public HtmlDocument LoadFromBrowser(string url)
		{
			return this.LoadFromBrowser(url, (object browser) => true);
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x0000F29C File Offset: 0x0000D49C
		internal string WebBrowserOuterHtml(object webBrowser)
		{
			object value = webBrowser.GetType().GetProperty("Document").GetValue(webBrowser, null);
			object obj = value.GetType().GetMethod("GetElementsByTagName", new Type[] { typeof(string) }).Invoke(value, new string[] { "HTML" });
			object value2 = obj.GetType().GetProperty("Item", new Type[] { typeof(int) }).GetValue(obj, new object[] { 0 });
			return (string)value2.GetType().GetProperty("OuterHtml").GetValue(value2, null);
		}

		/// <summary>Loads HTML using a WebBrowser and Application.DoEvents.</summary>
		/// <exception cref="T:System.Exception">Thrown when an exception error condition occurs.</exception>
		/// <param name="url">The requested URL, such as "http://html-agility-pack.net/".</param>
		/// <param name="isBrowserScriptCompleted">(Optional) Check if the browser script has all been run and completed.</param>
		/// <returns>A new HTML document.</returns>
		// Token: 0x060001C4 RID: 452 RVA: 0x0000F350 File Offset: 0x0000D550
		public HtmlDocument LoadFromBrowser(string url, Func<string, bool> isBrowserScriptCompleted = null)
		{
			return this.LoadFromBrowser(url, (object browser) => isBrowserScriptCompleted == null || isBrowserScriptCompleted(this.WebBrowserOuterHtml(browser)));
		}

		/// <summary>Loads HTML using a WebBrowser and Application.DoEvents.</summary>
		/// <exception cref="T:System.Exception">Thrown when an exception error condition occurs.</exception>
		/// <param name="url">The requested URL, such as "http://html-agility-pack.net/".</param>
		/// <param name="isBrowserScriptCompleted">(Optional) Check if the browser script has all been run and completed.</param>
		/// <returns>A new HTML document.</returns>
		// Token: 0x060001C5 RID: 453 RVA: 0x0000F384 File Offset: 0x0000D584
		public HtmlDocument LoadFromBrowser(string url, Func<object, bool> isBrowserScriptCompleted = null)
		{
			Assembly assembly = AppDomain.CurrentDomain.GetAssemblies().FirstOrDefault<Assembly>((Assembly x) => x.GetName().Name == "System.Windows.Forms");
			if (assembly == null)
			{
				try
				{
					Assembly assembly2 = AppDomain.CurrentDomain.GetAssemblies().FirstOrDefault<Assembly>((Assembly x) => x.GetName().Name == "System");
					if (assembly2 != null)
					{
						Assembly.LoadFile(assembly2.CodeBase.Replace("System", "System.Windows.Forms").Replace("file:///", ""));
					}
				}
				catch (Exception)
				{
				}
				assembly = AppDomain.CurrentDomain.GetAssemblies().FirstOrDefault<Assembly>((Assembly x) => x.GetName().Name == "System.Windows.Forms");
				if (assembly == null)
				{
					throw new Exception("Oops! No reference to System.Windows.Forms have been loaded. Make sure your project load any type from this assembly to make sure the reference is added to the domain assemblies list. Example: `var webBrowserType = typeof(WebBrowser);`");
				}
			}
			Type type = assembly.GetType("System.Windows.Forms.WebBrowser");
			ConstructorInfo constructor = type.GetConstructor(new Type[0]);
			MethodInfo method = assembly.GetType("System.Windows.Forms.Application").GetMethod("DoEvents");
			Uri uri = new Uri(url);
			HtmlDocument htmlDocument = new HtmlDocument();
			string text = "WebBrowser Execution Timeout Expired. The timeout period elapsed prior to completion of the operation. To avoid this error, increase the WebBrowserTimeout value or set it to 0 (unlimited).";
			using (IDisposable disposable = (IDisposable)constructor.Invoke(new object[0]))
			{
				type.GetProperty("ScriptErrorsSuppressed").SetValue(disposable, true, null);
				type.GetMethod("Navigate", new Type[] { typeof(Uri) }).Invoke(disposable, new object[] { uri });
				PropertyInfo property = type.GetProperty("ReadyState");
				PropertyInfo property2 = type.GetProperty("IsBusy");
				Stopwatch stopwatch = new Stopwatch();
				stopwatch.Start();
				while ((int)property.GetValue(disposable, null) != 4 || (bool)property2.GetValue(disposable, null))
				{
					if (this.BrowserTimeout.TotalMilliseconds != 0.0 && (double)stopwatch.ElapsedMilliseconds > this.BrowserTimeout.TotalMilliseconds)
					{
						throw new Exception(text);
					}
					method.Invoke(null, new object[0]);
					Thread.Sleep(this._browserDelay);
				}
				if (isBrowserScriptCompleted != null)
				{
					while (!isBrowserScriptCompleted(disposable))
					{
						if (this.BrowserTimeout.TotalMilliseconds != 0.0 && (double)stopwatch.ElapsedMilliseconds > this.BrowserTimeout.TotalMilliseconds)
						{
							this.WebBrowserOuterHtml(disposable);
							throw new Exception(text);
						}
						method.Invoke(null, new object[0]);
						Thread.Sleep(this._browserDelay);
					}
				}
				string text2 = this.WebBrowserOuterHtml(disposable);
				htmlDocument.LoadHtml(text2);
			}
			return htmlDocument;
		}

		/// <summary>
		/// Creates an instance of the given type from the specified Internet resource.
		/// </summary>
		/// <param name="htmlUrl">The requested URL, such as "http://Myserver/Mypath/Myfile.asp".</param>
		/// <param name="xsltUrl">The URL that specifies the XSLT stylesheet to load.</param>
		/// <param name="xsltArgs">An <see cref="T:System.Xml.Xsl.XsltArgumentList" /> containing the namespace-qualified arguments used as input to the transform.</param>
		/// <param name="type">The requested type.</param>
		/// <returns>An newly created instance.</returns>
		// Token: 0x060001C6 RID: 454 RVA: 0x0000F680 File Offset: 0x0000D880
		public object CreateInstance(string htmlUrl, string xsltUrl, XsltArgumentList xsltArgs, Type type)
		{
			return this.CreateInstance(htmlUrl, xsltUrl, xsltArgs, type, null);
		}

		/// <summary>
		/// Creates an instance of the given type from the specified Internet resource.
		/// </summary>
		/// <param name="htmlUrl">The requested URL, such as "http://Myserver/Mypath/Myfile.asp".</param>
		/// <param name="xsltUrl">The URL that specifies the XSLT stylesheet to load.</param>
		/// <param name="xsltArgs">An <see cref="T:System.Xml.Xsl.XsltArgumentList" /> containing the namespace-qualified arguments used as input to the transform.</param>
		/// <param name="type">The requested type.</param>
		/// <param name="xmlPath">A file path where the temporary XML before transformation will be saved. Mostly used for debugging purposes.</param>
		/// <returns>An newly created instance.</returns>
		// Token: 0x060001C7 RID: 455 RVA: 0x0000F690 File Offset: 0x0000D890
		public object CreateInstance(string htmlUrl, string xsltUrl, XsltArgumentList xsltArgs, Type type, string xmlPath)
		{
			StringWriter stringWriter = new StringWriter();
			XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter);
			if (xsltUrl == null)
			{
				this.LoadHtmlAsXml(htmlUrl, xmlTextWriter);
			}
			else if (xmlPath == null)
			{
				this.LoadHtmlAsXml(htmlUrl, xsltUrl, xsltArgs, xmlTextWriter);
			}
			else
			{
				this.LoadHtmlAsXml(htmlUrl, xsltUrl, xsltArgs, xmlTextWriter, xmlPath);
			}
			xmlTextWriter.Flush();
			XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(stringWriter.ToString()));
			XmlSerializer xmlSerializer = new XmlSerializer(type);
			object obj;
			try
			{
				obj = xmlSerializer.Deserialize(xmlTextReader);
			}
			catch (InvalidOperationException ex)
			{
				throw new Exception(ex + ", --- xml:" + stringWriter);
			}
			return obj;
		}

		/// <summary>
		/// Loads an HTML document from an Internet resource and saves it to the specified XmlTextWriter, after an XSLT transformation.
		/// </summary>
		/// <param name="htmlUrl">The requested URL, such as "http://Myserver/Mypath/Myfile.asp".</param>
		/// <param name="xsltUrl">The URL that specifies the XSLT stylesheet to load.</param>
		/// <param name="xsltArgs">An XsltArgumentList containing the namespace-qualified arguments used as input to the transform.</param>
		/// <param name="writer">The XmlTextWriter to which you want to save.</param>
		// Token: 0x060001C8 RID: 456 RVA: 0x0000F720 File Offset: 0x0000D920
		public void LoadHtmlAsXml(string htmlUrl, string xsltUrl, XsltArgumentList xsltArgs, XmlTextWriter writer)
		{
			this.LoadHtmlAsXml(htmlUrl, xsltUrl, xsltArgs, writer, null);
		}

		/// <summary>
		/// Loads an HTML document from an Internet resource and saves it to the specified XmlTextWriter, after an XSLT transformation.
		/// </summary>
		/// <param name="htmlUrl">The requested URL, such as "http://Myserver/Mypath/Myfile.asp". May not be null.</param>
		/// <param name="xsltUrl">The URL that specifies the XSLT stylesheet to load.</param>
		/// <param name="xsltArgs">An XsltArgumentList containing the namespace-qualified arguments used as input to the transform.</param>
		/// <param name="writer">The XmlTextWriter to which you want to save.</param>
		/// <param name="xmlPath">A file path where the temporary XML before transformation will be saved. Mostly used for debugging purposes.</param>
		// Token: 0x060001C9 RID: 457 RVA: 0x0000F730 File Offset: 0x0000D930
		public void LoadHtmlAsXml(string htmlUrl, string xsltUrl, XsltArgumentList xsltArgs, XmlTextWriter writer, string xmlPath)
		{
			if (htmlUrl == null)
			{
				throw new ArgumentNullException("htmlUrl");
			}
			HtmlDocument htmlDocument = this.Load(htmlUrl);
			if (xmlPath != null)
			{
				XmlTextWriter xmlTextWriter = new XmlTextWriter(xmlPath, htmlDocument.Encoding);
				htmlDocument.Save(xmlTextWriter);
				xmlTextWriter.Close();
			}
			if (xsltArgs == null)
			{
				xsltArgs = new XsltArgumentList();
			}
			xsltArgs.AddParam("url", "", htmlUrl);
			xsltArgs.AddParam("requestDuration", "", this.RequestDuration);
			xsltArgs.AddParam("fromCache", "", this.FromCache);
			XslCompiledTransform xslCompiledTransform = new XslCompiledTransform();
			xslCompiledTransform.Load(xsltUrl);
			xslCompiledTransform.Transform(htmlDocument, xsltArgs, writer);
		}

		// Token: 0x04000088 RID: 136
		private bool _autoDetectEncoding = true;

		// Token: 0x04000089 RID: 137
		private bool _cacheOnly;

		// Token: 0x0400008A RID: 138
		private string _cachePath;

		// Token: 0x0400008B RID: 139
		private bool _fromCache;

		// Token: 0x0400008C RID: 140
		private int _requestDuration;

		// Token: 0x0400008D RID: 141
		private Uri _responseUri;

		// Token: 0x0400008E RID: 142
		private HttpStatusCode _statusCode = HttpStatusCode.OK;

		// Token: 0x0400008F RID: 143
		private int _streamBufferSize = 1024;

		// Token: 0x04000090 RID: 144
		private bool _useCookies;

		// Token: 0x04000091 RID: 145
		private bool _usingCache;

		// Token: 0x04000092 RID: 146
		private bool _usingCacheAndLoad;

		// Token: 0x04000093 RID: 147
		private string _userAgent = "Mozilla/5.0 (Windows; U; Windows NT 5.1; en-US; rv:x.x.x) Gecko/20041107 Firefox/x.x";

		/// <summary>
		/// Occurs after an HTTP request has been executed.
		/// </summary>
		// Token: 0x04000094 RID: 148
		public HtmlWeb.PostResponseHandler PostResponse;

		/// <summary>
		/// Occurs before an HTML document is handled.
		/// </summary>
		// Token: 0x04000095 RID: 149
		public HtmlWeb.PreHandleDocumentHandler PreHandleDocument;

		/// <summary>
		/// Occurs before an HTTP request is executed.
		/// </summary>
		// Token: 0x04000096 RID: 150
		public HtmlWeb.PreRequestHandler PreRequest;

		// Token: 0x04000097 RID: 151
		private static Dictionary<string, string> _mimeTypes;

		// Token: 0x04000098 RID: 152
		private Encoding _encoding;

		// Token: 0x0400009A RID: 154
		private TimeSpan _browserTimeout = TimeSpan.FromSeconds(30.0);

		// Token: 0x0400009B RID: 155
		private TimeSpan _browserDelay = TimeSpan.FromMilliseconds(100.0);

		/// <summary>
		/// Represents the method that will handle the PostResponse event.
		/// </summary>
		// Token: 0x02000037 RID: 55
		// (Invoke) Token: 0x060002B4 RID: 692
		public delegate void PostResponseHandler(HttpWebRequest request, HttpWebResponse response);

		/// <summary>
		/// Represents the method that will handle the PreHandleDocument event.
		/// </summary>
		// Token: 0x02000038 RID: 56
		// (Invoke) Token: 0x060002B8 RID: 696
		public delegate void PreHandleDocumentHandler(HtmlDocument document);

		/// <summary>
		/// Represents the method that will handle the PreRequest event.
		/// </summary>
		// Token: 0x02000039 RID: 57
		// (Invoke) Token: 0x060002BC RID: 700
		public delegate bool PreRequestHandler(HttpWebRequest request);
	}
}
