using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using C1.Win.C1Preview;
using C1.Win.C1Ribbon;
using Foxtable.My;
using Foxtable.My.Resources;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.VisualBasic.FileIO;
using Microsoft.Win32;
using Office2007Renderer;

namespace Foxtable
{
	// Token: 0x020004CF RID: 1231
	[StandardModule]
	internal sealed class O00O0_oo_
	{
		// Token: 0x06004EE6 RID: 20198 RVA: 0x0020AD18 File Offset: 0x00208F18
		internal static string <<EMPTY_NAME>>()
		{
			int a_ = 12;
			if (Operators.CompareString(O00O0_oo_.O_00__O.0O., "", true) == 0)
			{
				O00O0_oo_.O_00__O.0O. = o__Oo__OOO0_.DecryptText(O00O0_oo_.O0_0.o_0O_Oo0_., oo0_0OO00O.b("ﶚ", a_), oo0_0OO00O.b("ﲜﶞ춠욢", a_));
			}
			return O00O0_oo_.O_00__O.0O.;
		}

		// Token: 0x06004EE7 RID: 20199
		[DllImport("Interop.ADOSC.dll")]
		private static extern int FindPort_2(int A_0, int A_1, int A_2, StringBuilder A_3);

		// Token: 0x06004EE8 RID: 20200
		[DllImport("Interop.ADOSC.dll")]
		private static extern int EncString(string A_0, StringBuilder A_1, string A_2);

		// Token: 0x06004EE9 RID: 20201
		[DllImport("Interop.ADOSC.dll")]
		private static extern int GetID(ref int A_0, ref int A_1, string A_2);

		// Token: 0x06004EEA RID: 20202
		[DllImport("Interop.ADOSC.dll")]
		private static extern int YRead(ref byte A_0, short A_1, short A_2, string A_3, string A_4, string A_5);

		// Token: 0x06004EEB RID: 20203 RVA: 0x0020AD70 File Offset: 0x00208F70
		static O00O0_oo_()
		{
			int a_ = 0;
			O00O0_oo_.O0_.O_00. = new List<OOOoO__0_o0>();
			O00O0_oo_.O0_.O_00. = new Dictionary<string, O0_OOOO>();
			O00O0_oo_.Oo.O_. = true;
			O00O0_oo_.O00oO_.0. = true;
			O00O0_oo_.O__o00o0.Ooo. = new ProjectProperty();
			O00O0_oo_.OO_0.0o. = Foxtable.My.Resources.a.o._o0OooO0_o0.().ToBitmap();
			O00O0_oo_.Oo.__O. = Foxtable.My.Resources.a.o_O.oO.().ToBitmap();
			O00O0_oo_.ooo0.o. = false;
			O00O0_oo_.O__o00o0.Ooo. = new DataTable();
			O00O0_oo_.OO_0.0o. = new List<string>();
			O00O0_oo_.O.oo__O_0. = true;
			O00O0_oo_.o.Oo_. = oo0_0OO00O.b("쪎꒐ꪒꎔ펖ꂘ궚꒜\uda9e馠鞤鞦骨龪龮膰", a_);
			O00O0_oo_.o0_.0. = new List<string>();
			O00O0_oo_.o_.o0_oO. = oo0_0OO00O.b("삎처슢톤욦ﶨ쪪쾬쎮풰", a_);
			O00O0_oo_.OO__.0O. = oo0_0OO00O.b("Ꚓ", a_);
			O00O0_oo_.oO.0Oo_. = oo0_0OO00O.b("\ud990얔ꂘ좚\udb9c뒞잠袦風힬ﲮ\uddb2膴쒶蚺肼", a_);
			O00O0_oo_.OoO.oO0OO. = true;
			O00O0_oo_.O__o00o0.Ooo. = new Dictionary<string, Bitmap>();
			O00O0_oo_.o_Oo00o.o_O. = Foxtable.My.Resources.a.O0_OO0.o_.().ToBitmap();
			O00O0_oo_.oO_oOoOO0o.O. = false;
			O00O0_oo_.o0__.OO0_0. = oo0_0OO00O.b("삎ﲔﲘꦚ궜꺞銠힤슦첨얪", a_);
			O00O0_oo_.OoOO.o_0O. = oo0_0OO00O.b("삎ﲔﲘꦚ궜꺞銠힤슦첨얪", a_);
			O00O0_oo_.O00._. = oo0_0OO00O.b("\ud98e슐ꆒꖔꚖꪘ\udc9a爵쒠춢", a_);
			O00O0_oo_.O0o.oo_OO0. = oo0_0OO00O.b("ӕ싟", a_);
			O00O0_oo_.o0_0.0. = 9;
			O00O0_oo_.O__o00o0.Ooo. = Color.Transparent;
			O00O0_oo_.o0_0.0. = Color.Transparent;
			O00O0_oo_.O00._. = false;
			O00O0_oo_.OO_0.0o. = new oOO000o_();
			O00O0_oo_.O_Oo_.0Oo. = oo0_0OO00O.b("ﲎﶘ爵쒠킢쪤햦\udda8", a_);
			O00O0_oo_.OooOo0._OooOoo. = oo0_0OO00O.b("쪎ﮖ쪘", a_);
			O00O0_oo_.O0_0.o_0O_Oo0_. = oo0_0OO00O.b("햎횐ꊒ몔쎖햜낞쪢쮤\udda8閬햲횴ﾸ춼ꛀ닂賄黆ﳈꛊ諌", a_);
			O00O0_oo_.O_00__O.0O. = "";
			O00O0_oo_.o0_0.0. = "";
			O__OO0__O.O0O0.o_..AddRange(new string[]
			{
				o0oO0O0_0__.O_Ooo_0.OOooO.(),
				o0oO0O0_0__.o_o_oOo_O_._.(),
				o0oO0O0_0__.O0o.oOooOO___O.(),
				o0oO0O0_0__.oO.00o00O.(),
				o0oO0O0_0__.Oo.oOO_0_O0.(),
				o0oO0O0_0__.O.__o__oOo.(),
				o0oO0O0_0__.O_.0oO0oOOo00.(),
				o0oO0O0_0__.OoOoooO.oooO0o.(),
				o0oO0O0_0__.O_.O_oo.(),
				o0oO0O0_0__.Oo_.O.(),
				o0oO0O0_0__.oO_00_0_0o_.o0.(),
				o0oO0O0_0__.oO_o_0oo_.O.(),
				o0oO0O0_0__.o0oooO.Oo.()
			});
			O__OO0__O.oO0.o0O..AddRange(new string[]
			{
				oo0_0OO00O.b("킎\ud890練ﮜ", a_),
				oo0_0OO00O.b("킎\udd90ﲒﲖﲘﾚ", a_),
				oo0_0OO00O.b("\udc8e쒚캜펠힢瘝첨욪\uddac삮쎰튲잴캶", a_),
				oo0_0OO00O.b("\udc8e쒚\udb9c춠힢삤햦ﾪ좬슮솰\udcb2잴횶쮸슺", a_),
				oo0_0OO00O.b("\udc8e쒚\udb9c춠힢삤햦ﺪ쎬욮산욲킴", a_),
				oo0_0OO00O.b("킎슐ﲒ튘ﺚ", a_),
				oo0_0OO00O.b("ﲎ쪔\udf96ﺚﺞ펠삢춤\udea6좬\ud9ae풰\udfb2", a_)
			});
			O00O0_oo_.Oo.O_. = c.oo0o__o00O._.().FileSystem.GetParentPath(Application.ExecutablePath) + oo0_0OO00O.b("펎\ud890ﺒﲘ솜", a_);
			OO_00oOO.Vars.O0O__.O_oo__.(oo0_0OO00O.b("\udc8e삔ﶘ漢爵톢첤즦\udda8쎬즮\udeb0", a_), typeof(bool), true);
			OO_00oOO.Vars.O0O__.O_oo__.(oo0_0OO00O.b("\udc8e삔ﶘ漢爵쒢스햦첨첪첬\udbae풰", a_), typeof(bool), false);
			OO_00oOO.Vars.O0O__.O_oo__.(oo0_0OO00O.b("\udc8e횔ﲜ좠슢잤쮦첨사쪮ﲰ\udcb2톴튶", a_), typeof(bool), false);
			OooOOo.O0O__O_.oOO_Oo. = o__Oo__OOO0_.oo00__O0_._oO.(SysInfo.ConnectName, oo0_0OO00O.b("", a_), oo0_0OO00O.b("ﮎ璉", a_)).Split(new char[]
			{
				'.'
			});
			OooOOo.O0O__O_.oOO_Oo. = new object[]
			{
				0,
				888,
				Conversions.ToInteger(o__Oo__OOO0_.oo00__O0_._oO.(SysInfo.ConnectType, oo0_0OO00O.b("", a_), oo0_0OO00O.b("ﮎ璉", a_))),
				OooOOo.O.O0O0oo0O.
			};
		}

		// Token: 0x06004EEC RID: 20204 RVA: 0x0020B16C File Offset: 0x0020936C
		internal static string <<EMPTY_NAME>>()
		{
			int a_ = 6;
			return OO_00oOO.ProjectPath + oo0_0OO00O.b("즔爵철", a_) + o0oO0O0_0__.O_00_.0_0o_.();
		}

		// Token: 0x06004EED RID: 20205 RVA: 0x0020B1A1 File Offset: 0x002093A1
		internal static o_000O_O00_ <<EMPTY_NAME>>()
		{
			if (O00O0_oo_.o_.OoO_0O. == null)
			{
				O00O0_oo_.o_.OoO_0O. = new o_000O_O00_();
			}
			else if (O00O0_oo_.o_.OoO_0O..Disposing || O00O0_oo_.o_.OoO_0O..IsDisposed)
			{
				O00O0_oo_.o_.OoO_0O. = new o_000O_O00_();
			}
			return O00O0_oo_.o_.OoO_0O.;
		}

		// Token: 0x06004EEE RID: 20206 RVA: 0x0020B1DD File Offset: 0x002093DD
		internal static void <<EMPTY_NAME>>(o_000O_O00_ A_0)
		{
			O00O0_oo_.o_.OoO_0O. = A_0;
		}

		// Token: 0x06004EEF RID: 20207 RVA: 0x0020B1E5 File Offset: 0x002093E5
		internal static oOOoO0oO__0o <<EMPTY_NAME>>()
		{
			if (O00O0_oo_.oOOOOoo._. == null)
			{
				O00O0_oo_.oOOOOoo._. = new oOOoO0oO__0o();
			}
			else if (O00O0_oo_.oOOOOoo._..Disposing || O00O0_oo_.oOOOOoo._..IsDisposed)
			{
				O00O0_oo_.oOOOOoo._. = new oOOoO0oO__0o();
			}
			return O00O0_oo_.oOOOOoo._.;
		}

		// Token: 0x06004EF0 RID: 20208 RVA: 0x0020B221 File Offset: 0x00209421
		internal static OoOo0 <<EMPTY_NAME>>()
		{
			if (O00O0_oo_.oOOOOoo._. == null)
			{
				O00O0_oo_.oOOOOoo._. = new OoOo0();
			}
			else if (O00O0_oo_.oOOOOoo._..Disposing || O00O0_oo_.oOOOOoo._..IsDisposed)
			{
				O00O0_oo_.oOOOOoo._. = new OoOo0();
			}
			return O00O0_oo_.oOOOOoo._.;
		}

