using System;
using System.Diagnostics;
using System.Text;
using System.Windows.Forms;
using Foxtable.My;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000449 RID: 1097
	[StandardModule]
	internal sealed class o_0_oOO__
	{
		// Token: 0x06004A04 RID: 18948 RVA: 0x0020BCCC File Offset: 0x00209ECC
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

		// Token: 0x06004A05 RID: 18949 RVA: 0x0020BCFC File Offset: 0x00209EFC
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

		// Token: 0x06004A06 RID: 18950 RVA: 0x0020BD54 File Offset: 0x00209F54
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

		// Token: 0x06004A07 RID: 18951 RVA: 0x0020BDC0 File Offset: 0x00209FC0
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

		// Token: 0x06004A08 RID: 18952 RVA: 0x0020BDFC File Offset: 0x00209FFC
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

		// Token: 0x06004A09 RID: 18953 RVA: 0x0020BE38 File Offset: 0x0020A038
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

		// Token: 0x06004A0A RID: 18954 RVA: 0x0020BEBC File Offset: 0x0020A0BC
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

		// Token: 0x06004A0B RID: 18955 RVA: 0x0020BF98 File Offset: 0x0020A198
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

		// Token: 0x06004A0C RID: 18956 RVA: 0x0020C008 File Offset: 0x0020A208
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

		// Token: 0x06004A0D RID: 18957 RVA: 0x0020C054 File Offset: 0x0020A254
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

		// Token: 0x06004A0E RID: 18958 RVA: 0x0020C08C File Offset: 0x0020A28C
		internal static string <<EMPTY_NAME>>()
		{
			string str = null;
			string str2 = null;
			o_0_oOO__.o0.0oO0.(ref str, ref str2);
			string text = str + str2;
			return Strings.Format(Conversions.ToLong((Conversions.ToLong(O__OO0__O.O.__.(text)) ^ Conversions.ToLong(text)).ToString().PadRight(16, '0').Substring(0, 16)), "0000-0000-0000-0000");
		}

		// Token: 0x06004A0F RID: 18959 RVA: 0x0020C0F0 File Offset: 0x0020A2F0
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

		// Token: 0x06004A10 RID: 18960 RVA: 0x0020C504 File Offset: 0x0020A704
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

		// Token: 0x06004A11 RID: 18961 RVA: 0x0020C52C File Offset: 0x0020A72C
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

		// Token: 0x06004A12 RID: 18962 RVA: 0x0020C55C File Offset: 0x0020A75C
		internal static bool <<EMPTY_NAME>>()
		{
			int num;
			bool result;
			int num4;
			object obj;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				string text = o_0_oOO__.o0.0oO0.(1600, 50, false).Trim();
				IL_1D:
				num2 = 3;
				string text2 = "";
				IL_26:
				num2 = 4;
				string text3 = "";
				IL_2F:
				num2 = 5;
				o_0_oOO__.o0.0oO0.(ref text2, ref text3);
				IL_3A:
				num2 = 6;
				text = text.Replace("?", "").Trim();
				IL_54:
				num2 = 7;
				if (Operators.CompareString(text, "", true) <= 0 || text.Length != 34 || text.IndexOf('\0') >= 0)
				{
					goto IL_B7;
				}
				IL_7C:
				num2 = 8;
				if (Operators.CompareString(text, o_0_oOO__.oO._0o_O0oOo.(text2 + text3), true) == 0 && Operators.CompareString(o_0_oOO__.oO._0o_O0oOo.("datasoft"), "E89F1CD11523466200", true) == 0)
				{
					goto IL_DB;
				}
				IL_AD:
				num2 = 9;
				result = false;
				goto IL_21F;
				IL_B7:
				num2 = 11;
				if (Operators.CompareString(o_0_oOO__.oO._0o_O0oOo.("datasoft"), "E89F1CD11523466200", true) == 0)
				{
					goto IL_DB;
				}
				IL_D1:
				num2 = 12;
				result = false;
				goto IL_21F;
				IL_DB:
				num2 = 13;
				text = o_0_oOO__.o0.0oO0.(1650, 50, false).Trim();
				IL_F2:
				num2 = 14;
				text = text.Replace("?", "").Trim();
				IL_10D:
				num2 = 15;
				if (Operators.CompareString(text, "", true) <= 0 || text.Length != 18 || text.IndexOf('\0') >= 0)
				{
					goto IL_17E;
				}
				IL_136:
				num2 = 16;
				DateTime dateTime = o_0_oOO__.o0.0oO0.();
				IL_140:
				num2 = 17;
				string text4 = Strings.Format(dateTime, "yyyyMMdd");
				IL_156:
				num2 = 18;
				text4 = o_0_oOO__.oO._0o_O0oOo.(text4);
				IL_162:
				num2 = 19;
				if (Operators.CompareString(text, text4, true) == 0)
				{
					goto IL_21A;
				}
				IL_174:
				num2 = 20;
				result = false;
				goto IL_21F;
				IL_17E:
				num2 = 22;
				string text5 = o_0_oOO__.o0.0oO0.(1800, 50, false).Trim();
				IL_195:
				num2 = 23;
				text5 = o__Oo__OOO0_.oo00__O0_._oO.(text5, text2, text3);
				IL_1A5:
				num2 = 24;
				DateTime dateTime2 = new DateTime(Conversions.ToInteger(text5.Substring(0, 4)), Conversions.ToInteger(text5.Substring(4, 2)), Conversions.ToInteger(text5.Substring(6, 2)));
				IL_1D9:
				num2 = 25;
				string text6 = Strings.Format(dateTime2, "yyyyMMdd");
				IL_1EF:
				num2 = 26;
				text6 = o_0_oOO__.oO._0o_O0oOo.(text6);
				IL_1FB:
				num2 = 27;
				text6 = text6.PadRight(50);
				IL_209:
				num2 = 28;
				o_0_oOO__.Oo.0.(text6, 1650, false);
				IL_21A:
				num2 = 29;
				result = true;
				IL_21F:
				goto IL_2E9;
				IL_224:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_2AA:
				goto IL_2DE;
				IL_2AC:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_2BC:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_2AC;
			}
			IL_2DE:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_2E9:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
			return result;
		}

		// Token: 0x06004A13 RID: 18963 RVA: 0x0020C878 File Offset: 0x0020AA78
		internal static bool <<EMPTY_NAME>>()
		{
			int num;
			bool result;
			int num4;
			object obj;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				if (o_0_oOO__.Oo.0. != BooleanEnum.Default)
				{
					goto IL_13F;
				}
				IL_13:
				num2 = 3;
				o_0_oOO__.Oo.0. = BooleanEnum.False;
				IL_1B:
				num2 = 4;
				string left = o_0_oOO__.o0.0oO0.(o_0_oOO__.Oo.0. + 225, o_0_oOO__.oo_.o. - 25, false).Trim();
				IL_3D:
				num2 = 5;
				string text = "";
				IL_46:
				num2 = 6;
				string text2 = "";
				IL_4F:
				num2 = 7;
				o_0_oOO__.o0.0oO0.(ref text, ref text2);
				IL_5A:
				num2 = 8;
				string text3 = text + text2;
				IL_67:
				num2 = 9;
				text3 = o__Oo__OOO0_.o__0__.o0o0O_.(text3, text2, text);
				IL_77:
				num2 = 10;
				text3 = Strings.Left(o__Oo__OOO0_.MD5Encrypt(text3), o_0_oOO__.o_0_o._OoO. - 25);
				IL_90:
				num2 = 11;
				if (Operators.CompareString(left, text3, true) != 0)
				{
					goto IL_A8;
				}
				IL_9F:
				num2 = 12;
				o_0_oOO__.Oo.0. = BooleanEnum.True;
				IL_A8:
				num2 = 13;
				if (o_0_oOO__.Oo.0. != BooleanEnum.False)
				{
					goto IL_13F;
				}
				IL_B6:
				num2 = 14;
				DateTime d = o_0_oOO__.o0.0oO0.();
				IL_C0:
				num2 = 15;
				Version version = c.O000OO.O0___.().Info.Version;
				IL_D4:
				num2 = 16;
				DateTime dateTime = new DateTime(version.Major, version.Minor, version.Build);
				IL_F3:
				version = null;
				IL_F6:
				num2 = 18;
				if (DateTime.Compare(DateTime.Today, dateTime.AddDays(-15.0)) < 0 || (d - DateTime.Today).TotalDays <= (double)(10 * o_0_oOO__.O0o0_0_o_O_.__.))
				{
					goto IL_13F;
				}
				IL_136:
				num2 = 19;
				o_0_oOO__.Oo.0. = BooleanEnum.True;
				IL_13F:
				num2 = 20;
				result = (o_0_oOO__.Oo.0. == BooleanEnum.True);
				IL_14B:
				goto IL_1F1;
				IL_150:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_1B2:
				goto IL_1E6;
				IL_1B4:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_1C4:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_1B4;
			}
			IL_1E6:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_1F1:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
			return result;
		}

		// Token: 0x06004A14 RID: 18964 RVA: 0x0020CA9C File Offset: 0x0020AC9C
		internal static string <<EMPTY_NAME>>()
		{
			string text = "";
			string text2 = "";
			o_0_oOO__.o0.0oO0.(ref text, ref text2);
			string text3 = o__Oo__OOO0_.EncryptText(o_0_oOO__.oO._0o_O0oOo.(text + text2), text, text2);
			int num = 4096;
			foreach (char @string in text3)
			{
				num += Strings.Asc(@string);
			}
			return Strings.Format(num % 10000, "").PadLeft(4, '0');
		}

		// Token: 0x06004A15 RID: 18965 RVA: 0x0020CB20 File Offset: 0x0020AD20
		internal static string <<EMPTY_NAME>>()
		{
			int num = Conversions.ToInteger(c.oo0o__o00O._.().Registry.GetValue("HKEY_CURRENT_USER\\Software\\FoxTable", "RegisterCode", 1));
			num = 500 + (Math.Min(Math.Max(1, num), 3) - 1) * 10;
			string result;
			if (Operators.CompareString(o_0_oOO__.o0.0oO0.(num, 1, false), "Y", true) == 0)
			{
				result = o_0_oOO__.o0.0oO0.(num + 1, 4, false);
			}
			else
			{
				result = "0000";
			}
			return result;
		}

		// Token: 0x04001E12 RID: 7698
		internal static string <<EMPTY_NAME>>;

		// Token: 0x04001E13 RID: 7699
		private static int <<EMPTY_NAME>> = 1700;

		// Token: 0x04001E14 RID: 7700
		private static int <<EMPTY_NAME>> = 100;

		// Token: 0x04001E15 RID: 7701
		private static int <<EMPTY_NAME>> = 100;

		// Token: 0x04001E16 RID: 7702
		private static int <<EMPTY_NAME>> = 512;

		// Token: 0x04001E17 RID: 7703
		private static BooleanEnum <<EMPTY_NAME>>;
	}
}
