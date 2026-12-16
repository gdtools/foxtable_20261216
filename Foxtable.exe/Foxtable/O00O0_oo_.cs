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
	// Token: 0x020004E2 RID: 1250
	[StandardModule]
	internal sealed class O00O0_oo_
	{
		// Token: 0x060051D0 RID: 20944 RVA: 0x002465AC File Offset: 0x002447AC
		internal static string <<EMPTY_NAME>>()
		{
			int a_ = 19;
			if (Operators.CompareString(O00O0_oo_.O_00__O.0O., "", true) == 0)
			{
				O00O0_oo_.O_00__O.0O. = o__Oo__OOO0_.DecryptText(O00O0_oo_.O0_0.o_0O_Oo0_., oo0_0OO00O.b("즮\udeb0쮲", a_), oo0_0OO00O.b("\udbae킰톲\ud9b4튶", a_));
			}
			return O00O0_oo_.O_00__O.0O.;
		}

		// Token: 0x060051D1 RID: 20945
		[DllImport("Interop.ADOSC.dll")]
		private static extern int FindPort_2(int A_0, int A_1, int A_2, StringBuilder A_3);

		// Token: 0x060051D2 RID: 20946
		[DllImport("Interop.ADOSC.dll")]
		private static extern int EncString(string A_0, StringBuilder A_1, string A_2);

		// Token: 0x060051D3 RID: 20947
		[DllImport("Interop.ADOSC.dll")]
		private static extern int GetID(ref int A_0, ref int A_1, string A_2);

		// Token: 0x060051D4 RID: 20948
		[DllImport("Interop.ADOSC.dll")]
		private static extern int YRead(ref byte A_0, short A_1, short A_2, string A_3, string A_4, string A_5);

		// Token: 0x060051D5 RID: 20949 RVA: 0x00246604 File Offset: 0x00244804
		static O00O0_oo_()
		{
			int a_ = 10;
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
			O00O0_oo_.o.Oo_. = oo0_0OO00O.b("鶧鎩骫覯蒱足肷ﲹ躻躽蛃", a_);
			O00O0_oo_.o0_.0. = new List<string>();
			O00O0_oo_.o_.o0_oO. = oo0_0OO00O.b("\udda7\udea9즫\udcad솱톳쒵ﲷ\udbb9좻\udfbd钿ꏁꛃ꫅귇", a_);
			O00O0_oo_.OO__.0O. = oo0_0OO00O.b("쮥첧龩", a_);
			O00O0_oo_.oO.0Oo_. = oo0_0OO00O.b("\udca5\udea9ﲫ\udfad覯鶵\udeb7醽賁뻃闅诇꓉뷍臏", a_);
			O00O0_oo_.OoO.oO0OO. = true;
			O00O0_oo_.O__o00o0.Ooo. = new Dictionary<string, Bitmap>();
			O00O0_oo_.o_Oo00o.o_O. = Foxtable.My.Resources.a.O0_OO0.o_.().ToBitmap();
			O00O0_oo_.oO_oOoOO0o.O. = false;
			O00O0_oo_.o0__.OO0_0. = oo0_0OO00O.b("캧첩얫춭햯肱蒳螵讷ﶹ캻\udbbdꖿ곁", a_);
			O00O0_oo_.OoOO.o_0O. = oo0_0OO00O.b("캧첩얫춭햯肱蒳螵讷ﶹ캻\udbbdꖿ곁", a_);
			O00O0_oo_.O00._. = oo0_0OO00O.b("ﮧ颩鲫龭莯욳펵\uddb7풹", a_);
			O00O0_oo_.O0o.oo_OO0. = oo0_0OO00O.b("ⷾﯨ", a_);
			O00O0_oo_.o0_0.0. = 9;
			O00O0_oo_.O__o00o0.Ooo. = Color.Transparent;
			O00O0_oo_.o0_0.0. = Color.Transparent;
			O00O0_oo_.O00._. = false;
			O00O0_oo_.OO_0.0o. = new oOO000o_();
			O00O0_oo_.O_Oo_.0Oo. = oo0_0OO00O.b("향톧\ud9a9쮫\udcad풯욱욳펵\uddb7즹펻첽뒿", a_);
			O00O0_oo_.OooOo0._OooOoo. = oo0_0OO00O.b("킧즩즫슭욱톳", a_);
			O00O0_oo_.O0_0.o_0O_Oo0_. = oo0_0OO00O.b("ﲥ鮩莫節좯\uddb1ﲳ馵펹튻ﾽ뒿迁ﳃ釅过곉꿋铍雏蟑ꓓ鯕뿗ꯙ闛蟝헟迡ꏣ", a_);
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
				oo0_0OO00O.b("殮캩즫삭쒯\udbb1튳쾵", a_),
				oo0_0OO00O.b("殮얩쾫얭햯횱", a_),
				oo0_0OO00O.b("톧\ud9a9\ud8ab쮭\uddaf\ud9b5쪷캹ꖿ꿁듃꧅뫇ꯉ뻋럍", a_),
				oo0_0OO00O.b("톧\ud9a9\ud8ab쮭\uddaf\udfb5풷캹\ud9bb첽龿雁ꇃꯅ룇ꗉ뻋꿍ꋏꯑ", a_),
				oo0_0OO00O.b("톧\ud9a9\ud8ab쮭\uddaf\udfb5풷캹\ud9bb첽龿韁꫃꿅맇뿉꧋", a_),
				oo0_0OO00O.b("殮ﮧ얩\udeab\udaadﮯힱ춳", a_),
				oo0_0OO00O.b("향톧\ud9a9\ud9afힱ욳ힵ쪷\ud9b9풻잽龿軁ꇃ냅귇ꛉ", a_)
			});
			O00O0_oo_.Oo.O_. = c.oo0o__o00O._.().FileSystem.GetParentPath(Application.ExecutablePath) + oo0_0OO00O.b("瘟잩춫즭햯솱", a_);
			OO_00oOO.Vars.O0O__.O_oo__.(oo0_0OO00O.b("톧\ud9a9嶺\udead풯펱삳펵좹햻킽뒿证꫃ꃅꟇ", a_), typeof(bool), true);
			OO_00oOO.Vars.O0O__.O_oo__.(oo0_0OO00O.b("톧\ud9a9嶺\udead풯펱삳펵醴\uddb9\udbbb첽ꖿꗁꗃ닅귇", a_), typeof(bool), false);
			OO_00oOO.Vars.O0O__.O_oo__.(oo0_0OO00O.b("톧\ud9a9솭\uddaf슱햳습톷\udbb9\udebb튽ꖿ证꧃ꏅ藇ꗉ꣋ꯍ", a_), typeof(bool), false);
			OooOOo.O0O__O_.oOO_Oo. = o__Oo__OOO0_.oo00__O0_._oO.(SysInfo.ConnectName, oo0_0OO00O.b("슥즧\udea9춫", a_), oo0_0OO00O.b("튥즧좩삫쮭", a_)).Split(new char[]
			{
				'.'
			});
			OooOOo.O0O__O_.oOO_Oo. = new object[]
			{
				0,
				888,
				Conversions.ToInteger(o__Oo__OOO0_.oo00__O0_._oO.(SysInfo.ConnectType, oo0_0OO00O.b("슥즧\udea9춫", a_), oo0_0OO00O.b("튥즧좩삫쮭", a_))),
				OooOOo.O.O0O0oo0O.
			};
		}

		// Token: 0x060051D6 RID: 20950 RVA: 0x00246A00 File Offset: 0x00244C00
		internal static string <<EMPTY_NAME>>()
		{
			int a_ = 12;
			return c.oo0o__o00O._.().FileSystem.GetParentPath(Application.ExecutablePath) + oo0_0OO00O.b("\ud9a9햫\uddad쒯ힱ\ud9b3", a_) + o0oO0O0_0__.O_00_.0_0o_.();
		}

		// Token: 0x060051D7 RID: 20951 RVA: 0x00246A44 File Offset: 0x00244C44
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

		// Token: 0x060051D8 RID: 20952 RVA: 0x00246A80 File Offset: 0x00244C80
		internal static void <<EMPTY_NAME>>(o_000O_O00_ A_0)
		{
			O00O0_oo_.o_.OoO_0O. = A_0;
		}

		// Token: 0x060051D9 RID: 20953 RVA: 0x00246A88 File Offset: 0x00244C88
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

		// Token: 0x060051DA RID: 20954 RVA: 0x00246AC4 File Offset: 0x00244CC4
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

		// Token: 0x060051DB RID: 20955 RVA: 0x00246B00 File Offset: 0x00244D00
		internal static void <<EMPTY_NAME>>(OoOo0 A_0)
		{
			O00O0_oo_.oOOOOoo._. = A_0;
		}

		// Token: 0x060051DC RID: 20956 RVA: 0x00246B08 File Offset: 0x00244D08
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

		// Token: 0x060051DD RID: 20957 RVA: 0x00246B44 File Offset: 0x00244D44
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

		// Token: 0x060051DE RID: 20958 RVA: 0x00246B80 File Offset: 0x00244D80
		internal static void <<EMPTY_NAME>>(O_O_ooo A_0)
		{
			O00O0_oo_.o_.OoO_0O. = A_0;
		}

		// Token: 0x060051DF RID: 20959 RVA: 0x00246B88 File Offset: 0x00244D88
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

		// Token: 0x060051E0 RID: 20960 RVA: 0x00246BC4 File Offset: 0x00244DC4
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

		// Token: 0x060051E1 RID: 20961 RVA: 0x00246C00 File Offset: 0x00244E00
		internal static void <<EMPTY_NAME>>(Oo_o0OO_0O_ A_0)
		{
			O00O0_oo_.oOOOOoo._. = A_0;
		}

		// Token: 0x060051E2 RID: 20962 RVA: 0x00246C08 File Offset: 0x00244E08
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

		// Token: 0x060051E3 RID: 20963 RVA: 0x00246C44 File Offset: 0x00244E44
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

		// Token: 0x060051E4 RID: 20964 RVA: 0x00246C80 File Offset: 0x00244E80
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

		// Token: 0x060051E5 RID: 20965 RVA: 0x00246CBC File Offset: 0x00244EBC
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

		// Token: 0x060051E6 RID: 20966 RVA: 0x00246CF8 File Offset: 0x00244EF8
		internal static OleDbConnection <<EMPTY_NAME>>()
		{
			return O00O0_oo_.oOOOOoo._.;
		}

		// Token: 0x060051E7 RID: 20967 RVA: 0x00246CFF File Offset: 0x00244EFF
		internal static void <<EMPTY_NAME>>(OleDbConnection A_0)
		{
			O00O0_oo_.oOOOOoo._. = A_0;
		}

		// Token: 0x060051E8 RID: 20968 RVA: 0x00246D07 File Offset: 0x00244F07
		internal static DataSet <<EMPTY_NAME>>()
		{
			return O00O0_oo_.O0_.O_00.;
		}

		// Token: 0x060051E9 RID: 20969 RVA: 0x00246D0E File Offset: 0x00244F0E
		internal static void <<EMPTY_NAME>>(DataSet A_0)
		{
			O00O0_oo_.O0_.O_00. = A_0;
		}

		// Token: 0x060051EA RID: 20970 RVA: 0x00246D16 File Offset: 0x00244F16
		internal static DataSet <<EMPTY_NAME>>()
		{
			return O00O0_oo_.O___.O_0OoO.;
		}

		// Token: 0x060051EB RID: 20971 RVA: 0x00246D1D File Offset: 0x00244F1D
		internal static void <<EMPTY_NAME>>(DataSet A_0)
		{
			O00O0_oo_.O___.O_0OoO. = A_0;
		}

		// Token: 0x060051EC RID: 20972 RVA: 0x00246D25 File Offset: 0x00244F25
		internal static Dictionary<string, OOOoO__0_o0> <<EMPTY_NAME>>()
		{
			return O00O0_oo_.O__o00o0.Ooo.;
		}

		// Token: 0x060051ED RID: 20973 RVA: 0x00246D2C File Offset: 0x00244F2C
		internal static void <<EMPTY_NAME>>(Dictionary<string, OOOoO__0_o0> A_0)
		{
			O00O0_oo_.O__o00o0.Ooo. = A_0;
		}

		// Token: 0x060051EE RID: 20974 RVA: 0x00246D34 File Offset: 0x00244F34
		internal static List<OOOoO__0_o0> <<EMPTY_NAME>>()
		{
			return O00O0_oo_.O0_.O_00.;
		}

		// Token: 0x060051EF RID: 20975 RVA: 0x00246D3B File Offset: 0x00244F3B
		internal static void <<EMPTY_NAME>>(List<OOOoO__0_o0> A_0)
		{
			O00O0_oo_.O0_.O_00. = A_0;
		}

		// Token: 0x060051F0 RID: 20976 RVA: 0x00246D43 File Offset: 0x00244F43
		internal static Dictionary<string, OleDbConnection> <<EMPTY_NAME>>()
		{
			return O00O0_oo_.o_.OoO_0O.;
		}

		// Token: 0x060051F1 RID: 20977 RVA: 0x00246D4A File Offset: 0x00244F4A
		internal static void <<EMPTY_NAME>>(Dictionary<string, OleDbConnection> A_0)
		{
			O00O0_oo_.o_.OoO_0O. = A_0;
		}

		// Token: 0x060051F2 RID: 20978 RVA: 0x00246D52 File Offset: 0x00244F52
		internal static Dictionary<string, OoOO00> <<EMPTY_NAME>>()
		{
			return O00O0_oo_.o_.OoO_0O.;
		}

		// Token: 0x060051F3 RID: 20979 RVA: 0x00246D59 File Offset: 0x00244F59
		internal static void <<EMPTY_NAME>>(Dictionary<string, OoOO00> A_0)
		{
			O00O0_oo_.o_.OoO_0O. = A_0;
		}

		// Token: 0x060051F4 RID: 20980 RVA: 0x00246D61 File Offset: 0x00244F61
		internal static Dictionary<string, OO00OOO> <<EMPTY_NAME>>()
		{
			return O00O0_oo_.O__o00o0.Ooo.;
		}

		// Token: 0x060051F5 RID: 20981 RVA: 0x00246D68 File Offset: 0x00244F68
		internal static void <<EMPTY_NAME>>(Dictionary<string, OO00OOO> A_0)
		{
			O00O0_oo_.O__o00o0.Ooo. = A_0;
		}

		// Token: 0x060051F6 RID: 20982 RVA: 0x00246D70 File Offset: 0x00244F70
		internal static string <<EMPTY_NAME>>()
		{
			return O00O0_oo_.oO_0_O.0OoOo.(O00O0_oo_.O_._0o_Oo0.());
		}

		// Token: 0x060051F7 RID: 20983 RVA: 0x00246D7C File Offset: 0x00244F7C
		internal static string <<EMPTY_NAME>>(DataSet A_0)
		{
			int a_ = 15;
			DataRow dataRow = A_0.Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Rows.Find(new object[]
			{
				oo0_0OO00O.b("ﮪ\udfac삮\udbb0횲횴쎶\udfba\ud8bc톾뗀ꫂꏄ뻆", a_),
				oooOo.o__OO_oOO.o0_0.
			});
			string result;
			if (dataRow != null)
			{
				result = Conversions.ToString(dataRow[oo0_0OO00O.b("슬솮ힰ\udab2튴", a_)]);
			}
			else
			{
				result = o0oO0O0_0__.O_Ooo_0.OOooO.();
			}
			return result;
		}

		// Token: 0x060051F8 RID: 20984 RVA: 0x00246DF3 File Offset: 0x00244FF3
		internal static Dictionary<string, O0_OOOO> <<EMPTY_NAME>>()
		{
			return O00O0_oo_.O0_.O_00.;
		}

		// Token: 0x060051F9 RID: 20985 RVA: 0x00246DFC File Offset: 0x00244FFC
		internal static ImageList <<EMPTY_NAME>>()
		{
			int a_ = 9;
			if (O00O0_oo_.o_.OoO_0O. == null)
			{
				O00O0_oo_.o_.OoO_0O. = new ImageList();
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("욦쮨캪솬", a_), OO_00oOO.GetImage(oo0_0OO00O.b("욦쮨캪솬膮\ud8b0킲\udab4", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("좦얨쒪\udfac킰톲킴\udbb6", a_), OO_00oOO.GetImage(oo0_0OO00O.b("좦얨쒪\udfac킰톲킴\udbb6鞸튺\udebc킾", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("튦\udda8\udfaa슬솮", a_), OO_00oOO.GetImage(oo0_0OO00O.b("튦\udda8\udfaa슬솮龰\udab2횴\ud8b6", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("슦톨\udfaa삮즰", a_), OO_00oOO.GetImage(oo0_0OO00O.b("슦톨\udfaa삮즰鶲\udcb4풶횸", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("캦쒨캪ﺬ\udfae킰\uddb2\ud8b6솸", a_), OO_00oOO.GetImage(oo0_0OO00O.b("캦쒨캪ﺬ\udfae킰\uddb2\ud8b6솸閺풼\udcbe껀", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("쾦첨좪욬\udeb0쮲", a_), OO_00oOO.GetImage(oo0_0OO00O.b("쾦첨좪욬\udeb0쮲鮴\udeb6\udab8풺", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("욦춨슪슬쒰잲솴\ud8b6ힸ", a_), OO_00oOO.GetImage(oo0_0OO00O.b("욦춨슪슬쒰잲솴\ud8b6ힸ閺풼\udcbe껀", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("좦쒨즪슬\udeb0쮲", a_), OO_00oOO.GetImage(oo0_0OO00O.b("좦쒨즪슬\udeb0쮲鮴\udeb6\udab8풺", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("쾦첨좪욬쪮햰\udab4\udab6\udbb8풺ﾼ킾맀", a_), OO_00oOO.GetImage(oo0_0OO00O.b("쾦첨좪욬쪮햰\udab4\udab6\udbb8풺ﾼ킾맀계꓆ꛈ", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("햦욨\udbaa삮우\uddb2\ud8b6솸", a_), OO_00oOO.GetImage(oo0_0OO00O.b("햦욨\udbaa삮우\uddb2\ud8b6솸閺풼\udcbe껀", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("캦\udaa8\udfaa삮즰", a_), OO_00oOO.GetImage(oo0_0OO00O.b("캦\udaa8\udfaa삮즰鶲\udcb4풶횸", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("햦욨\udeaa\uddac\udeb0쮲", a_), OO_00oOO.GetImage(oo0_0OO00O.b("햦욨\udeaa\uddac\udeb0쮲鮴\udeb6\udab8풺", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("욦잨캪솬", a_), OO_00oOO.GetImage(oo0_0OO00O.b("욦잨캪솬膮\ud8b0킲\udab4", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("욦쮨슬솮얰솲\udab4\udbb6", a_), OO_00oOO.GetImage(oo0_0OO00O.b("욦쮨슬솮얰솲\udab4\udbb6鞸튺\udebc킾", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("쪦좨첪좬", a_), OO_00oOO.GetImage(oo0_0OO00O.b("쪦좨첪좬膮\ud8b0킲\udab4", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("햦첨캪ﮬ욮풰쒲", a_), OO_00oOO.GetImage(oo0_0OO00O.b("햦첨캪ﮬ욮풰쒲鮴\udeb6\udab8풺", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("좦\ud9a8슪캬킰솲", a_), OO_00oOO.GetImage(oo0_0OO00O.b("좦\ud9a8슪캬킰솲鮴\udeb6\udab8풺", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("욦\udfa8첬\uddae", a_), OO_00oOO.GetImage(oo0_0OO00O.b("욦\udfa8첬\uddae龰\udab2횴\ud8b6", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("쾦좨\ud9aa\ud9ac", a_), OO_00oOO.GetImage(oo0_0OO00O.b("쾦좨\ud9aa\ud9ac膮\ud8b0킲\udab4", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("욦\udda8캪怜욮\udcb0횲\ud8b6풸\ud9ba튼ﶾ껀믂", a_), OO_00oOO.GetImage(oo0_0OO00O.b("욦\udda8캪怜욮\udcb0횲\ud8b6풸\ud9ba튼ﶾ껀믂껆꫈꓊", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("욦\udda8캪怜욮\udcb0횲\udeb6\udab8킺\ud8bc춾", a_), OO_00oOO.GetImage(oo0_0OO00O.b("욦\udda8캪怜욮\udcb0횲\udeb6\udab8킺\ud8bc춾ꫂꛄ꣆", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("튦쒨캪\udfac욮튰\udab4\udab6\udbb8풺ﾼ킾맀", a_), OO_00oOO.GetImage(oo0_0OO00O.b("튦쒨캪\udfac욮튰\udab4\udab6\udbb8풺ﾼ킾맀계꓆ꛈ", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("햦욨첪\udfac쪮슰삲횶쮸", a_), OO_00oOO.GetImage(oo0_0OO00O.b("햦욨첪\udfac쪮슰삲횶쮸閺풼\udcbe껀", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("욦\udba8슬쮮풰", a_), OO_00oOO.GetImage(oo0_0OO00O.b("욦\udba8슬쮮풰鶲\udcb4풶횸", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("쾦첨좪욬쪮햰ﾲ\udcb4쒶춸了튼잾", a_), OO_00oOO.GetImage(oo0_0OO00O.b("쾦첨좪욬쪮햰ﾲ\udcb4쒶춸了튼잾ꫂꛄ꣆", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("햦좨좪욬킰솲", a_), OO_00oOO.GetImage(oo0_0OO00O.b("햦좨좪욬킰솲鮴\udeb6\udab8풺", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("힦얨슪\ud9ac\udeb0\uddb2솴횶킸햺\ud8bc춾", a_), OO_00oOO.GetImage(oo0_0OO00O.b("힦얨슪\ud9ac\udeb0\uddb2솴횶킸햺\ud8bc춾ꫂꛄ꣆", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("햦첨캪", a_), OO_00oOO.GetImage(oo0_0OO00O.b("톤햦첨캪莬욮튰\udcb2", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("욦\udda8쪪욮슰잲", a_), OO_00oOO.GetImage(oo0_0OO00O.b("욦\udda8쪪욮슰잲鮴\udeb6\udab8풺", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("슦톨\udfaa", a_), OO_00oOO.GetImage(oo0_0OO00O.b("슦톨\udfaa莬욮튰\udcb2", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("캦쪨\udfaa\ud8ac\uddae풰\udcb4튶캸\udeba쾼", a_), OO_00oOO.GetImage(oo0_0OO00O.b("캦쪨\udfaa\ud8ac\uddae풰\udcb4튶캸\udeba쾼醾ꣀꃂ꫄", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("캦얨캪캮\udfb0튲튴튶쮸", a_), OO_00oOO.GetImage(oo0_0OO00O.b("캦얨캪캮\udfb0튲튴튶쮸閺풼\udcbe껀", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("슦쮨\udfac삮우삲킴얶", a_), OO_00oOO.GetImage(oo0_0OO00O.b("슦쮨\udfac삮우삲킴얶鞸튺\udebc킾", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("슦쮨ﶪ쒬쪮우횲잴", a_), OO_00oOO.GetImage(oo0_0OO00O.b("슦쮨\udfac삮우삲킴얶鞸튺\udebc킾", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("욦삨얪\ud9ac쪮쎰", a_), OO_00oOO.GetImage(oo0_0OO00O.b("욦삨얪\ud9ac쪮쎰鶲\udcb4풶횸", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("욦\udba8슬쮮풰", a_), OO_00oOO.GetImage(oo0_0OO00O.b("욦\udba8슬쮮풰鶲\udcb4풶횸", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("욦얨캪쎬쮮킰솲", a_), OO_00oOO.GetImage(oo0_0OO00O.b("욦얨캪쎬쮮킰솲鮴\udeb6\udab8풺", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("욦\udca8첪좬", a_), OO_00oOO.GetImage(oo0_0OO00O.b("욦\udca8첪좬膮\ud8b0킲\udab4", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("욦잨\udfaa\ud9ac瑩\ud8b0횲슴", a_), OO_00oOO.GetImage(oo0_0OO00O.b("욦잨\udfaa\ud9ac瑩\ud8b0횲슴馶킸\ud8ba튼", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("ﶪ쒬쪮우횲잴", a_), OO_00oOO.GetImage(oo0_0OO00O.b("ﶪ쒬쪮우횲잴馶킸\ud8ba튼", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("욦\ud9a8", a_), OO_00oOO.GetImage(oo0_0OO00O.b("좤욦\ud9a8薪쒬첮\udeb0", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("욦\udba8", a_), OO_00oOO.GetImage(oo0_0OO00O.b("욦\udba8薪쒬첮\udeb0", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("펤욦", a_), OO_00oOO.GetImage(oo0_0OO00O.b("펤욦螨슪캬삮", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("좦쒨욪첬솮햰풴솶\udcb8", a_), OO_00oOO.GetImage(oo0_0OO00O.b("욦\udfa8캪莬욮튰\udcb2", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("좦쒨욪첬솮햰킴\udbb6\udcb8쾺\ud8bc", a_), OO_00oOO.GetImage(oo0_0OO00O.b("슦얨캪\ud9ac쪮龰\udab2횴\ud8b6", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("좦쒨욪첬솮햰\udbb4펶횸", a_), OO_00oOO.GetImage(oo0_0OO00O.b("즦춨쒪莬욮튰\udcb2", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("좦쒨욪첬솮햰\ud9b4\udeb6\udeb8햺\udabeꟀ럂", a_), OO_00oOO.GetImage(oo0_0OO00O.b("쮦삨첪쎬ﮮ\udeb0ﾲ킴톶춸閺풼\udcbe껀", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("좦쒨욪첬솮햰\ud9b4\udeb6\udeb8햺횾ꛀꯂ뇄", a_), OO_00oOO.GetImage(oo0_0OO00O.b("쮦삨첪쎬ﮮ\udeb0\udcb4킶톸쾺鎼횾ꋀ곂", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("좦쒨욪첬솮햰\ud9b4\udeb6\udeb8햺킾뇀", a_), OO_00oOO.GetImage(oo0_0OO00O.b("쮦삨첪쎬ﮮ\udeb0\udab4잶鞸튺\udebc킾", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("좦쒨욪첬솮햰\ud9b4\udeb6\udeb8햺ﾼ킾뗀럂꫄꫆", a_), OO_00oOO.GetImage(oo0_0OO00O.b("쮦삨첪쎬ﮮ\udeb0\udab4쎶춸풺킼醾ꣀꃂ꫄", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("좦쒨욪첬솮햰풴\udab6\udcb8풼\udbbe뗀ꯂ", a_), OO_00oOO.GetImage(oo0_0OO00O.b("욦쒨캪窱욮햰잲\uddb4馶킸\ud8ba튼", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("좦쒨욪첬솮햰풴\udab6\udcb8\ud8bc횾ꛀꯂ뇄", a_), OO_00oOO.GetImage(oo0_0OO00O.b("욦쒨캪쪮\ud8b0풲\uddb4쎶鞸튺\udebc킾", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("좦쒨욪첬솮햰풴\udab6\udcb8풼얾꓀", a_), OO_00oOO.GetImage(oo0_0OO00O.b("욦쒨캪ﺬ욮쮰횲鮴\udeb6\udab8풺", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("좦쒨욪첬솮햰풴\udab6\udcb8튼춾ꣀ맂꫄꧆뷈꫊ꇌ鳎ꇐ닒뛔닖", a_), OO_00oOO.GetImage(oo0_0OO00O.b("욦쒨캪삮쎰\udab2쾴\ud8b6ힸ쾺\udcbc펾鋀돂꓄꓆곈꓌곎뻐", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("좦쒨욪첬솮햰풴\udab6\udcb8\ud8bc춾뗀ꫂꛄꛆꗈ飊뷌껎닐뛒", a_), OO_00oOO.GetImage(oo0_0OO00O.b("욦쒨캪ﮬ쪮쎰잲\udcb4풶\ud8b8ힺ쾾ꃀꃂꃄꃈ꣊ꋌ", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("좦쒨욪첬솮햰킴쎶\udaba\udfbc꿀Ꟃꃄ뿆", a_), OO_00oOO.GetImage(oo0_0OO00O.b("욦쮨쎬쮮풰쮲鮴\udeb6\udab8풺", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("좦쒨욪첬솮햰\udab4슶\udbb8ힺ\ud8bc", a_), OO_00oOO.GetImage(oo0_0OO00O.b("좦\udca8즪솬쪮龰\udab2횴\ud8b6", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("좦얨\udeaa사솮", a_), OO_00oOO.GetImage(oo0_0OO00O.b("좦얨\udeaa사솮龰\udab2횴\ud8b6", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("욦쮨잪좬", a_), OO_00oOO.GetImage(oo0_0OO00O.b("욦쮨잪좬膮\ud8b0킲\udab4", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("슦쪨쒪\udfac쮮솲\udcb4펶", a_), OO_00oOO.GetImage(oo0_0OO00O.b("슦쪨쒪\udfac쮮\udab2\udbb4펶횸첺鎼횾ꋀ곂", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("좦욨잪\udeac", a_), OO_00oOO.GetImage(oo0_0OO00O.b("좦욨잪삮즰鶲\udcb4풶횸", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("햦욨\udbaa좬\uddae얰쪲", a_), OO_00oOO.GetImage(oo0_0OO00O.b("햦욨\udbaa좬\uddae얰쪲鮴\udeb6\udab8풺", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("좦춨캪", a_), OO_00oOO.GetImage(oo0_0OO00O.b("톦첨얪\ud9ac膮\ud8b0킲\udab4", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("캦첨잪즬", a_), OO_00oOO.GetImage(oo0_0OO00O.b("캦첨잪즬膮\ud8b0킲\udab4", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("캦잨캪", a_), OO_00oOO.GetImage(oo0_0OO00O.b("캦잨캪鲬馮龰\udab2횴\ud8b6", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("캦\udaa8\udfaaﮬ욮풰쒲", a_), OO_00oOO.GetImage(oo0_0OO00O.b("캦\udaa8\udfaaﮬ욮풰쒲鮴\udeb6\udab8풺", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("좦잨\udfaaﶬ욮튰\ud8b2킴얶", a_), OO_00oOO.GetImage(oo0_0OO00O.b("좦잨\udfaaﶬ욮튰\ud8b2킴얶鞸튺\udebc킾", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("좦얨쒪\udfacﾮ\ud8b0킲\udeb4튶쮸", a_), OO_00oOO.GetImage(oo0_0OO00O.b("좦얨쒪\udfacﾮ\ud8b0킲\udeb4튶쮸閺풼\udcbe껀", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("펦좨\udfaa\ud8ac\udcae튲잴", a_), OO_00oOO.GetImage(oo0_0OO00O.b("펦좨\udfaa\ud8ac\udcae튲잴馶킸\ud8ba튼", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("좦욨잪캮쎰", a_), OO_00oOO.GetImage(oo0_0OO00O.b("좦욨잪캮쎰鶲\udcb4풶횸", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("욦삨얪쪮\udfb0욲", a_), OO_00oOO.GetImage(oo0_0OO00O.b("욦삨얪쪮\udfb0욲鮴\udeb6\udab8풺", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("슦잨\udeaa\udbae풰\udeb2", a_), OO_00oOO.GetImage(oo0_0OO00O.b("슦잨\udeaa\udbae풰\udeb2鮴\udeb6\udab8풺", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("힦얨슪\ud9ac쒰잲솴\ud8b6ힸ", a_), OO_00oOO.GetImage(oo0_0OO00O.b("힦얨슪\ud9ac쒰잲솴\ud8b6ힸ閺풼\udcbe껀", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("좦잨\udfaa좬솮얰ﺲ킴\ud9b6첸", a_), OO_00oOO.GetImage(oo0_0OO00O.b("좦잨\udfaa좬솮얰ﺲ킴\ud9b6첸閺풼\udcbe껀", a_)));
				O00O0_oo_.o_.OoO_0O..Images.Add(oo0_0OO00O.b("슦\ud9a8쪪\udfac캮얰\udcb2잴", a_), OO_00oOO.GetImage(oo0_0OO00O.b("슦\ud9a8쪪\udfac캮얰\udcb2잴馶킸\ud8ba튼", a_)));
			}
			return O00O0_oo_.o_.OoO_0O.;
		}

		// Token: 0x060051FA RID: 20986 RVA: 0x00247C3C File Offset: 0x00245E3C
		internal static string <<EMPTY_NAME>>()
		{
			int a_ = 2;
			return oo0_0OO00O.b("힝춟쎡쎣쎥袧얫슭햯솱좳鲵隷펹\udfbb톽﮿꓅ꗇ뫉ﻏ뗑뷓냕득郟藡\udfe3쳥웧髩苫觭쯯\ud8f1\udaf3苵釷鳹쟻觽淿搁砃伅䬇䔉䈋爍㨏㰑紓甕眗昙帛匝瀟帡รࠥ䨧䜩尫刭眯笱爳䨵ሷᐹ嬻圽☿㹁ใᙅേ൉か摍繏㡑⑓ㅕ⑗ਖ਼ቛᥝᱟ䡡䩣ᙥ٧൩ၫ㩭㥯㑱㉳ੵ剷呹ࡻ᝽ﺁ펃쮅캇ꚋꂍﾑ", a_);
		}

		// Token: 0x060051FB RID: 20987 RVA: 0x00247C60 File Offset: 0x00245E60
		internal static ImageFormat <<EMPTY_NAME>>(string A_0)
		{
			int a_ = 8;
			string left = Path.GetExtension(A_0).Trim(new char[]
			{
				'.'
			});
			ImageFormat result;
			if (Operators.CompareString(left, oo0_0OO00O.b("욣쮥\ud8a7", a_), true) == 0)
			{
				result = ImageFormat.Bmp;
			}
			else if (Operators.CompareString(left, oo0_0OO00O.b("솣쮥캧", a_), true) == 0)
			{
				result = ImageFormat.Emf;
			}
			else if (Operators.CompareString(left, oo0_0OO00O.b("쎣쾥캧", a_), true) == 0)
			{
				result = ImageFormat.Gif;
			}
			else if (Operators.CompareString(left, oo0_0OO00O.b("캣횥쾧", a_), true) == 0)
			{
				result = ImageFormat.Jpeg;
			}
			else if (Operators.CompareString(left, oo0_0OO00O.b("풣좥쾧", a_), true) == 0)
			{
				result = ImageFormat.Png;
			}
			else if (Operators.CompareString(left, oo0_0OO00O.b("킣쾥캧", a_), true) == 0)
			{
				result = ImageFormat.Tiff;
			}
			else if (Operators.CompareString(left, oo0_0OO00O.b("펣쮥캧", a_), true) == 0)
			{
				result = ImageFormat.Wmf;
			}
			else
			{
				result = ImageFormat.Bmp;
			}
			return result;
		}

		// Token: 0x060051FC RID: 20988 RVA: 0x00247D78 File Offset: 0x00245F78
		internal static bool <<EMPTY_NAME>>(string A_0, ref double A_1)
		{
			int a_ = 3;
			long num = 1L;
			if (A_0.StartsWith(oo0_0OO00O.b("늞", a_)))
			{
				A_0 = A_0.Substring(1);
				num = -1L;
			}
			A_0 = A_0.Replace(oo0_0OO00O.b("蕡", a_), oo0_0OO00O.b("ꖞ", a_));
			long num2;
			if (A_0.IndexOf(oo0_0OO00O.b("뾞", a_)) > 0)
			{
				if (!long.TryParse(A_0.Substring(A_0.IndexOf(oo0_0OO00O.b("뾞", a_)) + 1), out num2))
				{
					return false;
				}
				A_0 = A_0.Substring(0, A_0.IndexOf(oo0_0OO00O.b("뾞", a_)));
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

		// Token: 0x060051FD RID: 20989 RVA: 0x00247EE4 File Offset: 0x002460E4
		internal static bool <<EMPTY_NAME>>(double A_0, ref string A_1)
		{
			int a_ = 15;
			string str = "";
			if (A_0 < 0.0)
			{
				str = oo0_0OO00O.b("蚪", a_);
			}
			A_0 = Math.Abs(A_0);
			TimeSpan timeSpan = TimeSpan.FromSeconds(A_0);
			int num = timeSpan.Days * 24 + timeSpan.Hours;
			A_1 = Microsoft.VisualBasic.Strings.Format(num, oo0_0OO00O.b("鮪鶬", a_));
			if (timeSpan.Minutes > 0 || timeSpan.Seconds > 0 || timeSpan.Milliseconds > 0)
			{
				A_1 = A_1 + oo0_0OO00O.b("醪", a_) + Microsoft.VisualBasic.Strings.Format(timeSpan.Minutes, oo0_0OO00O.b("鮪鶬", a_));
			}
			if (timeSpan.Seconds > 0 || timeSpan.Milliseconds > 0)
			{
				A_1 = A_1 + oo0_0OO00O.b("醪", a_) + Microsoft.VisualBasic.Strings.Format(timeSpan.Seconds, oo0_0OO00O.b("鮪鶬", a_));
			}
			if (timeSpan.Milliseconds > 0)
			{
				A_1 = A_1 + oo0_0OO00O.b("讪", a_) + Microsoft.VisualBasic.Strings.Format(timeSpan.Milliseconds, oo0_0OO00O.b("鮪鶬龮", a_));
			}
			A_1 = str + A_1;
			return true;
		}

		// Token: 0x060051FE RID: 20990 RVA: 0x00248044 File Offset: 0x00246244
		internal static bool <<EMPTY_NAME>>()
		{
			return !o_0_oOO__.Oo._OOO.() && OO_00oOO.O__O0O__.O_o0.;
		}

		// Token: 0x060051FF RID: 20991 RVA: 0x00248063 File Offset: 0x00246263
		internal static void <<EMPTY_NAME>>(bool A_0)
		{
			OO_00oOO.O__O0O__.O_o0. = A_0;
		}

		// Token: 0x06005200 RID: 20992 RVA: 0x0024806C File Offset: 0x0024626C
		internal static Image <<EMPTY_NAME>>()
		{
			int a_ = 16;
			if (O00O0_oo_.O00.oOo. == null && OO_00oOO.FileSys.FileExists(O00O0_oo_.Ooo_Oo.O0ooO.() + oo0_0OO00O.b("삫솭톯횱\uddb3\ud8b5\udfb7钹\udbbbힽꚿ", a_)))
			{
				O00O0_oo_.O00.oOo. = OO_00oOO.GetImage(O00O0_oo_.Ooo_Oo.O0ooO.() + oo0_0OO00O.b("삫솭톯횱\uddb3\ud8b5\udfb7钹\udbbbힽꚿ", a_));
			}
			return O00O0_oo_.O00.oOo.;
		}

		// Token: 0x06005201 RID: 20993 RVA: 0x002480D4 File Offset: 0x002462D4
		internal static string <<EMPTY_NAME>>(string A_0)
		{
			int a_ = 1;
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
					A_0 = c.oo0o__o00O._.().FileSystem.GetParentPath(Application.ExecutablePath) + oo0_0OO00O.b("솜철슢스슦\udaa8", a_) + c.oo0o__o00O._.().FileSystem.GetName(A_0);
					if (!File.Exists(A_0))
					{
						return null;
					}
				}
				result = A_0;
			}
			return result;
		}

		// Token: 0x06005202 RID: 20994 RVA: 0x002481A4 File Offset: 0x002463A4
		internal static string <<EMPTY_NAME>>(TimeSpan A_0)
		{
			int a_ = 17;
			string text = "";
			if (A_0.Hours > 0)
			{
				text = Conversions.ToString(A_0.Hours) + oo0_0OO00O.b("寉", a_);
			}
			if (A_0.Minutes > 0)
			{
				text = text + Conversions.ToString(A_0.Minutes) + oo0_0OO00O.b("꯾", a_);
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
				text = text + Conversions.ToString(num) + oo0_0OO00O.b("翕", a_);
			}
			return text;
		}

		// Token: 0x06005203 RID: 20995 RVA: 0x00248280 File Offset: 0x00246480
		internal static void <<EMPTY_NAME>>(ref string A_0, ref string A_1)
		{
			int a_ = 13;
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
			A_0 = Microsoft.VisualBasic.Strings.Format(num, oo0_0OO00O.b("馨鮪鶬龮膰莲薴螶", a_));
			A_1 = Microsoft.VisualBasic.Strings.Format(num2, oo0_0OO00O.b("馨鮪鶬龮膰莲薴螶", a_));
		}

		// Token: 0x06005204 RID: 20996 RVA: 0x00248320 File Offset: 0x00246520
		internal static string <<EMPTY_NAME>>(short A_0, short A_1, bool A_2)
		{
			int a_ = 18;
			string result;
			if (!O00O0_oo_.O.OoOOO0_O_o.())
			{
				result = "";
			}
			else
			{
				byte[] array = new byte[(int)(A_1 - 1 + 1)];
				if (O00O0_oo_.YRead(ref array[0], A_0, A_1, oo0_0OO00O.b("鮭薯讱足覆惡", a_), oo0_0OO00O.b("肵肷覹辻", a_), O00O0_oo_.O00oO_.0.) == 0)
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

		// Token: 0x06005205 RID: 20997 RVA: 0x002483A8 File Offset: 0x002465A8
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

		// Token: 0x06005206 RID: 20998 RVA: 0x002483FC File Offset: 0x002465FC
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

		// Token: 0x06005207 RID: 20999 RVA: 0x00248440 File Offset: 0x00246640
		internal static bool <<EMPTY_NAME>>(Assembly A_0, string A_1, object[] A_2, bool A_3 = false, string A_4 = "", bool A_5 = false)
		{
			int a_ = 3;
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
				if (O00O0_oo_.OoO.oO0OO. && A_0.FullName.IndexOf(oo0_0OO00O.b("놞첢힤쪦螨", a_), StringComparison.CurrentCultureIgnoreCase) > 0)
				{
					text = OooOOo.o_o_.O_.(text);
				}
				MethodInfo method = A_0.GetType(oo0_0OO00O.b("쪞튠욢힤욨쾪좬", a_)).GetMethod(text);
				if (Operators.CompareString(A_1, oo0_0OO00O.b("첞\ud8a0킢톤슦쒨즬쎮풰", a_), true) == 0 && o00O_O.O_o_O0000.O0_o.(1, 99) == o00O_O.O_o_O0000.O0_o.(1, 99) && OO_00oOO.SystemReady && !o_0_oOO__.Oo0.0o.() && !O00O0_oo_.oO_oOoOO0o.O.)
				{
					O0_0_O__.o_0O_0oo.oo0.();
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
					if (A_1.IndexOf(oo0_0OO00O.b("삞", a_)) > 0)
					{
						A_1 = A_1.Substring(0, A_1.IndexOf(oo0_0OO00O.b("삞", a_)));
					}
					if (Operators.CompareString(A_4, "", true) > 0)
					{
						A_1 = A_4 + oo0_0OO00O.b("뎞", a_) + A_1;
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

		// Token: 0x06005208 RID: 21000 RVA: 0x00248600 File Offset: 0x00246800
		internal static string <<EMPTY_NAME>>(string A_0, DataSet A_1 = null)
		{
			int a_ = 9;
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
			if (A_0.StartsWith(oo0_0OO00O.b("\udea4", a_)) && A_0.EndsWith(oo0_0OO00O.b("", a_)))
			{
				int num = A_0.LastIndexOf(oo0_0OO00O.b("ﺤ", a_));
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
				string a_3 = o_0_oOO__.oO._0o_O0oOo.(text);
				result = o__Oo__OOO0_.oo00__O0_._oO.(A_0, a_2, a_3);
			}
			else
			{
				result = o__Oo__OOO0_.oo00__O0_._oO.(A_0, a_2, o0oO0O0_0__.O_00_.0_0o_.(A_1));
			}
			return result;
		}

		// Token: 0x06005209 RID: 21001 RVA: 0x002486F4 File Offset: 0x002468F4
		internal static string <<EMPTY_NAME>>(string A_0)
		{
			int a_ = 16;
			string a_2 = O00O0_oo_.O.oO__o.();
			if (A_0.StartsWith(oo0_0OO00O.b("", a_)) && A_0.EndsWith(oo0_0OO00O.b("", a_)))
			{
				a_2 = Ooo_.O._00o.(O00O0_oo_.OooOo0._OooOoo., O00O0_oo_.O.oO__o.().Substring(0, 5)).Substring(0, 5);
				A_0 = A_0.TrimStart(new char[]
				{
					'['
				}).TrimEnd(new char[]
				{
					']'
				});
			}
			return o__Oo__OOO0_.oo00__O0_._oO.(A_0, oo0_0OO00O.b("嶺\uddad햯삱쎵횷\ud9b9좻ힽ꾿곁", a_), a_2);
		}

		// Token: 0x0600520A RID: 21002 RVA: 0x00248794 File Offset: 0x00246994
		internal static DataTable <<EMPTY_NAME>>()
		{
			int a_ = 14;
			DataTable dataTable = null;
			if (O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O0o.oOooOO___O.()].Rows.Count == 0)
			{
				OooOOoOOo.OOO._OO_.();
			}
			DataRow dataRow = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Rows.Find(new object[]
			{
				oo0_0OO00O.b("ﾩ\udfab쮭슯", a_),
				oooOo.o0_0_o00._.
			});
			bool flag;
			if (dataRow != null && Operators.CompareString(dataRow[oo0_0OO00O.b("쎫삭횯\udbb1펳", a_)].ToString(), oo0_0OO00O.b("鮩", a_), true) == 0)
			{
				flag = true;
			}
			if (flag)
			{
				string text = "";
				string text2 = "";
				DataRow dataRow2 = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Rows.Find(new object[]
				{
					oo0_0OO00O.b("ﾩ\udfab쮭슯", a_),
					oooOo.Oo_o_0_._.
				});
				if (dataRow2 != null)
				{
					text = dataRow2[oo0_0OO00O.b("쎫삭횯\udbb1펳", a_)].ToString();
				}
				dataRow2 = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Rows.Find(new object[]
				{
					oo0_0OO00O.b("ﾩ\udfab쮭슯", a_),
					oooOo.o__0._0o_00.
				});
				if (dataRow2 != null)
				{
					text2 = dataRow2[oo0_0OO00O.b("쎫삭횯\udbb1펳", a_)].ToString();
				}
				if (!text2.StartsWith(oo0_0OO00O.b("", a_)))
				{
					text2 = oo0_0OO00O.b("", a_) + text2 + oo0_0OO00O.b("", a_);
				}
				if (Operators.CompareString(text, "", true) > 0 && Operators.CompareString(text2, "", true) > 0)
				{
					if (O00O0_oo_.O.o0o_.().ContainsKey(text))
					{
						dataTable = new DataTable();
						OleDbDataAdapter oleDbDataAdapter;
						if (O__OO0__O.OO_.0oo00Oo0O_.(O00O0_oo_.O.o0o_.()[text]))
						{
							oleDbDataAdapter = new OleDbDataAdapter(oo0_0OO00O.b("囹즫슭햯톱삳隵銷骹請첽꾿꿁", a_) + text2, O00O0_oo_.O.o0o_.()[text]);
						}
						else
						{
							oleDbDataAdapter = new OleDbDataAdapter(oo0_0OO00O.b("囹즫슭햯톱삳隵銷骹請첽꾿꿁", a_) + text2, O00O0_oo_.O.o0o_.()[text]);
						}
						oleDbDataAdapter.Fill(dataTable);
						O__OO0__O.oO_OO0.OOoOO.(oleDbDataAdapter);
						dataTable.ExtendedProperties.Add(oo0_0OO00O.b("춫\udaad톯킳ힵ좷캹\ud9bb첽", a_), oleDbDataAdapter);
					}
					else if (Operators.CompareString(text, "", true) > 0 && Operators.CompareString(text2, "", true) > 0 && O00O0_oo_.oo___O0OO.0.().ContainsKey(text))
					{
						OO00OOO oo00OOO = O00O0_oo_.oo___O0OO.0.()[text];
						string a_2;
						if (oo00OOO.Oo.o00. == DataServerTypeEnum.Oracle)
						{
							a_2 = oo0_0OO00O.b("囹즫슭햯톱삳隵銷骹請첽꾿꿁", a_) + text2;
						}
						else
						{
							a_2 = oo0_0OO00O.b("囹즫슭햯톱삳隵銷骹請첽꾿꿁", a_) + text2;
						}
						HttpClient httpClient = oo00OOO.o_.O0O_O0o0.();
						httpClient.FormData[oo0_0OO00O.b("쾫\udaad\ud9af\uddb1\udab3", a_)] = 1.ToString();
						httpClient.Select = a_2;
						dataTable = httpClient.GetBaseDataTable();
						DataTable dataTable2 = new DataTable(dataTable, null, null, text2, null);
						dataTable2.ConnectionName = text;
						dataTable2.DataServer = httpClient.O_.OO_00O0o.;
						dataTable2.UpdateServer = httpClient.O_.OO_00O0o.;
						dataTable2.UpdateColumns = (List<string>)dataTable.ExtendedProperties[oo0_0OO00O.b("ﾩ\udcab쪭톯욱톳ힷ횹즻펽꺿뇁", a_)];
						dataTable.ExtendedProperties.Clear();
						dataTable.ExtendedProperties.Add(oo0_0OO00O.b("ﶩ즫청슱킳ힵ첷\udfb9캻", a_), dataTable2);
					}
					foreach (DataRow dataRow3 in O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O0o.oOooOO___O.()].Select(oo0_0OO00O.b("힭삯ힱ隵薷骹", a_) + Conversions.ToString(0) + oo0_0OO00O.b("誩\udcad邯쾵좷\udfb9麽ﶿ", a_) + Conversions.ToString(1)))
					{
						DataRow dataRow4 = dataTable.NewRow();
						dataRow4[oo0_0OO00O.b("춫쎭햯", a_)] = RuntimeHelpers.GetObjectValue(dataRow3[oo0_0OO00O.b("춫쎭햯", a_)]);
						dataRow4[oo0_0OO00O.b("ﺩ햫\udead햯", a_)] = RuntimeHelpers.GetObjectValue(dataRow3[oo0_0OO00O.b("ﺩ햫\udead햯", a_)]);
						dataRow4[oo0_0OO00O.b("쎫삭횯\udbb1펳", a_)] = RuntimeHelpers.GetObjectValue(dataRow3[oo0_0OO00O.b("쎫삭횯\udbb1펳", a_)]);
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

		// Token: 0x0600520B RID: 21003 RVA: 0x00248C94 File Offset: 0x00246E94
		internal static void <<EMPTY_NAME>>(string A_0, DataTable A_1)
		{
			int a_ = 17;
			DataRow dataRow = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Rows.Find(new object[]
			{
				oo0_0OO00O.b("\udcae풰솲", a_),
				oooOo.o0_0_o00._.
			});
			if (dataRow != null && Operators.CompareString(dataRow[oo0_0OO00O.b("삮\udfb0햲\udcb4킶", a_)].ToString(), oo0_0OO00O.b("鲬", a_), true) == 0)
			{
				string text = "";
				string text2 = "";
				DataRow dataRow2 = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Rows.Find(new object[]
				{
					oo0_0OO00O.b("\udcae풰솲", a_),
					oooOo.Oo_o_0_._.
				});
				if (dataRow2 != null)
				{
					text = dataRow2[oo0_0OO00O.b("삮\udfb0햲\udcb4킶", a_)].ToString();
					if (O00O0_oo_.O.o0o_.().ContainsKey(text))
					{
						dataRow2 = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Rows.Find(new object[]
						{
							oo0_0OO00O.b("\udcae풰솲", a_),
							oooOo.o__0._0o_00.
						});
						if (dataRow2 != null)
						{
							text2 = dataRow2[oo0_0OO00O.b("삮\udfb0햲\udcb4킶", a_)].ToString();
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
								oo0_0OO00O.b("ﺬ쪮\uddb0횲횴쎶馸醺鶼料돀곂꣄", a_),
								text2,
								oo0_0OO00O.b("趬\ud8ae\ud9b0횲잴튶馸\udcbc튾꓀", a_),
								A_0,
								oo0_0OO00O.b("説", a_)
							}), O00O0_oo_.O.o0o_.()[text]);
						}
						else
						{
							oleDbDataAdapter = new OleDbDataAdapter(string.Concat(new string[]
							{
								oo0_0OO00O.b("ﺬ쪮\uddb0횲횴쎶馸醺鶼料돀곂꣄鋈", a_),
								text2,
								oo0_0OO00O.b("辮\udbb2킴얶\udcb8鮺ꃀ껂ꃄ髆", a_),
								A_0,
								oo0_0OO00O.b("説", a_)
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
								oo0_0OO00O.b("ﺬ쪮\uddb0횲횴쎶馸醺鶼料돀곂꣄", a_),
								text2,
								oo0_0OO00O.b("趬\ud8ae\ud9b0횲잴튶馸\udcbc튾꓀", a_),
								A_0,
								oo0_0OO00O.b("説", a_)
							});
						}
						else
						{
							a_2 = string.Concat(new string[]
							{
								oo0_0OO00O.b("ﺬ쪮\uddb0횲횴쎶馸醺鶼料돀곂꣄鋈", a_),
								text2,
								oo0_0OO00O.b("辮\udbb2킴얶\udcb8鮺ꃀ껂ꃄ髆", a_),
								A_0,
								oo0_0OO00O.b("説", a_)
							});
						}
						HttpClient httpClient = oo00OOO.o_.O0O_O0o0.();
						httpClient.Select = a_2;
						httpClient.FormData[oo0_0OO00O.b("첮얰\udab2\udab4\ud9b6", a_)] = 2.ToString();
						httpClient.FormData[oo0_0OO00O.b("좮\udfb0\udcb2잴튶\ud8ba햼\udabe곀ꋂ", a_)] = oo0_0OO00O.b("怜\uddae쒰횲", a_);
						dataTable = httpClient.GetBaseDataTable();
					}
					if (dataTable.Rows.Count > 0)
					{
						dataRow2 = dataTable.Rows[0];
						DataRow[] array = A_1.Select(oo0_0OO00O.b("킰\udeb2킴馸蚺鶼颾", a_) + A_0 + oo0_0OO00O.b("説", a_));
						if (array.Length == 0)
						{
							A_1.ImportRow(dataRow2);
							return;
						}
						array[0][oo0_0OO00O.b("삮\udfb0햲\udcb4킶", a_)] = RuntimeHelpers.GetObjectValue(dataRow2[oo0_0OO00O.b("삮\udfb0햲\udcb4킶", a_)]);
						if (OO_00oOO.Users.OOO_000.__OO0..ContainsKey(array[0]))
						{
							OO_00oOO.Users.OOO_000.__OO0..Remove(array[0]);
						}
					}
				}
			}
		}

		// Token: 0x0600520C RID: 21004 RVA: 0x002490D0 File Offset: 0x002472D0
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

		// Token: 0x0600520D RID: 21005 RVA: 0x002491F8 File Offset: 0x002473F8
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

		// Token: 0x0600520E RID: 21006 RVA: 0x002492CC File Offset: 0x002474CC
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

		// Token: 0x0600520F RID: 21007 RVA: 0x00249428 File Offset: 0x00247628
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

		// Token: 0x06005210 RID: 21008 RVA: 0x00249568 File Offset: 0x00247768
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

		// Token: 0x06005211 RID: 21009 RVA: 0x00249750 File Offset: 0x00247950
		internal static bool <<EMPTY_NAME>>(ProjectProperty A_0)
		{
			return OO_00oOO.ModifierKey == Keys.Control;
		}

		// Token: 0x06005212 RID: 21010 RVA: 0x0024975E File Offset: 0x0024795E
		internal static Office2007Renderer <<EMPTY_NAME>>()
		{
			if (O00O0_oo_.o_.OoO_0O. == null)
			{
				O00O0_oo_.o_.OoO_0O. = new Office2007Renderer();
			}
			return O00O0_oo_.o_.OoO_0O.;
		}

		// Token: 0x06005213 RID: 21011 RVA: 0x00249778 File Offset: 0x00247978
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

		// Token: 0x06005214 RID: 21012 RVA: 0x00249888 File Offset: 0x00247A88
		internal static void <<EMPTY_NAME>>(C1PrintPreviewDialog A_0)
		{
			int a_ = 11;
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
											if (Operators.CompareString(toolStripItem.Name, oo0_0OO00O.b("얦\udda8얪욮\uddb0횲횶쾸\udeba", a_), true) == 0 || Operators.CompareString(toolStripItem.Name, oo0_0OO00O.b("얦\udda8얪ﶬ\uddae\ud8b0\uddb2솴", a_), true) == 0)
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

		// Token: 0x06005215 RID: 21013 RVA: 0x00249A7C File Offset: 0x00247C7C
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

		// Token: 0x06005216 RID: 21014 RVA: 0x00249AA8 File Offset: 0x00247CA8
		internal static string <<EMPTY_NAME>>()
		{
			int a_ = 8;
			if (!OO_00oOO.FileSys.DirectoryExists(OO_00oOO.ProjectPath + oo0_0OO00O.b("쎥얧\udaa9ﺫ쮭삯\uddb1욳습ﺷ펹킻\udbbd뎿黁", a_)))
			{
				OO_00oOO.FileSys.CreateDirectory(OO_00oOO.ProjectPath + oo0_0OO00O.b("쎥얧\udaa9ﺫ쮭삯\uddb1욳습ﺷ펹킻\udbbd뎿黁", a_));
			}
			return OO_00oOO.ProjectPath + oo0_0OO00O.b("쎥얧\udaa9ﺫ쮭삯\uddb1욳습ﺷ펹킻\udbbd뎿黁", a_);
		}

		// Token: 0x06005217 RID: 21015 RVA: 0x00249B1C File Offset: 0x00247D1C
		internal static string <<EMPTY_NAME>>()
		{
			int a_ = 12;
			return c.oo0o__o00O._.().FileSystem.GetParentPath(Application.ExecutablePath) + oo0_0OO00O.b("", a_);
		}

		// Token: 0x06005218 RID: 21016 RVA: 0x00249B5C File Offset: 0x00247D5C
		public static void <<EMPTY_NAME>>()
		{
			int a_ = 18;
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
						string directory = fileInfo.DirectoryName + oo0_0OO00O.b("", a_) + Path.GetFileNameWithoutExtension(text) + oo0_0OO00O.b("肭횯\udbb1\ud8b3펵쮷", a_);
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

		// Token: 0x06005219 RID: 21017 RVA: 0x00249D00 File Offset: 0x00247F00
		internal static bool <<EMPTY_NAME>>()
		{
			return AppDomain.CurrentDomain.DomainManager != null;
		}

		// Token: 0x040021B4 RID: 8628
		internal static string <<EMPTY_NAME>>;

		// Token: 0x040021B5 RID: 8629
		internal static bool <<EMPTY_NAME>>;

		// Token: 0x040021B6 RID: 8630
		internal static bool <<EMPTY_NAME>>;

		// Token: 0x040021B7 RID: 8631
		private static DataSet <<EMPTY_NAME>>;

		// Token: 0x040021B8 RID: 8632
		private static DataSet <<EMPTY_NAME>>;

		// Token: 0x040021B9 RID: 8633
		private static OleDbConnection <<EMPTY_NAME>>;

		// Token: 0x040021BA RID: 8634
		private static Dictionary<string, OOOoO__0_o0> <<EMPTY_NAME>>;

		// Token: 0x040021BB RID: 8635
		private static List<OOOoO__0_o0> <<EMPTY_NAME>>;

		// Token: 0x040021BC RID: 8636
		private static Dictionary<string, OleDbConnection> <<EMPTY_NAME>>;

		// Token: 0x040021BD RID: 8637
		private static Dictionary<string, OoOO00> <<EMPTY_NAME>>;

		// Token: 0x040021BE RID: 8638
		private static Dictionary<string, OO00OOO> <<EMPTY_NAME>>;

		// Token: 0x040021BF RID: 8639
		private static Dictionary<string, O0_OOOO> <<EMPTY_NAME>>;

		// Token: 0x040021C0 RID: 8640
		private static ImageList <<EMPTY_NAME>>;

		// Token: 0x040021C1 RID: 8641
		private static oOOoO0oO__0o <<EMPTY_NAME>>;

		// Token: 0x040021C2 RID: 8642
		private static o_000O_O00_ <<EMPTY_NAME>>;

		// Token: 0x040021C3 RID: 8643
		private static Oo_o0OO_0O_ <<EMPTY_NAME>>;

		// Token: 0x040021C4 RID: 8644
		private static OoO0o <<EMPTY_NAME>>;

		// Token: 0x040021C5 RID: 8645
		private static O_o_ <<EMPTY_NAME>>;

		// Token: 0x040021C6 RID: 8646
		private static o_o_OOO_ <<EMPTY_NAME>>;

		// Token: 0x040021C7 RID: 8647
		private static OoOo0 <<EMPTY_NAME>>;

		// Token: 0x040021C8 RID: 8648
		private static O_O_ooo <<EMPTY_NAME>>;

		// Token: 0x040021C9 RID: 8649
		private static ooo0__ <<EMPTY_NAME>>;

		// Token: 0x040021CA RID: 8650
		private static Oo000____ <<EMPTY_NAME>>;

		// Token: 0x040021CB RID: 8651
		private static o0_O_O0_0OOo <<EMPTY_NAME>>;

		// Token: 0x040021CC RID: 8652
		internal static readonly string <<EMPTY_NAME>>;

		// Token: 0x040021CD RID: 8653
		internal static string <<EMPTY_NAME>>;

		// Token: 0x040021CE RID: 8654
		internal static Assembly <<EMPTY_NAME>>;

		// Token: 0x040021CF RID: 8655
		internal static bool <<EMPTY_NAME>>;

		// Token: 0x040021D0 RID: 8656
		internal static bool <<EMPTY_NAME>>;

		// Token: 0x040021D1 RID: 8657
		internal static ProjectProperty <<EMPTY_NAME>>;

		// Token: 0x040021D2 RID: 8658
		internal static Assembly <<EMPTY_NAME>>;

		// Token: 0x040021D3 RID: 8659
		internal static Image <<EMPTY_NAME>>;

		// Token: 0x040021D4 RID: 8660
		internal static Image <<EMPTY_NAME>>;

		// Token: 0x040021D5 RID: 8661
		internal static bool <<EMPTY_NAME>>;

		// Token: 0x040021D6 RID: 8662
		internal static DataTable <<EMPTY_NAME>>;

		// Token: 0x040021D7 RID: 8663
		internal static List<string> <<EMPTY_NAME>>;

		// Token: 0x040021D8 RID: 8664
		internal static int <<EMPTY_NAME>>;

		// Token: 0x040021D9 RID: 8665
		internal static bool <<EMPTY_NAME>>;

		// Token: 0x040021DA RID: 8666
		internal static RibbonButton <<EMPTY_NAME>>;

		// Token: 0x040021DB RID: 8667
		private static string <<EMPTY_NAME>>;

		// Token: 0x040021DC RID: 8668
		internal static string <<EMPTY_NAME>>;

		// Token: 0x040021DD RID: 8669
		internal static List<string> <<EMPTY_NAME>>;

		// Token: 0x040021DE RID: 8670
		internal static string <<EMPTY_NAME>>;

		// Token: 0x040021DF RID: 8671
		internal static string <<EMPTY_NAME>>;

		// Token: 0x040021E0 RID: 8672
		internal static string <<EMPTY_NAME>>;

		// Token: 0x040021E1 RID: 8673
		internal static bool <<EMPTY_NAME>>;

		// Token: 0x040021E2 RID: 8674
		internal static bool <<EMPTY_NAME>>;

		// Token: 0x040021E3 RID: 8675
		internal static Assembly <<EMPTY_NAME>>;

		// Token: 0x040021E4 RID: 8676
		internal static o\u3002\u3000\u3000O\u3002 <<EMPTY_NAME>>;

		// Token: 0x040021E5 RID: 8677
		internal static Office2007Renderer <<EMPTY_NAME>>;

		// Token: 0x040021E6 RID: 8678
		internal static bool <<EMPTY_NAME>>;

		// Token: 0x040021E7 RID: 8679
		internal static Dictionary<string, Bitmap> <<EMPTY_NAME>>;

		// Token: 0x040021E8 RID: 8680
		internal static Bitmap <<EMPTY_NAME>>;

		// Token: 0x040021E9 RID: 8681
		internal static O\u3000\u3002\u3002\u3002 <<EMPTY_NAME>>;

		// Token: 0x040021EA RID: 8682
		internal static bool <<EMPTY_NAME>>;

		// Token: 0x040021EB RID: 8683
		internal static string <<EMPTY_NAME>>;

		// Token: 0x040021EC RID: 8684
		internal static string <<EMPTY_NAME>>;

		// Token: 0x040021ED RID: 8685
		internal static string <<EMPTY_NAME>>;

		// Token: 0x040021EE RID: 8686
		internal static string <<EMPTY_NAME>>;

		// Token: 0x040021EF RID: 8687
		internal static int <<EMPTY_NAME>>;

		// Token: 0x040021F0 RID: 8688
		internal static Color <<EMPTY_NAME>>;

		// Token: 0x040021F1 RID: 8689
		internal static Color <<EMPTY_NAME>>;

		// Token: 0x040021F2 RID: 8690
		internal static bool <<EMPTY_NAME>>;

		// Token: 0x040021F3 RID: 8691
		internal static oOO000o_ <<EMPTY_NAME>>;

		// Token: 0x040021F4 RID: 8692
		internal static string <<EMPTY_NAME>>;

		// Token: 0x040021F5 RID: 8693
		internal static string <<EMPTY_NAME>>;

		// Token: 0x040021F6 RID: 8694
		private static string <<EMPTY_NAME>>;

		// Token: 0x040021F7 RID: 8695
		private static string <<EMPTY_NAME>>;

		// Token: 0x040021F8 RID: 8696
		private static Image <<EMPTY_NAME>>;

		// Token: 0x020004E3 RID: 1251
		[EditorBrowsable(EditorBrowsableState.Never)]
		public class DeveloperValider
		{
			// Token: 0x170011BC RID: 4540
			// (get) Token: 0x0600521B RID: 21019 RVA: 0x00249D28 File Offset: 0x00247F28
			// (set) Token: 0x0600521C RID: 21020 RVA: 0x00249D30 File Offset: 0x00247F30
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

			// Token: 0x040021F9 RID: 8697
			private string <<EMPTY_NAME>>;
		}
	}
}
