using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Security;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using System.Windows.Forms;
using ActiproSoftware.Products;
using ActiproSoftware.Text.Languages.DotNet.Reflection;
using ActiproSoftware.Text.Languages.DotNet.Reflection.Implementation;
using ActiproSoftware.Text.Languages.VB.Implementation;
using ActiproSoftware.Text.Parsing;
using ActiproSoftware.Text.Parsing.Implementation;
using ADODB;
using ADOX;
using C1.Win.C1Ribbon;
using Foxtable.My;
using Foxtable.My.Resources;
using Foxtable.Syscmd;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.VisualBasic.FileIO;
using Microsoft.Win32;

namespace Foxtable
{
	// Token: 0x02000450 RID: 1104
	[StandardModule]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public sealed class Main
	{
		// Token: 0x06004A65 RID: 19045 RVA: 0x0020E5BC File Offset: 0x0020C7BC
		static Main()
		{
			// Note: this type is marked as 'beforefieldinit'.
			int a_ = 15;
			Foxtable.Main.O0.oOO00. = SplashFormStateEnum.Normal;
			Foxtable.Main.O0.oOO00. = new o\u3002\u3002\u3000\u3000\u3000\u3002\u3000_\u3002\u3002();
			Foxtable.Main.OO.O_0oO0Oo. = 85;
			Foxtable.Main.OOO.___0Ooo. = 90;
			Foxtable.Main.OO.O_0oO0Oo. = oo0_0OO00O.b("캪힬삮練잲\udbb4肶톸\ud9be귀Ꟃ뷄飈볊裌ꗎꃐ鏔뛖跘뗚诜蛠ꛢ뛤详部鏪蓬쓮鿰룲뻴蓶뛸ꏺ훼賾䬀㬂䄄椆笈䴊稌眎縐瀒䴔尖䨘嘚圜眞洠昢椤ࠦ䨨爪ᠬ䠮䜰儲ش崶愸区唼尾㡀≂ౄ繆煈Ὂ≌祎ቐ⑒ごⵖ㭘൚ᥜ㉞偠ୢ噤٦⍨䑪㱬Ѯ䕰ղ♴ᅶᡸɺ⽼㱾랂놄슆몈쪊ﲎ敖햒ꪖ꒘", a_);
		}

		// Token: 0x06004A66 RID: 19046
		[DllImport("Foxtable.IO.dll", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
		private static extern int SetValue([MarshalAs(UnmanagedType.VBByRefStr)] ref string A_0);

		// Token: 0x17001053 RID: 4179
		// (get) Token: 0x06004A67 RID: 19047 RVA: 0x0020E603 File Offset: 0x0020C803
		internal static o\u3002\u3002\u3000\u3000\u3000\u3002\u3000_\u3002\u3002 ProcessForm
		{
			get
			{
				if (Foxtable.Main.O0.oOO00. == null || Foxtable.Main.O0.oOO00..IsDisposed)
				{
					Foxtable.Main.O0.oOO00. = new o\u3002\u3002\u3000\u3000\u3000\u3002\u3000_\u3002\u3002();
				}
				return Foxtable.Main.O0.oOO00.;
			}
		}

		// Token: 0x06004A68 RID: 19048 RVA: 0x0020E628 File Offset: 0x0020C828
		private static void <<EMPTY_NAME>>()
		{
			int a_ = 15;
			MessageBox.Show(oo0_0OO00O.b("蟍韋⯘龰ﶲ馸ﶺ쾼\udebe곀ꛂ닄꣆믈ꃊ﷎￐鶦ﮱṗ閕턣㾻㒌肉\uddba㝩ꕠ잍悰ﴏѹ늧傈즪헺돼뫾唀⌂䌄甆栈昊栌砎縐愒縔㜖⬘㔚ⴜ㼞爠猢ᜤ┖", a_), oo0_0OO00O.b("눿䈧", a_), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			string text = O00O0_oo_.Ooo_Oo.O0ooO.() + oo0_0OO00O.b("쾪슬\ud8ae\udfb0\udfb2\udab4횶\uddb8햺\ud8bc쮾닀돂ꇈ뿊ꃌ", a_);
			if (OO_00oOO.FileSys.FileExists(text))
			{
				new Process
				{
					File = text
				}.Start();
			}
		}

		// Token: 0x06004A69 RID: 19049 RVA: 0x0020E69C File Offset: 0x0020C89C
		[STAThread]
		public static void Main()
		{
			int a_ = 0;
			int num;
			int num4;
			object obj;
			try
			{
				IL_09:
				ProjectData.ClearProjectError();
				num = 1;
				IL_10:
				int num2 = 2;
				if (AmbientParseRequestDispatcherProvider.Dispatcher != null)
				{
					goto IL_64;
				}
				IL_19:
				num2 = 3;
				AmbientParseRequestDispatcherProvider.Dispatcher = new ThreadedParseRequestDispatcher();
				IL_25:
				num2 = 4;
				string cachePath = Path.Combine(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), oo0_0OO00O.b("\uda9b\ud89f횡얣쒥쒧쾩貫\udfaf횱톳첷쾹\ud8bbힽ꾿", a_)), oo0_0OO00O.b("\udd9b펟잡즣쒥쒧펩貫ﲭ햯슱\udbb3억톷캹펻첽릿", a_));
				IL_56:
				num2 = 5;
				AmbientAssemblyRepositoryProvider.Repository = new FileBasedAssemblyRepository(cachePath);
				IL_64:
				num2 = 6;
				BackgroundWorker backgroundWorker = new BackgroundWorker();
				IL_6C:
				num2 = 7;
				backgroundWorker.DoWork += Foxtable.Main.oooO.0o_o0o0O0.;
				IL_80:
				num2 = 8;
				backgroundWorker.RunWorkerAsync();
				IL_88:
				num2 = 9;
				ActiproLicenseManager.RegisterLicense(oo0_0OO00O.b("\uda9b\ud89f횡얣쒥쒧쾩", a_), oo0_0OO00O.b("쮛힝邡隣鞥薧ﶩ磌ﺯ馳薵覷躹见鏃跅髇ﻉ韍鯏金鏓", a_));
				IL_AC:
				num2 = 10;
				if (OO_00oOO.FileSys.FileExists(O00O0_oo_.Ooo_Oo.O0ooO.() + oo0_0OO00O.b("쒟財삣쪥쒧", a_)) || OO_00oOO.FileSys.FileExists(O00O0_oo_.Ooo_Oo.O0ooO.() + oo0_0OO00O.b("ﮝ풟힡풣장\ud8a7쎩芫쪭\udcaf\udeb1", a_)))
				{
					goto IL_614;
				}
				IL_FD:
				num2 = 12;
				if (OO_00oOO.FileSys.DirectoryExists(Environment.GetFolderPath(Environment.SpecialFolder.Personal) + oo0_0OO00O.b("삛\ud89d쾟\udaa1킣장쪧용즫휵廙", a_)))
				{
					goto IL_14B;
				}
				IL_125:
				num2 = 13;
				OO_00oOO.FileSys.CreateDirectory(Environment.GetFolderPath(Environment.SpecialFolder.Personal) + oo0_0OO00O.b("삛\ud89d쾟\udaa1킣장쪧용즫휵廙", a_));
				IL_14B:
				num2 = 14;
				O_0Oo00Oo0o.LoadRuntime();
				IL_154:
				num2 = 15;
				string a_2 = "";
				IL_15E:
				num2 = 16;
				if (Operators.CompareString(OO_00oOO.IssueName(), "", true) != 0)
				{
					goto IL_18A;
				}
				IL_173:
				num2 = 17;
				throw new Exception(oo0_0OO00O.b("蔎焖醟銡钣", a_));
				IL_18A:
				num2 = 18;
				if (!SystemInformation.TerminalServerSession)
				{
					goto IL_1D9;
				}
				IL_194:
				num2 = 19;
				MessageBox.Show(o__Oo__OOO0_.DecryptText(Foxtable.Main.OO.O_0oO0Oo., oo0_0OO00O.b("궛", a_), oo0_0OO00O.b("꺛", a_)), oo0_0OO00O.b("䳸ꓤ", a_), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				goto IL_614;
				IL_1D9:
				num2 = 21;
				if (c.O000OO.O0___.().CommandLineArgs.Count <= 0 || !c.oo0o__o00O._.().FileSystem.FileExists(c.O000OO.O0___.().CommandLineArgs[0]))
				{
					goto IL_229;
				}
				IL_20F:
				num2 = 22;
				a_2 = c.O000OO.O0___.().CommandLineArgs[0].Trim();
				IL_229:
				num2 = 23;
				Application.CurrentCulture = new CultureInfo(oo0_0OO00O.b("趟", a_));
				IL_244:
				num2 = 24;
				Foxtable.Main.O0.oOO00. = Application.ExecutablePath.Substring(0, Application.ExecutablePath.Length - 3) + oo0_0OO00O.b("ﾛ춟", a_);
				IL_276:
				num2 = 25;
				if (!O__OO0__O.O.__.())
				{
					goto IL_28D;
				}
				IL_280:
				num2 = 26;
				Foxtable.Main.OoO0_0.O0.();
				goto IL_614;
				IL_28D:
				num2 = 28;
				if (o_0_oOO__.Oo._OOO.())
				{
					goto IL_2BB;
				}
				IL_297:
				num2 = 29;
				MessageBox.Show(O00O0_oo_.O_oo_.0Oo_O.(), oo0_0OO00O.b("䳸ꓤ", a_), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				goto IL_614;
				IL_2BB:
				num2 = 32;
				if (DateTime.Compare(o_0_oOO__.o0.0oO0.(), Conversions.ToDate(OO_00oOO.ApplicationVertion())) >= 0)
				{
					goto IL_313;
				}
				IL_2D5:
				num2 = 33;
				MessageBox.Show(O00O0_oo_.OOO._O.().Trim(new char[1]) + Conversions.ToString(o_0_oOO__.o0.0oO0.()), oo0_0OO00O.b("䳸ꓤ", a_), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				goto IL_614;
				IL_313:
				num2 = 35;
				if (o_0_oOO__.O_0_oOO0ooO.O.())
				{
					goto IL_352;
				}
				IL_31D:
				num2 = 36;
				Foxtable.Main.O0.oOO00. = SplashFormStateEnum.Hide;
				IL_326:
				num2 = 37;
				Application.DoEvents();
				IL_32E:
				num2 = 38;
				MessageBox.Show(O00O0_oo_.Oo_0.oooOo.(), oo0_0OO00O.b("䳸ꓤ", a_), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				goto IL_614;
				IL_352:
				num2 = 40;
				ServicePointManager.ServerCertificateValidationCallback = new RemoteCertificateValidationCallback(Foxtable.Main.oo.oo0o.);
				IL_366:
				num2 = 41;
				SystemEvents.PowerModeChanged += O00O0_oo_.O0_.O_00.;
				IL_37A:
				num2 = 42;
				Application.EnableVisualStyles();
				IL_382:
				num2 = 43;
				Thread thread = new Thread(new ThreadStart(Foxtable.Main.O_.o0O0_0.));
				IL_398:
				num2 = 44;
				thread.Start();
				IL_3A2:
				num2 = 45;
				Application.DoEvents();
				IL_3AA:
				num2 = 46;
				string text = Foxtable.My.Resources.a.OOO_0._.();
				Foxtable.Main.SetValue(ref text);
				IL_3BC:
				num2 = 47;
				AppDomain.CurrentDomain.AssemblyResolve += Foxtable.Main.oooO.0o_o0o0O0.;
				IL_3D5:
				num2 = 48;
				Foxtable.Main.oooO.0o_o0o0O0.(O00O0_oo_.Ooo_Oo.O0ooO.() + oo0_0OO00O.b("\ude9b캟ﺡ", a_));
				IL_3F5:
				num2 = 49;
				if (!OO_00oOO.FileSys.DirectoryExists(O00O0_oo_.Ooo_Oo.O0ooO.() + oo0_0OO00O.b("\ude9b캟", a_)))
				{
					goto IL_4CD;
				}
				IL_41F:
				num2 = 50;
				if (OO_00oOO.FileSys.FileExists(O00O0_oo_.Ooo_Oo.O0ooO.() + oo0_0OO00O.b("삛\udc9d즟첡춧\ud8a9\udfab잭\udfaf\udcb1骳습삷캹", a_)))
				{
					goto IL_46E;
				}
				IL_446:
				num2 = 51;
				OO_00oOO.FileSys.DeleteDirectory(O00O0_oo_.Ooo_Oo.O0ooO.() + oo0_0OO00O.b("\ude9b캟", a_), DeleteDirectoryOption.DeleteAllContents);
				goto IL_4CD;
				IL_46E:
				num2 = 53;
				string right = OO_00oOO.FileSys.ReadAllText(O00O0_oo_.Ooo_Oo.O0ooO.() + oo0_0OO00O.b("삛\udc9d즟첡춧\ud8a9\udfab잭\udfaf\udcb1骳습삷캹", a_));
				IL_495:
				num2 = 54;
				if (Operators.CompareString(OO_00oOO.ApplicationVertion(), right, true) == 0)
				{
					goto IL_4CD;
				}
				IL_4A7:
				num2 = 55;
				OO_00oOO.FileSys.DeleteDirectory(O00O0_oo_.Ooo_Oo.O0ooO.() + oo0_0OO00O.b("\ude9b캟", a_), DeleteDirectoryOption.DeleteAllContents);
				IL_4CD:
				num2 = 56;
				if (OO_00oOO.FileSys.DirectoryExists(O00O0_oo_.Ooo_Oo.O0ooO.() + oo0_0OO00O.b("\ude9b캟", a_)))
				{
					goto IL_544;
				}
				IL_4F4:
				num2 = 57;
				OO_00oOO.FileSys.CreateDirectory(O00O0_oo_.Ooo_Oo.O0ooO.() + oo0_0OO00O.b("\ude9b캟", a_));
				IL_519:
				num2 = 58;
				OO_00oOO.FileSys.WriteAllText(O00O0_oo_.Ooo_Oo.O0ooO.() + oo0_0OO00O.b("삛\udc9d즟첡춧\ud8a9\udfab잭\udfaf\udcb1骳습삷캹", a_), OO_00oOO.ApplicationVertion(), false);
				IL_544:
				num2 = 59;
				DateTimeFormatInfo dateTimeFormatInfo = Application.CurrentCulture.DateTimeFormat;
				IL_553:
				num2 = 60;
				dateTimeFormatInfo.DateSeparator = oo0_0OO00O.b("놛", a_);
				IL_56B:
				num2 = 61;
				dateTimeFormatInfo.TimeSeparator = oo0_0OO00O.b("ꚛ", a_);
				IL_583:
				num2 = 62;
				dateTimeFormatInfo.ShortDatePattern = oo0_0OO00O.b("\ud99f\udba1覣螩좫쪭", a_);
				IL_59B:
				num2 = 63;
				dateTimeFormatInfo.LongDatePattern = oo0_0OO00O.b("\ud99f\udba1覣螩좫쪭", a_);
				IL_5B3:
				num2 = 64;
				dateTimeFormatInfo.ShortTimePattern = oo0_0OO00O.b("풛꒝춟쾡", a_);
				IL_5CB:
				num2 = 65;
				dateTimeFormatInfo.LongTimePattern = oo0_0OO00O.b("풛횝骟쾡즣鲥\udba7\ud9a9", a_);
				IL_5E3:
				dateTimeFormatInfo = null;
				IL_5E6:
				num2 = 67;
				Foxtable.Main.O0.oOO00. = Thread.CurrentThread.ManagedThreadId;
				IL_5F8:
				num2 = 68;
				Foxtable.Main.o_._0O0.(a_2);
				IL_602:
				num2 = 69;
				Foxtable.Main.O0.oOO00. = SplashFormStateEnum.Close;
				IL_60B:
				num2 = 70;
				OO_00oOO.SystemReady = true;
				IL_614:
				goto IL_782;
				IL_619:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_743:
				goto IL_777;
				IL_745:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_755:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_745;
			}
			IL_777:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_782:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x06004A6A RID: 19050 RVA: 0x0020EE50 File Offset: 0x0020D050
		private static void <<EMPTY_NAME>>(string A_0)
		{
			int a_ = 19;
			Control.CheckForIllegalCrossThreadCalls = false;
			Foxtable.Main.o._0ooO.();
			Foxtable.Main.O0.oOO00. = new ji();
			Thread thread = new Thread(new ThreadStart(Foxtable.Main.OOo_._.));
			thread.Start();
			if (Operators.CompareString(A_0, "", true) == 0)
			{
				A_0 = Foxtable.Main.oooO.0o_o0o0O0.();
				O00O0_oo_.O00O0O_0.0_oo. = A_0;
			}
			if (Project.Open(A_0, new string[0]))
			{
				Foxtable.Main.O0.oOO00. = SplashFormStateEnum.Hide;
				if (thread.ThreadState != System.Threading.ThreadState.Stopped)
				{
					thread.Abort();
				}
				if (!Foxtable.Main.O0.oOO00..IsDisposed)
				{
					o0__O0o__00oo o0__O0o__00oo = new o0__O0o__00oo();
					Foxtable.Main.ooO0o00O.0_000. = o0__O0o__00oo.OOo.oO.();
					if ((Foxtable.Main.ooO0o00O.0_000. <= Foxtable.Main.OO.O_0oO0Oo. && !o_0_oOO__.Oo._OOO.()) || (o0__O0o__00oo.OOo.oO.() || (O_0_O_00_.o_0o0._o0.() && o0__O0o__00oo.OOo.oO.())) || (Foxtable.Main.ooO0o00O.0_000. <= Foxtable.Main.OOO.___0Ooo. && !o_0_oOO__.Oo._OOO.()))
					{
						NetworkChange.NetworkAvailabilityChanged += Foxtable.Main.oo.oo0o.;
						NetworkChange.NetworkAddressChanged += Foxtable.Main.oo.oo0o.;
						Application.Run(Foxtable.Main.O0.oOO00.);
						if (OO_00oOO.oO0OO__O.__O. != null)
						{
							OO_00oOO.oO0OO__O.__O..CloseCom();
						}
						NetworkChange.NetworkAvailabilityChanged -= Foxtable.Main.oo.oo0o.;
						NetworkChange.NetworkAddressChanged -= Foxtable.Main.oo.oo0o.;
						Foxtable.Main.o_._0O0.();
						if (Operators.CompareString(O00O0_oo_.O00O0O_0.0_oo., "", true) > 0 && c.oo0o__o00O._.().FileSystem.FileExists(O00O0_oo_.O00O0O_0.0_oo.))
						{
							try
							{
								c.oo0o__o00O._.().FileSystem.DeleteDirectory(c.oo0o__o00O._.().FileSystem.GetParentPath(O00O0_oo_.O00O0O_0.0_oo.), DeleteDirectoryOption.DeleteAllContents);
							}
							catch (Exception ex)
							{
							}
						}
						OO_00oOO.Ports.Clear();
						OO_00oOO.FileWatcher.Enabled = false;
						if (Foxtable.Main.O0.oOO00.)
						{
							Process.Start(Application.ExecutablePath, oo0_0OO00O.b("趮", a_) + OO_00oOO.ProjectFile + oo0_0OO00O.b("趮", a_));
						}
					}
				}
			}
		}

		// Token: 0x06004A6B RID: 19051 RVA: 0x0020F058 File Offset: 0x0020D258
		private static string <<EMPTY_NAME>>()
		{
			int a_ = 18;
			string text = Environment.GetFolderPath(Environment.SpecialFolder.Personal) + oo0_0OO00O.b("\uddb1첳습\ud9b7\ud8b9킻\udbbd龿雁ꇃꯅ룇ꗉ뻋꿍ꋏꯑ裓", a_) + ShareLibriay.GetRandString(6) + oo0_0OO00O.b("", a_);
			string text2 = text + ShareLibriay.GetRandString(6) + o0oO0O0_0__.O_oOoOoo._O.();
			string text3 = O00O0_oo_.Ooo_Oo.O0ooO.() + oo0_0OO00O.b("\ud9af\udcb1ힷ승좻\udfbdꊿ껁ꇃ談ꛉ귋ꃍ믏", a_) + o0oO0O0_0__.O_oOoOoo._O.();
			c.oo0o__o00O._.().FileSystem.CreateDirectory(text);
			if (!OO_00oOO.FileSys.DirectoryExists(OO_00oOO.FileSys.GetParentPath(text3)))
			{
				OO_00oOO.FileSys.CreateDirectory(OO_00oOO.FileSys.GetParentPath(text3));
			}
			string text4 = oo0_0OO00O.b("껣㳡믿濥⋻헦맷ퟪ臬", a_);
			if (!OO_00oOO.FileSys.FileExists(text3))
			{
				if (!OooOOo.Oo00o_.0.(text3))
				{
					return "";
				}
				OleDbConnection a_2 = new OleDbConnection(OooOOoOOo.o00OOO0.o_.(text3));
				OOoOO__0_O_0O oooOO__0_O_0O = new OOoOO__0_O_0O(a_2, false, true);
				int num = 0;
				do
				{
					if (!oooOO__0_O_0O.O0._OO_0.().o.Ooo0_.(oo0_0OO00O.b("옥", a_) + Conversions.ToString(Strings.Chr(65 + num))))
					{
						oooOO__0_O_0O.O0._OO_0.().oo0.o0o.(oo0_0OO00O.b("옥", a_) + Conversions.ToString(Strings.Chr(65 + num)));
					}
					O00Oo0o__ o00Oo0o__ = oooOO__0_O_0O.O0._OO_0.().o.o00o_.(oo0_0OO00O.b("옥", a_) + Conversions.ToString(Strings.Chr(65 + num)));
					int num2 = 0;
					do
					{
						o00Oo0o__.O0.00oOO0o.().oO_O0O.oO00_0.(oo0_0OO00O.b("苖", a_) + Conversions.ToString(text4[num2]) + oo0_0OO00O.b("맿", a_), ColumnDataTypeEnum.String, int.MinValue);
						num2++;
					}
					while (num2 <= 9);
					num++;
				}
				while (num <= 2);
				oooOO__0_O_0O.O_.oO0_0oOOOOO.(false, false);
			}
			OO_00oOO.FileSys.CopyFile(text3, text2);
			return text2;
		}

		// Token: 0x06004A6C RID: 19052 RVA: 0x0020F268 File Offset: 0x0020D468
		private static void <<EMPTY_NAME>>()
		{
			CodeDomProvider codeDomProvider = new VBCodeProvider();
			CompilerParameters options = new CompilerParameters();
			codeDomProvider.CompileAssemblyFromSource(options, new string[]
			{
				""
			});
		}

		// Token: 0x06004A6D RID: 19053 RVA: 0x0020F298 File Offset: 0x0020D498
		[MethodImpl(MethodImplOptions.NoInlining)]
		private static void <<EMPTY_NAME>>()
		{
			int a_ = 0;
			if (Foxtable.Main.O_O__0_O.00. != 1)
			{
				Foxtable.Main.O_O__0_O.00. = 1;
				string text = c.oo0o__o00O._.().FileSystem.GetParentPath(Application.ExecutablePath) + oo0_0OO00O.b("삛\udd9d쾟첡슣쾥쾧蒩좫쾭쒯", a_);
				if (!c.oo0o__o00O._.().FileSystem.FileExists(text))
				{
					Foxtable.Main.O0.oOO00. = SplashFormStateEnum.Close;
					MessageBox.Show(oo0_0OO00O.b("턊⟺哯잣즥욧첩얫즭麯횱햳습뗹铬뉂훝읁㚞঻捏ꡝ켲", a_), oo0_0OO00O.b("䳸ꓤ", a_), MessageBoxButtons.OK, MessageBoxIcon.Hand);
					ProjectData.EndApp();
				}
				OleDbConnection selectConnection = new OleDbConnection(OooOOoOOo.o00OOO0.o_.(text));
				OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter(oo0_0OO00O.b("쾛ﮝ첟잡잣튥袧肩貫슯\uddb1\ud9b3隵쒹邿臁裃雅诇ꗉꋋ꣍맏뗑觓", a_), selectConnection);
				oleDbDataAdapter.FillSchema(O00O0_oo_.O__o00o0.Ooo., SchemaType.Source);
				oleDbDataAdapter.Fill(O00O0_oo_.O__o00o0.Ooo.);
				O__OO0__O.oO_OO0.OOoOO.(oleDbDataAdapter);
				O00O0_oo_.O__o00o0.Ooo..ExtendedProperties.Add(oo0_0OO00O.b("\ud89bﾝ풟쎡슥즧\udaa9\ud8ab쮭슯", a_), oleDbDataAdapter);
				DataRow dataRow = O00O0_oo_.O__o00o0.Ooo..Rows.Find(oo0_0OO00O.b("캛ﮝ쎟잡쪣튥쎩삫쮭쎯", a_));
				if (dataRow != null)
				{
					if (dataRow.IsNull(oo0_0OO00O.b("\udf9b캟쒡춣솥", a_)))
					{
						return;
					}
					foreach (string item in Conversions.ToString(dataRow[oo0_0OO00O.b("\udf9b캟쒡춣솥", a_)]).Split(new char[]
					{
						'\t'
					}, StringSplitOptions.RemoveEmptyEntries))
					{
						O00O0_oo_.OO_0.0o..Add(item);
					}
				}
				if (O00O0_oo_.O__o00o0.Ooo..Rows.Find(oo0_0OO00O.b("\uda9b\ud89f횡얣쒥쒧쾩", a_)) == null)
				{
					Foxtable.Main.O0.oOO00. = SplashFormStateEnum.Close;
					MessageBox.Show(oo0_0OO00O.b("糾훸쳞⏆僫꥘", a_), oo0_0OO00O.b("䳸ꓤ", a_), MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
				string right = oo0_0OO00O.b("꺛늝", a_) + OO_00oOO.ApplicationVertion();
				dataRow = O00O0_oo_.O__o00o0.Ooo..Rows.Find(oo0_0OO00O.b("\ud89b쾟얡좣쎥", a_));
				if (Operators.CompareString(dataRow[oo0_0OO00O.b("\udf9b캟쒡춣솥", a_)].ToString(), right, true) != 0)
				{
					Foxtable.Main.O0.oOO00. = SplashFormStateEnum.Hide;
					MessageBox.Show(oo0_0OO00O.b("糾훸쳞⏆僫꥘", a_), oo0_0OO00O.b("䳸ꓤ", a_), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					ProjectData.EndApp();
				}
				dataRow = O00O0_oo_.O__o00o0.Ooo..Rows.Find(oo0_0OO00O.b("좛얟쾡솣\ud8a7\udea9얫솭\udeaf솱", a_));
				if (dataRow != null && !dataRow.IsNull(oo0_0OO00O.b("\udf9b캟쒡춣솥", a_)))
				{
					string[] array2 = dataRow[oo0_0OO00O.b("\udf9b캟쒡춣솥", a_)].ToString().Split(new char[]
					{
						'\v'
					});
					if (array2.Length >= 5)
					{
						O00O0_oo_.o0__.OO0_0. = array2[0];
						O00O0_oo_.OoOO.o_0O. = array2[1];
						O00O0_oo_.O00._. = array2[2];
						O00O0_oo_.O0o.oo_OO0. = array2[3];
						if (!int.TryParse(array2[4], out O00O0_oo_.o0_0.0.))
						{
							O00O0_oo_.o0_0.0. = 9;
						}
					}
					if (array2.Length >= 8)
					{
						ColorConverter colorConverter = new ColorConverter();
						O00O0_oo_.O00._. = Conversions.ToBoolean(array2[5]);
						object obj = colorConverter.ConvertFrom(array2[6]);
						O00O0_oo_.O__o00o0.Ooo. = ((obj != null) ? ((Color)obj) : default(Color));
						object obj2 = colorConverter.ConvertFrom(array2[7]);
						O00O0_oo_.o0_0.0. = ((obj2 != null) ? ((Color)obj2) : default(Color));
					}
				}
			}
		}

		// Token: 0x06004A6E RID: 19054 RVA: 0x0020F5F8 File Offset: 0x0020D7F8
		internal static void <<EMPTY_NAME>>(string A_0)
		{
			int a_ = 6;
			CatalogClass catalogClass = new CatalogClass();
			((_Catalog)catalogClass).Create(OooOOoOOo.oo0OOooO0_o0._.(A_0));
			ADOX.Table table = new TableClass();
			Index index = new IndexClass();
			table.Name = oo0_0OO00O.b("\udca1ﺭ\uddb1\udab3킵톷\uddb9", a_);
			table.Columns.Append(oo0_0OO00O.b("얣쮥춧", a_), ADOX.DataTypeEnum.adVarWChar, 64);
			table.Columns.Append(oo0_0OO00O.b("쮣좥캧쎩쮫", a_), ADOX.DataTypeEnum.adLongVarWChar, 0);
			table.Columns[oo0_0OO00O.b("쮣좥캧쎩쮫", a_)].Attributes = ColumnAttributesEnum.adColNullable;
			index.Name = oo0_0OO00O.b("횣쾥얧쮩\udeab힭ﮯힱ춳", a_);
			index.Columns.Append(oo0_0OO00O.b("얣쮥춧", a_), ADOX.DataTypeEnum.adVarWChar, 0);
			index.PrimaryKey = true;
			index.Unique = true;
			table.Indexes.Append(index, RuntimeHelpers.GetObjectValue(Missing.Value));
			((_Catalog)catalogClass).Tables.Append(table);
			((Connection)((_Catalog)catalogClass).ActiveConnection).Close();
		}

		// Token: 0x06004A6F RID: 19055 RVA: 0x0020F710 File Offset: 0x0020D910
		internal static void <<EMPTY_NAME>>()
		{
			int a_ = 0;
			if (Operators.CompareString(OO_00oOO.ProjectFile, O00O0_oo_.O00O0O_0.0_oo., true) != 0)
			{
				if (O00O0_oo_.OO_0.0o..Contains(OO_00oOO.ProjectFile))
				{
					O00O0_oo_.OO_0.0o..Remove(OO_00oOO.ProjectFile);
				}
				O00O0_oo_.OO_0.0o..Insert(0, OO_00oOO.ProjectFile);
			}
			RibbonItemCollection rightPaneItems = Foxtable.Main.O0.oOO00..oOo_Oo.0Oooo.().ApplicationMenu.RightPaneItems;
			for (int i = rightPaneItems.Count - 1; i >= 0; i += -1)
			{
				if (rightPaneItems[i].Tag != null && Operators.CompareString(Conversions.ToString(rightPaneItems[i].Tag), oo0_0OO00O.b("캛ﮝ쎟잡쪣튥쎩삫쮭", a_), true) == 0)
				{
					rightPaneItems.RemoveAt(i);
				}
			}
			int num = Math.Min(O00O0_oo_.OO_0.0o., O00O0_oo_.OO_0.0o..Count) - 1;
			for (int j = 0; j <= num; j++)
			{
				RibbonListItem ribbonListItem = new RibbonListItem();
				RibbonButton ribbonButton = new RibbonButton();
				ribbonButton.Name = oo0_0OO00O.b("캛ﮝ쎟잡쪣튥쎩삫쮭", a_) + Conversions.ToString(j);
				ribbonButton.Text = Conversions.ToString(j + 1) + oo0_0OO00O.b("늛뺝", a_) + c.oo0o__o00O._.().FileSystem.GetName(O00O0_oo_.OO_0.0o.[j]);
				ribbonButton.ToolTip = O00O0_oo_.OO_0.0o.[j];
				ribbonListItem.Tag = oo0_0OO00O.b("캛ﮝ쎟잡쪣튥쎩삫쮭", a_);
				ribbonListItem.Items.Add(ribbonButton);
				ribbonListItem.Click += Foxtable.Main.O_.o0O0_0.;
				Foxtable.Main.O0.oOO00..oOo_Oo.0Oooo.().ApplicationMenu.RightPaneItems.Add(ribbonListItem);
			}
		}

		// Token: 0x06004A70 RID: 19056 RVA: 0x0020F8C8 File Offset: 0x0020DAC8
		private static void <<EMPTY_NAME>>()
		{
			int a_ = 16;
			string text = "";
			DataRow dataRow = O00O0_oo_.O__o00o0.Ooo..Rows.Find(oo0_0OO00O.b("ﺫ쮭펯ힱ\udab3습ﺷ펹킻\udbbd뎿", a_));
			if (dataRow == null)
			{
				dataRow = O00O0_oo_.O__o00o0.Ooo..NewRow();
				dataRow[oo0_0OO00O.b("쾭\uddafힱ", a_)] = oo0_0OO00O.b("ﺫ쮭펯ힱ\udab3습ﺷ펹킻\udbbd뎿", a_);
				O00O0_oo_.O__o00o0.Ooo..Rows.Add(dataRow);
			}
			try
			{
				foreach (string str in O00O0_oo_.OO_0.0o.)
				{
					if (Operators.CompareString(text, "", true) > 0)
					{
						text += oo0_0OO00O.b("ꖫ", a_);
					}
					text += str;
				}
			}
			finally
			{
				List<string>.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
			dataRow[oo0_0OO00O.b("솭\udeaf풱\uddb3통", a_)] = text;
			OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O__o00o0.Ooo., true);
		}

		// Token: 0x06004A71 RID: 19057 RVA: 0x0020F9D0 File Offset: 0x0020DBD0
		private static void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			int a_ = 17;
			RibbonButton ribbonButton = (RibbonButton)((RibbonListItem)A_0).Items[0];
			if (c.oo0o__o00O._.().FileSystem.FileExists(ribbonButton.ToolTip))
			{
				Project.Open(ribbonButton.ToolTip, new string[0]);
			}
			else
			{
				MessageBox.Show(oo0_0OO00O.b("⫉姠볾鷣뙉", a_), oo0_0OO00O.b("総闗", a_), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				O00O0_oo_.OO_0.0o..Remove(ribbonButton.ToolTip);
				Foxtable.Main.O0_.O0__000_O.();
			}
		}

		// Token: 0x06004A72 RID: 19058 RVA: 0x0020FA67 File Offset: 0x0020DC67
		private static void <<EMPTY_NAME>>()
		{
			new o\u3000\u3002\u3000\u3002\u3000\u3002\u3002_\u3000().ShowDialog();
			do
			{
				Thread.Sleep(500);
			}
			while (!OO_00oOO.SystemReady);
		}

		// Token: 0x06004A73 RID: 19059 RVA: 0x0020FA88 File Offset: 0x0020DC88
		internal static void <<EMPTY_NAME>>(string A_0)
		{
			int a_ = 17;
			if (OO_00oOO.FileSys.DirectoryExists(A_0))
			{
				if (!OO_00oOO.FileSys.FileExists(A_0 + oo0_0OO00O.b("ﮬ쪮쎰삲\udcb4\ud8b6ힸ閺즼잾뗀", a_)))
				{
					OO_00oOO.FileSys.DeleteDirectory(A_0, DeleteDirectoryOption.DeleteAllContents);
				}
				else
				{
					string right = OO_00oOO.FileSys.ReadAllText(A_0 + oo0_0OO00O.b("ﮬ쪮쎰삲\udcb4\ud8b6ힸ閺즼잾뗀", a_));
					if (Operators.CompareString(OO_00oOO.ApplicationVertion(), right, true) != 0)
					{
						OO_00oOO.FileSys.DeleteDirectory(A_0, DeleteDirectoryOption.DeleteAllContents);
					}
				}
			}
			if (!OO_00oOO.FileSys.DirectoryExists(A_0))
			{
				OO_00oOO.FileSys.CreateDirectory(A_0);
				OO_00oOO.FileSys.WriteAllText(A_0 + oo0_0OO00O.b("ﮬ쪮쎰삲\udcb4\ud8b6ힸ閺즼잾뗀", a_), OO_00oOO.ApplicationVertion(), false);
			}
		}

		// Token: 0x06004A74 RID: 19060 RVA: 0x0020FB50 File Offset: 0x0020DD50
		private static Assembly <<EMPTY_NAME>>(object A_0, ResolveEventArgs A_1)
		{
			int a_ = 4;
			if (O00O0_oo_.O_._0o_Oo0.() != null && Operators.CompareString(O00O0_oo_.O.oO__o.(), "", true) > 0 && A_1.Name.StartsWith(OooOOo.ooo_O.0.("") + oo0_0OO00O.b("躟톣쒥쒧쎩쾫芭", a_), StringComparison.CurrentCultureIgnoreCase))
			{
				string text = OO_00oOO.ProjectPath + oo0_0OO00O.b("ﲟ춣좥", a_) + OooOOo.ooo_O.0.("") + oo0_0OO00O.b("躟톣쒥쒧쎩쾫肭풯\udeb1\ud8b3", a_);
				if (OO_00oOO.FileSys.FileExists(text))
				{
					return Assembly.Load(File.ReadAllBytes(text));
				}
			}
			else if (Operators.CompareString(OooOOo.Oo.O_OO., "", true) > 0 && A_1.Name.StartsWith(OooOOo.ooo_O.0.(OooOOo.o00O_0.o.) + oo0_0OO00O.b("躟톣쒥쒧쎩쾫芭", a_), StringComparison.CurrentCultureIgnoreCase))
			{
				string text2 = OO_00oOO.FileSys.GetParentPath(OooOOo.o00O_0.o.) + oo0_0OO00O.b("ﲟ춣좥", a_) + OooOOo.ooo_O.0.(OooOOo.o00O_0.o.) + oo0_0OO00O.b("躟톣쒥쒧쎩쾫肭풯\udeb1\ud8b3", a_);
				if (OO_00oOO.FileSys.FileExists(text2))
				{
					return Assembly.Load(File.ReadAllBytes(text2));
				}
			}
			if (OooOOo.O_Ooo0_.00_. == null)
			{
				OooOOo.O_Ooo0_.00_. = RuntimeHelpers.GetObjectValue(A_0);
			}
			return null;
		}

		// Token: 0x06004A75 RID: 19061 RVA: 0x0020FCAC File Offset: 0x0020DEAC
		private static void <<EMPTY_NAME>>(object A_0, NetworkAvailabilityEventArgs A_1)
		{
			if (OO_00oOO.SystemReady && Foxtable.Main.O0.oOO00. != null && !Foxtable.Main.O0.oOO00..IsDisposed)
			{
				Foxtable.Main.O0.oOO00..Invoke(new Main.oooo_o_o0oo0O(Foxtable.Main.oooO.0o_o0o0O0.), new object[]
				{
					A_1.IsAvailable
				});
			}
		}

		// Token: 0x06004A76 RID: 19062 RVA: 0x0020FCFE File Offset: 0x0020DEFE
		private static void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (OO_00oOO.SystemReady && OO_00oOO.BaseMainForm != null && OO_00oOO.BaseMainForm.IsHandleCreated)
			{
				Foxtable.Main.O0.oOO00..Invoke(new Main.OOOOO_(Foxtable.Main.oooO.0o_o0o0O0.));
			}
		}

		// Token: 0x06004A77 RID: 19063 RVA: 0x0020FD34 File Offset: 0x0020DF34
		private static void <<EMPTY_NAME>>(bool A_0)
		{
			int a_ = 7;
			try
			{
				foreach (IMClient imclient in OO_00oOO.IMClients.Values)
				{
					if (!imclient.O0o0_0oO._. && imclient.Ready)
					{
						Control control = new O0\u3000\u3002\u3000\u3000\u3000(imclient, imclient.O0o0__0__OO._.);
						imclient.Stop();
						control.Show();
					}
				}
			}
			finally
			{
				Dictionary<string, IMClient>.ValueCollection.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
			NetworkAvailabilityEventArgs networkAvailabilityEventArgs = new NetworkAvailabilityEventArgs(A_0);
			O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., oo0_0OO00O.b("삤펦\udea8쒪\udfac쒮얲풴\udeb6햸\udaba\udfbc횾귀ꫂ뇄뻆諈ꏊ곌ꇎ뛐뛒뇔", a_), new object[]
			{
				networkAvailabilityEventArgs
			}, false, oo0_0OO00O.b("\uda3a䯒", a_), false);
		}

		// Token: 0x06004A78 RID: 19064 RVA: 0x0020FDF0 File Offset: 0x0020DFF0
		private static void <<EMPTY_NAME>>()
		{
			int a_ = 17;
			O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., oo0_0OO00O.b("쪮얰쒲\udab4얶트諸\ud9bc\udbbe돀ꛂ뛄듆諈ꏊ곌ꇎ뛐뛒뇔", a_), null, false, oo0_0OO00O.b("퐴䇘", a_), false);
		}

		// Token: 0x06004A79 RID: 19065 RVA: 0x0020FE30 File Offset: 0x0020E030
		internal static bool <<EMPTY_NAME>>(object A_0, X509Certificate A_1, X509Chain A_2, SslPolicyErrors A_3)
		{
			return true;
		}

		// Token: 0x06004A7A RID: 19066 RVA: 0x0020FE34 File Offset: 0x0020E034
		private static void <<EMPTY_NAME>>(object A_0, DoWorkEventArgs A_1)
		{
			int a_ = 7;
			IProjectAssembly service = new VBSyntaxLanguage().GetService<IProjectAssembly>();
			service.AssemblyReferences.AddMsCorLib();
			service.AssemblyReferences.Add(oo0_0OO00O.b("\udca4풦\udda8캪사", a_));
			foreach (string text in SysInfo.referFiles.Split(new char[]
			{
				'\n',
				'\r'
			}, StringSplitOptions.RemoveEmptyEntries))
			{
				text = Path.GetFileNameWithoutExtension(text);
				if (service.AssemblyReferences.Add(text) == null)
				{
					service.AssemblyReferences.Add(Assembly.LoadWithPartialName(text));
				}
			}
			service.AssemblyReferences.Clear();
			GC.Collect();
			GC.Collect();
		}

		// Token: 0x04001E35 RID: 7733
		internal static ji <<EMPTY_NAME>>;

		// Token: 0x04001E36 RID: 7734
		internal static string <<EMPTY_NAME>>;

		// Token: 0x04001E37 RID: 7735
		internal static SplashFormStateEnum <<EMPTY_NAME>>;

		// Token: 0x04001E38 RID: 7736
		internal static bool <<EMPTY_NAME>>;

		// Token: 0x04001E39 RID: 7737
		internal static int <<EMPTY_NAME>>;

		// Token: 0x04001E3A RID: 7738
		private static o\u3002\u3002\u3000\u3000\u3000\u3002\u3000_\u3002\u3002 <<EMPTY_NAME>>;

		// Token: 0x04001E3B RID: 7739
		private static int <<EMPTY_NAME>>;

		// Token: 0x04001E3C RID: 7740
		private static int <<EMPTY_NAME>>;

		// Token: 0x04001E3D RID: 7741
		private static int <<EMPTY_NAME>>;

		// Token: 0x04001E3E RID: 7742
		private static string <<EMPTY_NAME>>;

		// Token: 0x04001E3F RID: 7743
		private static int <<EMPTY_NAME>>;

		// Token: 0x02000451 RID: 1105
		// (Invoke) Token: 0x06004A7E RID: 19070
		public delegate void oooo_o_o0oo0O(bool A_0);

		// Token: 0x02000452 RID: 1106
		// (Invoke) Token: 0x06004A82 RID: 19074
		public delegate void OOOOO_();
	}
}
