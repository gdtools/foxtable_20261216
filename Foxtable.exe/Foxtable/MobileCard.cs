using System;
using System.ComponentModel;
using System.Reflection;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200023D RID: 573
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class MobileCard
	{
		// Token: 0x06001B68 RID: 7016 RVA: 0x000C09B0 File Offset: 0x000BEBB0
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

		// Token: 0x170005D6 RID: 1494
		// (get) Token: 0x06001B69 RID: 7017 RVA: 0x000C0A3C File Offset: 0x000BEC3C
		// (set) Token: 0x06001B6A RID: 7018 RVA: 0x000C0A44 File Offset: 0x000BEC44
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

		// Token: 0x170005D7 RID: 1495
		// (get) Token: 0x06001B6B RID: 7019 RVA: 0x000C0A4D File Offset: 0x000BEC4D
		// (set) Token: 0x06001B6C RID: 7020 RVA: 0x000C0A55 File Offset: 0x000BEC55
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

		// Token: 0x170005D8 RID: 1496
		// (get) Token: 0x06001B6D RID: 7021 RVA: 0x000C0A5E File Offset: 0x000BEC5E
		// (set) Token: 0x06001B6E RID: 7022 RVA: 0x000C0A66 File Offset: 0x000BEC66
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

		// Token: 0x170005D9 RID: 1497
		// (get) Token: 0x06001B6F RID: 7023 RVA: 0x000C0A6F File Offset: 0x000BEC6F
		// (set) Token: 0x06001B70 RID: 7024 RVA: 0x000C0A77 File Offset: 0x000BEC77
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

		// Token: 0x170005DA RID: 1498
		// (get) Token: 0x06001B71 RID: 7025 RVA: 0x000C0A80 File Offset: 0x000BEC80
		// (set) Token: 0x06001B72 RID: 7026 RVA: 0x000C0A88 File Offset: 0x000BEC88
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

		// Token: 0x170005DB RID: 1499
		// (get) Token: 0x06001B73 RID: 7027 RVA: 0x000C0A91 File Offset: 0x000BEC91
		// (set) Token: 0x06001B74 RID: 7028 RVA: 0x000C0A99 File Offset: 0x000BEC99
		[o_oo_oOo__(6.0)]
		[DisplayName("邮编")]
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

		// Token: 0x170005DC RID: 1500
		// (get) Token: 0x06001B75 RID: 7029 RVA: 0x000C0AA2 File Offset: 0x000BECA2
		// (set) Token: 0x06001B76 RID: 7030 RVA: 0x000C0AAA File Offset: 0x000BECAA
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

		// Token: 0x170005DD RID: 1501
		// (get) Token: 0x06001B77 RID: 7031 RVA: 0x000C0AB3 File Offset: 0x000BECB3
		// (set) Token: 0x06001B78 RID: 7032 RVA: 0x000C0ABB File Offset: 0x000BECBB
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

		// Token: 0x170005DE RID: 1502
		// (get) Token: 0x06001B79 RID: 7033 RVA: 0x000C0AC4 File Offset: 0x000BECC4
		// (set) Token: 0x06001B7A RID: 7034 RVA: 0x000C0ACC File Offset: 0x000BECCC
		[o_oo_oOo__(9.0)]
		[DisplayName("手机")]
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

		// Token: 0x170005DF RID: 1503
		// (get) Token: 0x06001B7B RID: 7035 RVA: 0x000C0AD5 File Offset: 0x000BECD5
		// (set) Token: 0x06001B7C RID: 7036 RVA: 0x000C0ADD File Offset: 0x000BECDD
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

		// Token: 0x170005E0 RID: 1504
		// (get) Token: 0x06001B7D RID: 7037 RVA: 0x000C0AE6 File Offset: 0x000BECE6
		// (set) Token: 0x06001B7E RID: 7038 RVA: 0x000C0AEE File Offset: 0x000BECEE
		[o_oo_oOo__(12.0)]
		[DisplayName("网址")]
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

		// Token: 0x06001B7F RID: 7039 RVA: 0x000C0AF8 File Offset: 0x000BECF8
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

		// Token: 0x04000B88 RID: 2952
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B89 RID: 2953
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B8A RID: 2954
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B8B RID: 2955
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B8C RID: 2956
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B8D RID: 2957
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B8E RID: 2958
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B8F RID: 2959
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B90 RID: 2960
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B91 RID: 2961
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B92 RID: 2962
		private string <<EMPTY_NAME>>;
	}
}
