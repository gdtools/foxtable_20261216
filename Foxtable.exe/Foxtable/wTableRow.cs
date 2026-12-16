using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000232 RID: 562
	[o_00__("A0063")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class wTableRow
	{
		// Token: 0x06001ADB RID: 6875 RVA: 0x000BDEB5 File Offset: 0x000BC0B5
		public wTableRow()
		{
			this.o0o._0O0o0. = new List<string>();
		}

		// Token: 0x170005AF RID: 1455
		// (get) Token: 0x06001ADC RID: 6876 RVA: 0x000BDEC8 File Offset: 0x000BC0C8
		// (set) Token: 0x06001ADD RID: 6877 RVA: 0x000BDED0 File Offset: 0x000BC0D0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string Class
		{
			get
			{
				return this.ooo.0o.;
			}
			set
			{
				this.ooo.0o. = value;
			}
		}

		/// <summary>
		/// 用于设置行的属性
		/// </summary>
		/// <returns></returns>
		// Token: 0x170005B0 RID: 1456
		// (get) Token: 0x06001ADE RID: 6878 RVA: 0x000BDED9 File Offset: 0x000BC0D9
		// (set) Token: 0x06001ADF RID: 6879 RVA: 0x000BDEE1 File Offset: 0x000BC0E1
		public string Attribute
		{
			get
			{
				return this.oO0oo0._Oo.;
			}
			set
			{
				this.oO0oo0._Oo. = value;
			}
		}

		/// <summary>
		/// 用于手工设置行的主键值
		/// </summary>
		/// <returns></returns>
		// Token: 0x170005B1 RID: 1457
		// (get) Token: 0x06001AE0 RID: 6880 RVA: 0x000BDEEA File Offset: 0x000BC0EA
		// (set) Token: 0x06001AE1 RID: 6881 RVA: 0x000BDEF2 File Offset: 0x000BC0F2
		public string Primarykey
		{
			get
			{
				return this.oOOo._O.;
			}
			set
			{
				this.oOOo._O. = value;
			}
		}

		/// <summary>
		/// 增加多个单元格
		/// </summary>
		/// <param name="values">各单元格的值</param>
		// Token: 0x06001AE2 RID: 6882 RVA: 0x000BDEFB File Offset: 0x000BC0FB
		[o_00__("A0068")]
		public void AddCells(params string[] values)
		{
			this.o0o._0O0o0..AddRange(values);
		}

		/// <summary>
		/// 增加多个单元
		/// </summary>
		/// <param name="values">一个包括各单元格值的集合或数组</param>
		// Token: 0x06001AE3 RID: 6883 RVA: 0x000BDF09 File Offset: 0x000BC109
		[o_00__("A0068")]
		public void AddCells(IEnumerable<string> values)
		{
			this.o0o._0O0o0..AddRange(values);
		}

		/// <summary>
		/// 增加一个单元格
		/// </summary>
		/// <param name="value">单元格的值</param>
		/// <param name="Attribute">可选参数，用于设置单元格的属性</param>
		// Token: 0x06001AE4 RID: 6884 RVA: 0x000BDF17 File Offset: 0x000BC117
		[o_00__("A0068")]
		public void AddCell(string value, string Attribute = "")
		{
			if (Operators.CompareString(Attribute, "", true) > 0)
			{
				this.o0o._0O0o0..Add(value + "\v" + Attribute);
				return;
			}
			this.o0o._0O0o0..Add(value);
		}

		// Token: 0x06001AE5 RID: 6885 RVA: 0x000BDF4C File Offset: 0x000BC14C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void <<EMPTY_NAME>>(StringBuilder A_0, int A_1, wRowCollection A_2, int A_3, bool A_4, int A_5, string A_6 = "")
		{
			A_0.Append("<tr");
			if (Operators.CompareString(this.Attribute, "", true) > 0)
			{
				A_0.Append(" " + this.Attribute);
			}
			if (Operators.CompareString(this.oOOo._O., "", true) > 0)
			{
				A_0.Append(" data-key='" + this.oOOo._O. + "'");
			}
			if (A_4)
			{
				this.Class += " alt";
			}
			if (Operators.CompareString(this.Class, "", true) > 0)
			{
				A_0.Append(" class='" + this.Class + "'");
			}
			A_0.Append(">");
			string[] array = new string[0];
			if (Operators.CompareString(A_6, "", true) > 0)
			{
				array = A_6.Split(new char[]
				{
					','
				});
			}
			int num = this.o0o._0O0o0..Count - 1;
			int i = 0;
			while (i <= num)
			{
				string text = this.o0o._0O0o0.[i];
				int num2 = 1;
				int num3 = 1;
				if (this.ooo.0o.)
				{
					this.ooo.0o.(A_1, i, A_2, ref num2, ref num3);
					if (num2 != -1 && num3 != -1)
					{
						A_0.Append("<th data-idx='" + Conversions.ToString(i) + "'");
						if (num2 > 1)
						{
							A_0.Append(" rowspan='" + Conversions.ToString(num2) + "'");
						}
						if (num3 > 1)
						{
							A_0.Append(" colspan='" + Conversions.ToString(num3) + "'");
						}
						if ((A_1 == 0 || A_2[A_1 - 1].o0o._0O0o0..Count > i) && array.Length > i && Operators.CompareString(array[i], "", true) > 0)
						{
							A_0.Append(" width='" + array[i] + "'");
							goto IL_241;
						}
						goto IL_241;
					}
				}
				else
				{
					if (A_3 > i)
					{
						num2 = this.ooo.0o.(A_1, i, A_2);
						if (num2 == -1)
						{
							goto IL_2B8;
						}
					}
					if (i < A_5)
					{
						A_0.Append("<th");
					}
					else
					{
						A_0.Append("<td");
					}
					if (num2 > 1)
					{
						A_0.Append(" rowspan='" + Conversions.ToString(num2) + "'");
						goto IL_241;
					}
					goto IL_241;
				}
				IL_2B8:
				i++;
				continue;
				IL_241:
				if (text.IndexOf('\v') >= 0)
				{
					string[] array2 = text.Split(new char[]
					{
						'\v'
					});
					A_0.Append(" " + array2[1] + ">" + array2[0]);
				}
				else
				{
					A_0.Append(">" + text);
				}
				if (this.ooo.0o. || i < A_5)
				{
					A_0.Append("</th>");
					goto IL_2B8;
				}
				A_0.Append("</td>");
				goto IL_2B8;
			}
			A_0.AppendLine("</tr>");
		}

		// Token: 0x06001AE6 RID: 6886 RVA: 0x000BE228 File Offset: 0x000BC428
		private int <<EMPTY_NAME>>(int A_0, int A_1, wRowCollection A_2)
		{
			int num = 1;
			int result;
			if (A_0 > 0 && A_2[A_0 - 1].o0o._0O0o0..Count > A_1 && this.ooo.0o.(A_2[A_0 - 1].o0o._0O0o0.[A_1], this.o0o._0O0o0.[A_1]))
			{
				result = -1;
			}
			else
			{
				int num2 = A_0 + 1;
				int num3 = A_2.Count - 1;
				int num4 = num2;
				while (num4 <= num3 && A_2[num4].o0o._0O0o0..Count > A_1 && this.ooo.0o.(A_2[num4].o0o._0O0o0.[A_1], this.o0o._0O0o0.[A_1]))
				{
					num++;
					num4++;
				}
				result = num;
			}
			return result;
		}

		// Token: 0x06001AE7 RID: 6887 RVA: 0x000BE2D8 File Offset: 0x000BC4D8
		private bool <<EMPTY_NAME>>(string A_0, string A_1)
		{
			string[] array = A_0.Split(new char[]
			{
				'\v'
			});
			string[] array2 = A_1.Split(new char[]
			{
				'\v'
			});
			return Operators.CompareString(array[0], array2[0], true) == 0;
		}

		// Token: 0x06001AE8 RID: 6888 RVA: 0x000BE318 File Offset: 0x000BC518
		private void <<EMPTY_NAME>>(int A_0, int A_1, wRowCollection A_2, ref int A_3, ref int A_4)
		{
			if (A_0 > 0 && A_2[A_0 - 1].o0o._0O0o0..Count > A_1 && this.ooo.0o.(A_2[A_0 - 1].o0o._0O0o0.[A_1], this.o0o._0O0o0.[A_1]))
			{
				A_3 = -1;
			}
			if (A_3 == 1 && A_1 > 0 && Operators.CompareString(this.o0o._0O0o0.[A_1], this.o0o._0O0o0.[A_1 - 1], true) == 0)
			{
				bool flag = true;
				int num = A_0 + 1;
				int num2 = A_2.Count - 1;
				int num3 = num;
				while (num3 <= num2 && A_2[num3].o0o._0O0o0..Count > A_1)
				{
					if (this.ooo.0o.(A_2[num3].o0o._0O0o0.[A_1 - 1], this.o0o._0O0o0.[A_1]) ^ this.ooo.0o.(A_2[num3].o0o._0O0o0.[A_1], this.o0o._0O0o0.[A_1]))
					{
						flag = false;
						break;
					}
					if (!this.ooo.0o.(A_2[num3].o0o._0O0o0.[A_1 - 1], this.o0o._0O0o0.[A_1]))
					{
						break;
					}
					num3++;
				}
				if (flag)
				{
					A_4 = -1;
				}
			}
			if (A_3 == 1 && A_4 == 1)
			{
				int num4 = A_0 + 1;
				int num5 = A_2.Count - 1;
				int num6 = num4;
				while (num6 <= num5 && A_2[num6].o0o._0O0o0..Count > A_1 && this.ooo.0o.(A_2[num6].o0o._0O0o0.[A_1], this.o0o._0O0o0.[A_1]))
				{
					A_3++;
					num6++;
				}
				int num7 = A_1 + 1;
				int num8 = this.o0o._0O0o0..Count - 1;
				for (int i = num7; i <= num8; i++)
				{
					bool flag2 = true;
					int num9 = A_0 + A_3 - 1;
					for (int j = A_0; j <= num9; j++)
					{
						if (A_2[j].o0o._0O0o0..Count <= i || !this.ooo.0o.(A_2[j].o0o._0O0o0.[i], this.o0o._0O0o0.[A_1]))
						{
							flag2 = false;
							break;
						}
					}
					if (!flag2)
					{
						break;
					}
					A_4++;
				}
			}
		}

		// Token: 0x04000B53 RID: 2899
		internal bool <<EMPTY_NAME>>;

		// Token: 0x04000B54 RID: 2900
		internal List<string> <<EMPTY_NAME>>;

		// Token: 0x04000B55 RID: 2901
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B56 RID: 2902
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B57 RID: 2903
		internal string <<EMPTY_NAME>>;
	}
}
