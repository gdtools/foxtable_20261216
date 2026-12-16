using System;
using System.ComponentModel;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000238 RID: 568
	[o_00__("A0083")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class wToptips : wElement, O__O__OoO_
	{
		// Token: 0x06001B15 RID: 6933 RVA: 0x000BEFC7 File Offset: 0x000BD1C7
		internal wToptips(string A_0, string A_1, string A_2) : base(A_0, A_1)
		{
			this.oo0.00____0. = A_2;
		}

		/// <summary>
		/// 整数型，默认为0，用于设置TopTips初始显示的毫秒数
		/// </summary>
		/// <returns></returns>
		// Token: 0x170005C4 RID: 1476
		// (get) Token: 0x06001B16 RID: 6934 RVA: 0x000BEFD8 File Offset: 0x000BD1D8
		// (set) Token: 0x06001B17 RID: 6935 RVA: 0x000BEFE0 File Offset: 0x000BD1E0
		public int msec
		{
			get
			{
				return this.oo0.00____0.;
			}
			set
			{
				this.oo0.00____0. = value;
			}
		}

		// Token: 0x170005C5 RID: 1477
		// (get) Token: 0x06001B18 RID: 6936 RVA: 0x000BEFE9 File Offset: 0x000BD1E9
		private string baseClass
		{
			get
			{
				return "weui_toptips weui_warn fox_toptips";
			}
		}

		// Token: 0x06001B19 RID: 6937 RVA: 0x000BEFF0 File Offset: 0x000BD1F0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void <<EMPTY_NAME>>(StringBuilder A_0, wui A_1)
		{
			string text = "<div";
			if (Operators.CompareString(base.Class, "", true) == 0)
			{
				text = text + " class='" + this.baseClass + "'";
			}
			else
			{
				text = string.Concat(new string[]
				{
					text,
					" class='",
					this.baseClass,
					" ",
					base.Class,
					"'"
				});
			}
			text = string.Concat(new string[]
			{
				text,
				" name='",
				base.ID,
				"' id='",
				base.ID,
				"'style='display:none'"
			});
			if (Operators.CompareString(base.Attribute, "", true) > 0)
			{
				text = text + " " + base.Attribute;
			}
			text = text + ">" + this.oo0.00____0. + "</div>";
			A_0.AppendLine(text);
			if (this.msec > 0)
			{
				A_1.Scripts.Add(string.Concat(new string[]
				{
					"show('",
					base.ID,
					"',",
					Conversions.ToString(this.msec),
					");"
				}));
			}
		}

		// Token: 0x04000B6E RID: 2926
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B6F RID: 2927
		private int <<EMPTY_NAME>>;
	}
}
