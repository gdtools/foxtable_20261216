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
	// Token: 0x0200043F RID: 1087
	[EditorBrowsable(EditorBrowsableState.Never)]
	[StandardModule]
	public sealed class Main
	{
		// Token: 0x060047AF RID: 18351 RVA: 0x001D98F8 File Offset: 0x001D7AF8
		static Main()
		{
			// Note: this type is marked as 'beforefieldinit'.
			int a_ = 4;
			Foxtable.Main.O0.oOO00. = SplashFormStateEnum.Normal;
			Foxtable.Main.O0.oOO00. = new o\u3002\u3002\u3000\u3000\u3000\u3002\u3000_\u3002\u3002();
			Foxtable.Main.OO.O_0oO0Oo. = 85;
			Foxtable.Main.OOO.___0Ooo. = 90;
			Foxtable.Main.OO.O_0oO0Oo. = oo0_0OO00O.b("튘ꢞ즠ﶤ솦얨쾪햬骮쒲\uddb6좸辺﮼\udebe闀귂鏄껈車黌ꏎ꣐ꯒ볔ﳖ럘郚雜곞껠믢커铦ꏨ폪ꧬ臮菰뗲苴迶雸飺ꗼ듾刀丂伄漆䔈上䄌‎爐䨒—瀖漘礚⸜甞礠䬢䴤䐦倨䨪搬ᘮर朲娴Ķ稸䰺堼䔾⍀ᕂń⩆硈⍊繌⹎᭐籒є㱖浘ⵚ๜㥞`ᩢ㝤⑦๨彪奬⩮䉰㉲ṴѶቸ㵺᩼䉾벀", a_);
		}

		// Token: 0x060047B0 RID: 18352
		[DllImport("Foxtable.IO.dll", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
		private static extern int SetValue([MarshalAs(UnmanagedType.VBByRefStr)] ref string A_0);

		// Token: 0x1700104E RID: 4174
		// (get) Token: 0x060047B1 RID: 18353 RVA: 0x001D993F File Offset: 0x001D7B3F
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

		// Token: 0x060047B2 RID: 18354 RVA: 0x001D9964 File Offset: 0x001D7B64
		private static void <<EMPTY_NAME>>()
		{
			int a_ = 12;
			MessageBox.Show(oo0_0OO00O.b("럽ꟻᯨ辠覨\udfac캮\udcb0횲슴\ud8b6쮸킺鶼趾趶็薅섳⾫Ҽ낹ݙ镐횦傀ᑩꊷ䂘\ud9ba엪ꏬꫮꗰ폲돴藶飸雺飼裾渀焂渄✆㬈┊㴌⼎䈐䌒✔ᔦ", a_), oo0_0OO00O.b("舏爗", a_), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			string text = O00O0_oo_.Ooo_Oo.O0ooO.() + oo0_0OO00O.b("ﾚ쾠쾢쪤욦춨얪좬\udbae슰쎲螴馶톸쾺킼", a_);
			if (OO_00oOO.FileSys.FileExists(text))
			{
				new Process
				{
					File = text
				}.Start();
			}
		}

		// Token: 0x060047B3 RID: 18355 RVA: 0x001D99D8 File Offset: 0x001D7BD8
		[STAThread]
		public static void Main()
		{
			int a_ = 17;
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
				if (OO_00oOO.FileSys.FileExists(O00O0_oo_.Ooo_Oo.O0ooO.() + oo0_0OO00O.b("좟쮡삣袥첧용삫", a_)) || OO_00oOO.FileSys.FileExists(O00O0_oo_.Ooo_Oo.O0ooO.() + oo0_0OO00O.b("펟잡킣펥\ud8a7쮩\udcab잭麯횱\ud8b3\udab5", a_)))
				{
					goto IL_45B;
				}
				IL_60:
				num2 = 4;
				if (OO_00oOO.FileSys.DirectoryExists(Environment.GetFolderPath(Environment.SpecialFolder.Personal) + oo0_0OO00O.b("ﲟ쮣\udea5\udca7쮩캫슭햯쬩嫅", a_)))
				{
					goto IL_AC;
				}
				IL_87:
				num2 = 5;
				OO_00oOO.FileSys.CreateDirectory(Environment.GetFolderPath(Environment.SpecialFolder.Personal) + oo0_0OO00O.b("ﲟ쮣\udea5\udca7쮩캫슭햯쬩嫅", a_));
				IL_AC:
				num2 = 6;
				O_0Oo00Oo0o.LoadRuntime();
				IL_B4:
				num2 = 7;
				string a_2 = "";
				IL_BC:
				num2 = 8;
				if (Operators.CompareString(OO_00oOO.IssueName(), "", true) != 0)
				{
					goto IL_E7;
				}
				IL_D0:
				num2 = 9;
				throw new Exception(oo0_0OO00O.b("뤊䴪閣隥颧", a_));
				IL_E7:
				num2 = 10;
				if (!O__OO0__O.O.__.())
				{
					goto IL_FE;
				}
				IL_F1:
				num2 = 11;
				Foxtable.Main.OoO0_0.O0.();
				goto IL_45B;
				IL_FE:
				num2 = 13;
				if (c.O000OO.O0___.().CommandLineArgs.Count <= 0 || !c.oo0o__o00O._.().FileSystem.FileExists(c.O000OO.O0___.().CommandLineArgs[0]))
				{
					goto IL_14D;
				}
				IL_134:
				num2 = 14;
				a_2 = c.O000OO.O0___.().CommandLineArgs[0].Trim();
				IL_14D:
				num2 = 15;
				Application.CurrentCulture = new CultureInfo(oo0_0OO00O.b("\uda9f쪡覣", a_));
				IL_168:
				num2 = 16;
				Foxtable.Main.O0.oOO00. = Application.ExecutablePath.Substring(0, Application.ExecutablePath.Length - 3) + oo0_0OO00O.b("쎟쪡즣", a_);
				IL_19A:
				num2 = 17;
				ServicePointManager.ServerCertificateValidationCallback = new RemoteCertificateValidationCallback(Foxtable.Main.oo.oo0o.);
				IL_1AE:
				num2 = 18;
				SystemEvents.PowerModeChanged += O00O0_oo_.O0_.O_00.;
				IL_1C2:
				num2 = 19;
				Application.EnableVisualStyles();
				IL_1CA:
				num2 = 20;
				Thread thread = new Thread(new ThreadStart(Foxtable.Main.O_.o0O0_0.));
				IL_1E0:
				num2 = 21;
				thread.Start();
				IL_1EA:
				num2 = 22;
				Application.DoEvents();
				IL_1F2:
				num2 = 23;
				string text = Foxtable.My.Resources.a.OOO_0._.();
				Foxtable.Main.SetValue(ref text);
				IL_204:
				num2 = 24;
				AppDomain.CurrentDomain.AssemblyResolve += Foxtable.Main.oooO.0o_o0o0O0.;
				IL_21D:
				num2 = 25;
				Foxtable.Main.oooO.0o_o0o0O0.(O00O0_oo_.Ooo_Oo.O0ooO.() + oo0_0OO00O.b("쮡쪣瘟", a_));
				IL_23D:
				num2 = 26;
				if (!OO_00oOO.FileSys.DirectoryExists(O00O0_oo_.Ooo_Oo.O0ooO.() + oo0_0OO00O.b("쮡쪣", a_)))
				{
					goto IL_315;
				}
				IL_267:
				num2 = 27;
				if (OO_00oOO.FileSys.FileExists(O00O0_oo_.Ooo_Oo.O0ooO.() + oo0_0OO00O.b("ﲟ춣좥ﲩ즫\udcad쎯\udbb1\udbb3\ud8b5隷캹쒻쪽", a_)))
				{
					goto IL_2B6;
				}
				IL_28E:
				num2 = 28;
				OO_00oOO.FileSys.DeleteDirectory(O00O0_oo_.Ooo_Oo.O0ooO.() + oo0_0OO00O.b("쮡쪣", a_), DeleteDirectoryOption.DeleteAllContents);
				goto IL_315;
				IL_2B6:
				num2 = 30;
				string right = OO_00oOO.FileSys.ReadAllText(O00O0_oo_.Ooo_Oo.O0ooO.() + oo0_0OO00O.b("ﲟ춣좥ﲩ즫\udcad쎯\udbb1\udbb3\ud8b5隷캹쒻쪽", a_));
				IL_2DD:
				num2 = 31;
				if (Operators.CompareString(OO_00oOO.ApplicationVertion(), right, true) == 0)
				{
					goto IL_315;
				}
				IL_2EF:
				num2 = 32;
				OO_00oOO.FileSys.DeleteDirectory(O00O0_oo_.Ooo_Oo.O0ooO.() + oo0_0OO00O.b("쮡쪣", a_), DeleteDirectoryOption.DeleteAllContents);
				IL_315:
				num2 = 33;
				if (OO_00oOO.FileSys.DirectoryExists(O00O0_oo_.Ooo_Oo.O0ooO.() + oo0_0OO00O.b("쮡쪣", a_)))
				{
					goto IL_38C;
				}
				IL_33C:
				num2 = 34;
				OO_00oOO.FileSys.CreateDirectory(O00O0_oo_.Ooo_Oo.O0ooO.() + oo0_0OO00O.b("쮡쪣", a_));
				IL_361:
				num2 = 35;
				OO_00oOO.FileSys.WriteAllText(O00O0_oo_.Ooo_Oo.O0ooO.() + oo0_0OO00O.b("ﲟ춣좥ﲩ즫\udcad쎯\udbb1\udbb3\ud8b5隷캹쒻쪽", a_), OO_00oOO.ApplicationVertion(), false);
				IL_38C:
				num2 = 36;
				DateTimeFormatInfo dateTimeFormatInfo = Application.CurrentCulture.DateTimeFormat;
				IL_39B:
				num2 = 37;
				dateTimeFormatInfo.DateSeparator = oo0_0OO00O.b("趟", a_);
				IL_3B3:
				num2 = 38;
				dateTimeFormatInfo.TimeSeparator = oo0_0OO00O.b("骟", a_);
				IL_3CB:
				num2 = 39;
				dateTimeFormatInfo.ShortDatePattern = oo0_0OO00O.b("\ud99f\udba1\udda3\udfa5薧莭풯횱", a_);
				IL_3E3:
				num2 = 40;
				dateTimeFormatInfo.LongDatePattern = oo0_0OO00O.b("\ud99f\udba1\udda3\udfa5薧莭풯횱", a_);
				IL_3FB:
				num2 = 41;
				dateTimeFormatInfo.ShortTimePattern = oo0_0OO00O.b("颡즣쮥", a_);
				IL_413:
				num2 = 42;
				dateTimeFormatInfo.LongTimePattern = oo0_0OO00O.b("麣쮥얧邩\udfab\uddad", a_);
				IL_42B:
				dateTimeFormatInfo = null;
				IL_42E:
				num2 = 44;
				Foxtable.Main.O0.oOO00. = Thread.CurrentThread.ManagedThreadId;
				IL_440:
				num2 = 45;
				Foxtable.Main.o_._0O0.(a_2);
				IL_449:
				num2 = 46;
				Foxtable.Main.O0.oOO00. = SplashFormStateEnum.Close;
				IL_452:
				num2 = 47;
				OO_00oOO.SystemReady = true;
				IL_45B:
				goto IL_56D;
				IL_460:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_52E:
				goto IL_562;
				IL_530:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_540:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_530;
			}
			IL_562:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_56D:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x060047B4 RID: 18356 RVA: 0x001D9F78 File Offset: 0x001D8178
		private static void <<EMPTY_NAME>>(string A_0)
		{
			int a_ = 1;
			Control.CheckForIllegalCrossThreadCalls = false;
			Foxtable.Main.o._0ooO.();
			DataRow dataRow = O00O0_oo_.O__o00o0.Ooo..Rows.Find(oo0_0OO00O.b("삏歹캝튟춡캣쎥쮧\udea9잭\udcafힱ", a_));
			if (dataRow != null && !dataRow.IsNull(oo0_0OO00O.b("펏﶑望ﶙ", a_)))
			{
				A_0 = OO_00oOO.ApplicationPath + oo0_0OO00O.b("ﮓﲕﶗ蓮슝", a_) + dataRow[oo0_0OO00O.b("펏﶑望ﶙ", a_)].ToString();
				if (OO_00oOO.FileSys.FileExists(A_0))
				{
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
						if (Foxtable.Main.O0.oOO00..IsDisposed)
						{
							if ((c.O000OO.O0___.().CommandLineArgs.Count != 1 || Operators.CompareString(c.O000OO.O0___.().CommandLineArgs[0], oo0_0OO00O.b("﶑", a_), true) != 0) && OO_00oOO.FileSys.FileExists(OO_00oOO.ApplicationPath + oo0_0OO00O.b("펏﶑ﺗﮝ躟잡\udca3쎥", a_)) && c.oo0o__o00O._.().FileSystem.DirectoryExists(OO_00oOO.ApplicationPath + oo0_0OO00O.b("ﾙ쎛\ud89d쾟\udaa1ﮣ즧\udea9쒫", a_)))
							{
								new Process
								{
									StartInfo = 
									{
										FileName = OO_00oOO.ApplicationPath + oo0_0OO00O.b("펏﶑ﺗﮝ躟잡\udca3쎥", a_),
										Arguments = Process.GetCurrentProcess().ProcessName
									}
								}.Start();
								Process.GetCurrentProcess().Kill();
								return;
							}
						}
						else
						{
							o0__O0o__00oo o0__O0o__00oo = new o0__O0o__00oo();
							Foxtable.Main.ooO0o00O.0_000. = o0__O0o__00oo.OOo.oO.();
							if ((Foxtable.Main.ooO0o00O.0_000. > Foxtable.Main.OO.O_0oO0Oo. || o_0_oOO__.Oo._OOO.()) && !o0__O0o__00oo.OOo.oO.())
							{
								O0_0_O__.o_0O_0oo.oo0.();
							}
							try
							{
								foreach (string path in OO_00oOO.FileSys.GetFiles(OO_00oOO.ApplicationPath, Microsoft.VisualBasic.FileIO.SearchOption.SearchTopLevelOnly, new string[]
								{
									oo0_0OO00O.b("﶑聯ﮝ躟袡", a_)
								}))
								{
									if ((File.GetAttributes(path) & FileAttributes.Hidden) == FileAttributes.Hidden)
									{
										File.SetAttributes(path, FileAttributes.Normal);
									}
								}
							}
							finally
							{
								IEnumerator<string> enumerator;
								if (enumerator != null)
								{
									enumerator.Dispose();
								}
							}
							DataRow dataRow2 = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Rows.Find(new object[]
							{
								oo0_0OO00O.b("톏잡횣튥솧얩슫", a_),
								oooOo.O__0o.O00.
							});
							if (dataRow2 == null || Operators.CompareString(dataRow2[oo0_0OO00O.b("펏﶑望ﶙ", a_)].ToString(), OO_00oOO.ApplicationVertion(), true) != 0)
							{
								MessageBox.Show(oo0_0OO00O.b("糧\udce1뫲ᓃ釣Ꮕ훯賸꿯ꓭ判꥘", a_), oo0_0OO00O.b("䃬꣨", a_), MessageBoxButtons.OK, MessageBoxIcon.Hand);
								return;
							}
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
								Process.Start(Application.ExecutablePath);
								return;
							}
							if ((c.O000OO.O0___.().CommandLineArgs.Count != 1 || Operators.CompareString(c.O000OO.O0___.().CommandLineArgs[0], oo0_0OO00O.b("﶑", a_), true) != 0) && OO_00oOO.FileSys.FileExists(OO_00oOO.ApplicationPath + oo0_0OO00O.b("펏﶑ﺗﮝ躟잡\udca3쎥", a_)) && c.oo0o__o00O._.().FileSystem.DirectoryExists(OO_00oOO.ApplicationPath + oo0_0OO00O.b("ﾙ쎛\ud89d쾟\udaa1ﮣ즧\udea9쒫", a_)))
							{
								new Process
								{
									StartInfo = 
									{
										FileName = OO_00oOO.ApplicationPath + oo0_0OO00O.b("펏﶑ﺗﮝ躟잡\udca3쎥", a_),
										Arguments = Process.GetCurrentProcess().ProcessName
									}
								}.Start();
								Process.GetCurrentProcess().Kill();
							}
						}
					}
				}
			}
		}

		// Token: 0x060047B5 RID: 18357 RVA: 0x001DA470 File Offset: 0x001D8670
		private static string <<EMPTY_NAME>>()
		{
			int a_ = 14;
			string text = Environment.GetFolderPath(Environment.SpecialFolder.Personal) + oo0_0OO00O.b("솜\ud99e캠\udba2톤욦쮨잪좬횲\ud8b4잶횸즺\udcbc춾룀鿂", a_) + ShareLibriay.GetRandString(6) + oo0_0OO00O.b("솜", a_);
			string text2 = text + ShareLibriay.GetRandString(6) + o0oO0O0_0__.O_oOoOoo._O.();
			string text3 = O00O0_oo_.Ooo_Oo.O0ooO.() + oo0_0OO00O.b("\udf9c쾠ﾢ좦톨\udfaa첬춮\uddb0횲鮴햸\udaba펼풾", a_) + o0oO0O0_0__.O_oOoOoo._O.();
			c.oo0o__o00O._.().FileSystem.CreateDirectory(text);
			if (!OO_00oOO.FileSys.DirectoryExists(OO_00oOO.FileSys.GetParentPath(text3)))
			{
				OO_00oOO.FileSys.CreateDirectory(OO_00oOO.FileSys.GetParentPath(text3));
			}
			string text4 = oo0_0OO00O.b("鷒Ꮠ꣮磴㇪쫷ꫦ샻", a_);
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
					if (!oooOO__0_O_0O.O0._OO_0.().o.Ooo0_.(oo0_0OO00O.b("", a_) + Conversions.ToString(Strings.Chr(65 + num))))
					{
						oooOO__0_O_0O.O0._OO_0.().oo0.o0o.(oo0_0OO00O.b("", a_) + Conversions.ToString(Strings.Chr(65 + num)));
					}
					O00Oo0o__ o00Oo0o__ = oooOO__0_O_0O.O0._OO_0.().o.o00o_.(oo0_0OO00O.b("", a_) + Conversions.ToString(Strings.Chr(65 + num)));
					int num2 = 0;
					do
					{
						o00Oo0o__.O0.00oOO0o.().oO_O0O.oO00_0.(oo0_0OO00O.b("뇧", a_) + Conversions.ToString(text4[num2]) + oo0_0OO00O.b("諎", a_), ColumnDataTypeEnum.String, int.MinValue);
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

		// Token: 0x060047B6 RID: 18358 RVA: 0x001DA680 File Offset: 0x001D8880
		private static void <<EMPTY_NAME>>()
		{
			CodeDomProvider codeDomProvider = new VBCodeProvider();
			CompilerParameters options = new CompilerParameters();
			codeDomProvider.CompileAssemblyFromSource(options, new string[]
			{
				""
			});
		}

		// Token: 0x060047B7 RID: 18359 RVA: 0x001DA6B0 File Offset: 0x001D88B0
		[MethodImpl(MethodImplOptions.NoInlining)]
		private static void <<EMPTY_NAME>>()
		{
			int a_ = 2;
			if (Foxtable.Main.O_O__0_O.00. != 1)
			{
				Foxtable.Main.O_O__0_O.00. = 1;
				string text = c.oo0o__o00O._.().FileSystem.GetParentPath(Application.ExecutablePath) + oo0_0OO00O.b("춐킒杖練ﾘ煮놞얠슢톤", a_);
				if (!c.oo0o__o00O._.().FileSystem.FileExists(text))
				{
					Foxtable.Main.O0.oOO00. = SplashFormStateEnum.Close;
					MessageBox.Show(oo0_0OO00O.b("\udc01﷭ዱ懘滛咽좠쒢认쎦좨\udfaaꃢ駧뽍ꏖ눶䯥瓄ᘴ鿬ꕖ숽", a_), oo0_0OO00O.b("䇳ꧫ", a_), MessageBoxButtons.OK, MessageBoxIcon.Hand);
					ProjectData.EndApp();
				}
				OleDbConnection selectConnection = new OleDbConnection(OooOOoOOo.o00OOO0.o_.(text));
				OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter(oo0_0OO00O.b("슐璉滛붜떞膠힤좦쒨讪톮ﺲﺼ킾꿀ꗂ계ꃆ铈", a_), selectConnection);
				oleDbDataAdapter.FillSchema(O00O0_oo_.O__o00o0.Ooo., SchemaType.Source);
				oleDbDataAdapter.Fill(O00O0_oo_.O__o00o0.Ooo.);
				O__OO0__O.oO_OO0.OOoOO.(oleDbDataAdapter);
				O00O0_oo_.O__o00o0.Ooo..ExtendedProperties.Add(oo0_0OO00O.b("햐\ud898ﾚﲜ햠욢힤", a_), oleDbDataAdapter);
				DataRow dataRow = O00O0_oo_.O__o00o0.Ooo..Rows.Find(oo0_0OO00O.b("쎐\udb9c춠욢횤", a_));
				if (dataRow != null)
				{
					if (dataRow.IsNull(oo0_0OO00O.b("튐ﲒﮔﲚ", a_)))
					{
						return;
					}
					foreach (string item in Conversions.ToString(dataRow[oo0_0OO00O.b("튐ﲒﮔﲚ", a_)]).Split(new char[]
					{
						'\t'
					}, StringSplitOptions.RemoveEmptyEntries))
					{
						O00O0_oo_.OO_0.0o..Add(item);
					}
				}
				if (O00O0_oo_.O__o00o0.Ooo..Rows.Find(oo0_0OO00O.b("힐ﲒ連爵", a_)) == null)
				{
					Foxtable.Main.O0.oOO00. = SplashFormStateEnum.Close;
					MessageBox.Show(oo0_0OO00O.b("燵\udbf7\ud805里ỽ淔鱣", a_), oo0_0OO00O.b("䇳ꧫ", a_), MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
				string right = oo0_0OO00O.b("ꎐ뾒", a_) + OO_00oOO.ApplicationVertion();
				dataRow = O00O0_oo_.O__o00o0.Ooo..Rows.Find(oo0_0OO00O.b("햐ﲒ杖ﺚ", a_));
				if (Operators.CompareString(dataRow[oo0_0OO00O.b("튐ﲒﮔﲚ", a_)].ToString(), right, true) != 0)
				{
					Foxtable.Main.O0.oOO00. = SplashFormStateEnum.Hide;
					MessageBox.Show(oo0_0OO00O.b("燵\udbf7\ud805里ỽ淔鱣", a_), oo0_0OO00O.b("䇳ꧫ", a_), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					ProjectData.EndApp();
				}
				dataRow = O00O0_oo_.O__o00o0.Ooo..Rows.Find(oo0_0OO00O.b("얐ﮒ殺ﲘ풚좠첢쮤풦", a_));
				if (dataRow != null && !dataRow.IsNull(oo0_0OO00O.b("튐ﲒﮔﲚ", a_)))
				{
					string[] array2 = dataRow[oo0_0OO00O.b("튐ﲒﮔﲚ", a_)].ToString().Split(new char[]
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

		// Token: 0x060047B8 RID: 18360 RVA: 0x001DAA10 File Offset: 0x001D8C10
		internal static void <<EMPTY_NAME>>(string A_0)
		{
			int a_ = 1;
			CatalogClass catalogClass = new CatalogClass();
			((_Catalog)catalogClass).Create(OooOOoOOo.oo0OOooO0_o0._.(A_0));
			ADOX.Table table = new TableClass();
			Index index = new IndexClass();
			table.Name = oo0_0OO00O.b("욑\ud993욕\udb97횙첛\udd9d쾟첡슣쾥쾧", a_);
			table.Columns.Append(oo0_0OO00O.b("\ude8f煉", a_), ADOX.DataTypeEnum.adVarWChar, 64);
			table.Columns.Append(oo0_0OO00O.b("펏﶑望ﶙ", a_), ADOX.DataTypeEnum.adLongVarWChar, 0);
			table.Columns[oo0_0OO00O.b("펏﶑望ﶙ", a_)].Attributes = ColumnAttributesEnum.adColNullable;
			index.Name = oo0_0OO00O.b("삏ﶓﮕ聯햝얟\udba1", a_);
			index.Columns.Append(oo0_0OO00O.b("\ude8f煉", a_), ADOX.DataTypeEnum.adVarWChar, 0);
			index.PrimaryKey = true;
			index.Unique = true;
			table.Indexes.Append(index, RuntimeHelpers.GetObjectValue(Missing.Value));
			((_Catalog)catalogClass).Tables.Append(table);
			((Connection)((_Catalog)catalogClass).ActiveConnection).Close();
		}

		// Token: 0x060047B9 RID: 18361 RVA: 0x001DAB28 File Offset: 0x001D8D28
		internal static void <<EMPTY_NAME>>()
		{
			if (Operators.CompareString(OO_00oOO.ProjectFile, O00O0_oo_.O00O0O_0.0_oo., true) != 0)
			{
				if (O00O0_oo_.OO_0.0o..Contains(OO_00oOO.ProjectFile))
				{
					O00O0_oo_.OO_0.0o..Remove(OO_00oOO.ProjectFile);
				}
				O00O0_oo_.OO_0.0o..Insert(0, OO_00oOO.ProjectFile);
			}
		}

		// Token: 0x060047BA RID: 18362 RVA: 0x001DAB78 File Offset: 0x001D8D78
		private static void <<EMPTY_NAME>>()
		{
			int a_ = 10;
			string text = "";
			DataRow dataRow = O00O0_oo_.O__o00o0.Ooo..Rows.Find(oo0_0OO00O.b("쮘ﺚﺜ爵쾠힢캦얨캪\udeac", a_));
			if (dataRow == null)
			{
				dataRow = O00O0_oo_.O__o00o0.Ooo..NewRow();
				dataRow[oo0_0OO00O.b("힘漢爵", a_)] = oo0_0OO00O.b("쮘ﺚﺜ爵쾠힢캦얨캪\udeac", a_);
				O00O0_oo_.O__o00o0.Ooo..Rows.Add(dataRow);
			}
			try
			{
				foreach (string str in O00O0_oo_.OO_0.0o.)
				{
					if (Operators.CompareString(text, "", true) > 0)
					{
						text += oo0_0OO00O.b("邘", a_);
					}
					text += str;
				}
			}
			finally
			{
				List<string>.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
			dataRow[oo0_0OO00O.b("\uda98咽좠쒢", a_)] = text;
			OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O__o00o0.Ooo., true);
		}

		// Token: 0x060047BB RID: 18363 RVA: 0x001DAC80 File Offset: 0x001D8E80
		private static void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			int a_ = 11;
			RibbonButton ribbonButton = (RibbonButton)((RibbonListItem)A_0).Items[0];
			if (c.oo0o__o00O._.().FileSystem.FileExists(ribbonButton.ToolTip))
			{
				Project.Open(ribbonButton.ToolTip, new string[0]);
			}
			else
			{
				MessageBox.Show(oo0_0OO00O.b("᷼櫕鏓諶ꕜ", a_), oo0_0OO00O.b("䫺ꛢ", a_), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				O00O0_oo_.OO_0.0o..Remove(ribbonButton.ToolTip);
				Foxtable.Main.O0_.O0__000_O.();
			}
		}

		// Token: 0x060047BC RID: 18364 RVA: 0x001DAD17 File Offset: 0x001D8F17
		private static void <<EMPTY_NAME>>()
		{
			new o\u3000\u3002\u3000\u3002\u3000\u3002\u3002_\u3000().ShowDialog();
			do
			{
				Thread.Sleep(500);
			}
			while (!OO_00oOO.SystemReady);
		}

		// Token: 0x060047BD RID: 18365 RVA: 0x001DAD38 File Offset: 0x001D8F38
		internal static void <<EMPTY_NAME>>(string A_0)
		{
			int a_ = 4;
			if (OO_00oOO.FileSys.DirectoryExists(A_0))
			{
				if (!OO_00oOO.FileSys.FileExists(A_0 + oo0_0OO00O.b("얒辠힢\udda4펦", a_)))
				{
					OO_00oOO.FileSys.DeleteDirectory(A_0, DeleteDirectoryOption.DeleteAllContents);
				}
				else
				{
					string right = OO_00oOO.FileSys.ReadAllText(A_0 + oo0_0OO00O.b("얒辠힢\udda4펦", a_));
					if (Operators.CompareString(OO_00oOO.ApplicationVertion(), right, true) != 0)
					{
						OO_00oOO.FileSys.DeleteDirectory(A_0, DeleteDirectoryOption.DeleteAllContents);
					}
				}
			}
			if (!OO_00oOO.FileSys.DirectoryExists(A_0))
			{
				OO_00oOO.FileSys.CreateDirectory(A_0);
				OO_00oOO.FileSys.WriteAllText(A_0 + oo0_0OO00O.b("얒辠힢\udda4펦", a_), OO_00oOO.ApplicationVertion(), false);
			}
		}

		// Token: 0x060047BE RID: 18366 RVA: 0x001DAE00 File Offset: 0x001D9000
		private static Assembly <<EMPTY_NAME>>(object A_0, ResolveEventArgs A_1)
		{
			int a_ = 13;
			if (O00O0_oo_.O_._0o_Oo0.() != null && Operators.CompareString(O00O0_oo_.O.oO__o.(), "", true) > 0 && A_1.Name.StartsWith(OooOOo.ooo_O.0.("") + oo0_0OO00O.b("늛캝햟삡좣쾥쮧蚩", a_), StringComparison.CurrentCultureIgnoreCase))
			{
				string text = OO_00oOO.ProjectPath + oo0_0OO00O.b("삛\udc9d즟첡", a_) + OooOOo.ooo_O.0.("") + oo0_0OO00O.b("늛캝햟삡좣쾥쮧蒩좫슭\udcaf", a_);
				if (OO_00oOO.FileSys.FileExists(text))
				{
					return Assembly.Load(File.ReadAllBytes(text));
				}
			}
			else if (Operators.CompareString(OooOOo.Oo.O_OO., "", true) > 0 && A_1.Name.StartsWith(OooOOo.ooo_O.0.(OooOOo.o00O_0.o.) + oo0_0OO00O.b("늛캝햟삡좣쾥쮧蚩", a_), StringComparison.CurrentCultureIgnoreCase))
			{
				string text2 = OO_00oOO.FileSys.GetParentPath(OooOOo.o00O_0.o.) + oo0_0OO00O.b("삛\udc9d즟첡", a_) + OooOOo.ooo_O.0.(OooOOo.o00O_0.o.) + oo0_0OO00O.b("늛캝햟삡좣쾥쮧蒩좫슭\udcaf", a_);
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

		// Token: 0x060047BF RID: 18367 RVA: 0x001DAF5C File Offset: 0x001D915C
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

		// Token: 0x060047C0 RID: 18368 RVA: 0x001DAFAE File Offset: 0x001D91AE
		private static void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (OO_00oOO.SystemReady && OO_00oOO.BaseMainForm != null && OO_00oOO.BaseMainForm.IsHandleCreated)
			{
				Foxtable.Main.O0.oOO00..Invoke(new Main.OOOOO_(Foxtable.Main.oooO.0o_o0o0O0.));
			}
		}

		// Token: 0x060047C1 RID: 18369 RVA: 0x001DAFE4 File Offset: 0x001D91E4
		private static void <<EMPTY_NAME>>(bool A_0)
		{
			int a_ = 11;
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
			O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., oo0_0OO00O.b("풙鍊힟춡횣춥\udca9춫잭\udcaf펱횳\udfb5풷펹좻잽莿꫁ꗃꣅ꿇꿉꣋", a_), new object[]
			{
				networkAvailabilityEventArgs
			}, false, oo0_0OO00O.b("狭", a_), false);
		}

		// Token: 0x060047C2 RID: 18370 RVA: 0x001DB0A0 File Offset: 0x001D92A0
		private static void <<EMPTY_NAME>>()
		{
			int a_ = 5;
			O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., oo0_0OO00O.b("\uda93쮟삣슥\udaa7쾩\udfab\uddad\udab1햳\ud8b5\udfb7\udfb9\ud8bb", a_), null, false, oo0_0OO00O.b("磣", a_), false);
		}

		// Token: 0x060047C3 RID: 18371 RVA: 0x001DB0E0 File Offset: 0x001D92E0
		internal static bool <<EMPTY_NAME>>(object A_0, X509Certificate A_1, X509Chain A_2, SslPolicyErrors A_3)
		{
			return true;
		}

		// Token: 0x04001D52 RID: 7506
		internal static ji <<EMPTY_NAME>>;

		// Token: 0x04001D53 RID: 7507
		internal static string <<EMPTY_NAME>>;

		// Token: 0x04001D54 RID: 7508
		internal static SplashFormStateEnum <<EMPTY_NAME>>;

		// Token: 0x04001D55 RID: 7509
		internal static bool <<EMPTY_NAME>>;

		// Token: 0x04001D56 RID: 7510
		internal static int <<EMPTY_NAME>>;

		// Token: 0x04001D57 RID: 7511
		private static o\u3002\u3002\u3000\u3000\u3000\u3002\u3000_\u3002\u3002 <<EMPTY_NAME>>;

		// Token: 0x04001D58 RID: 7512
		private static int <<EMPTY_NAME>>;

		// Token: 0x04001D59 RID: 7513
		private static int <<EMPTY_NAME>>;

		// Token: 0x04001D5A RID: 7514
		private static int <<EMPTY_NAME>>;

		// Token: 0x04001D5B RID: 7515
		private static string <<EMPTY_NAME>>;

		// Token: 0x04001D5C RID: 7516
		private static int <<EMPTY_NAME>>;

		// Token: 0x02000440 RID: 1088
		// (Invoke) Token: 0x060047C7 RID: 18375
		public delegate void oooo_o_o0oo0O(bool A_0);

		// Token: 0x02000441 RID: 1089
		// (Invoke) Token: 0x060047CB RID: 18379
		public delegate void OOOOO_();
	}
}
