using System;
using System.Data;
using System.Diagnostics;
using System.Text;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000438 RID: 1080
	[StandardModule]
	internal sealed class o_0_oOO__
	{
		// Token: 0x0600474F RID: 18255 RVA: 0x001D75B0 File Offset: 0x001D57B0
		internal static bool <<EMPTY_NAME>>()
		{
			string oo.0. = null;
			bool result;
			if (Oo0OO_oo.ooo._O00o00.(0, 123, 1011412005, ref oo.0.) == 0)
			{
				o_0_oOO__.Oo.0. = oo.0.;
				result = true;
			}
			else
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06004750 RID: 18256 RVA: 0x001D75E0 File Offset: 0x001D57E0
		internal static bool <<EMPTY_NAME>>(string A_0, int A_1, bool A_2)
		{
			bool result;
			if (!o_0_oOO__.Oo._OOO.())
			{
				result = false;
			}
			else
			{
				byte[] bytes;
				if (A_2)
				{
					bytes = Encoding.Unicode.GetBytes(A_0);
				}
				else
				{
					bytes = Encoding.ASCII.GetBytes(A_0);
				}
				result = (Oo0OO_oo.o0.O0oO0o.(ref bytes, (short)A_1, (short)bytes.Length, "20020317", "91730521", o_0_oOO__.Oo.0.) == 0);
			}
			return result;
		}

		// Token: 0x06004751 RID: 18257 RVA: 0x001D7638 File Offset: 0x001D5838
		internal static string <<EMPTY_NAME>>(int A_0, int A_1, bool A_2)
		{
			string result;
			if (!o_0_oOO__.Oo._OOO.())
			{
				result = "";
			}
			else
			{
				byte[] bytes = new byte[A_1 - 1 + 1];
				if (Oo0OO_oo.oO00OOo_O_.0.(ref bytes, (short)A_0, (short)A_1, "5599ABCD", "FEDC6833", o_0_oOO__.Oo.0.) == 0)
				{
					if (A_2)
					{
						result = Encoding.Unicode.GetString(bytes);
					}
					else
					{
						result = Encoding.ASCII.GetString(bytes);
					}
				}
				else
				{
					result = "";
				}
			}
			return result;
		}

		// Token: 0x06004752 RID: 18258 RVA: 0x001D76A4 File Offset: 0x001D58A4
		internal static int <<EMPTY_NAME>>(int A_0)
		{
			int result;
			int num;
			if (!o_0_oOO__.Oo._OOO.())
			{
				result = A_0;
			}
			else if (Oo0OO_oo.O_O.ooo0_Oo.(A_0, ref num, o_0_oOO__.Oo.0.) == 0)
			{
				result = num;
			}
			else
			{
				result = o00O_O.O_o_O0000.O0_o.(10000, 99999);
			}
			return result;
		}

		// Token: 0x06004753 RID: 18259 RVA: 0x001D76E0 File Offset: 0x001D58E0
		internal static int <<EMPTY_NAME>>(int A_0)
		{
			int result;
			int num;
			if (!o_0_oOO__.Oo._OOO.())
			{
				result = A_0;
			}
			else if (Oo0OO_oo.O_O0O0__o0_.0_.(A_0, ref num, o_0_oOO__.Oo.0.) == 0)
			{
				result = num;
			}
			else
			{
				result = o00O_O.O_o_O0000.O0_o.(10000, 99999);
			}
			return result;
		}

		// Token: 0x06004754 RID: 18260 RVA: 0x001D771C File Offset: 0x001D591C
		internal static void <<EMPTY_NAME>>(ref string A_0, ref string A_1)
		{
			int num;
			int num2;
			if (o_0_oOO__.Oo._OOO.() && Oo0OO_oo.O_00oOoo_O.o.(ref num, ref num2, o_0_oOO__.Oo.0.) == 0)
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
			A_0 = Strings.Format(num, "00000000");
			A_1 = Strings.Format(num2, "00000000");
		}

		// Token: 0x06004755 RID: 18261 RVA: 0x001D77A0 File Offset: 0x001D59A0
		internal static DateTime <<EMPTY_NAME>>()
		{
			if (o_0_oOO__.Oo._OOO.())
			{
				try
				{
					string a_ = "";
					string a_2 = "";
					string text = o_0_oOO__.o0.0oO0.(1800, 50, false).Trim();
					o_0_oOO__.o0.0oO0.(ref a_, ref a_2);
					text = o__Oo__OOO0_.oo00__O0_._oO.(text, a_, a_2);
					return new DateTime(Conversions.ToInteger(text.Substring(0, 4)), Conversions.ToInteger(text.Substring(4, 2)), Conversions.ToInteger(text.Substring(6, 2)));
				}
				catch (Exception ex)
				{
					MessageBox.Show(O00O0_oo_.oO._oo0.(), "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					return DateTime.Today.AddDays(-100.0);
				}
			}
			return DateTime.Today.AddDays(-100.0);
		}

		// Token: 0x06004756 RID: 18262 RVA: 0x001D787C File Offset: 0x001D5A7C
		internal static bool <<EMPTY_NAME>>()
		{
			string text = "";
			string text2 = "";
			o_0_oOO__.o0.0oO0.(ref text, ref text2);
			string text3 = o_0_oOO__.o0.0oO0.(1850, 75, false).Trim();
			if (Operators.CompareString(text3, "", true) > 0)
			{
				text3 = o__Oo__OOO0_.oo00__O0_._oO.(text3, text, text2);
			}
			string text4 = text + text2;
			text4 = o__Oo__OOO0_.MD5Encrypt(text4).Substring(0, 16);
			return Operators.CompareString(text3, text4, true) == 0;
		}

		// Token: 0x06004757 RID: 18263 RVA: 0x001D78EC File Offset: 0x001D5AEC
		internal static bool <<EMPTY_NAME>>()
		{
			string text = "integer";
			if (!o_0_oOO__.Oo._OOO.())
			{
			}
			string text2 = null;
			string strToHash;
			if (Oo0OO_oo.ooo._O00o00.(text, ref text2, o_0_oOO__.Oo.0.) == 0)
			{
				strToHash = text2.ToString();
			}
			else
			{
				strToHash = text;
			}
			return Operators.CompareString(o__Oo__OOO0_.MD5Encrypt(strToHash), "tyr4CJXAlbeZlLvWONeM0g==", true) == 0;
		}

		// Token: 0x06004758 RID: 18264 RVA: 0x001D7938 File Offset: 0x001D5B38
		internal static string <<EMPTY_NAME>>(string A_0)
		{
			if (!o_0_oOO__.Oo._OOO.())
			{
			}
			string text = null;
			string result;
			if (Oo0OO_oo.ooo._O00o00.(A_0, ref text, o_0_oOO__.Oo.0.) == 0)
			{
				result = text;
			}
			else
			{
				result = o00O_O.oo0.0o0_0.(A_0.Length);
			}
			return result;
		}

		// Token: 0x06004759 RID: 18265 RVA: 0x001D7970 File Offset: 0x001D5B70
		internal static string <<EMPTY_NAME>>()
		{
			string str = null;
			string str2 = null;
			o_0_oOO__.o0.0oO0.(ref str, ref str2);
			string text = str + str2;
			return Strings.Format(Conversions.ToLong((Conversions.ToLong(O__OO0__O.O.__.(text)) ^ Conversions.ToLong(text)).ToString().PadRight(16, '0').Substring(0, 16)), "0000-0000-0000-0000");
		}

		// Token: 0x0600475A RID: 18266 RVA: 0x001D79D4 File Offset: 0x001D5BD4
		internal static bool <<EMPTY_NAME>>(int A_0)
		{
			bool result;
			if (!o_0_oOO__.Oo._OOO.())
			{
				try
				{
					string tempFileName = OO_00oOO.FileSys.GetTempFileName();
					OO_00oOO.FileSys.DeleteFile(tempFileName);
					ShareLibriay.Network.DownloadFile("http://www.foxtable.com/update/eval.txt", tempFileName, "", "", false, 5000, false);
					if (OO_00oOO.FileSys.FileExists(tempFileName))
					{
						string text = OO_00oOO.FileSys.ReadAllText(tempFileName, Encoding.Default);
						OO_00oOO.FileSys.DeleteFile(tempFileName);
						string[] array = text.Split(new char[]
						{
							'|'
						});
						if (array.Length == 3)
						{
							DateTime dateTime;
							DateTime.TryParse(array[0], out dateTime);
							DateTime t = Conversions.ToDate(OO_00oOO.ApplicationVertion());
							if (DateTime.Compare(dateTime, t) <= 0)
							{
								if (A_0 != 4)
								{
									MessageBox.Show("您正在使用的Foxtable已经是最新版本！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
								}
								return true;
							}
							if (MessageBox.Show(array[1].Replace("{0}", Strings.Format(dateTime, "yyyy-MM-dd")), "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
							{
								Process.Start("iexplore.exe", array[2]);
								return true;
							}
						}
					}
				}
				catch (Exception a_)
				{
					if (A_0 == 1)
					{
						O0_0_O__.o0OOo__._o.(a_, "");
					}
				}
				result = false;
			}
			else
			{
				DateTime dateTime2 = Conversions.ToDate(OO_00oOO.ApplicationVertion());
				new Process();
				int value = Conversions.ToInteger(Interaction.IIf(Operators.CompareString(OO_00oOO.IssueName(), "开发版", true) == 0, 1, 0));
				string text2 = O_0_O_00_.OO00o0O.O0.();
				string text3 = O_0_O_00_.oO0o._oo0oO.();
				string str = null;
				string str2 = null;
				o_0_oOO__.o0.0oO0.(ref str, ref str2);
				string text4 = str + str2;
				string text5;
				if (Operators.CompareString(o_0_oOO__.oO._0o_O0oOo.("hubiao2012"), "F330056DB66FD827313200", true) == 0)
				{
					text5 = (Conversions.ToLong(O__OO0__O.O.__.(text4)) ^ Conversions.ToLong(text4)).ToString();
					text5 = text5.PadRight(16, '0').Substring(0, 16);
					text5 = Strings.Format(Conversions.ToLong(text5), "0000-0000-0000-0000");
				}
				else
				{
					text5 = "{" + Strings.Format(Conversions.ToLong(text4), "0000-0000-0000-0000") + "}";
				}
				if (A_0 == 2)
				{
					text3 = "$" + text3;
				}
				else if (A_0 == 3)
				{
					text3 = "$$" + text3;
				}
				else if (A_0 == 4)
				{
					text3 = "$$$" + text3;
				}
				try
				{
					string text6 = string.Concat(new string[]
					{
						"http://www.foxtable.com/verify/Verify.aspx?lx=",
						Conversions.ToString(value),
						"&bh=",
						text5,
						"&jqm=",
						text2,
						"&zcm=",
						text3,
						"&bb=",
						Conversions.ToString(dateTime2),
						"&rt=4"
					});
					DateTime dateTime3;
					if (DateTime.TryParse(new HttpClient(text6).GetData(true), out dateTime3))
					{
						if (DateTime.Compare(dateTime2, dateTime3) >= 0)
						{
							if (A_0 == 1)
							{
								MessageBox.Show("您正在使用的Foxtable已经是最新版本！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
							}
							return true;
						}
						if (MessageBox.Show("Foxtable的最新版本" + Strings.Format(dateTime3, "yyyy-MM-dd") + "已经发布, 是否现在下载？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1, MessageBoxOptions.ServiceNotification) == DialogResult.Yes)
						{
							text6 = string.Concat(new string[]
							{
								"http://www.foxtable.com/verify/Verify.aspx?lx=",
								Conversions.ToString(value),
								"&bh=",
								text5,
								"&jqm=",
								text2,
								"&zcm=",
								text3,
								"&bb=",
								Conversions.ToString(dateTime2),
								"&rt=1"
							});
							Process.Start("iexplore.exe", text6);
							return true;
						}
					}
				}
				catch (Exception a_2)
				{
					if (A_0 == 1)
					{
						O0_0_O__.o0OOo__._o.(a_2, "");
					}
				}
				result = false;
			}
			return result;
		}

		// Token: 0x0600475B RID: 18267 RVA: 0x001D7DE8 File Offset: 0x001D5FE8
		internal static int <<EMPTY_NAME>>()
		{
			int num2;
			short num = (short)num2;
			bool flag = Oo0OO_oo.o_OoO._oO0O0.(ref num, o_0_oOO__.Oo.0.) != 0;
			num2 = (int)num;
			int result;
			if (flag)
			{
				result = 0;
			}
			else
			{
				result = num2;
			}
			return result;
		}

		// Token: 0x0600475C RID: 18268 RVA: 0x001D7E10 File Offset: 0x001D6010
		internal static string <<EMPTY_NAME>>(string A_0)
		{
			if (!o_0_oOO__.Oo._OOO.())
			{
			}
			string text = null;
			string result;
			if (Oo0OO_oo.Oo0_o_.0_o.(A_0, ref text, o_0_oOO__.Oo.0.) == 0)
			{
				result = text;
			}
			else
			{
				result = A_0;
			}
			return result;
		}

		// Token: 0x0600475D RID: 18269 RVA: 0x001D7E40 File Offset: 0x001D6040
		internal static bool <<EMPTY_NAME>>()
		{
			if (o_0_oOO__.a == BooleanEnum.Default)
			{
				if (Operators.CompareString(O00O0_oo_.O__o00o0.Ooo..AdvancedHid, "", true) == 0 || Operators.CompareString(O00O0_oo_.O__o00o0.Ooo..AdvancedREG, "", true) == 0)
				{
					o_0_oOO__.a = BooleanEnum.False;
				}
				else
				{
					DataRow dataRow = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Rows.Find(new object[]
					{
						"AdvancedHID",
						oooOo.ooo_oo.O0.
					});
					if (dataRow == null || Operators.CompareString(dataRow["Config"].ToString(), O00O0_oo_.O__o00o0.Ooo..AdvancedHid, true) != 0)
					{
						o_0_oOO__.a = BooleanEnum.False;
					}
					else
					{
						dataRow = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Rows.Find(new object[]
						{
							"AdvanceREG",
							oooOo.oOOO_o_.OO_.
						});
						if (dataRow == null || Operators.CompareString(dataRow["Config"].ToString(), O00O0_oo_.O__o00o0.Ooo..AdvancedREG, true) != 0)
						{
							o_0_oOO__.a = BooleanEnum.False;
						}
						else if (new OooOOoOOo.O0O_O0O().O0_.o___0.())
						{
							o_0_oOO__.a = BooleanEnum.True;
						}
						else
						{
							o_0_oOO__.a = BooleanEnum.False;
						}
					}
				}
			}
			return o_0_oOO__.a == BooleanEnum.True;
		}

		// Token: 0x0600475E RID: 18270 RVA: 0x001D7F83 File Offset: 0x001D6183
		internal static string <<EMPTY_NAME>>()
		{
			return O00O0_oo_.O__o00o0.Ooo..AdvancedHid;
		}

		// Token: 0x0600475F RID: 18271 RVA: 0x001D7F8F File Offset: 0x001D618F
		internal static string <<EMPTY_NAME>>()
		{
			return O00O0_oo_.O__o00o0.Ooo..AdvancedREG;
		}

		// Token: 0x04001D2F RID: 7471
		internal static string <<EMPTY_NAME>>;

		// Token: 0x04001D30 RID: 7472
		private static int <<EMPTY_NAME>> = 1700;

		// Token: 0x04001D31 RID: 7473
		private static int <<EMPTY_NAME>> = 100;

		// Token: 0x04001D32 RID: 7474
		private static int <<EMPTY_NAME>> = 100;

		// Token: 0x04001D33 RID: 7475
		private static int <<EMPTY_NAME>> = 512;

		// Token: 0x04001D34 RID: 7476
		private static BooleanEnum a;
	}
}
