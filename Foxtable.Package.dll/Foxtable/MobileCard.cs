using System;
using System.ComponentModel;
using System.Reflection;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000230 RID: 560
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class MobileCard
	{
		// Token: 0x06001A19 RID: 6681 RVA: 0x000A8588 File Offset: 0x000A6788
		public MobileCard()
		{
			this.O._oO. = "";
			this.o___OO.0_O0. = "";
			this.OO0_oo.O_Oo. = "";
			this.oOOO0_.Oo_0_00. = "";
			this.o0O__O.OO_oo. = "";
			this.O0_oO0o_.__. = "";
			this.OO.__. = "";
			this.oO.oo0_O. = "";
			this.oo_ooo.OO. = "";
			this.o_OOo00.OO_0. = "";
			this.O_OOoO00_.o. = "";
		}

		// Token: 0x170005D5 RID: 1493
		// (get) Token: 0x06001A1A RID: 6682 RVA: 0x000A8614 File Offset: 0x000A6814
		// (set) Token: 0x06001A1B RID: 6683 RVA: 0x000A861C File Offset: 0x000A681C
		[DisplayName("姓名")]
		[o_oo_oOo__(1.0)]
		public string N
		{
			get
			{
				return this.O._oO.;
			}
			set
			{
				this.O._oO. = value;
			}
		}

		// Token: 0x170005D6 RID: 1494
		// (get) Token: 0x06001A1C RID: 6684 RVA: 0x000A8625 File Offset: 0x000A6825
		// (set) Token: 0x06001A1D RID: 6685 RVA: 0x000A862D File Offset: 0x000A682D
		[DisplayName("职务")]
		[o_oo_oOo__(2.0)]
		public string TIL
		{
			get
			{
				return this.o___OO.0_O0.;
			}
			set
			{
				this.o___OO.0_O0. = value;
			}
		}

		// Token: 0x170005D7 RID: 1495
		// (get) Token: 0x06001A1E RID: 6686 RVA: 0x000A8636 File Offset: 0x000A6836
		// (set) Token: 0x06001A1F RID: 6687 RVA: 0x000A863E File Offset: 0x000A683E
		[o_oo_oOo__(3.0)]
		[DisplayName("部门")]
		public string DIV
		{
			get
			{
				return this.OO0_oo.O_Oo.;
			}
			set
			{
				this.OO0_oo.O_Oo. = value;
			}
		}

		// Token: 0x170005D8 RID: 1496
		// (get) Token: 0x06001A20 RID: 6688 RVA: 0x000A8647 File Offset: 0x000A6847
		// (set) Token: 0x06001A21 RID: 6689 RVA: 0x000A864F File Offset: 0x000A684F
		[DisplayName("公司")]
		[o_oo_oOo__(4.0)]
		public string COR
		{
			get
			{
				return this.oOOO0_.Oo_0_00.;
			}
			set
			{
				this.oOOO0_.Oo_0_00. = value;
			}
		}

		// Token: 0x170005D9 RID: 1497
		// (get) Token: 0x06001A22 RID: 6690 RVA: 0x000A8658 File Offset: 0x000A6858
		// (set) Token: 0x06001A23 RID: 6691 RVA: 0x000A8660 File Offset: 0x000A6860
		[DisplayName("地址")]
		[o_oo_oOo__(5.0)]
		public string ADR
		{
			get
			{
				return this.o0O__O.OO_oo.;
			}
			set
			{
				this.o0O__O.OO_oo. = value;
			}
		}

		// Token: 0x170005DA RID: 1498
		// (get) Token: 0x06001A24 RID: 6692 RVA: 0x000A8669 File Offset: 0x000A6869
		// (set) Token: 0x06001A25 RID: 6693 RVA: 0x000A8671 File Offset: 0x000A6871
		[DisplayName("邮编")]
		[o_oo_oOo__(6.0)]
		public string ZIP
		{
			get
			{
				return this.O0_oO0o_.__.;
			}
			set
			{
				this.O0_oO0o_.__. = value;
			}
		}

		// Token: 0x170005DB RID: 1499
		// (get) Token: 0x06001A26 RID: 6694 RVA: 0x000A867A File Offset: 0x000A687A
		// (set) Token: 0x06001A27 RID: 6695 RVA: 0x000A8682 File Offset: 0x000A6882
		[DisplayName("电话")]
		[o_oo_oOo__(7.0)]
		public string TEL
		{
			get
			{
				return this.OO.__.;
			}
			set
			{
				this.OO.__. = value;
			}
		}

		// Token: 0x170005DC RID: 1500
		// (get) Token: 0x06001A28 RID: 6696 RVA: 0x000A868B File Offset: 0x000A688B
		// (set) Token: 0x06001A29 RID: 6697 RVA: 0x000A8693 File Offset: 0x000A6893
		[o_oo_oOo__(8.0)]
		[DisplayName("传真")]
		public string FAX
		{
			get
			{
				return this.oO.oo0_O.;
			}
			set
			{
				this.oO.oo0_O. = value;
			}
		}

		// Token: 0x170005DD RID: 1501
		// (get) Token: 0x06001A2A RID: 6698 RVA: 0x000A869C File Offset: 0x000A689C
		// (set) Token: 0x06001A2B RID: 6699 RVA: 0x000A86A4 File Offset: 0x000A68A4
		[DisplayName("手机")]
		[o_oo_oOo__(9.0)]
		public string M
		{
			get
			{
				return this.oo_ooo.OO.;
			}
			set
			{
				this.oo_ooo.OO. = value;
			}
		}

		// Token: 0x170005DE RID: 1502
		// (get) Token: 0x06001A2C RID: 6700 RVA: 0x000A86AD File Offset: 0x000A68AD
		// (set) Token: 0x06001A2D RID: 6701 RVA: 0x000A86B5 File Offset: 0x000A68B5
		[DisplayName("邮箱")]
		[o_oo_oOo__(10.0)]
		public string EM
		{
			get
			{
				return this.o_OOo00.OO_0.;
			}
			set
			{
				this.o_OOo00.OO_0. = value;
			}
		}

		// Token: 0x170005DF RID: 1503
		// (get) Token: 0x06001A2E RID: 6702 RVA: 0x000A86BE File Offset: 0x000A68BE
		// (set) Token: 0x06001A2F RID: 6703 RVA: 0x000A86C6 File Offset: 0x000A68C6
		[DisplayName("网址")]
		[o_oo_oOo__(12.0)]
		public string URL
		{
			get
			{
				return this.O_OOoO00_.o.;
			}
			set
			{
				this.O_OOoO00_.o. = value;
			}
		}

		// Token: 0x06001A30 RID: 6704 RVA: 0x000A86D0 File Offset: 0x000A68D0
		public string GetCardInfo()
		{
			string text = "\u0001\u0010CARD:";
			foreach (PropertyInfo propertyInfo in base.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public))
			{
				string text2 = Conversions.ToString(propertyInfo.GetValue(this, null));
				if (Operators.CompareString(text2, "", true) > 0)
				{
					text = string.Concat(new string[]
					{
						text,
						propertyInfo.Name,
						":",
						text2,
						";"
					});
				}
			}
			return text + ";";
		}

		// Token: 0x04000AFB RID: 2811
		private string <<EMPTY_NAME>>;

		// Token: 0x04000AFC RID: 2812
		private string <<EMPTY_NAME>>;

		// Token: 0x04000AFD RID: 2813
		private string <<EMPTY_NAME>>;

		// Token: 0x04000AFE RID: 2814
		private string <<EMPTY_NAME>>;

		// Token: 0x04000AFF RID: 2815
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B00 RID: 2816
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B01 RID: 2817
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B02 RID: 2818
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B03 RID: 2819
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B04 RID: 2820
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B05 RID: 2821
		private string <<EMPTY_NAME>>;
	}
}