		// Token: 0x06004EF1 RID: 20209 RVA: 0x0020B25D File Offset: 0x0020945D
		internal static void <<EMPTY_NAME>>(OoOo0 A_0)
		{
			O00O0_oo_.oOOOOoo._. = A_0;
		}

		// Token: 0x06004EF2 RID: 20210 RVA: 0x0020B265 File Offset: 0x00209465
		internal static Oo000____ <<EMPTY_NAME>>()
		{
			if (O00O0_oo_.oOOOOoo._. == null)
			{
				O00O0_oo_.oOOOOoo._. = new Oo000____();
			}
			else if (O00O0_oo_.oOOOOoo._..Disposing || O00O0_oo_.oOOOOoo._..IsDisposed)
			{
				O00O0_oo_.oOOOOoo._. = new Oo000____();
			}
			return O00O0_oo_.oOOOOoo._.;
		}

		// Token: 0x06004EF3 RID: 20211 RVA: 0x0020B2A1 File Offset: 0x002094A1
		internal static O_O_ooo <<EMPTY_NAME>>()
		{
			if (O00O0_oo_.o_.OoO_0O. == null)
			{
				O00O0_oo_.o_.OoO_0O. = new O_O_ooo();
			}
			else if (O00O0_oo_.o_.OoO_0O..Disposing || O00O0_oo_.o_.OoO_0O..IsDisposed)
			{
				O00O0_oo_.o_.OoO_0O. = new O_O_ooo();
			}
			return O00O0_oo_.o_.OoO_0O.;
		}

		// Token: 0x06004EF4 RID: 20212 RVA: 0x0020B2DD File Offset: 0x002094DD
		internal static void <<EMPTY_NAME>>(O_O_ooo A_0)
		{
			O00O0_oo_.o_.OoO_0O. = A_0;
		}

		// Token: 0x06004EF5 RID: 20213 RVA: 0x0020B2E5 File Offset: 0x002094E5
		internal static o0_O_O0_0OOo <<EMPTY_NAME>>()
		{
			if (O00O0_oo_.oOOOOoo._. == null)
			{
				O00O0_oo_.oOOOOoo._. = new o0_O_O0_0OOo();
			}
			else if (O00O0_oo_.oOOOOoo._..Disposing || O00O0_oo_.oOOOOoo._..IsDisposed)
			{
				O00O0_oo_.oOOOOoo._. = new o0_O_O0_0OOo();
			}
			return O00O0_oo_.oOOOOoo._.;
		}

		// Token: 0x06004EF6 RID: 20214 RVA: 0x0020B321 File Offset: 0x00209521
		internal static Oo_o0OO_0O_ <<EMPTY_NAME>>()
		{
			if (O00O0_oo_.oOOOOoo._. == null)
			{
				O00O0_oo_.oOOOOoo._. = new Oo_o0OO_0O_();
			}
			else if (O00O0_oo_.oOOOOoo._..Disposing || O00O0_oo_.oOOOOoo._..IsDisposed)
			{
				O00O0_oo_.oOOOOoo._. = new Oo_o0OO_0O_();
			}
			return O00O0_oo_.oOOOOoo._.;
		}

		// Token: 0x06004EF7 RID: 20215 RVA: 0x0020B35D File Offset: 0x0020955D
		internal static void <<EMPTY_NAME>>(Oo_o0OO_0O_ A_0)
		{
			O00O0_oo_.oOOOOoo._. = A_0;
		}

		// Token: 0x06004EF8 RID: 20216 RVA: 0x0020B365 File Offset: 0x00209565
		internal static OoO0o <<EMPTY_NAME>>()
		{
			if (O00O0_oo_.oOOOOoo._. == null)
			{
				O00O0_oo_.oOOOOoo._. = new OoO0o();
			}
			else if (O00O0_oo_.oOOOOoo._..Disposing || O00O0_oo_.oOOOOoo._..IsDisposed)
			{
				O00O0_oo_.oOOOOoo._. = new OoO0o();
			}
			return O00O0_oo_.oOOOOoo._.;
		}

		// Token: 0x06004EF9 RID: 20217 RVA: 0x0020B3A1 File Offset: 0x002095A1
		internal static O_o_ <<EMPTY_NAME>>()
		{
			if (O00O0_oo_.oOOOOoo._. == null)
			{
				O00O0_oo_.oOOOOoo._. = new O_o_();
			}
			else if (O00O0_oo_.oOOOOoo._..Disposing || O00O0_oo_.oOOOOoo._..IsDisposed)
			{
				O00O0_oo_.oOOOOoo._. = new O_o_();
			}
			return O00O0_oo_.oOOOOoo._.;
		}

		// Token: 0x06004EFA RID: 20218 RVA: 0x0020B3DD File Offset: 0x002095DD
		internal static o_o_OOO_ <<EMPTY_NAME>>()
		{
			if (O00O0_oo_.oOOOOoo._. == null)
			{
				O00O0_oo_.oOOOOoo._. = new o_o_OOO_();
			}
			else if (O00O0_oo_.oOOOOoo._..Disposing || O00O0_oo_.oOOOOoo._..IsDisposed)
			{
				O00O0_oo_.oOOOOoo._. = new o_o_OOO_();
			}
			return O00O0_oo_.oOOOOoo._.;
		}

		// Token: 0x06004EFB RID: 20219 RVA: 0x0020B419 File Offset: 0x00209619
		internal static ooo0__ <<EMPTY_NAME>>()
		{
			if (O00O0_oo_.oOOOOoo._. == null)
			{
				O00O0_oo_.oOOOOoo._. = new ooo0__();
			}
			else if (O00O0_oo_.oOOOOoo._..Disposing || O00O0_oo_.oOOOOoo._..IsDisposed)
			{
				O00O0_oo_.oOOOOoo._. = new ooo0__();
			}
			return O00O0_oo_.oOOOOoo._.;
		}

		// Token: 0x06004EFC RID: 20220 RVA: 0x0020B455 File Offset: 0x00209655
		internal static OleDbConnection <<EMPTY_NAME>>()
		{
			return O00O0_oo_.oOOOOoo._.;
		}

		// Token: 0x06004EFD RID: 20221 RVA: 0x0020B45C File Offset: 0x0020965C
		internal static void <<EMPTY_NAME>>(OleDbConnection A_0)
		{
			O00O0_oo_.oOOOOoo._. = A_0;
		}

		// Token: 0x06004EFE RID: 20222 RVA: 0x0020B464 File Offset: 0x00209664
		internal static DataSet <<EMPTY_NAME>>()
		{
			return O00O0_oo_.O0_.O_00.;
		}

		// Token: 0x06004EFF RID: 20223 RVA: 0x0020B46B File Offset: 0x0020966B
		internal static void <<EMPTY_NAME>>(DataSet A_0)
		{
			O00O0_oo_.O0_.O_00. = A_0;
		}

		// Token: 0x06004F00 RID: 20224 RVA: 0x0020B473 File Offset: 0x00209673
		internal static DataSet <<EMPTY_NAME>>()
		{
			return O00O0_oo_.O___.O_0OoO.;
		}

		// Token: 0x06004F01 RID: 20225 RVA: 0x0020B47A File Offset: 0x0020967A
		internal static void <<EMPTY_NAME>>(DataSet A_0)
		{
			O00O0_oo_.O___.O_0OoO. = A_0;
		}

		// Token: 0x06004F02 RID: 20226 RVA: 0x0020B482 File Offset: 0x00209682
		internal static Dictionary<string, OOOoO__0_o0> <<EMPTY_NAME>>()
		{
			return O00O0_oo_.O__o00o0.Ooo.;
		}

		// Token: 0x06004F03 RID: 20227 RVA: 0x0020B489 File Offset: 0x00209689
		internal static void <<EMPTY_NAME>>(Dictionary<string, OOOoO__0_o0> A_0)
		{
			O00O0_oo_.O__o00o0.Ooo. = A_0;
		}

		// Token: 0x06004F04 RID: 20228 RVA: 0x0020B491 File Offset: 0x00209691
		internal static List<OOOoO__0_o0> <<EMPTY_NAME>>()
		{
			return O00O0_oo_.O0_.O_00.;
		}

		// Token: 0x06004F05 RID: 20229 RVA: 0x0020B498 File Offset: 0x00209698
		internal static void <<EMPTY_NAME>>(List<OOOoO__0_o0> A_0)
		{
			O00O0_oo_.O0_.O_00. = A_0;
		}

		// Token: 0x06004F06 RID: 20230 RVA: 0x0020B4A0 File Offset: 0x002096A0
		internal static Dictionary<string, OleDbConnection> <<EMPTY_NAME>>()
		{
			return O00O0_oo_.o_.OoO_0O.;
		}

		// Token: 0x06004F07 RID: 20231 RVA: 0x0020B4A7 File Offset: 0x002096A7
		internal static void <<EMPTY_NAME>>(Dictionary<string, OleDbConnection> A_0)
		{
			O00O0_oo_.o_.OoO_0O. = A_0;
		}

		// Token: 0x06004F08 RID: 20232 RVA: 0x0020B4AF File Offset: 0x002096AF
		internal static Dictionary<string, OoOO00> <<EMPTY_NAME>>()
		{
			return O00O0_oo_.o_.OoO_0O.;
		}

		// Token: 0x06004F09 RID: 20233 RVA: 0x0020B4B6 File Offset: 0x002096B6
		internal static void <<EMPTY_NAME>>(Dictionary<string, OoOO00> A_0)
		{
			O00O0_oo_.o_.OoO_0O. = A_0;
		}

		// Token: 0x06004F0A RID: 20234 RVA: 0x0020B4BE File Offset: 0x002096BE
		internal static Dictionary<string, OO00OOO> <<EMPTY_NAME>>()
		{
			return O00O0_oo_.O__o00o0.Ooo.;
		}

		// Token: 0x06004F0B RID: 20235 RVA: 0x0020B4C5 File Offset: 0x002096C5
		internal static void <<EMPTY_NAME>>(Dictionary<string, OO00OOO> A_0)
		{
			O00O0_oo_.O__o00o0.Ooo. = A_0;
		}

		// Token: 0x06004F0C RID: 20236 RVA: 0x0020B4CD File Offset: 0x002096CD
		internal static string <<EMPTY_NAME>>()
		{
			return O00O0_oo_.oO_0_O.0OoOo.(O00O0_oo_.O_._0o_Oo0.());
		}

		// Token: 0x06004F0D RID: 20237 RVA: 0x0020B4DC File Offset: 0x002096DC
		internal static string <<EMPTY_NAME>>(DataSet A_0)
		{
			int a_ = 10;
			DataRow dataRow = A_0.Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Rows.Find(new object[]
			{
				oo0_0OO00O.b("즘쒠삢톤춨캪쎬\udbae\ud8b0햲체", a_),
				oooOo.o__OO_oOO.o0_0.
			});
			string result;
			if (dataRow != null)
			{
				result = Conversions.ToString(dataRow[oo0_0OO00O.b("\uda98咽좠쒢", a_)]);
			}
			else
			{
				result = o0oO0O0_0__.O_Ooo_0.OOooO.();
			}
			return result;
		}

		// Token: 0x06004F0E RID: 20238 RVA: 0x0020B553 File Offset: 0x00209753
		internal static Dictionary<string, O0_OOOO> <<EMPTY_NAME>>()
		{
			return O00O0_oo_.O0_.O_00.;
		}

		// Token: 0x06004F0F RID: 20239 RVA: 0x0020B55C File Offset: 0x0020975C
		internal static ImageList <<EMPTY_NAME>>()
		{
			int a_ = 0;
			if (O00O0_oo_.o_.OoO_0O. == null)
			{
				O00O0_oo_.o_.OoO_0O. = new ImageList();
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("쎎ﮖ", a_), OO_00oOO.GetImage(oo0_0OO00O.b("쎎ﮖ래ﺜ", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("첎ﺐﾒ杖햘漢ﾜ爵춠", a_), OO_00oOO.GetImage(oo0_0OO00O.b("첎ﺐﾒ杖햘漢ﾜ爵춠趢첤쒦욨", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("춎", a_), OO_00oOO.GetImage(oo0_0OO00O.b("춎떚ﲞ캠", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("\udb8e햖", a_), OO_00oOO.GetImage(oo0_0OO00O.b("\udb8e햖뎜슠첢", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("\udb8eﺒ쒖漢\udd9e캠\udba2", a_), OO_00oOO.GetImage(oo0_0OO00O.b("\udb8eﺒ쒖漢\udd9e캠\udba2认캦쪨쒪", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("첎戀ﲖ\udb98", a_), OO_00oOO.GetImage(oo0_0OO00O.b("첎戀ﲖ\udb98놞좠삢쪤", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("\udd8eﲔ\udb98캠춢", a_), OO_00oOO.GetImage(oo0_0OO00O.b("\udd8eﲔ\udb98캠춢认캦쪨쒪", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("첎ﺐﺒ\udb98", a_), OO_00oOO.GetImage(oo0_0OO00O.b("첎ﺐﺒ\udb98놞좠삢쪤", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("첎戀ﲖﲘﾚ\ude9c철솢쪤욨펪", a_), OO_00oOO.GetImage(oo0_0OO00O.b("첎戀ﲖﲘﾚ\ude9c철솢쪤욨펪莬욮튰\udcb2", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("쮎ﲒ펖\udd9e캠\udba2", a_), OO_00oOO.GetImage(oo0_0OO00O.b("쮎ﲒ펖\udd9e캠\udba2认캦쪨쒪", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("쎎햖", a_), OO_00oOO.GetImage(oo0_0OO00O.b("쎎햖뎜슠첢", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("좎ﲒ\udb98", a_), OO_00oOO.GetImage(oo0_0OO00O.b("좎ﲒ\udb98놞좠삢쪤", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("\udf8eﶒﮖ", a_), OO_00oOO.GetImage(oo0_0OO00O.b("\udf8eﶒﮖ래ﺜ", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("\udb8e횔춠", a_), OO_00oOO.GetImage(oo0_0OO00O.b("\udb8e횔춠趢첤쒦욨", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("욎ﲐ", a_), OO_00oOO.GetImage(oo0_0OO00O.b("욎ﲐ래ﺜ", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("\udb8e솖ﺚ", a_), OO_00oOO.GetImage(oo0_0OO00O.b("\udb8e솖ﺚ놞좠삢쪤", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("\udb8eﺐﲔ\udb98漢", a_), OO_00oOO.GetImage(oo0_0OO00O.b("\udb8eﺐﲔ\udb98漢놞좠삢쪤", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("솎힔", a_), OO_00oOO.GetImage(oo0_0OO00O.b("솎힔떚ﲞ캠", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("첎戀", a_), OO_00oOO.GetImage(oo0_0OO00O.b("첎戀래ﺜ", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("쮎쎖\udc9e캠캢잤좦쒪햬", a_), OO_00oOO.GetImage(oo0_0OO00O.b("쮎쎖\udc9e캠캢잤좦쒪햬膮\ud8b0킲\udab4", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("쮎쎖쾞좠삢캤슦\udba8", a_), OO_00oOO.GetImage(oo0_0OO00O.b("쮎쎖쾞좠삢캤슦\udba8薪쒬첮\udeb0", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("솎ﺒ\ude9c철솢쪤욨펪", a_), OO_00oOO.GetImage(oo0_0OO00O.b("솎ﺒ\ude9c철솢쪤욨펪莬욮튰\udcb2", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("\udf8eﲒﲘ\udd9e삠톢", a_), OO_00oOO.GetImage(oo0_0OO00O.b("\udf8eﲒﲘ\udd9e삠톢认캦쪨쒪", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("춎횔ﶘﺚ", a_), OO_00oOO.GetImage(oo0_0OO00O.b("춎횔ﶘﺚ뎜슠첢", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("첎戀ﲖﲘﾚ톜튠힢좦톨", a_), OO_00oOO.GetImage(oo0_0OO00O.b("첎戀ﲖﲘﾚ톜튠힢좦톨薪쒬첮\udeb0", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("\udb8eﲖ\udb98漢", a_), OO_00oOO.GetImage(oo0_0OO00O.b("\udb8eﲖ\udb98漢놞좠삢쪤", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("\udc8eﾒﲔ\uda98삠쪢쮤슦\udba8", a_), OO_00oOO.GetImage(oo0_0OO00O.b("\udc8eﾒﲔ\uda98삠쪢쮤슦\udba8薪쒬첮\udeb0", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("\udb8e", a_), OO_00oOO.GetImage(oo0_0OO00O.b("ﮎ릖", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("쮎\udb96", a_), OO_00oOO.GetImage(oo0_0OO00O.b("쮎\udb96놞좠삢쪤", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("\udb8e", a_), OO_00oOO.GetImage(oo0_0OO00O.b("\udb8e릖", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("\udf8eﺚ쮜쒠풢삤햦", a_), OO_00oOO.GetImage(oo0_0OO00O.b("\udf8eﺚ쮜쒠풢삤햦螨슪캬삮", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("즎ﾒ\uda96ﲜ쒠톢", a_), OO_00oOO.GetImage(oo0_0OO00O.b("즎ﾒ\uda96ﲜ쒠톢认캦쪨쒪", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("\ud88e힔爵펠", a_), OO_00oOO.GetImage(oo0_0OO00O.b("\ud88e힔爵펠趢첤쒦욨", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("\ud88e쎔ﺖﲘ", a_), OO_00oOO.GetImage(oo0_0OO00O.b("\ud88e힔爵펠趢첤쒦욨", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("\udf8e朗ﮔﲘ", a_), OO_00oOO.GetImage(oo0_0OO00O.b("\udf8e朗ﮔﲘ뎜슠첢", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("춎횔ﶘﺚ", a_), OO_00oOO.GetImage(oo0_0OO00O.b("춎횔ﶘﺚ뎜슠첢", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("첎ﾒ練ﶘ漢", a_), OO_00oOO.GetImage(oo0_0OO00O.b("첎ﾒ練ﶘ漢놞좠삢쪤", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("좎", a_), OO_00oOO.GetImage(oo0_0OO00O.b("좎래ﺜ", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("좎ﶒ쾘", a_), OO_00oOO.GetImage(oo0_0OO00O.b("좎ﶒ쾘辠쪢욤좦", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("\udf8e햐햒쎔ﺖﲘ", a_), OO_00oOO.GetImage(oo0_0OO00O.b("\udf8e햐햒쎔ﺖﲘ辠쪢욤좦", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("슎", a_), OO_00oOO.GetImage(oo0_0OO00O.b("뮔ﺖ滛", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("\ud98e", a_), OO_00oOO.GetImage(oo0_0OO00O.b("\ud98e뮔ﺖ滛", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("年", a_), OO_00oOO.GetImage(oo0_0OO00O.b("年붒ﲔ", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("첎ﺐﺒﾚ캜ﺞ힠욢", a_), OO_00oOO.GetImage(oo0_0OO00O.b("\udc8e릖", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("첎ﺐﺒﾚ\ud99c爵춠욢톤슦", a_), OO_00oOO.GetImage(oo0_0OO00O.b("쮎ﾒﲘ떚ﲞ캠", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("첎ﺐﺒﾚ좜얠첢", a_), OO_00oOO.GetImage(oo0_0OO00O.b("\uda8eﾐ杖릖", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("첎ﺐﺒﾚ\udc9c좠쒢쮤첨춪\ud9ac", a_), OO_00oOO.GetImage(oo0_0OO00O.b("캎﶐朗練춘톜爵잠힢认캦쪨쒪", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("첎ﺐﺒﾚ\udc9c좠쒢쮤삨첪얬\udbae", a_), OO_00oOO.GetImage(oo0_0OO00O.b("캎﶐朗練춘쾜욠쮢톤覦삨좪슬", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("첎ﺐﺒﾚ\udc9c좠쒢쮤욨\udbaa", a_), OO_00oOO.GetImage(oo0_0OO00O.b("캎﶐朗練춘즜토趢첤쒦욨", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("첎ﺐﺒﾚ\udc9c좠쒢쮤욨\udfaa\ud9ac삮\udcb0", a_), OO_00oOO.GetImage(oo0_0OO00O.b("캎﶐朗練춘\udf9c햠힢쪤쪦螨슪캬삮", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("첎ﺐﺒﾚ캜ﺞ철욢캦춨\udfaa얬", a_), OO_00oOO.GetImage(oo0_0OO00O.b("\udc8eﺒ삖ﾚ辠쪢욤좦", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("첎ﺐﺒﾚ캜ﺞ철욢슦삨첪얬\udbae", a_), OO_00oOO.GetImage(oo0_0OO00O.b("\udc8eﺒ\udf96ﲘ煮햠趢첤쒦욨", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("첎ﺐﺒﾚ캜ﺞ철욢캦펨캪", a_), OO_00oOO.GetImage(oo0_0OO00O.b("\udc8eﺒ쒖놞좠삢쪤", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("첎ﺐﺒﾚ캜ﺞ철욢좦\udba8슪힬삮\udfb0잲풴\udbb6쮺\udcbc\udcbe꓀", a_), OO_00oOO.GetImage(oo0_0OO00O.b("\udc8eﺒ\udf96캠춢톤욦얨\uddac캮튰횲鮴\udeb6\udab8풺", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("첎ﺐﺒﾚ캜ﺞ철욢슦\udba8\udfaa쒬첮킰\udfb2잶\ud8b8\ud8ba\ud8bc", a_), OO_00oOO.GetImage(oo0_0OO00O.b("\udc8eﺒ솖ﲘ슠슢즤\ud9a8쪪캬쪮龰\udab2횴\ud8b6", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("첎ﺐﺒﾚ캜爵햠쒤얦얪즬쪮즰", a_), OO_00oOO.GetImage(oo0_0OO00O.b("\udb8e\udc94練ﶘﺚ놞좠삢쪤", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("첎ﺐﺒﾚ\ud99c풠솢즤슦", a_), OO_00oOO.GetImage(oo0_0OO00O.b("쮎ﺐﮖﲘ떚ﲞ캠", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("첎ﺐﾒ殺", a_), OO_00oOO.GetImage(oo0_0OO00O.b("첎ﺐﾒ殺떚ﲞ캠", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("\udb8e璉", a_), OO_00oOO.GetImage(oo0_0OO00O.b("\udb8e璉래ﺜ", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("\udd8e杖ﶘ\udc9a얠", a_), OO_00oOO.GetImage(oo0_0OO00O.b("\udd8e杖ﶘ첚얠첢튤覦삨좪슬", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("\udb8eﺐﲒ璉", a_), OO_00oOO.GetImage(oo0_0OO00O.b("\udb8eﺐﲒ璉햖뎜슠첢", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("\udf8eﲒ", a_), OO_00oOO.GetImage(oo0_0OO00O.b("\udf8eﲒ놞좠삢쪤", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("첎ﺐ", a_), OO_00oOO.GetImage(oo0_0OO00O.b("쪎ﮔ래ﺜ", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("즎璉", a_), OO_00oOO.GetImage(oo0_0OO00O.b("즎璉래ﺜ", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("쎎ﶒ", a_), OO_00oOO.GetImage(oo0_0OO00O.b("쎎ﶒꚖ꾘떚ﲞ캠", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("쎎솖ﺚ", a_), OO_00oOO.GetImage(oo0_0OO00O.b("쎎솖ﺚ놞좠삢쪤", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("즎ﺐﶒ잖爵펠", a_), OO_00oOO.GetImage(oo0_0OO00O.b("즎ﺐﶒ잖爵펠趢첤쒦욨", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("첎ﺐﾒ杖즘ﺜ쒠톢", a_), OO_00oOO.GetImage(oo0_0OO00O.b("첎ﺐﾒ杖즘ﺜ쒠톢认캦쪨쒪", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("\udc8e\ud99aﲜ", a_), OO_00oOO.GetImage(oo0_0OO00O.b("\udc8e\ud99aﲜ辠쪢욤좦", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("\udb8eﺐﲒ璉햖", a_), OO_00oOO.GetImage(oo0_0OO00O.b("\udb8eﺐﲒ璉햖뎜슠첢", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("슎朗ﮔ\uda96ﲘ", a_), OO_00oOO.GetImage(oo0_0OO00O.b("슎朗ﮔ\uda96ﲘ놞좠삢쪤", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("슎ﶒ\ude96ﺚ", a_), OO_00oOO.GetImage(oo0_0OO00O.b("슎ﶒ\ude96ﺚ놞좠삢쪤", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("\udc8eﾒﲔ\udb98캠춢", a_), OO_00oOO.GetImage(oo0_0OO00O.b("\udc8eﾒﲔ\udb98캠춢认캦쪨쒪", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("첎ﺐﶒ킜爵쾠횢", a_), OO_00oOO.GetImage(oo0_0OO00O.b("첎ﺐﶒ킜爵쾠횢认캦쪨쒪", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("\udc8e", a_), OO_00oOO.GetImage(oo0_0OO00O.b("\udc8e辠쪢욤좦", a_)));
			}
			return O00O0_oo_.o_.OoO_0O.;
		}

		// Token: 0x06004F10 RID: 20240 RVA: 0x0020C39C File Offset: 0x0020A59C
		internal static string <<EMPTY_NAME>>()
		{
			int a_ = 16;
			return oo0_0OO00O.b("횞철슢스슦覨쒬쎮풰삲즴鶶鞸튺\udebc킾變ꗆ꓈믊￐듒볔뇖뗞釠蓢\udee4췦쟨鯪菬裮쫰\ud9f2\udbf4菶郸鷺웼裾氀攂礄丆䨈䐊䌌猎㬐㴒簔琖瘘朚弜刞焠弢༤द䬨䘪崬匮瘰稲猴䬶ጸᔺ娼嘾❀㽂ངᝆైొㅌ敎罐㥒╔ざ╘୚፜ᡞᵠ䥢䭤ᝦݨ౪ᅬ㭮㡰㕲㍴୶卸啺ॼᙾﾂ튄쪆쾈ꞌꆎﺒ", a_);
		}

		// Token: 0x06004F11 RID: 20241 RVA: 0x0020C3C0 File Offset: 0x0020A5C0
		internal static ImageFormat <<EMPTY_NAME>>(string A_0)
		{
			int a_ = 10;
			string left = Path.GetExtension(A_0).Trim(new char[]
			{
				'.'
			});
			ImageFormat result;
			if (Operators.CompareString(left, oo0_0OO00O.b("ﮘ", a_), true) == 0)
			{
				result = ImageFormat.Bmp;
			}
			else if (Operators.CompareString(left, oo0_0OO00O.b("ﲘﮜ", a_), true) == 0)
			{
				result = ImageFormat.Emf;
			}
			else if (Operators.CompareString(left, oo0_0OO00O.b("ﺘﮜ", a_), true) == 0)
			{
				result = ImageFormat.Gif;
			}
			else if (Operators.CompareString(left, oo0_0OO00O.b("煮", a_), true) == 0)
			{
				result = ImageFormat.Jpeg;
			}
			else if (Operators.CompareString(left, oo0_0OO00O.b("煮", a_), true) == 0)
			{
				result = ImageFormat.Png;
			}
			else if (Operators.CompareString(left, oo0_0OO00O.b("ﮜ", a_), true) == 0)
			{
				result = ImageFormat.Tiff;
			}
			else if (Operators.CompareString(left, oo0_0OO00O.b("ﮜ", a_), true) == 0)
			{
				result = ImageFormat.Wmf;
			}
			else
			{
				result = ImageFormat.Bmp;
			}
			return result;
		}

		// Token: 0x06004F12 RID: 20242 RVA: 0x0020C4D8 File Offset: 0x0020A6D8
		internal static bool <<EMPTY_NAME>>(string A_0, ref double A_1)
		{
			int a_ = 7;
			long num = 1L;
			if (A_0.StartsWith(oo0_0OO00O.b("뮕", a_)))
			{
				A_0 = A_0.Substring(1);
				num = -1L;
			}
			A_0 = A_0.Replace(oo0_0OO00O.b("豪", a_), oo0_0OO00O.b("겕", a_));
			long num2;
			if (A_0.IndexOf(oo0_0OO00O.b("뚕", a_)) > 0)
			{
				if (!long.TryParse(A_0.Substring(A_0.IndexOf(oo0_0OO00O.b("뚕", a_)) + 1), out num2))
				{
					return false;
				}
				A_0 = A_0.Substring(0, A_0.IndexOf(oo0_0OO00O.b("뚕", a_)));
			}
			string[] array = A_0.Split(new char[]
			{
				':'
			});
			bool result;
			if (array.Length > 3)
			{
				result = false;
			}
			else
			{
				int num3 = array.Length - 1;
				long num4;
				long num5;
				long num6;
				for (int i = 0; i <= num3; i++)
				{
					if (i == 0)
					{
						if (!long.TryParse(array[i], out num4))
						{
							return false;
						}
					}
					else if (i == 1)
					{
						if (!long.TryParse(array[i], out num5))
						{
							return false;
						}
					}
					else if (i == 2 && !long.TryParse(array[i], out num6))
					{
						return false;
					}
				}
				A_1 = (double)(num4 * 3600L + num5 * 60L + num6) + (double)num2 / 1000.0;
				A_1 *= (double)num;
				result = true;
			}
			return result;
		}

		// Token: 0x06004F13 RID: 20243 RVA: 0x0020C644 File Offset: 0x0020A844
		internal static bool <<EMPTY_NAME>>(double A_0, ref string A_1)
		{
			int a_ = 6;
			string str = "";
			if (A_0 < 0.0)
			{
				str = oo0_0OO00O.b("뢔", a_);
			}
			A_0 = Math.Abs(A_0);
			TimeSpan timeSpan = TimeSpan.FromSeconds(A_0);
			int num = timeSpan.Days * 24 + timeSpan.Hours;
			A_1 = Microsoft.VisualBasic.Strings.Format(num, oo0_0OO00O.b("ꖔꞖ", a_));
			if (timeSpan.Minutes > 0 || timeSpan.Seconds > 0 || timeSpan.Milliseconds > 0)
			{
				A_1 = A_1 + oo0_0OO00O.b("꾔", a_) + Microsoft.VisualBasic.Strings.Format(timeSpan.Minutes, oo0_0OO00O.b("ꖔꞖ", a_));
			}
			if (timeSpan.Seconds > 0 || timeSpan.Milliseconds > 0)
			{
				A_1 = A_1 + oo0_0OO00O.b("꾔", a_) + Microsoft.VisualBasic.Strings.Format(timeSpan.Seconds, oo0_0OO00O.b("ꖔꞖ", a_));
			}
			if (timeSpan.Milliseconds > 0)
			{
				A_1 = A_1 + oo0_0OO00O.b("떔", a_) + Microsoft.VisualBasic.Strings.Format(timeSpan.Milliseconds, oo0_0OO00O.b("ꖔꞖꦘ", a_));
			}
			A_1 = str + A_1;
			return true;
		}

		// Token: 0x06004F14 RID: 20244 RVA: 0x0020C7A1 File Offset: 0x0020A9A1
		internal static bool <<EMPTY_NAME>>()
		{
			return false;
		}

		// Token: 0x06004F15 RID: 20245 RVA: 0x0020C7A4 File Offset: 0x0020A9A4
		internal static void <<EMPTY_NAME>>(bool A_0)
		{
			OO_00oOO.O__O0O__.O_o0. = A_0;
		}

		// Token: 0x06004F16 RID: 20246 RVA: 0x0020C7AC File Offset: 0x0020A9AC
		internal static Image <<EMPTY_NAME>>()
		{
			int a_ = 17;
			if (O00O0_oo_.a == null && OO_00oOO.FileSys.FileExists(O00O0_oo_.Ooo_Oo.O0ooO.() + oo0_0OO00O.b("첟춡얣슥솧쒩쮫肭힯\udbb1튳", a_)))
			{
				O00O0_oo_.a = OO_00oOO.GetImage(O00O0_oo_.Ooo_Oo.O0ooO.() + oo0_0OO00O.b("첟춡얣슥솧쒩쮫肭힯\udbb1튳", a_));
			}
			return O00O0_oo_.a;
		}

		// Token: 0x06004F17 RID: 20247 RVA: 0x0020C814 File Offset: 0x0020AA14
		internal static string <<EMPTY_NAME>>(string A_0)
		{
			int a_ = 0;
			string result;
			if (Operators.CompareString(A_0, "", true) == 0)
			{
				result = null;
			}
			else
			{
				A_0 = A_0.ToLower();
				if (Operators.CompareString(c.oo0o__o00O._.().FileSystem.GetParentPath(A_0), "", true) == 0)
				{
					if (OO_00oOO.FileSys.FileExists(O00O0_oo_.Oo.O_. + A_0))
					{
						A_0 = O00O0_oo_.Oo.O_. + A_0;
					}
					else
					{
						A_0 = O0_0_O__.oo_0._0.(A_0);
					}
				}
				if (!File.Exists(A_0))
				{
					A_0 = c.oo0o__o00O._.().FileSystem.GetParentPath(Application.ExecutablePath) + oo0_0OO00O.b("펎ﺒﲘ솜", a_) + c.oo0o__o00O._.().FileSystem.GetName(A_0);
					if (!File.Exists(A_0))
					{
						return null;
					}
				}
				result = A_0;
			}
			return result;
		}

		// Token: 0x06004F18 RID: 20248 RVA: 0x0020C8E4 File Offset: 0x0020AAE4
		internal static string <<EMPTY_NAME>>(TimeSpan A_0)
		{
			int a_ = 16;
			string text = "";
			if (A_0.Hours > 0)
			{
				text = Conversions.ToString(A_0.Hours) + oo0_0OO00O.b("槻", a_);
			}
			if (A_0.Minutes > 0)
			{
				text = text + Conversions.ToString(A_0.Minutes) + oo0_0OO00O.b("駌", a_);
			}
			if (A_0.Seconds > 0 || A_0.Milliseconds > 0)
			{
				double num;
				if (A_0.Seconds > 0)
				{
					num = (double)A_0.Seconds;
				}
				if (A_0.Milliseconds > 0)
				{
					num += Math.Round((double)A_0.Milliseconds / 1000.0, 3);
				}
				text = text + Conversions.ToString(num) + oo0_0OO00O.b("䷧", a_);
			}
			return text;
		}

		// Token: 0x06004F19 RID: 20249 RVA: 0x0020C9C0 File Offset: 0x0020ABC0
		internal static void <<EMPTY_NAME>>(ref string A_0, ref string A_1)
		{
			int a_ = 18;
			int num;
			int num2;
			if (O00O0_oo_.O.OoOOO0_O_o.() && O00O0_oo_.GetID(ref num, ref num2, O00O0_oo_.O00oO_.0.) == 0)
			{
				num = Math.Abs(num);
				num2 = Math.Abs(num2);
			}
			else
			{
				num = Math.Abs(o00O_O.O_o_O0000.O0_o.());
				num2 = Math.Abs(o00O_O.O_o_O0000.O0_o.());
			}
			num = num % 99999999 + 1;
			num2 = num2 % 99999999 + 1;
			A_0 = Microsoft.VisualBasic.Strings.Format(num, oo0_0OO00O.b("醠鎢閤鞦馨鮪鶬龮", a_));
			A_1 = Microsoft.VisualBasic.Strings.Format(num2, oo0_0OO00O.b("醠鎢閤鞦馨鮪鶬龮", a_));
		}

		// Token: 0x06004F1A RID: 20250 RVA: 0x0020CA60 File Offset: 0x0020AC60
		internal static string <<EMPTY_NAME>>(short A_0, short A_1, bool A_2)
		{
			int a_ = 11;
			string result;
			if (!O00O0_oo_.O.OoOOO0_O_o.())
			{
				result = "";
			}
			else
			{
				byte[] array = new byte[(int)(A_1 - 1 + 1)];
				if (O00O0_oo_.YRead(ref array[0], A_0, A_1, oo0_0OO00O.b("꾙ꦛꞝ馟", a_), oo0_0OO00O.b("\udc99\ud99b\uda9d钡鲣閥鮧", a_), O00O0_oo_.O00oO_.0.) == 0)
				{
					if (A_2)
					{
						result = Encoding.Unicode.GetString(array);
					}
					else
					{
						result = Encoding.ASCII.GetString(array);
					}
				}
				else
				{
					result = "";
				}
			}
			return result;
		}

		// Token: 0x06004F1B RID: 20251 RVA: 0x0020CAE8 File Offset: 0x0020ACE8
		internal static string <<EMPTY_NAME>>(string A_0)
		{
			if (!O00O0_oo_.O.OoOOO0_O_o.())
			{
			}
			int num = Encoding.ASCII.GetBytes(A_0).Length;
			if (num < 8)
			{
				num = 8;
			}
			StringBuilder stringBuilder = new StringBuilder("", num * 4);
			string result;
			if (O00O0_oo_.EncString(A_0, stringBuilder, O00O0_oo_.O00oO_.0.) == 0)
			{
				result = stringBuilder.ToString();
			}
			else
			{
				result = A_0;
			}
			return result;
		}

		// Token: 0x06004F1C RID: 20252 RVA: 0x0020CB3C File Offset: 0x0020AD3C
		internal static bool <<EMPTY_NAME>>()
		{
			StringBuilder stringBuilder = new StringBuilder("", 260);
			bool result;
			if (O00O0_oo_.FindPort_2(0, 200, 1016130710, stringBuilder) == 0)
			{
				O00O0_oo_.O00oO_.0. = stringBuilder.ToString();
				result = true;
			}
			else
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06004F1D RID: 20253 RVA: 0x0020CB80 File Offset: 0x0020AD80
		internal static bool <<EMPTY_NAME>>(Assembly A_0, string A_1, object[] A_2, bool A_3 = false, string A_4 = "", bool A_5 = false)
		{
			int a_ = 14;
			bool result;
			if (!OO_00oOO.SystemReady && !A_3)
			{
				result = true;
			}
			else if (A_0 == null)
			{
				result = true;
			}
			else
			{
				string text = A_1;
				if (A_0 == O00O0_oo_.OO_0.0o. || A_0 == O00O0_oo_.ooOo.O. || A_5)
				{
					text = OooOOo.o_o_.O_.(text);
				}
				if (O00O0_oo_.OoO.oO0OO. && A_0.FullName.IndexOf(oo0_0OO00O.b("뎜\ud99e캠톢좤覦", a_), StringComparison.CurrentCultureIgnoreCase) > 0)
				{
					text = OooOOo.o_o_.O_.(text);
				}
				MethodInfo method = A_0.GetType(oo0_0OO00O.b("좜쒠톢좦춨캪", a_)).GetMethod(text);
				if (Operators.CompareString(A_1, oo0_0OO00O.b("캜튠힢삤쪦쾪솬쪮", a_), true) == 0 && o00O_O.O_o_O0000.O0_o.(1, 99) == o00O_O.O_o_O0000.O0_o.(1, 99) && OO_00oOO.SystemReady && !O__OO0__O.a())
				{
					O00O0_oo_.OoO.oO0OO. = false;
					O00O0_oo_.OO_0.0o. = null;
				}
				if (Operators.CompareString(A_1, O00O0_oo_.OOO0o0_.oOOoo.(), true) == 0 && !O00O0_oo_.O00o_o_0.0o0o0.)
				{
					O00O0_oo_.O00o_o_0.0o0o0. = o_0_oOO__.o0.0oO0.();
					if (!O00O0_oo_.O00o_o_0.0o0o0.)
					{
						O00O0_oo_.O___.O_0OoO. = null;
						return false;
					}
				}
				try
				{
					if (method != null)
					{
						method.Invoke(null, A_2);
					}
				}
				catch (Exception ex)
				{
					if (A_1.IndexOf(oo0_0OO00O.b("슜", a_)) > 0)
					{
						A_1 = A_1.Substring(0, A_1.IndexOf(oo0_0OO00O.b("슜", a_)));
					}
					if (Operators.CompareString(A_4, "", true) > 0)
					{
						A_1 = A_4 + oo0_0OO00O.b("놜", a_) + A_1;
					}
					if (ex.InnerException != null)
					{
						O0_0_O__.o0OOo__._o.(ex.InnerException, A_1);
					}
					else
					{
						O0_0_O__.o0OOo__._o.(ex.InnerException, A_1);
					}
					return false;
				}
				result = true;
			}
			return result;
		}

		// Token: 0x06004F1E RID: 20254 RVA: 0x0020CD40 File Offset: 0x0020AF40
		internal static bool a()
		{
			int a_ = 7;
			int num;
			bool result;
			int num5;
			object obj;
			try
			{
				IL_09:
				ProjectData.ClearProjectError();
				num = 1;
				IL_10:
				int num2 = 2;
				DataRow dataRow = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O.__o__oOo.()].Rows.Find(new object[]
				{
					oo0_0OO00O.b("뺕좗얟송킣첧쾩슫\udaad\ud9af풱춳龵", a_),
					oo0_0OO00O.b("뺕좗얟송킣첧쾩슫\udaad\ud9af풱춳龵", a_)
				});
				IL_5A:
				num2 = 3;
				if (!SystemInformation.TerminalServerSession)
				{
					goto IL_6C;
				}
				IL_63:
				num2 = 4;
				result = true;
				goto IL_19B;
				IL_6C:
				num2 = 5;
				if (dataRow == null || dataRow.IsNull(oo0_0OO00O.b("햕瀞잟", a_)))
				{
					goto IL_196;
				}
				IL_8F:
				num2 = 6;
				string text = o__Oo__OOO0_.oo00__O0_._oO.(dataRow[oo0_0OO00O.b("햕瀞잟", a_)].ToString(), O_0_O_00_.oO0o._oo0oO.(O00O0_oo_.O.oO__o.()), o__Oo__OOO0_.MD5Encrypt(O00O0_oo_.O.oO__o.()));
				IL_C6:
				num2 = 7;
				string[] array = text.Split(new char[]
				{
					'|'
				});
				IL_DC:
				num2 = 8;
				string a_2 = array[0];
				IL_E4:
				num2 = 9;
				string str = array[1].Substring(0, 32);
				IL_F5:
				num2 = 10;
				string right = array[1].Substring(32, 4);
				IL_106:
				num2 = 11;
				string text2 = Ooo_.O._00o.(O00O0_oo_.OooOo0._OooOoo., a_2);
				IL_117:
				num2 = 12;
				text2 = o__Oo__OOO0_.o__0__.o0o0O_.(text2, Microsoft.VisualBasic.Strings.Left(str, 4), Microsoft.VisualBasic.Strings.Right(str, 4));
				IL_133:
				num2 = 13;
				text2 = Microsoft.VisualBasic.Strings.Left(text2, 4);
				IL_140:
				num2 = 14;
				string text3 = "";
				IL_14A:
				num2 = 15;
				int num3 = 0;
				do
				{
					IL_150:
					num2 = 16;
					text3 += Conversions.ToString(Microsoft.VisualBasic.Strings.Asc(text2[num3]) % 10);
					IL_172:
					num2 = 17;
					num3++;
				}
				while (num3 <= 3);
				IL_180:
				num2 = 18;
				if (Operators.CompareString(text3, right, true) != 0)
				{
					goto IL_196;
				}
				IL_18F:
				num2 = 19;
				result = true;
				goto IL_19B;
				IL_196:
				num2 = 20;
				result = false;
				IL_19B:
				goto IL_241;
				IL_1A0:
				int num4 = num5 + 1;
				num5 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num4);
				IL_202:
				goto IL_236;
				IL_204:
				num5 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_214:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num5 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_204;
			}
			IL_236:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_241:
			if (num5 != 0)
			{
				ProjectData.ClearProjectError();
			}
			return result;
		}

		// Token: 0x06004F1F RID: 20255 RVA: 0x0020CFB4 File Offset: 0x0020B1B4
		internal static string <<EMPTY_NAME>>(string A_0, DataSet A_1 = null)
		{
			int a_ = 8;
			string a_2;
			if (A_1 == null)
			{
				a_2 = O00O0_oo_.O.oO__o.();
				A_1 = O00O0_oo_.O_._0o_Oo0.();
			}
			else
			{
				a_2 = O00O0_oo_.oO_0_O.0OoOo.(A_1);
			}
			string result;
			if (A_0.StartsWith(oo0_0OO00O.b("", a_)) && A_0.EndsWith(oo0_0OO00O.b("쪖", a_)))
			{
				int num = A_0.LastIndexOf(oo0_0OO00O.b("첖", a_));
				string text = A_0.Substring(num);
				text = text.TrimStart(new char[]
				{
					'['
				}).TrimEnd(new char[]
				{
					']'
				});
				A_0 = A_0.Substring(0, num);
				A_0 = A_0.TrimStart(new char[]
				{
					'{'
				}).TrimEnd(new char[]
				{
					'}'
				});
				string a_3 = o__Oo__OOO0_.o__0__.o0o0O_.(text, oo0_0OO00O.b("", a_), oo0_0OO00O.b("", a_)).Substring(0, 5);
				result = o__Oo__OOO0_.oo00__O0_._oO.(A_0, a_2, a_3);
			}
			else
			{
				result = o__Oo__OOO0_.oo00__O0_._oO.(A_0, a_2, o0oO0O0_0__.O_00_.0_0o_.(A_1));
			}
			return result;
		}

		// Token: 0x06004F20 RID: 20256 RVA: 0x0020D0CC File Offset: 0x0020B2CC
		internal static DataTable <<EMPTY_NAME>>()
		{
			int a_ = 7;
			DataTable dataTable = null;
			if (O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O0o.oOooOO___O.()].Rows.Count == 0)
			{
				OooOOoOOo.OOO._OO_.();
			}
			DataRow dataRow = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Rows.Find(new object[]
			{
				oo0_0OO00O.b("쎕ﾙ", a_),
				oooOo.o0_0_o00._.
			});
			bool flag;
			if (dataRow != null && Operators.CompareString(dataRow[oo0_0OO00O.b("햕瀞잟", a_)].ToString(), oo0_0OO00O.b("ꞕ", a_), true) == 0)
			{
				flag = true;
			}
			if (flag)
			{
				string text = "";
				string text2 = "";
				DataRow dataRow2 = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Rows.Find(new object[]
				{
					oo0_0OO00O.b("쎕ﾙ", a_),
					oooOo.Oo_o_0_._.
				});
				if (dataRow2 != null)
				{
					text = dataRow2[oo0_0OO00O.b("햕瀞잟", a_)].ToString();
				}
				dataRow2 = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Rows.Find(new object[]
				{
					oo0_0OO00O.b("쎕ﾙ", a_),
					oooOo.o__0._0o_00.
				});
				if (dataRow2 != null)
				{
					text2 = dataRow2[oo0_0OO00O.b("햕瀞잟", a_)].ToString();
				}
				if (!text2.StartsWith(oo0_0OO00O.b("축", a_)))
				{
					text2 = oo0_0OO00O.b("축", a_) + text2 + oo0_0OO00O.b("쮕", a_);
				}
				if (Operators.CompareString(text, "", true) > 0 && Operators.CompareString(text2, "", true) > 0)
				{
					if (O00O0_oo_.O.o0o_.().ContainsKey(text))
					{
						dataTable = new DataTable();
						OleDbDataAdapter oleDbDataAdapter;
						if (O__OO0__O.OO_.0oo00Oo0O_.(O00O0_oo_.O.o0o_.()[text]))
						{
							oleDbDataAdapter = new OleDbDataAdapter(oo0_0OO00O.b("얕ﶗ鍊ﶝ풟芡躣蚥\ud8a9쎫쎭邯", a_) + text2, O00O0_oo_.O.o0o_.()[text]);
						}
						else
						{
							oleDbDataAdapter = new OleDbDataAdapter(oo0_0OO00O.b("얕ﶗ鍊ﶝ풟芡躣蚥\ud8a9쎫쎭邯", a_) + text2, O00O0_oo_.O.o0o_.()[text]);
						}
						oleDbDataAdapter.Fill(dataTable);
						O__OO0__O.oO_OO0.OOoOO.(oleDbDataAdapter);
						dataTable.ExtendedProperties.Add(oo0_0OO00O.b("튕聯ﶛ\udf9d쒟쎡풣튥춧\ud8a9", a_), oleDbDataAdapter);
					}
					else if (Operators.CompareString(text, "", true) > 0 && Operators.CompareString(text2, "", true) > 0 && O00O0_oo_.oo___O0OO.0.().ContainsKey(text))
					{
						OO00OOO oo00OOO = O00O0_oo_.oo___O0OO.0.()[text];
						string a_2;
						if (oo00OOO.Oo.o00. == DataServerTypeEnum.Oracle)
						{
							a_2 = oo0_0OO00O.b("얕ﶗ鍊ﶝ풟芡躣蚥\ud8a9쎫쎭邯", a_) + text2;
						}
						else
						{
							a_2 = oo0_0OO00O.b("얕ﶗ鍊ﶝ풟芡躣蚥\ud8a9쎫쎭邯", a_) + text2;
						}
						HttpClient httpClient = oo00OOO.o_.O0O_O0o0.();
						httpClient.FormData[oo0_0OO00O.b("힕ﮗ캟", a_)] = 1.ToString();
						httpClient.Select = a_2;
						dataTable = httpClient.GetBaseDataTable();
						DataTable dataTable2 = new DataTable(dataTable, null, null, text2, null);
						dataTable2.ConnectionName = text;
						dataTable2.DataServer = httpClient.O_.OO_00O0o.;
						dataTable2.UpdateServer = httpClient.O_.OO_00O0o.;
						dataTable2.UpdateColumns = (List<string>)dataTable.ExtendedProperties[oo0_0OO00O.b("쎕ﺙﶛ얟쮣쪥\udda7잩슫\uddad", a_)];
						dataTable.ExtendedProperties.Clear();
						dataTable.ExtendedProperties.Add(oo0_0OO00O.b("솕ﶗ즛쒟쎡킣쎥\udaa7", a_), dataTable2);
					}
					foreach (DataRow dataRow3 in O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O0o.oOooOO___O.()].Select(oo0_0OO00O.b("축첗ﮝﶟ芡馣蚥", a_) + Conversions.ToString(0) + oo0_0OO00O.b("뚕힗벛얝\udba1풣쎥誩醫躭", a_) + Conversions.ToString(1)))
					{
						DataRow dataRow4 = dataTable.NewRow();
						dataRow4[oo0_0OO00O.b("\ud895聯鍊", a_)] = RuntimeHelpers.GetObjectValue(dataRow3[oo0_0OO00O.b("\ud895聯鍊", a_)]);
						dataRow4[oo0_0OO00O.b("슕鍊", a_)] = RuntimeHelpers.GetObjectValue(dataRow3[oo0_0OO00O.b("슕鍊", a_)]);
						dataRow4[oo0_0OO00O.b("햕瀞잟", a_)] = RuntimeHelpers.GetObjectValue(dataRow3[oo0_0OO00O.b("햕瀞잟", a_)]);
						dataTable.Rows.Add(dataRow4);
					}
					dataTable.AcceptChanges();
				}
				else
				{
					dataTable = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O0o.oOooOO___O.()];
				}
			}
			else
			{
				dataTable = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O0o.oOooOO___O.()];
			}
			return dataTable;
		}

		// Token: 0x06004F21 RID: 20257 RVA: 0x0020D5CC File Offset: 0x0020B7CC
		internal static void <<EMPTY_NAME>>(string A_0, DataTable A_1)
		{
			int a_ = 7;
			DataRow dataRow = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Rows.Find(new object[]
			{
				oo0_0OO00O.b("쎕ﾙ", a_),
				oooOo.o0_0_o00._.
			});
			if (dataRow != null && Operators.CompareString(dataRow[oo0_0OO00O.b("햕瀞잟", a_)].ToString(), oo0_0OO00O.b("ꞕ", a_), true) == 0)
			{
				string text = "";
				string text2 = "";
				DataRow dataRow2 = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Rows.Find(new object[]
				{
					oo0_0OO00O.b("쎕ﾙ", a_),
					oooOo.Oo_o_0_._.
				});
				if (dataRow2 != null)
				{
					text = dataRow2[oo0_0OO00O.b("햕瀞잟", a_)].ToString();
					if (O00O0_oo_.O.o0o_.().ContainsKey(text))
					{
						dataRow2 = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Rows.Find(new object[]
						{
							oo0_0OO00O.b("쎕ﾙ", a_),
							oooOo.o__0._0o_00.
						});
						if (dataRow2 != null)
						{
							text2 = dataRow2[oo0_0OO00O.b("햕瀞잟", a_)].ToString();
						}
					}
				}
				if (Operators.CompareString(text, "", true) > 0 && Operators.CompareString(text2, "", true) > 0)
				{
					DataTable dataTable = new DataTable();
					if (O00O0_oo_.O.o0o_.().ContainsKey(text))
					{
						OleDbDataAdapter oleDbDataAdapter;
						if (O__OO0__O.OO_.0oo00Oo0O_.(O00O0_oo_.O.o0o_.()[text]))
						{
							oleDbDataAdapter = new OleDbDataAdapter(string.Concat(new string[]
							{
								oo0_0OO00O.b("얕ﶗ鍊ﶝ풟芡躣蚥\ud8a9쎫쎭邯", a_),
								text2,
								oo0_0OO00O.b("뚕鍊얟芡장얧쾩貫鎭邯閱", a_),
								A_0,
								oo0_0OO00O.b("놕", a_)
							}), O00O0_oo_.O.o0o_.()[text]);
						}
						else
						{
							oleDbDataAdapter = new OleDbDataAdapter(string.Concat(new string[]
							{
								oo0_0OO00O.b("얕ﶗ鍊ﶝ풟芡躣蚥\ud8a9쎫쎭邯", a_),
								text2,
								oo0_0OO00O.b("쮕뢗춙ﮝ튟잡蒣ﶥ쮩솫쮭銱観隵龷", a_),
								A_0,
								oo0_0OO00O.b("놕", a_)
							}), O00O0_oo_.O.o0o_.()[text]);
						}
						oleDbDataAdapter.Fill(dataTable);
					}
					else if (O00O0_oo_.oo___O0OO.0.().ContainsKey(text))
					{
						OO00OOO oo00OOO = O00O0_oo_.oo___O0OO.0.()[text];
						string a_2;
						if (oo00OOO.Oo.o00. == DataServerTypeEnum.Oracle)
						{
							a_2 = string.Concat(new string[]
							{
								oo0_0OO00O.b("얕ﶗ鍊ﶝ풟芡躣蚥\ud8a9쎫쎭邯", a_),
								text2,
								oo0_0OO00O.b("뚕鍊얟芡장얧쾩貫鎭邯閱", a_),
								A_0,
								oo0_0OO00O.b("놕", a_)
							});
						}
						else
						{
							a_2 = string.Concat(new string[]
							{
								oo0_0OO00O.b("얕ﶗ鍊ﶝ풟芡躣蚥\ud8a9쎫쎭邯", a_),
								text2,
								oo0_0OO00O.b("쮕뢗춙ﮝ튟잡蒣ﶥ쮩솫쮭銱観隵龷", a_),
								A_0,
								oo0_0OO00O.b("놕", a_)
							});
						}
						HttpClient httpClient = oo00OOO.o_.O0O_O0o0.();
						httpClient.Select = a_2;
						httpClient.FormData[oo0_0OO00O.b("힕ﮗ캟", a_)] = 2.ToString();
						httpClient.FormData[oo0_0OO00O.b("\udf95ﾗ얟잣캥춧잩춫", a_)] = oo0_0OO00O.b("슕鍊", a_);
						dataTable = httpClient.GetBaseDataTable();
					}
					if (dataTable.Rows.Count > 0)
					{
						dataRow2 = dataTable.Rows[0];
						DataRow[] array = A_1.Select(oo0_0OO00O.b("축횗ﮙﮝﶟ芡馣蚥辧", a_) + A_0 + oo0_0OO00O.b("놕", a_));
						if (array.Length == 0)
						{
							A_1.ImportRow(dataRow2);
							return;
						}
						array[0][oo0_0OO00O.b("햕瀞잟", a_)] = RuntimeHelpers.GetObjectValue(dataRow2[oo0_0OO00O.b("햕瀞잟", a_)]);
						if (OO_00oOO.Users.OOO_000.__OO0..ContainsKey(array[0]))
						{
							OO_00oOO.Users.OOO_000.__OO0..Remove(array[0]);
						}
					}
				}
			}
		}

		// Token: 0x06004F22 RID: 20258 RVA: 0x0020DA08 File Offset: 0x0020BC08
		internal static string <<EMPTY_NAME>>()
		{
			byte[] array = new byte[31];
			array[0] = 229;
			array[1] = 138;
			array[2] = 160;
			array[3] = 229;
			array[4] = 175;
			array[5] = 134;
			array[6] = 231;
			array[7] = 139;
			array[8] = 151;
			array[9] = 228;
			array[10] = 191;
			array[11] = 161;
			array[12] = 230;
			array[13] = 129;
			array[14] = 175;
			array[15] = 232;
			array[16] = 175;
			array[17] = 187;
			array[18] = 229;
			array[19] = 143;
			array[20] = 150;
			array[21] = 233;
			array[22] = 148;
			array[23] = 153;
			array[24] = 232;
			array[25] = 175;
			array[26] = 175;
			array[27] = 239;
			array[28] = 188;
			array[29] = 129;
			return Encoding.UTF8.GetString(array);
		}

		// Token: 0x06004F23 RID: 20259 RVA: 0x0020DB30 File Offset: 0x0020BD30
		internal static string <<EMPTY_NAME>>()
		{
			byte[] array = new byte[22];
			array[0] = 232;
			array[1] = 175;
			array[2] = 183;
			array[3] = 230;
			array[4] = 143;
			array[5] = 146;
			array[6] = 228;
			array[7] = 184;
			array[8] = 138;
			array[9] = 229;
			array[10] = 138;
			array[11] = 160;
			array[12] = 229;
			array[13] = 175;
			array[14] = 134;
			array[15] = 231;
			array[16] = 139;
			array[17] = 151;
			array[18] = 239;
			array[19] = 188;
			array[20] = 129;
			return Encoding.UTF8.GetString(array);
		}

		// Token: 0x06004F24 RID: 20260 RVA: 0x0020DC04 File Offset: 0x0020BE04
		internal static string <<EMPTY_NAME>>()
		{
			byte[] array = new byte[37];
			array[0] = 229;
			array[1] = 138;
			array[2] = 160;
			array[3] = 229;
			array[4] = 175;
			array[5] = 134;
			array[6] = 231;
			array[7] = 139;
			array[8] = 151;
			array[9] = 230;
			array[10] = 148;
			array[11] = 175;
			array[12] = 230;
			array[13] = 140;
			array[14] = 129;
			array[15] = 231;
			array[16] = 154;
			array[17] = 132;
			array[18] = 230;
			array[19] = 156;
			array[20] = 128;
			array[21] = 233;
			array[22] = 171;
			array[23] = 152;
			array[24] = 231;
			array[25] = 137;
			array[26] = 136;
			array[27] = 230;
			array[28] = 156;
			array[29] = 172;
			array[30] = 228;
			array[31] = 184;
			array[32] = 186;
			array[33] = 239;
			array[34] = 188;
			array[35] = 154;
			return Encoding.UTF8.GetString(array);
		}

		// Token: 0x06004F25 RID: 20261 RVA: 0x0020DD60 File Offset: 0x0020BF60
		internal static string <<EMPTY_NAME>>()
		{
			byte[] array = new byte[34];
			array[0] = 232;
			array[1] = 175;
			array[2] = 183;
			array[3] = 230;
			array[4] = 143;
			array[5] = 146;
			array[6] = 229;
			array[7] = 133;
			array[8] = 165;
			array[9] = 229;
			array[10] = 188;
			array[11] = 128;
			array[12] = 229;
			array[13] = 143;
			array[14] = 145;
			array[15] = 231;
			array[16] = 137;
			array[17] = 136;
			array[18] = 231;
			array[19] = 154;
			array[20] = 132;
			array[21] = 229;
			array[22] = 138;
			array[23] = 160;
			array[24] = 229;
			array[25] = 175;
			array[26] = 134;
			array[27] = 231;
			array[28] = 139;
			array[29] = 151;
			array[30] = 239;
			array[31] = 188;
			array[32] = 129;
			return Encoding.UTF8.GetString(array);
		}

		// Token: 0x06004F26 RID: 20262 RVA: 0x0020DEA0 File Offset: 0x0020C0A0
		internal static string <<EMPTY_NAME>>()
		{
			byte[] array = new byte[53];
			array[0] = 230;
			array[1] = 130;
			array[2] = 168;
			array[3] = 230;
			array[4] = 173;
			array[5] = 163;
			array[6] = 229;
			array[7] = 156;
			array[8] = 168;
			array[9] = 228;
			array[10] = 189;
			array[11] = 191;
			array[12] = 231;
			array[13] = 148;
			array[14] = 168;
			array[15] = 231;
			array[16] = 154;
			array[17] = 132;
			array[18] = 231;
			array[19] = 137;
			array[20] = 136;
			array[21] = 230;
			array[22] = 156;
			array[23] = 172;
			array[24] = 228;
			array[25] = 184;
			array[26] = 141;
			array[27] = 232;
			array[28] = 131;
			array[29] = 189;
			array[30] = 233;
			array[31] = 133;
			array[32] = 141;
			array[33] = 229;
			array[34] = 144;
			array[35] = 136;
			array[36] = 229;
			array[37] = 138;
			array[38] = 160;
			array[39] = 229;
			array[40] = 175;
			array[41] = 134;
			array[42] = 231;
			array[43] = 139;
			array[44] = 151;
			array[45] = 228;
			array[46] = 189;
			array[47] = 191;
			array[48] = 231;
			array[49] = 148;
			array[50] = 168;
			array[51] = 33;
			return Encoding.UTF8.GetString(array);
		}

		// Token: 0x06004F27 RID: 20263 RVA: 0x0020E088 File Offset: 0x0020C288
		internal static bool <<EMPTY_NAME>>(ProjectProperty A_0)
		{
			return !A_0.oOO0._. && OO_00oOO.ModifierKey == Keys.Control;
		}

		// Token: 0x06004F28 RID: 20264 RVA: 0x0020E0AF File Offset: 0x0020C2AF
		internal static Office2007Renderer <<EMPTY_NAME>>()
		{
			if (O00O0_oo_.o_.OoO_0O. == null)
			{
				O00O0_oo_.o_.OoO_0O. = new Office2007Renderer();
			}
			return O00O0_oo_.o_.OoO_0O.;
		}

		// Token: 0x06004F29 RID: 20265 RVA: 0x0020E0C8 File Offset: 0x0020C2C8
		internal static string <<EMPTY_NAME>>()
		{
			byte[] array = new byte[29];
			array[0] = 230;
			array[1] = 130;
			array[2] = 168;
			array[3] = 230;
			array[4] = 151;
			array[5] = 160;
			array[6] = 230;
			array[7] = 157;
			array[8] = 131;
			array[9] = 232;
			array[10] = 191;
			array[11] = 155;
			array[12] = 232;
			array[13] = 161;
			array[14] = 140;
			array[15] = 230;
			array[16] = 173;
			array[17] = 164;
			array[18] = 233;
			array[19] = 161;
			array[20] = 185;
			array[21] = 230;
			array[22] = 147;
			array[23] = 141;
			array[24] = 228;
			array[25] = 189;
			array[26] = 156;
			array[27] = 33;
			return Encoding.UTF8.GetString(array);
		}

		// Token: 0x06004F2A RID: 20266 RVA: 0x0020E1D8 File Offset: 0x0020C3D8
		internal static void <<EMPTY_NAME>>(C1PrintPreviewDialog A_0)
		{
			int a_ = 12;
			try
			{
				foreach (object obj in A_0.Controls[0].Controls)
				{
					Control control = (Control)obj;
					if (control is ToolStripPanel)
					{
						try
						{
							foreach (object obj2 in control.Controls)
							{
								Control control2 = (Control)obj2;
								if (control2 is ToolStrip)
								{
									try
									{
										foreach (object obj3 in ((ToolStrip)control2).Items)
										{
											ToolStripItem toolStripItem = (ToolStripItem)obj3;
											if (Operators.CompareString(toolStripItem.Name, oo0_0OO00O.b("連쪢즤슦直쪪\udbac쪮", a_), true) == 0 || Operators.CompareString(toolStripItem.Name, oo0_0OO00O.b("連톢첤즦\udda8", a_), true) == 0)
											{
												toolStripItem.Visible = false;
											}
										}
									}
									finally
									{
										IEnumerator enumerator3;
										if (enumerator3 is IDisposable)
										{
											(enumerator3 as IDisposable).Dispose();
										}
									}
								}
							}
							continue;
						}
						finally
						{
							IEnumerator enumerator2;
							if (enumerator2 is IDisposable)
							{
								(enumerator2 as IDisposable).Dispose();
							}
						}
					}
					if (control is ToolStripContentPanel)
					{
						try
						{
							foreach (object obj4 in control.Controls)
							{
								Control control3 = (Control)obj4;
								if (control3 is C1PreviewPane)
								{
									control3.ContextMenuStrip = null;
								}
							}
						}
						finally
						{
							IEnumerator enumerator4;
							if (enumerator4 is IDisposable)
							{
								(enumerator4 as IDisposable).Dispose();
							}
						}
					}
				}
			}
			finally
			{
				IEnumerator enumerator;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
		}

		// Token: 0x06004F2B RID: 20267 RVA: 0x0020E3CC File Offset: 0x0020C5CC
		internal static void <<EMPTY_NAME>>(object A_0, PowerModeChangedEventArgs A_1)
		{
			PowerModes mode = A_1.Mode;
			if (mode != PowerModes.Resume)
			{
				if (mode == PowerModes.Suspend)
				{
					O00O0_oo_.oO_oOoOO0o.O. = true;
					return;
				}
			}
			else
			{
				O00O0_oo_.oO_oOoOO0o.O. = false;
			}
		}

		// Token: 0x06004F2C RID: 20268 RVA: 0x0020E3F8 File Offset: 0x0020C5F8
		internal static string <<EMPTY_NAME>>()
		{
			int a_ = 17;
			if (!OO_00oOO.FileSys.DirectoryExists(OO_00oOO.ProjectPath + oo0_0OO00O.b("잡즣횥盛쾩\udcab솭슯욱\udfb5풷\udfb9쾻", a_)))
			{
				OO_00oOO.FileSys.CreateDirectory(OO_00oOO.ProjectPath + oo0_0OO00O.b("잡즣횥盛쾩\udcab솭슯욱\udfb5풷\udfb9쾻", a_));
			}
			return OO_00oOO.ProjectPath + oo0_0OO00O.b("잡즣횥盛쾩\udcab솭슯욱\udfb5풷\udfb9쾻", a_);
		}

		// Token: 0x06004F2D RID: 20269 RVA: 0x0020E46C File Offset: 0x0020C66C
		internal static string <<EMPTY_NAME>>()
		{
			int a_ = 5;
			return c.oo0o__o00O._.().FileSystem.GetParentPath(Application.ExecutablePath) + oo0_0OO00O.b("좓", a_);
		}

		// Token: 0x06004F2E RID: 20270 RVA: 0x0020E4AC File Offset: 0x0020C6AC
		public static void <<EMPTY_NAME>>()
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
				if (!OO_00oOO.FileSys.DirectoryExists(O00O0_oo_.oo___O0OO.0.()))
				{
					goto IL_F2;
				}
				IL_26:
				num2 = 3;
				IEnumerator<string> enumerator = OO_00oOO.FileSys.GetFiles(O00O0_oo_.oo___O0OO.0.()).GetEnumerator();
				while (enumerator.MoveNext())
				{
					string text = enumerator.Current;
					IL_4A:
					num2 = 4;
					FileInfo fileInfo = new FileInfo(text);
					IL_55:
					num2 = 5;
					if ((DateTime.Now - fileInfo.CreationTime).TotalMinutes > 5.0)
					{
						IL_7C:
						num2 = 6;
						fileInfo.Delete();
						IL_85:
						num2 = 7;
						string directory = fileInfo.DirectoryName + oo0_0OO00O.b("ﲟ", a_) + Path.GetFileNameWithoutExtension(text) + oo0_0OO00O.b("躟쒡춣쪥춧\ud9a9", a_);
						IL_B8:
						num2 = 8;
						if (OO_00oOO.FileSys.DirectoryExists(directory))
						{
							IL_C8:
							num2 = 9;
							OO_00oOO.FileSys.DeleteDirectory(directory, DeleteDirectoryOption.DeleteAllContents);
						}
					}
					IL_D8:
					num2 = 10;
				}
				IL_E6:
				num2 = 11;
				if (enumerator != null)
				{
					enumerator.Dispose();
				}
				IL_F2:
				goto IL_171;
				IL_F4:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_132:
				goto IL_166;
				IL_134:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_144:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_134;
			}
			IL_166:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_171:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x06004F2F RID: 20271 RVA: 0x0020E650 File Offset: 0x0020C850
		internal static bool <<EMPTY_NAME>>()
		{
			return AppDomain.CurrentDomain.DomainManager != null;
		}

		// Token: 0x040020C2 RID: 8386
		internal static string <<EMPTY_NAME>>;

		// Token: 0x040020C3 RID: 8387
		internal static bool <<EMPTY_NAME>>;

		// Token: 0x040020C4 RID: 8388
		internal static bool <<EMPTY_NAME>>;

		// Token: 0x040020C5 RID: 8389
		private static DataSet <<EMPTY_NAME>>;

		// Token: 0x040020C6 RID: 8390
		private static DataSet <<EMPTY_NAME>>;

		// Token: 0x040020C7 RID: 8391
		private static OleDbConnection <<EMPTY_NAME>>;

		// Token: 0x040020C8 RID: 8392
		private static Dictionary<string, OOOoO__0_o0> <<EMPTY_NAME>>;

		// Token: 0x040020C9 RID: 8393
		private static List<OOOoO__0_o0> <<EMPTY_NAME>>;

		// Token: 0x040020CA RID: 8394
		private static Dictionary<string, OleDbConnection> <<EMPTY_NAME>>;

		// Token: 0x040020CB RID: 8395
		private static Dictionary<string, OoOO00> <<EMPTY_NAME>>;

		// Token: 0x040020CC RID: 8396
		private static Dictionary<string, OO00OOO> <<EMPTY_NAME>>;

		// Token: 0x040020CD RID: 8397
		private static Dictionary<string, O0_OOOO> <<EMPTY_NAME>>;

		// Token: 0x040020CE RID: 8398
		private static ImageList <<EMPTY_NAME>>;

		// Token: 0x040020CF RID: 8399
		private static oOOoO0oO__0o <<EMPTY_NAME>>;

		// Token: 0x040020D0 RID: 8400
		private static o_000O_O00_ <<EMPTY_NAME>>;

		// Token: 0x040020D1 RID: 8401
		private static Oo_o0OO_0O_ <<EMPTY_NAME>>;

		// Token: 0x040020D2 RID: 8402
		private static OoO0o <<EMPTY_NAME>>;

		// Token: 0x040020D3 RID: 8403
		private static O_o_ <<EMPTY_NAME>>;

		// Token: 0x040020D4 RID: 8404
		private static o_o_OOO_ <<EMPTY_NAME>>;

		// Token: 0x040020D5 RID: 8405
		private static OoOo0 <<EMPTY_NAME>>;

		// Token: 0x040020D6 RID: 8406
		private static O_O_ooo <<EMPTY_NAME>>;

		// Token: 0x040020D7 RID: 8407
		private static ooo0__ <<EMPTY_NAME>>;

		// Token: 0x040020D8 RID: 8408
		private static Oo000____ <<EMPTY_NAME>>;

		// Token: 0x040020D9 RID: 8409
		private static o0_O_O0_0OOo <<EMPTY_NAME>>;

		// Token: 0x040020DA RID: 8410
		internal static readonly string <<EMPTY_NAME>>;

		// Token: 0x040020DB RID: 8411
		internal static string <<EMPTY_NAME>>;

		// Token: 0x040020DC RID: 8412
		internal static Assembly <<EMPTY_NAME>>;

		// Token: 0x040020DD RID: 8413
		internal static bool <<EMPTY_NAME>>;

		// Token: 0x040020DE RID: 8414
		internal static bool <<EMPTY_NAME>>;

		// Token: 0x040020DF RID: 8415
		internal static ProjectProperty <<EMPTY_NAME>>;

		// Token: 0x040020E0 RID: 8416
		internal static Assembly <<EMPTY_NAME>>;

		// Token: 0x040020E1 RID: 8417
		internal static Image <<EMPTY_NAME>>;

		// Token: 0x040020E2 RID: 8418
		internal static Image <<EMPTY_NAME>>;

		// Token: 0x040020E3 RID: 8419
		internal static bool <<EMPTY_NAME>>;

		// Token: 0x040020E4 RID: 8420
		internal static DataTable <<EMPTY_NAME>>;

		// Token: 0x040020E5 RID: 8421
		internal static List<string> <<EMPTY_NAME>>;

		// Token: 0x040020E6 RID: 8422
		internal static int <<EMPTY_NAME>>;

		// Token: 0x040020E7 RID: 8423
		internal static bool <<EMPTY_NAME>>;

		// Token: 0x040020E8 RID: 8424
		internal static RibbonButton <<EMPTY_NAME>>;

		// Token: 0x040020E9 RID: 8425
		private static string <<EMPTY_NAME>>;

		// Token: 0x040020EA RID: 8426
		internal static string <<EMPTY_NAME>>;

		// Token: 0x040020EB RID: 8427
		internal static List<string> <<EMPTY_NAME>>;

		// Token: 0x040020EC RID: 8428
		internal static string <<EMPTY_NAME>>;

		// Token: 0x040020ED RID: 8429
		internal static string <<EMPTY_NAME>>;

		// Token: 0x040020EE RID: 8430
		internal static string <<EMPTY_NAME>>;

		// Token: 0x040020EF RID: 8431
		internal static bool <<EMPTY_NAME>>;

		// Token: 0x040020F0 RID: 8432
		internal static bool <<EMPTY_NAME>>;

		// Token: 0x040020F1 RID: 8433
		internal static Assembly <<EMPTY_NAME>>;

		// Token: 0x040020F2 RID: 8434
		internal static o\u3002\u3000\u3000O\u3002 <<EMPTY_NAME>>;

		// Token: 0x040020F3 RID: 8435
		internal static Office2007Renderer <<EMPTY_NAME>>;

		// Token: 0x040020F4 RID: 8436
		internal static bool <<EMPTY_NAME>>;

		// Token: 0x040020F5 RID: 8437
		internal static Dictionary<string, Bitmap> <<EMPTY_NAME>>;

		// Token: 0x040020F6 RID: 8438
		internal static Bitmap <<EMPTY_NAME>>;

		// Token: 0x040020F7 RID: 8439
		internal static O\u3000\u3002\u3002\u3002 <<EMPTY_NAME>>;

		// Token: 0x040020F8 RID: 8440
		internal static bool <<EMPTY_NAME>>;

		// Token: 0x040020F9 RID: 8441
		internal static string <<EMPTY_NAME>>;

		// Token: 0x040020FA RID: 8442
		internal static string <<EMPTY_NAME>>;

		// Token: 0x040020FB RID: 8443
		internal static string <<EMPTY_NAME>>;

		// Token: 0x040020FC RID: 8444
		internal static string <<EMPTY_NAME>>;

		// Token: 0x040020FD RID: 8445
		internal static int <<EMPTY_NAME>>;

		// Token: 0x040020FE RID: 8446
		internal static Color <<EMPTY_NAME>>;

		// Token: 0x040020FF RID: 8447
		internal static Color <<EMPTY_NAME>>;

		// Token: 0x04002100 RID: 8448
		internal static bool <<EMPTY_NAME>>;

		// Token: 0x04002101 RID: 8449
		internal static oOO000o_ <<EMPTY_NAME>>;

		// Token: 0x04002102 RID: 8450
		internal static string <<EMPTY_NAME>>;

		// Token: 0x04002103 RID: 8451
		internal static string <<EMPTY_NAME>>;

		// Token: 0x04002104 RID: 8452
		private static string <<EMPTY_NAME>>;

		// Token: 0x04002105 RID: 8453
		private static string <<EMPTY_NAME>>;

		// Token: 0x04002106 RID: 8454
		private static Image a;

		// Token: 0x020004D0 RID: 1232
		[EditorBrowsable(EditorBrowsableState.Never)]
		public class DeveloperValider
		{
			// Token: 0x170011B7 RID: 4535
			// (get) Token: 0x06004F31 RID: 20273 RVA: 0x0020E678 File Offset: 0x0020C878
			// (set) Token: 0x06004F32 RID: 20274 RVA: 0x0020E680 File Offset: 0x0020C880
			public string Developer
			{
				get
				{
					return this.O00O0O_0.0_oo.;
				}
				set
				{
					this.O00O0O_0.0_oo. = value;
				}
			}

			// Token: 0x04002107 RID: 8455
			private string <<EMPTY_NAME>>;
		}
	}
}
